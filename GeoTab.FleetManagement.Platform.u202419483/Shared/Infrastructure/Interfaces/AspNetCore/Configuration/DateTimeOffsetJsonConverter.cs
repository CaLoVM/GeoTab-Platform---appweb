using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>
///     Reads and writes <see cref="DateTimeOffset" /> values using the fixed <c>"yyyy-MM-dd HH:mm:ss"</c> format
///     (interpreted as UTC), as required for request/response payloads across the platform.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class DateTimeOffsetJsonConverter : JsonConverter<DateTimeOffset>
{
    private const string Format = "yyyy-MM-dd HH:mm:ss";

    /// <inheritdoc />
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        var dateTime = DateTime.ParseExact(value!, Format, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        return new DateTimeOffset(dateTime);
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.UtcDateTime.ToString(Format, CultureInfo.InvariantCulture));
    }
}
