using System;
using System.Data;
using System.Text.Json;
using Dapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Application.Dapper
{
    public static class DapperJsonTypeHandlers
    {
        public static void EnsureRegistered()
        {
            SqlMapper.AddTypeHandler(JObjectHandler.Instance);
            SqlMapper.AddTypeHandler(JArrayHandler.Instance);
        }
    }

    public sealed class JObjectHandler : SqlMapper.TypeHandler<JObject>
    {
        public static readonly JObjectHandler Instance = new();

        private JObjectHandler() { }

        public override void SetValue(IDbDataParameter parameter, JObject? value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value?.ToString(Formatting.None) ?? "{}";
        }

        public override JObject Parse(object value)
        {
            if (value is null or DBNull) return new JObject();
            if (value is string s) return string.IsNullOrWhiteSpace(s) ? new JObject() : JObject.Parse(s);
            var fullName = value.GetType().FullName;
            if (string.Equals(fullName, "NpgsqlTypes.NpgsqlJsonb", StringComparison.Ordinal)
                || string.Equals(fullName, "NpgsqlTypes.NpgsqlJson", StringComparison.Ordinal))
                return JObject.Parse(value.ToString() ?? "{}");
            if (value is JsonElement je) return ParseJsonElement(je);
            if (value is JsonDocument jd) return ParseJsonElement(jd.RootElement);
            if (value is JObject j) return j;
            var serialized = JsonConvert.SerializeObject(value);
            if (string.IsNullOrWhiteSpace(serialized) || serialized == "null")
                return new JObject();
            return serialized.StartsWith("{", StringComparison.Ordinal)
                ? JObject.Parse(serialized)
                : new JObject { ["value"] = JToken.Parse(serialized) };
        }

        private static JObject ParseJsonElement(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Object => JObject.Parse(element.GetRawText()),
                JsonValueKind.Undefined => new JObject(),
                JsonValueKind.Null => new JObject(),
                _ => new JObject { ["value"] = JToken.Parse(element.GetRawText()) }
            };
        }
    }

    public sealed class JArrayHandler : SqlMapper.TypeHandler<JArray>
    {
        public static readonly JArrayHandler Instance = new();

        private JArrayHandler() { }

        public override void SetValue(IDbDataParameter parameter, JArray? value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value?.ToString(Formatting.None) ?? "[]";
        }

        public override JArray Parse(object value)
        {
            if (value is null or DBNull) return new JArray();
            if (value is string s) return string.IsNullOrWhiteSpace(s) ? new JArray() : JArray.Parse(s);
            var fullName = value.GetType().FullName;
            if (string.Equals(fullName, "NpgsqlTypes.NpgsqlJsonb", StringComparison.Ordinal)
                || string.Equals(fullName, "NpgsqlTypes.NpgsqlJson", StringComparison.Ordinal))
                return JArray.Parse(value.ToString() ?? "[]");
            if (value is JsonElement je) return JArray.Parse(je.GetRawText());
            if (value is JArray a) return a;
            var serialized = JsonConvert.SerializeObject(value);
            return string.IsNullOrWhiteSpace(serialized) ? new JArray() : JArray.Parse(serialized);
        }
    }
}
