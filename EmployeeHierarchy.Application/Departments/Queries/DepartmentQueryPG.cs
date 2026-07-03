using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Npgsql;
using EmployeeHierarchy.Application.Departments.Queries.Models;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using static Dapper.SqlMapper;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;

namespace EmployeeHierarchy.Application.Departments.Queries
{
    public class DepartmentQueryPG : IDepartmentQuery
    {
        private readonly string _connectionString = string.Empty;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public DepartmentQueryPG(string constr)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr) ? constr : throw new ArgumentNullException(nameof(constr));
        }

        public async Task<DepartmentQueryModel> GetDepartmentAsync(Guid id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();

            CollectionQuery query = new CollectionQuery();
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });

            var queryString = new QueryString("employee_hierarchy", "departments", new DepartmentQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    return await dbConnection.QueryFirstOrDefaultAsync<DepartmentQueryModel>(sql.DataQuery, sql.DynamicParameters);
                }
                catch
                {
                    throw;
                }
            }
        }

        public async Task<CollectionDtoModel<DepartmentSummary>> GetDepartmentsAsync(CollectionQuery query)
        {
            CollectionDtoModel<DepartmentSummary> result = new CollectionDtoModel<DepartmentSummary>();
            var queryString = new QueryString("employee_hierarchy", "departments", new DepartmentSummary());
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
                        var data = await dbConnection.QueryAsync<DepartmentSummary>(sql.DataQuery, sql.DynamicParameters);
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
