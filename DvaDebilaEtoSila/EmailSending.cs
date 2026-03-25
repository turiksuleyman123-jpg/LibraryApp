using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DvaDebilaEtoSila
{
    internal static class EmailSending
    {
        private readonly static string emailpassword = "ncmp kgtn unxl ervj", accountName = "example@gmail.com";
        public static void SendTo(string messageToEmail, string message_)
        {
            try
            {
                // Настройка письма
                MailMessage message = new MailMessage();
                message.From = new MailAddress(accountName);
                message.To.Add(messageToEmail);
                message.Subject = "Ваше сообщение от библиотекарьского приложения";
                message.Body = message_;
                

                // Пример: добавление вложения (если нужно)
                // Attachment attach = new Attachment("путь_к_файлу");
                // message.Attachments.Add(attach);

                // SMTP клиент
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(accountName, emailpassword);
                smtp.EnableSsl = true;

                smtp.Send(message);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
