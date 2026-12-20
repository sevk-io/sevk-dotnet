using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk;

internal sealed class JsonValueConverter : JsonConverter<object>
{
    private JsonSerializerOptions? _options;

    public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        JsonElement.ParseValue(ref reader);

    public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
    {
        _options ??= new JsonSerializerOptions(options)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never
        };

        JsonSerializer.Serialize(writer, value, value.GetType(), _options);
    }
}
