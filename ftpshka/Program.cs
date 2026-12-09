using System;
using System.IO;
using System.Net;

namespace FTP_Task
{
    class Program
    {
        static void Main(string[] args)
        {
            // Настройки сервера (при необходимости замените на свои)
            string ftpServer = "ftp://ftp.dlptest.com";
            string user = "dlpuser";
            string pass = "rNrKYTX9g7z3RgJRmxWu";

            while (true)
            {
                Console.WriteLine("\n--- FTP Менеджер ---");
                Console.WriteLine("1. Список файлов");
                Console.WriteLine("2. Загрузить файл (backup.txt)");
                Console.WriteLine("3. Скачать файл (test.txt)");
                Console.WriteLine("4. Выход");
                Console.WriteLine("5. Удалить файл с сервера (бонус)");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine()?.Trim();
                if (choice == "4") break;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowFileList(ftpServer, user, pass);
                            break;
                        case "2":
                            UploadFile(ftpServer, user, pass);
                            break;
                        case "3":
                            DownloadFile(ftpServer, user, pass);
                            break;
                        case "5":
                            DeleteFile(ftpServer, user, pass);
                            break;
                        default:
                            Console.WriteLine("Неверный выбор.");
                            break;
                    }
                }
                catch (WebException ex)
                {
                    // ОБРАБОТКА ОШИБОК FTP
                    if (ex.Response is FtpWebResponse ftpResp)
                    {
                        Console.WriteLine($"[ОШИБКА FTP]: {ftpResp.StatusCode} - {ftpResp.StatusDescription}");
                    }
                    else
                    {
                        Console.WriteLine($"[СЕТЕВАЯ ОШИБКА]: {ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ОБЩАЯ ОШИБКА]: {ex.Message}");
                }
            }
        }

        static void ShowFileList(string server, string user, string pass)
        {
            string baseUri = server.TrimEnd('/');
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUri + "/");
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(user, pass);
            request.UsePassive = true;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                Console.WriteLine("Файлы на сервере:\n" + reader.ReadToEnd());
            }
        }

        static void UploadFile(string server, string user, string pass)
        {
            // 1. Создаём локальный файл для теста
            string localFile = "backup.txt";
            File.WriteAllText(localFile, $"Резервная копия создана: {DateTime.Now}");

            // 2. Настраиваем запрос
            string baseUri = server.TrimEnd('/');
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUri + "/" + localFile);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(user, pass);
            request.UsePassive = true;

            // 3. Читаем локальный файл в массив байтов
            byte[] fileContents = File.ReadAllBytes(localFile);
            request.ContentLength = fileContents.Length;

            // 4. Отправляем данные в поток запроса
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(fileContents, 0, fileContents.Length);
            }

            // 5. Получаем ответ сервера
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Загрузка завершена. Статус: {response.StatusDescription}");
            }
        }

        static void DownloadFile(string server, string user, string pass)
        {
            string baseUri = server.TrimEnd('/');
            string remoteFile = baseUri + "/test.txt";
            string localFile = "downloaded_test.txt";

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(remoteFile);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(user, pass);
            request.UsePassive = true;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (Stream responseStream = response.GetResponseStream())
            using (FileStream fileStream = File.Create(localFile))
            {
                // Копируем данные из сети в локальный файл
                responseStream.CopyTo(fileStream);
                Console.WriteLine($"Файл скачан. Размер: {response.ContentLength} байт.");
            }
        }

        static void DeleteFile(string server, string user, string pass)
        {
            Console.Write("Введите имя файла на сервере для удаления (например, backup.txt): ");
            string fileName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(fileName))
            {
                Console.WriteLine("Имя файла не задано.");
                return;
            }

            string baseUri = server.TrimEnd('/');
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(baseUri + "/" + fileName.TrimStart('/'));
            request.Method = WebRequestMethods.Ftp.DeleteFile;
            request.Credentials = new NetworkCredential(user, pass);
            request.UsePassive = true;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                Console.WriteLine($"Удаление завершено. Статус: {response.StatusDescription}");
            }
        }
    }
}
