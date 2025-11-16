using System.Net;
using System.Net.Mail;

namespace TestTast;

public class Mail
{
    public static void SendMail(string path, string email)
    {
        var smtpServer = "smtp.yandex.ru";
        var port = 25;
        var login = "youremail";
        var password = "yourpassword";
        
        var date = DateTime.Now.ToString("dd.MM.yyyy");
        using var message = new MailMessage();
        message.From = new MailAddress(login);
        message.To.Add(email);
        message.Subject = $"Актуализация данных по банкам от {date}";
        message.Attachments.Add(new Attachment(path));
        using var client = new SmtpClient(smtpServer, port);
        client.Credentials =  new NetworkCredential(login, password);
        client.EnableSsl = true;
        try
        {
            client.Send(message);
            Console.WriteLine("Email sent successfully!");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }
}
