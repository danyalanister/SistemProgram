using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Выберите режим:");
        Console.WriteLine("1 - [Задание 1: Unicast] Получатель (порт 7000)");
        Console.WriteLine("2 - [Задание 1: Unicast] Отправитель (127.0.0.1:7000)");
        Console.WriteLine("3 - [Задание 2: Broadcast] Сервер (порт 7100)");
        Console.WriteLine("4 - [Задание 2: Broadcast] Клиент-искатель (порт 7100)");
        Console.WriteLine("5 - [Задание 3: Multicast] Отправитель (239.1.1.1:7200)");
        Console.WriteLine("6 - [Задание 3: Multicast] Получатель / подписчик (239.1.1.1:7200)");
        Console.WriteLine("7 - [Задание 3: Multicast] Посторонний / без группы (порт 7200)");
        Console.Write("Ваш выбор: ");

        string choice = Console.ReadLine()?.Trim();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RunUnicastReceiver();
                break;
            case "2":
                RunUnicastSender();
                break;
            case "3":
                RunBroadcastServer();
                break;
            case "4":
                RunBroadcastClient();
                break;
            case "5":
                RunMulticastSender();
                break;
            case "6":
                RunMulticastSubscriber();
                break;
            case "7":
                RunMulticastSpy();
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                break;
        }
    }

    static void RunUnicastReceiver()
    {
        // Создаём UdpClient, привязанный к порту 7000 для приёма датаграмм
        using var udp = new UdpClient(7000);
        Console.WriteLine("Сервер слушает порт 7000...");

        // Создаём конечную точку для записи адреса и порта отправителя
        IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

        // Принимаем одно сообщение и сохраняем адрес отправителя в remote
        byte[] data = udp.Receive(ref remote);
        string message = Encoding.UTF8.GetString(data);
        Console.WriteLine($"Получено от {remote}  {message}");

        // Отправляем ответ обратно конкретному отправителю (unicast)
        byte[] reply = Encoding.UTF8.GetBytes("Сообщение получено.");
        udp.Send(reply, reply.Length, remote);
    }

    static void RunUnicastSender()
    {
        // Создаём UdpClient без привязки к локальному порту (порт назначит ОС)
        using var udp = new UdpClient();
        udp.Client.ReceiveTimeout = 5000;

        // Задаём точный IP и порт получателя
        var target = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7000);

        // Отправляем сообщение по адресу получателя
        byte[] data = Encoding.UTF8.GetBytes("Привет!");
        udp.Send(data, data.Length, target);

        try
        {
            // Создаём конечную точку для получения адреса отвечающего узла
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

            // Ожидаем ответ от получателя до истечения таймаута
            byte[] replyBytes = udp.Receive(ref remote);
            string reply = Encoding.UTF8.GetString(replyBytes);
            Console.WriteLine($"Ответ сервера: {reply}");
        }
        catch (SocketException)
        {
            Console.WriteLine("Ответ от сервера не получен (таймаут).");
        }
    }

    static void RunBroadcastServer()
    {
        // Создаём UdpClient и разрешаем повторное использование адреса/порта
        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7100));
        Console.WriteLine("Сервер слушает порт 7100...");

        while (true)
        {
            // Создаём конечную точку для определения отправителя запроса
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

            // Принимаем входящую датаграмму
            byte[] data = udp.Receive(ref remote);
            string message = Encoding.UTF8.GetString(data);

            if (message == "ГДЕ_СЕРВЕР?")
            {
                Console.WriteLine($"Получен запрос от {remote}");

                // Отправляем ответ лично этому клиенту (unicast по адресу remote)
                byte[] reply = Encoding.UTF8.GetBytes("Я_СЕРВЕР");
                udp.Send(reply, reply.Length, remote);
            }
        }
    }

    static void RunBroadcastClient()
    {
        // Создаём UdpClient для широковещательной рассылки
        using var udp = new UdpClient();

        // Обязательно включаем broadcast, иначе Send выбросит SocketException
        udp.EnableBroadcast = true;
        udp.Client.ReceiveTimeout = 3000;

        // Адрес широковещательной рассылки 255.255.255.255 и порт 7100
        var broadcastEp = new IPEndPoint(IPAddress.Broadcast, 7100);

        // Отправляем запрос всем узлам в локальной подсети
        byte[] request = Encoding.UTF8.GetBytes("ГДЕ_СЕРВЕР?");
        udp.Send(request, request.Length, broadcastEp);

        var servers = new List<string>();

        try
        {
            while (true)
            {
                // Создаём конечную точку для записи адреса ответившего сервера
                IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

                // Принимаем ответ (после 3 секунд без пакетов сработает таймаут)
                byte[] replyBytes = udp.Receive(ref remote);
                string reply = Encoding.UTF8.GetString(replyBytes);

                if (reply == "Я_СЕРВЕР")
                {
                    servers.Add(remote.Address.ToString());
                }
            }
        }
        catch (SocketException)
        {
            // Таймаут ожидания ответов истёк
        }

        if (servers.Count > 0)
        {
            foreach (var ip in servers)
            {
                Console.WriteLine($"Найден сервер по адресу {ip}!");
            }
        }
        else
        {
            Console.WriteLine("Сервер не найден.");
        }
    }

    static void RunMulticastSender()
    {
        // Создаём UdpClient (отправителю вступать в группу multicast не нужно)
        using var udp = new UdpClient();

        // Групповой адрес multicast и порт 7200
        var groupEp = new IPEndPoint(IPAddress.Parse("239.1.1.1"), 7200);

        int number = 1;
        while (true)
        {
            string text = $"Привет группе! Сообщение №{number}";
            byte[] data = Encoding.UTF8.GetBytes(text);

            // Отправляем датаграмму на групповой адрес 239.1.1.1:7200
            udp.Send(data, data.Length, groupEp);
            Console.WriteLine($"Отправлено: {text}");

            number++;
            Thread.Sleep(2000);
        }
    }

    static void RunMulticastSubscriber()
    {
        var groupAddress = IPAddress.Parse("239.1.1.1");

        // Создаём UdpClient и привязываем к порту 7200 до вступления в группу
        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7200));

        // Вступаем в группу multicast, чтобы получать пакеты для 239.1.1.1
        udp.JoinMulticastGroup(groupAddress);
        Console.WriteLine("Вступили в группу 239.1.1.1:7200. Ожидание сообщений...");

        try
        {
            while (true)
            {
                // Создаём конечную точку для записи адреса отправителя
                IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

                // Принимаем групповое сообщение
                byte[] data = udp.Receive(ref remote);
                string text = Encoding.UTF8.GetString(data);
                Console.WriteLine($"[Multicast] {text}");
            }
        }
        finally
        {
            // Покидаем группу multicast при завершении работы
            udp.DropMulticastGroup(groupAddress);
        }
    }

    static void RunMulticastSpy()
    {
        // Создаём UdpClient без вызова JoinMulticastGroup
        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7200));
        Console.WriteLine("Ожидаю...");

        while (true)
        {
            // Создаём конечную точку для приёма датаграммы
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

            // Без подписки на группу сообщения на адрес 239.1.1.1 сюда не придут
            byte[] data = udp.Receive(ref remote);
            string text = Encoding.UTF8.GetString(data);
            Console.WriteLine($"Получено от {remote}: {text}");
        }
    }
}
