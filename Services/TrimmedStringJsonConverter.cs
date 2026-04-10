using System.Text.Json;
using System.Text.Json.Serialization;

namespace EquityYouthApp.Services
{
    public class TrimmedStringJsonConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString()?.Trim() ?? string.Empty;

            // même logique que ton binder
            if (!string.IsNullOrEmpty(value) && char.IsDigit(value[0]))
            {
                throw new JsonException("String cannot start with a digit");
            }

            return value;
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}