using System.Text.Json.Serialization;

namespace Application.Abstraction.CQRS.Result
{
    public sealed record Failure<TStatus>(TStatus Status, IReadOnlyList<string> Errors, string? Message = null);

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
