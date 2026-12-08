using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // HTTP: TCP-сервер слушает локальный адрес и порт 8080
        var listener = new TcpListener(IPAddress.Loopback, 8080);
        listener.Start();
        Console.WriteLine("HTTP server: http://localhost:8080");

        try
        {
            while (true)
            {
                // HTTP: принимаем входящее TCP-подключение клиента
                using TcpClient client = await listener.AcceptTcpClientAsync();
                using NetworkStream stream = client.GetStream();

                string request = await ReadHttpRequestAsync(stream);
                if (string.IsNullOrEmpty(request))
                {
                    continue;
                }

                // HTTP: берём первую строку запроса (request line), например: "GET /hello HTTP/1.1"
                string firstLine = request.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)[0];
                string[] parts = firstLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                string method = parts.Length > 0 ? parts[0] : "";
                string path = parts.Length > 1 ? parts[1] : "/";

                string statusLine;
                string body;

                if (method == "GET" && path == "/hello")
                {
                    statusLine = "HTTP/1.1 200 OK\r\n"; // HTTP: статус успешного ответа
                    body = "Hello, HTTP!";
                }
                else
                {
                    statusLine = "HTTP/1.1 404 Not Found\r\n"; // HTTP: статус для остальных путей
                    body = "Not Found";
                }

                // HTTP: считаем длину тела в байтах (важно для заголовка Content-Length)
                int contentLength = Encoding.UTF8.GetByteCount(body);

                // HTTP: формируем заголовки, пустую строку \r\n и тело ответа
                string response =
                    statusLine +
                    "Content-Type: text/plain; charset=utf-8\r\n" + // HTTP: тип содержимого тела
                    $"Content-Length: {contentLength}\r\n" +          // HTTP: длина тела в байтах
                    "Connection: close\r\n" +                         // HTTP: закрыть соединение после ответа
                    "\r\n" +                                          // HTTP: граница заголовков и тела
                    body;                                             // HTTP: тело HTTP-ответа

                byte[] responseBytes = Encoding.UTF8.GetBytes(response);

                // HTTP: отправляем готовый HTTP-ответ клиенту и закрываем подключение
                await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                await stream.FlushAsync();
            }
        }
        finally
        {
            listener.Stop();
        }
    }

    private static async Task<string> ReadHttpRequestAsync(NetworkStream stream)
    {
        var sb = new StringBuilder();
        byte[] buffer = new byte[4096];

        // HTTP: читаем поток, пока не встретим \r\n\r\n — конец HTTP-заголовков
        while (!sb.ToString().Contains("\r\n\r\n"))
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0)
            {
                break;
            }
            sb.Append(Encoding.ASCII.GetString(buffer, 0, bytesRead));
        }

        return sb.ToString();
    }
}
