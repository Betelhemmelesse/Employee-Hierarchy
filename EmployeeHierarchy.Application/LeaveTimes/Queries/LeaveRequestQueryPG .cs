using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Newtonsoft.Json.Linq;
using Npgsql;
using static Dapper.SqlMapper;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Queries
{
    public class LeaveRequestQueryPG : ILeaveRequestQuery
    {
        private readonly string _connectionString = string.Empty;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public LeaveRequestQueryPG(string constr)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr) ? constr : throw new ArgumentNullException(nameof(constr));
        }

        public async Task<LeaveRequestQueryModel> GetLeaveRequestAsync(Guid id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();
            AddTypeHandler(CollectionHandler<LeaveApprovalListItem>.Instance);

            CollectionQuery query = new CollectionQuery();
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });
            query.AddAggregateInclude(new AggregateInclude(
                "leave_requests",
                "leave_approvals",
                "leave_request_id",
                "id",
                "Approvals",
                new LeaveApprovalListItem()));

            var queryString = new QueryString("employee_hierarchy", "leave_requests", new LeaveRequestQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();
                DefaultTypeMap.MatchNamesWithUnderscores = true;

                var sql = constructQuery.Construct(query);
                var model = await dbConnection.QueryFirstOrDefaultAsync<LeaveRequestQueryModel>(sql.DataQuery, sql.DynamicParameters);
                if (model == null)
                    return null;

                // Map legacy column names to API response fields (company style: set derived fields after query).
                model.PositionId = model.EmployeeId;
                model.Duration = model.DurationStartDate == default && model.DurationEndDate == default && model.DurationTotalDays == 0
                    ? null
                    : JObject.FromObject(new
                    {
                        startDate = model.DurationStartDate,
                        endDate = model.DurationEndDate,
                        totalDays = model.DurationTotalDays
                    });

                var level1 = model.Approvals?.FirstOrDefault(a => a.ApprovalLevel == 1);
                model.ApproverName = level1?.ApproverName ?? string.Empty;
                return model;
            }
        }

        public async Task<CollectionDtoModel<LeaveRequestSummary>> GetLeaveRequestsAsync(CollectionQuery query)
        {
            DapperJsonTypeHandlers.EnsureRegistered();
            AddTypeHandler(CollectionHandler<LeaveApprovalListItem>.Instance);

            CollectionDtoModel<LeaveRequestSummary> result = new CollectionDtoModel<LeaveRequestSummary>();

            query.AddAggregateInclude(new AggregateInclude(
                "leave_requests",
                "leave_approvals",
                "leave_request_id",
                "id",
                "Approvals",
                new LeaveApprovalListItem()));

            var queryString = new QueryString("employee_hierarchy", "leave_requests", new LeaveRequestSummary());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();
                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    if (!query.Count)
                    {
                        var data = await dbConnection.QueryAsync<LeaveRequestSummary>(sql.DataQuery, sql.DynamicParameters);
                        var list = data.AsList();

                        foreach (var item in list)
                        {
                            item.PositionId = item.EmployeeId;
                            item.Duration = item.DurationStartDate == default && item.DurationEndDate == default && item.DurationTotalDays == 0
                                ? null
                                : JObject.FromObject(new
                                {
                                    startDate = item.DurationStartDate,
                                    endDate = item.DurationEndDate,
                                    totalDays = item.DurationTotalDays
                                });

                            var level1 = item.Approvals?.FirstOrDefault(a => a.ApprovalLevel == 1);
                            item.ApproverName = level1?.ApproverName ?? string.Empty;
                        }

                        result.Items = list;
                    }

                    var count = await dbConnection.QueryFirstOrDefaultAsync<int>(sql.CountQuery, sql.DynamicParameters);
                    result.Total = count;
                    return result;
                }
                catch
                {
                    throw;
                }
            }
        }
    }
}
