using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Npgsql;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using static Dapper.SqlMapper;


using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Queries
{
    public class LeaveApprovalQueryPG : ILeaveApprovalQuery
    {
        private readonly string _connectionString = string.Empty;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public LeaveApprovalQueryPG(string constr)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr) ? constr : throw new ArgumentNullException(nameof(constr));
        }


        public async Task<LeaveApprovalQueryModel> GetLeaveApprovalAsync(Guid id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();

            CollectionQuery query = new CollectionQuery();
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });

            var queryString = new QueryString("employee_hierarchy", "leave_approvals", new LeaveApprovalQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    return await dbConnection.QueryFirstOrDefaultAsync<LeaveApprovalQueryModel>(sql.DataQuery, sql.DynamicParameters);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public async Task<CollectionDtoModel<LeaveApprovalSummary>> GetLeaveApprovalsAsync(CollectionQuery query)
        {
            CollectionDtoModel<LeaveApprovalSummary> result = new CollectionDtoModel<LeaveApprovalSummary>();
            var queryString = new QueryString("employee_hierarchy", "leave_approvals", new LeaveApprovalSummary());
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
                        var data = await dbConnection.QueryAsync<LeaveApprovalSummary>(sql.DataQuery, sql.DynamicParameters);
                        result.Items = data.AsList();
                    }

                    var count = await dbConnection.QueryFirstOrDefaultAsync<int>(sql.CountQuery, sql.DynamicParameters);
                    result.Total = count;
                    return result;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}