using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.Bland.Calls.Requests;
using Soenneker.Bland.Calls.Responses;

namespace Soenneker.Bland.Calls;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(CreateCallRequest))]
[JsonSerializable(typeof(CreateCallResponse))]
[JsonSerializable(typeof(CallDetailsResponse))]
[JsonSerializable(typeof(CallsResponse))]
[JsonSerializable(typeof(CallStatusResponse))]
internal partial class BlandCallHttpJsonContext : JsonSerializerContext
{
}
