using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using PokerHands.Bll;

namespace PokerHands.Api;

// POST /api/hands  { "hands": [ { "playerName": "Alice", "cards": ["2H", "3D", "5S", "9C", "KD"] }, ... ] }
public class PokerHandsFunction(IValidator<PokerHandsRequest> validator)
{
    [Function("hands")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "hands")] HttpRequestData request)
    {
        PokerHandsRequest? body;
        try
        {
            body = await JsonSerializer.DeserializeAsync<PokerHandsRequest>(request.Body, JsonSerializerOptions.Web);
        }
        catch (JsonException)
        {
            body = null;
        }

        if (body is null)
        {
            return await BadRequest(request, [new { property = "", message = "The request body must be valid JSON." }]);
        }

        var result = await validator.ValidateAsync(body);
        if (!result.IsValid)
        {
            return await BadRequest(request, result.Errors.Select(e => new { property = e.PropertyName, message = e.ErrorMessage }));
        }

        return request.CreateResponse(HttpStatusCode.OK);
    }

    private static async Task<HttpResponseData> BadRequest(HttpRequestData request, IEnumerable<object> errors)
    {
        var response = request.CreateResponse(HttpStatusCode.BadRequest);
        await response.WriteAsJsonAsync(new { errors });
        return response;
    }
}
