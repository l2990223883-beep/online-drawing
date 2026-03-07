using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineDrawing
{
    public class ServerCommand
    {
        private static HubConnection connection;
        public static async Task<HubConnection> ServerConn()
        {
            //建立连接
            connection = new HubConnectionBuilder()
               .WithUrl("http://localhost:5066/drawhub")
               .WithAutomaticReconnect()
               .Build();

            //短线重连
            //connection.Closed += async (ex) =>
            //{
            //    await Task.Delay(1000);
            //    await connection.StartAsync();
            //};


            //connection.On<DrawingInfo, DrawingInfo>("ServerMessage", (DrawingInfo) =>
            //{
            //    Console.WriteLine(DrawingInfo.EndPoint.ToString());
            //    using(Graphics graphics = new Graphics())
            //});

            await connection.StartAsync();

            return connection;
        }

        public static async void Drawing(DrawingInfo info)
        {
            await connection.SendAsync("ServerToClient", info);
        }

        public static async void History(DrawingInfo info)
        {
            await connection.SendAsync("ServerToClient", info);
        }


    }
}
