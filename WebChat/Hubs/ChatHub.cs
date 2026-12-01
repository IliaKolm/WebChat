using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebChat.Models;
using WebChat.Data;
using Microsoft.EntityFrameworkCore;

namespace WebChat.Hubs;

public class ChatHub(MyAplicationContext db) : Hub
{
    private string Room => (string)Context.Items["room"]!;

    public override async Task OnConnectedAsync()
    {
        var room = Context.GetHttpContext()?.Request.Query["room"].ToString();
        if (string.IsNullOrEmpty(room) || room == "public") room = "public";
        else if (Guid.TryParse(room, out var id)) room = id.ToString();
        else { Context.Abort(); return; }
        Context.Items["room"] = room;
        await Groups.AddToGroupAsync(Context.ConnectionId, room);
        await Clients.Caller.SendAsync("History", await db.Messages.Where(m => m.Room == room).OrderBy(m => m.SentAt).ThenBy(m => m.Id).ToListAsync());
        await base.OnConnectedAsync();
    }

    [Authorize(Roles = "admin")]
    public async Task Remove(string uuid)
    {
        if (Context.User?.IsInRole("admin") != true) return;

        if (!Guid.TryParse(uuid, out var id)) return;
        var model = await db.Messages.FirstOrDefaultAsync(m => m.Id == id && m.Room == Room);
        if (model == null) return;
        db.Messages.Remove(model);
        await db.SaveChangesAsync();
        await Clients.Group(Room).SendAsync("RemoveMessage", id.ToString());
    }

    public async Task Send(string message)
    {
        var model = new MessageModel
        {
            Id = Guid.NewGuid(),
            Room = Room,
            SentAt = DateTime.UtcNow,
            Message = message,
            Date = DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm:ss"),
            User = Context.User?.Identity?.Name
        };
        db.Messages.Add(model);
        await db.SaveChangesAsync();
        await Clients.Group(Room).SendAsync("SendMessage", model);
    }
}
