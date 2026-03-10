using Microsoft.AspNetCore.SignalR;

namespace SignalR.Server.Hubs
{
    public class DrawHub : Hub
    {
        // 1. 客户端连接后，调用此方法加入指定的“端口/房间”
        public async Task JoinRoom(string roomPort)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomPort);
            Console.WriteLine($"Client {Context.ConnectionId} joined room {roomPort}");
        }

        // 2. 发送绘画数据（只发给同房间的其他人）
        public async Task SendToRoom(string roomPort, DrawingInfo info)
        {
            await Clients.OthersInGroup(roomPort).SendAsync("ServerMessage", info);
        }

        // 3. 发送同步撤回指令（只发给同房间的其他人）
        public async Task SendUndoToRoom(string roomPort)
        {
            await Clients.OthersInGroup(roomPort).SendAsync("ServerUndo");
        }


        // 4. 发送同步清空指令（只发给同房间的其他人）
        public async Task SendClearToRoom(string roomPort)
        {
            await Clients.OthersInGroup(roomPort).SendAsync("ServerClear");
        }
    }
}