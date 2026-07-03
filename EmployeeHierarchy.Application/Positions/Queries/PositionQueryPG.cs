using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Dapper;
using Npgsql;
using EmployeeHierarchy.Application.Positions.Queries.Models;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using static Dapper.SqlMapper;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;

namespace EmployeeHierarchy.Application.Positions.Queries
{
    public class PositionQueryPG : IPositionQuery
    {
        private readonly string _connectionString = string.Empty;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public PositionQueryPG(string constr)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr) ? constr : throw new ArgumentNullException(nameof(constr));
        }

        public async Task<PositionQueryModel> GetPositionAsync(Guid id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();
            AddTypeHandler(CollectionHandler<PositionQueryModel>.Instance);

            CollectionQuery query = new CollectionQuery();
            query.Filter.Add(new List<Filter>() { new Filter { Field = "id", Operator = "=", Value = id.ToString() } });
            query.AddAggregateInclude(new AggregateInclude(
                "positions",
                "positions",
                "parent_id",
                "id",
                "Children",
                new PositionQueryModel()));
            var queryString = new QueryString("employee_hierarchy", "positions", new PositionQueryModel());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    return await dbConnection.QueryFirstOrDefaultAsync<PositionQueryModel>(sql.DataQuery, sql.DynamicParameters);
                }
                catch
                {
                    throw;
                }
            }
        }

       
        public async Task<CollectionDtoModel<PositionSummary>> GetPositionsAsync(CollectionQuery query)
        {
            CollectionDtoModel<PositionSummary> result = new CollectionDtoModel<PositionSummary>();
            var queryString = new QueryString("employee_hierarchy", "positions", new PositionSummary());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);
            DapperJsonTypeHandlers.EnsureRegistered();
            AddTypeHandler(CollectionHandler<PositionSummary>.Instance);

            // Aggregate include: positions -> positions (children)
            // This allows the query builder to return each position with a JSON-aggregated "Children" collection.
            query.AddAggregateInclude(new AggregateInclude(
                "positions",          // parent table
                "positions",          // child table
                "parent_id",          // FK in child table
                "id",                 // PK in parent table
                "Children",           // property name on PositionSummary
                new PositionSummary() // child projection model
            ));

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    if (!query.Count)
                    {
                        var data = await dbConnection.QueryAsync<PositionSummary>(sql.DataQuery, sql.DynamicParameters);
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


        public async Task<CollectionDtoModel<PositionSummary>> GetPositionsByDepartmentAsync(Guid departmentId, CollectionQuery query)
        {
            CollectionDtoModel<PositionSummary> result = new CollectionDtoModel<PositionSummary>();
            var queryString = new QueryString("employee_hierarchy", "positions", new PositionSummary());
            IQueryConstructor constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);
            DapperJsonTypeHandlers.EnsureRegistered();
            AddTypeHandler(CollectionHandler<PositionSummary>.Instance);

            query.Filter.Add(new List<Filter>() { new Filter { Field = "department_id", Operator = "=", Value = departmentId.ToString() } });

            // Aggregate include: positions -> positions (children)
            // query.AddAggregateInclude(new AggregateInclude(
            //     "positions",          // parent table
            //     "positions",          // child table
            //     "parent_id",          // FK in child table
            //     "id",                 // PK in parent table
            //     "Children",           // property name on PositionSummary
            //     new PositionSummary() // child projection model
            // ));

            using (NpgsqlConnection dbConnection = Connection)
            {
                dbConnection.Open();

                DefaultTypeMap.MatchNamesWithUnderscores = true;
                var sql = constructQuery.Construct(query);

                try
                {
                    if (!query.Count)
                    {
                        var data = await dbConnection.QueryAsync<PositionSummary>(sql.DataQuery, sql.DynamicParameters);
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
