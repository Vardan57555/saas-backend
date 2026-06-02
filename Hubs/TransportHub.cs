using Microsoft.AspNetCore.SignalR;

namespace ReviroBackend.Api.Hubs;

public class TransportHub : Hub
{
    public async Task JoinTransportGroup(string transportId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, transportId);
    }

    public async Task LeaveTransportGroup(string transportId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, transportId);
    }

    public async Task SendLocationUpdate(object locationData)
    {
        await Clients.All.SendAsync("LocationUpdated", locationData);
    }
}
