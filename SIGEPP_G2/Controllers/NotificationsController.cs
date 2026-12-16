using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.DTOs.Notifications;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<NotificationDto>>> GetMine([FromQuery] bool unreadOnly = false) =>
        Ok(await notificationService.GetMineAsync(User.GetUserId(), unreadOnly));
    
    [HttpGet("{unread-count}")]
    public async Task<IActionResult> UnreadCount() =>
        Ok(new { count = await notificationService.CountUnreadAsync(User.GetUserId()) });

    [HttpPost("{id}/unread}")]
    public async Task<IActionResult> MarkAsRead(string id)
    {
        await notificationService.MarkAsReadAsync(User.GetUserId(), id);
        return Ok();
    }
    
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await notificationService.MarkAllAsReadAsync(User.GetUserId());
        return NoContent();
    }
    
}