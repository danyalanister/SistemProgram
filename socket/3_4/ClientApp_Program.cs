using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunClientAsync().GetAwaiter().GetResult();
        }

        static async Task RunClientAsync()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Отправить приветствие (Задание 3)");
                Console.WriteLine("2 - Запросить дату (Задание 4)");
                Console.WriteLine("3 - Запросить время (Задание 4)");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();

                if (choice == null || choice.Trim() == "0")
                {
                    break;
                }

                string payload = "";
                switch (choice.Trim())
                {
                    case "1":
                        payload = "Привет, сервер!";
                        break;
                    case "2":
                        payload = "DATE";
                        break;
                    case "3":
                        payload = "TIME";
                        break;
                    default:
                        continue;
                }

                using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                {
                    await Task.Factory.FromAsync(
                        (cb, state) => socket.BeginConnect(new IPEndPoint(IPAddress.Loopback, 11000), cb, state),
                        socket.EndConnect,
                        null);

                    byte[] outBytes = Encoding.UTF8.GetBytes(payload);
                    await Task<int>.Factory.FromAsync(
                        (cb, state) => socket.BeginSend(outBytes, 0, outBytes.Length, SocketFlags.None, cb, state),
                        socket.EndSend,
                        null);

                    byte[] buffer = new byte[1024];
                    int received = await Task<int>.Factory.FromAsync(
                        (cb, state) => socket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, cb, state),
                        socket.EndReceive,
                        null);

                    string reply = Encoding.UTF8.GetString(buffer, 0, received);
                    IPEndPoint serverEndPoint = socket.RemoteEndPoint as IPEndPoint;
                    string serverIp = serverEndPoint != null ? serverEndPoint.Address.ToString() : "127.0.0.1";
                    Console.WriteLine("В " + DateTime.Now.ToString("HH:mm") + " от " + serverIp + " получена строка: " + reply);
                }
            }
        }
    }
}
