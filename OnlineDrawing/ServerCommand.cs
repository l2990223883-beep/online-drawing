using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Threading.Tasks;

namespace OnlineDrawing
{
    public class ServerCommand
    {
        private static HubConnection connection;

        public static async Task<HubConnection> ServerConn()
        {
            connection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5066/drawhub")
                .WithAutomaticReconnect()
                .Build();

            await connection.StartAsync();
            return connection;
        }

        // 加入房间
        public static async void JoinRoom(string roomPort)
        {
            if (connection.State == HubConnectionState.Connected)
                await connection.SendAsync("JoinRoom", roomPort);
        }

        // 传输绘画动作（带上房间号）
        public static async void Drawing(string roomPort, DrawingInfo info)
        {
            if (connection.State == HubConnectionState.Connected)
                await connection.SendAsync("SendToRoom", roomPort, info);
        }

        // 传输撤回指令
        public static async void SendUndo(string roomPort)
        {
            if (connection.State == HubConnectionState.Connected)
                await connection.SendAsync("SendUndoToRoom", roomPort);
        }

        // 传输清空指令
        public static async void SendClear(string roomPort)
        {
            if (connection.State == HubConnectionState.Connected)
                await connection.SendAsync("SendClearToRoom", roomPort);
        }
    }
}