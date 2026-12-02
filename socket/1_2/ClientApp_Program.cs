using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ClientApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Отправить приветствие (Задание 1)");
                Console.WriteLine("2 - Запросить дату (Задание 2)");
                Console.WriteLine("3 - Запросить время (Задание 2)");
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
                    socket.Connect(new IPEndPoint(IPAddress.Loopback, 11000));
                    socket.Send(Encoding.UTF8.GetBytes(payload));

                    byte[] buffer = new byte[1024];
                    int received = socket.Receive(buffer);
                    string reply = Encoding.UTF8.GetString(buffer, 0, received);

                    IPEndPoint serverEndPoint = socket.RemoteEndPoint as IPEndPoint;
                    string serverIp = serverEndPoint != null ? serverEndPoint.Address.ToString() : "127.0.0.1";
                    Console.WriteLine("В " + DateTime.Now.ToString("HH:mm") + " от " + serverIp + " получена строка: " + reply);
                }
            }
        }
    }
}
