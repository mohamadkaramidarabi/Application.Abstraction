using System.Text.Json.Serialization;

namespace Application.Abstraction.CQRS.Result
{
    public sealed record Success<TResponse, TStatus>(TStatus Status, TResponse Data);

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SuccessResult
    {
        Done,
        Created,
        NoContent,
        Modified
    }
}
