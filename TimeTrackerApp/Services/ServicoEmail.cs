using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace TimeTrackerApp.Services
{
    /// <summary>
    /// Serviço responsável pelo envio do relatório de produtividade via protocolo SMTP.
    /// </summary>
    public class ServicoEmail
    {
        private readonly string _servidorSmtp;
        private readonly int _porta;

        public ServicoEmail(string servidorSmtp = "smtp.gmail.com", int porta = 587)
        {
            _servidorSmtp = servidorSmtp;
            _porta = porta;
        }

        /// <summary>
        /// Envia o relatório de forma assíncrona para não travar a interface gráfica.
        /// </summary>
        public Task EnviarRelatorioAsync(
            string emailRemetente,
            string senhaApp,
            string emailDestinatario,
            string assunto,
            string corpoTexto)
        {
            return Task.Run(() =>
            {
                if (string.IsNullOrWhiteSpace(emailRemetente) ||
                    string.IsNullOrWhiteSpace(senhaApp) ||
                    string.IsNullOrWhiteSpace(emailDestinatario))
                {
                    throw new InvalidOperationException("Preencha o e-mail remetente, a Senha de App e o destinatário.");
                }

                // Garante compatibilidade com TLS 1.2 exigido pelos servidores atuais no .NET 4.7
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (SmtpClient smtpClient = new SmtpClient(_servidorSmtp, _porta))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(emailRemetente.Trim(), senhaApp.Trim());
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtpClient.Timeout = 15000;

                    using (MailMessage mensagem = new MailMessage())
                    {
                        mensagem.From = new MailAddress(emailRemetente.Trim(), "Time Tracker - Produtividade");
                        mensagem.To.Add(new MailAddress(emailDestinatario.Trim()));
                        mensagem.Subject = assunto;
                        mensagem.Body = corpoTexto;
                        mensagem.IsBodyHtml = false;

                        smtpClient.Send(mensagem);
                    }
                }
            });
        }
    }
}