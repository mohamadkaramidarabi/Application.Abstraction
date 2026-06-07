using System.Text.Json.Serialization;

namespace Application.Abstraction.CQRS.Result
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FailureResult
    {
        Validation,
        NotFound,
        Unauthorized,
        Forbidden,
        Server,
        Timeout
    }
}
