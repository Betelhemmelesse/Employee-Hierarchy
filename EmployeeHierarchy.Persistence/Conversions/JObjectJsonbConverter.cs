using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Persistence.Conversions
{
    /// <summary>
    /// EF Core maps jsonb via System.Text.Json by default, which corrupts Newtonsoft JObject
    /// (scalar properties become empty arrays). Store and load as JSON text instead.
    /// </summary>
    public sealed class JObjectJsonbConverter : ValueConverter<JObject?, string?>
    {
        public JObjectJsonbConverter()
            : base(
                v => v == null ? null : v.ToString(Formatting.None),
                v => string.IsNullOrWhiteSpace(v) ? null : JObject.Parse(v))
        {
        }
    }
}
