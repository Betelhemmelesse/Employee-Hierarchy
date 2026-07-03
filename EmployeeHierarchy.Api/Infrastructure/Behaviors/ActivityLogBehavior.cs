using System;

using System.Security.Claims;

using System.Threading;

using System.Threading.Tasks;

using EmployeeHierarchy.Application.Common;

using EmployeeHierarchy.Application.Users.Commands;

using EmployeeHierarchy.Domain.ActivityLog;

using MediatR;

using Microsoft.AspNetCore.Http;

using Microsoft.Extensions.Logging;

using Microsoft.IdentityModel.JsonWebTokens;

using Newtonsoft.Json.Linq;

using ActivityLogEntity = EmployeeHierarchy.Domain.ActivityLog.ActivityLog;



namespace EmployeeHierarchy.Api.Infrastructure.Behaviors

{

    public class ActivityLogBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>

        where TRequest : IRequest<TResponse>

    {

        private readonly IActivityLogRepository _activityLogRepository;

        private readonly IImmuAuditService _immuAuditService;

        private readonly IActivityLogContentBuilder _activityLogContentBuilder;

        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly ILogger<ActivityLogBehavior<TRequest, TResponse>> _logger;



        public ActivityLogBehavior(

            IActivityLogRepository activityLogRepository,

            IImmuAuditService immuAuditService,

            IActivityLogContentBuilder activityLogContentBuilder,

            IHttpContextAccessor httpContextAccessor,

            ILogger<ActivityLogBehavior<TRequest, TResponse>> logger)

        {

            _activityLogRepository = activityLogRepository;

            _immuAuditService = immuAuditService;

            _activityLogContentBuilder = activityLogContentBuilder;

            _httpContextAccessor = httpContextAccessor;

            _logger = logger;

        }



        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)

        {

            var response = await next();



            if (request is not IAuditableCommand auditable)

                return response;



            if (response is int affected && affected == 0)

                return response;



            if (response == null)

                return response;



            var objectId = auditable.ObjectId;

            if (objectId == Guid.Empty && response is IHasId hasId)

                objectId = hasId.Id;



            if (objectId == Guid.Empty)

            {

                _logger.LogWarning("ActivityLogBehavior could not resolve ObjectId for {RequestType}; skipping audit log.", typeof(TRequest).Name);

                return response;

            }



            var (userId, userName) = await ResolveActorAsync(request, cancellationToken);

            var (title, message) = BuildTitleAndMessage(

                auditable.ObjectType,

                auditable.Action,

                userName);



            JObject? snapshotObject = null;

            try

            {

                if (auditable.CapturedEntity != null)
                    snapshotObject = JObject.FromObject(auditable.CapturedEntity);

            }

            catch (Exception ex)

            {

                _logger.LogWarning(ex, "Failed to serialize snapshot object for {RequestType}; SnapshotObject will be null.", typeof(TRequest).Name);

            }



            var log = new ActivityLogEntity

            {

                Id = Guid.NewGuid(),

                Title = title,

                Message = message,

                Type = auditable.Action,

                ObjectId = objectId,

                ObjectType = auditable.ObjectType,

                UserId = userId,

                UserName = userName,

                AdditionalData = null,

                SnapshotObject = snapshotObject,

                CreatedAt = DateTime.UtcNow

            };



            _activityLogRepository.Add(log);



            // Runs after UserTransactionBehaviour has committed the domain change (see MediatorModule registration order).

            await _activityLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken: cancellationToken);



            await _immuAuditService.StoreHashAsync(log);



            return response;

        }



        private async Task<(Guid UserId, string UserName)> ResolveActorAsync(TRequest request, CancellationToken cancellationToken)

        {

            var httpContext = _httpContextAccessor.HttpContext;

            var personnelIdHeader = httpContext?.Request?.Headers["X-Personnel-Id"].ToString();

            var hasPersonnelHeader = !string.IsNullOrWhiteSpace(personnelIdHeader);



            if (hasPersonnelHeader && Guid.TryParse(personnelIdHeader, out var headerUserId) && headerUserId != Guid.Empty)

            {

                var lookedUp = await LookupUserNameAsync(headerUserId, cancellationToken);

                return (headerUserId, lookedUp);

            }



            var principal = httpContext?.User;

            if (principal?.Identity?.IsAuthenticated == true)

            {

                var subClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value

                    ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var uniqueName = principal.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value

                    ?? principal.FindFirst(ClaimTypes.Name)?.Value;



                if (Guid.TryParse(subClaim, out var jwtUserId) && jwtUserId != Guid.Empty)

                {

                    if (!string.IsNullOrWhiteSpace(uniqueName))

                        return (jwtUserId, uniqueName);



                    var lookedUp = await LookupUserNameAsync(jwtUserId, cancellationToken);

                    return (jwtUserId, lookedUp);

                }



                if (!string.IsNullOrWhiteSpace(uniqueName))

                    return (Guid.Empty, uniqueName);

            }



            // Pre-authentication self-service registration: no acting user exists yet.

            if (request is RegisterCommand)

                return (Guid.Empty, "Self-registered");



            if (!hasPersonnelHeader)

                return (Guid.Empty, "Unknown");



            // Header was present but unparsable or user id was empty.

            return (Guid.Empty, "Unknown");

        }



        private async Task<string> LookupUserNameAsync(Guid userId, CancellationToken cancellationToken)

        {

            return await _activityLogContentBuilder.ResolveUserNameAsync(userId, cancellationToken);

        }



        private (string Title, string Message) BuildTitleAndMessage(

            string objectType,

            string action,

            string userName)

        {

            var actorLabel = string.IsNullOrWhiteSpace(userName) ? "an unknown user" : userName;

            return _activityLogContentBuilder.BuildTitleAndMessage(objectType, action, actorLabel);

        }

    }

}


