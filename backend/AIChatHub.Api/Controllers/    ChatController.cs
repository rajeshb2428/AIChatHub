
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
} 