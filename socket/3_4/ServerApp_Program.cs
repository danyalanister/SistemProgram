using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunServerAsync().GetAwaiter().GetResult();
        }

        static async Task RunServerAsync()
        {
            Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Any, 11000));
            listener.Listen(100);

            Console.WriteLine("Асинхронный сервер запущен на порту 11000...");

            while (true)
            {
                Socket client = await Task.Factory.FromAsync(
                    listener.BeginAccept,
                    listener.EndAccept,
                    null);

                Task ignored = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(Socket client)
        {
            using (client)
            {
                IPEndPoint remoteEndPoint = client.RemoteEndPoint as IPEndPoint;
                string clientIp = remoteEndPoint != null ? remoteEndPoint.Address.ToString() : "unknown";

                byte[] buffer = new byte[1024];
                int received = await Task<int>.Factory.FromAsync(
                    (cb, state) => client.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, cb, state),
                    client.EndReceive,
                    null);

                if (received <= 0)
                {
                    return;
                }

                string message = Encoding.UTF8.GetString(buffer, 0, received).Trim();
                Console.WriteLine("В " + DateTime.Now.ToString("HH:mm") + " от " + clientIp + " получена строка: " + message);

                string response;
                bool closeAfterResponse = false;

                if (message.Equals("TIME", StringComparison.OrdinalIgnoreCase))
                {
                    response = DateTime.Now.ToString("HH:mm:ss");
                    closeAfterResponse = true;
                }
                else if (message.Equals("DATE", StringComparison.OrdinalIgnoreCase))
                {
                    response = DateTime.Now.ToString("dd.MM.yyyy");
                    closeAfterResponse = true;
                }
                else
                {
                    response = "Привет, клиент!";
                }

                byte[] outBytes = Encoding.UTF8.GetBytes(response);
                await Task<int>.Factory.FromAsync(
                    (cb, state) => client.BeginSend(outBytes, 0, outBytes.Length, SocketFlags.None, cb, state),
                    client.EndSend,
                    null);

                if (closeAfterResponse)
                {
                    client.Shutdown(SocketShutdown.Both);
                }
            }
        }
    }
}
