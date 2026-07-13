# Team Chat — Blazor + SignalR

A real-time chat room built with **Blazor Server (.NET 8, Interactive Server render mode)** and
**SignalR**, with a custom, non-templated visual design (deep teal / gold, custom message
bubbles, live presence indicator).

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- Any modern browser

## Run it

```bash
cd BlazorSignalRChat
dotnet restore
dotnet run
```

Then open the URL printed in the console (default: `http://localhost:5140`).

To see the real-time chat in action, open the same URL in **two different browser tabs
(or one normal + one incognito window)** and pick two different display names — messages,
join/leave notices, and the live "N online" counter will sync instantly between them.

## How it works

| File | Responsibility |
|---|---|
| `Hubs/ChatHub.cs` | SignalR hub — receives messages, tracks who's connected, broadcasts to all clients |
| `Components/Pages/Chat.razor` | The chat page — opens a `HubConnection` to `/chathub`, renders the join screen and the live message list |
| `wwwroot/css/chat.css` | All styling — color tokens, message bubble shapes, presence pulse animation |
| `wwwroot/js/chat.js` | Tiny JS interop helper that auto-scrolls the message panel on new messages |
| `Program.cs` | Wires up Razor Components + SignalR and maps the `/chathub` endpoint |

## Extending it

- **Persist messages**: back the hub with a database (EF Core) so history survives restarts.
- **Rooms**: add a `roomName` parameter to `Announce`/`SendMessage` and use SignalR `Groups`.
- **Auth**: replace the free-text display name with `[Authorize]` + `Context.User.Identity.Name`.
- **Typing indicator**: send a lightweight `Typing` hub message on `oninput`, debounced client-side.
