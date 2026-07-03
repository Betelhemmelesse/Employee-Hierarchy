using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Npgsql;
using EmployeeHierarchy.Application.Users.Queries.Models;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using static Dapper.SqlMapper;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;

namespace EmployeeHierarchy.Application.Users.Queries
{
    public class UserQueryPG : IUserQuery
    {
        private readonly string _connectionString = string.Empty;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public UserQueryPG(string constr)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr) ? constr : throw new ArgumentNullException(nameof(constr));
        }

        public async Task<UserQueryModel> GetUserAsync(Guid id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();

            CollectionQuery query = new CollectionQuery();
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });

            var queryString = new QueryString("employee_hierarchy", "users", new UserQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    return await dbConnection.QueryFirstOrDefaultAsync<UserQueryModel>(sql.DataQuery, sql.DynamicParameters);
                }
                catch
                {
                    throw;
                }
            }
        }

        public async Task<UserQueryModel> GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail))
            {
                return null;
            }

            DapperJsonTypeHandlers.EnsureRegistered();

            var byUsernameQuery = new CollectionQuery();
            byUsernameQuery.Filter.Add(new List<Filter> { new Filter { Field = "username", Operator = "=", Value = usernameOrEmail } });

            var queryString = new QueryString("employee_hierarchy", "users", new UserQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;

                try
                {
                    var byUsernameSql = constructQuery.Construct(byUsernameQuery);
                    var user = await dbConnection.QueryFirstOrDefaultAsync<UserQueryModel>(byUsernameSql.DataQuery, byUsernameSql.DynamicParameters);
                    if (user != null)
                    {
                        return user;
                    }

                    var byEmailQuery = new CollectionQuery();
                    byEmailQuery.Filter.Add(new List<Filter> { new Filter { Field = "email", Operator = "=", Value = usernameOrEmail } });
                    var byEmailSql = constructQuery.Construct(byEmailQuery);
                    return await dbConnection.QueryFirstOrDefaultAsync<UserQueryModel>(byEmailSql.DataQuery, byEmailSql.DynamicParameters);
                }
                catch
                {
                    throw;
                }
            }
        }

        public async Task<CollectionDtoModel<UserSummary>> GetUsersAsync(CollectionQuery query)
        {
            CollectionDtoModel<UserSummary> result = new CollectionDtoModel<UserSummary>();
            var queryString = new QueryString("employee_hierarchy", "users", new UserSummary());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);
            DapperJsonTypeHandlers.EnsureRegistered();

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    if (!query.Count)
                    {
                        var data = await dbConnection.QueryAsync<UserSummary>(sql.DataQuery, sql.DynamicParameters);
                        result.Items = data.AsList();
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
