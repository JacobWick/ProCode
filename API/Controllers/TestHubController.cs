using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

[ApiController]
[Route("[controller]")]
public class TestHubController : ControllerBase
{
    private readonly IHubContext<NotificationHub> _hub;
    public TestHubController(IHubContext<NotificationHub> hub) => _hub = hub;

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] string msg)
    {
        await _hub.Clients.All.SendAsync("ReceiveNotification", new { message = msg, date = DateTime.UtcNow });
        return Ok();
    }
}