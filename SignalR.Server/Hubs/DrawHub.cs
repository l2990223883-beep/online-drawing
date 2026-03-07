using Microsoft.AspNetCore.SignalR;

namespace SignalR.Server.Hubs
{
    public class DrawHub:Hub
    {
        public void Say(string s)
        {
            Console.WriteLine(s);
        }


        public async void ServerToClient(DrawingInfo info)
        {
            await Clients.Others.SendAsync("ServerMessage", info);
        }
    }
}
