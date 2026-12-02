using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ServerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Any, 11000));
            listener.Listen(10);

            Console.WriteLine("Синхронный сервер запущен на порту 11000...");

            while (true)
            {
                using (Socket client = listener.Accept())
                {
                    IPEndPoint remoteEndPoint = client.RemoteEndPoint as IPEndPoint;
                    string clientIp = remoteEndPoint != null ? remoteEndPoint.Address.ToString() : "unknown";

                    byte[] buffer = new byte[1024];
                    int received = client.Receive(buffer);
                    if (received <= 0)
                    {
                        continue;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, received).Trim();
                    string nowTime = DateTime.Now.ToString("HH:mm");
                    Console.WriteLine("В " + nowTime + " от " + clientIp + " получена строка: " + message);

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
                    client.Send(outBytes);

                    if (closeAfterResponse)
                    {
                        client.Shutdown(SocketShutdown.Both);
                    }
                }
            }
        }
    }
}
