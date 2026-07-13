using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace BlazorSignalRChat.Hubs;

/// <summary>
/// Central hub for the chat room. Tracks who is connected so the UI can
/// show a live presence count, and broadcasts messages/system events
/// to every connected client.
/// </summary>
public class ChatHub : Hub
{
    // ConnectionId -> display name, shared across all clients of this hub instance.
    private static readonly ConcurrentDictionary<string, string> ConnectedUsers = new();

    /// <summary>
    /// Called once by the client right after it picks a display name.
    /// </summary>
    public async Task Announce(string userName)
    {
        ConnectedUsers[Context.ConnectionId] = userName;

        await Clients.Others.SendAsync("ReceiveSystemMessage", $"{userName} joined the chat", Timestamp());
        await Clients.All.SendAsync("PresenceUpdated", ConnectedUsers.Count);
    }

    /// <summary>
    /// Broadcasts a chat message to every connected client, including the sender.
    /// </summary>
    public async Task SendMessage(string user, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        await Clients.All.SendAsync("ReceiveMessage", user, message.Trim(), Timestamp());
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectedUsers.TryRemove(Context.ConnectionId, out var userName))
        {
            await Clients.Others.SendAsync("ReceiveSystemMessage", $"{userName} left the chat", Timestamp());
            await Clients.All.SendAsync("PresenceUpdated", ConnectedUsers.Count);
        }

        await base.OnDisconnectedAsync(exception);
    }

    private static string Timestamp() => DateTime.Now.ToString("HH:mm");
}
