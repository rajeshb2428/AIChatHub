
using AIChatHub.Application.Features.Chat;
using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Features.Chat.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIChatHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatApplicationService _chatService;

    public ChatController(IChatApplicationService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Chat(ChatRequest request)
    {
        var response = await _chatService.GetResponseAsync(request);

        return Ok(response);
    }
    [HttpPost("stream")]
    public async Task Stream(ChatRequest request)
    {
        Response.ContentType = "text/event-stream";
        Response.Headers.Append(
            "Cache-Control",
            "no-cache"
        );

        Response.Headers.Append(
            "X-Accel-Buffering",
            "no"
        );


        await foreach(var chunk in _chatService.StreamResponseAsync(request))
        {   
            // Console.WriteLine(
            //     $"Sending chunk: {chunk.Content}"
            // );
            await Response.WriteAsync(
                $"data: {chunk.Content}\n\n"
            );

            await Response.Body.FlushAsync();
        }
    }

    [HttpGet("embedding")]
    public async Task<IActionResult> TestEmbedding(
        [FromServices] IEmbeddingProvider provider)
    {
        var vector =
            await provider.GenerateEmbeddingAsync(
                "Dependency Injection in ASP.NET Core");


        return Ok(new
        {
            Size = vector.Length,
            FirstValues = vector.Take(5)
        });
    }

} 