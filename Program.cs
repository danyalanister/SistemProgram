using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace SMTP_Task
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Настройки SMTP-сервера
            string smtpServer = "smtp.yandex.ru"; 
            int port = 587;
            string senderEmail = "your_email@yandex.ru";
            string senderPassword = "your_app_password";
            string recipientEmail = "recipient@example.com";

            // Путь к файлу для вложения
            string filePath = "report.txt";

            // 2. Создаём файл для вложения программно
            File.WriteAllText(filePath, "Этот файл создан программно в рамках задания по SMTP.");

            // 3. Настраиваем SmtpClient
            SmtpClient client = new SmtpClient(smtpServer, port);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(senderEmail, senderPassword);

            // 4. Формируем письмо
            MailMessage message = new MailMessage();
            message.From = new MailAddress(senderEmail, "Студент");
            message.To.Add(new MailAddress(recipientEmail));
            message.Subject = "Практическая работа по SMTP";

            // HTML-тело письма
            message.Body = @"
                <h2>Отчёт по практической работе SMTP</h2>
                <p>Письмо отправлено автоматически из консольного приложения на C#.</p>
                <ul>
                    <li>Настройка SmtpClient и порта 587 с шифрованием</li>
                    <li>Формирование письма в формате HTML</li>
                    <li>Прикрепление файла через Attachment</li>
                </ul>";
            message.IsBodyHtml = true;

            // 5. Добавляем вложение
            Attachment attachment = new Attachment(filePath);
            message.Attachments.Add(attachment);

            // 6. Отправка с обработкой ошибок и освобождением ресурсов
            try
            {
                client.Send(message);
                Console.WriteLine("Письмо успешно отправлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при отправке: " + ex.Message);
            }
            finally
            {
                // Освобождаем ресурсы, чтобы не держать потоки и файл открытыми
                attachment?.Dispose();
                message?.Dispose();
                client?.Dispose();
            }
        }
    }
}
