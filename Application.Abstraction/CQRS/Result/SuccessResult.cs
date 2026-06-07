using System.Text.Json.Serialization;

namespace Application.Abstraction.CQRS.Result
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SuccessResult
    {
        Done,
        Created,
        NoContent,
        Modified
    }
}
