using System.Net;
using System.Net.Mail;

namespace ConectMaster.Helpers
{
    public static class EmailHelper
    {
        private static readonly string SmtpHost = Environment.GetEnvironmentVariable("SMTP_HOST") ?? "localhost";
        private static readonly int SmtpPort = int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var port) ? port : 587;
        private static readonly bool SmtpSecure = bool.TryParse(Environment.GetEnvironmentVariable("SMTP_SECURE"), out var secure) && secure;
        private static readonly string SmtpUser = Environment.GetEnvironmentVariable("SMTP_USER") ?? string.Empty;
        private static readonly string SmtpPass = Environment.GetEnvironmentVariable("SMTP_PASS") ?? string.Empty;
        private static readonly string SmtpFrom = Environment.GetEnvironmentVariable("SMTP_FROM") ?? "suporte@meudominio.com";
        private static readonly string AppNome = Environment.GetEnvironmentVariable("APP_NAME") ?? "ConectMaster";

        /// <summary>
        /// Envia e-mail de confirmação de abertura de solicitação de suporte
        /// </summary>
        public static async Task EnviarConfirmacaoSuporteAsync(
            string destinatario,
            string nome,
            int protocolo,
            string tipoProblema,
            string descricao)
        {
            if (string.IsNullOrWhiteSpace(destinatario)) return;

            var tipoNome = tipoProblema switch
            {
                "EsqueceuSenha" => "Esqueceu a senha",
                "ContaBloqueada" => "Conta bloqueada",
                "NaoConsegueLogar" => "Não consigo logar",
                "RedefinirAcesso" => "Redefinir acesso",
                "Outro" => "Outro problema",
                _ => tipoProblema
            };

            var corpo = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; }}
        h2 {{ color: #3769a7; }}
        table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
        td {{ padding: 10px; border: 1px solid #ddd; }}
        .label {{ background: #f9f9f9; font-weight: bold; }}
        .footer {{ margin-top: 30px; padding: 15px; background: #eef4fb; border-radius: 5px; font-size: 12px; color: #555; }}
    </style>
</head>
<body>
    <h2>Solicitação de Suporte Recebida</h2>
    <p>Olá, <strong>{nome}</strong>,</p>
    <p>Sua solicitação de suporte foi recebida com sucesso pela nossa equipe de TI.</p>
    <table>
        <tr><td class=""label"">Protocolo:</td><td>#{protocolo}</td></tr>
        <tr><td class=""label"">Tipo de problema:</td><td>{tipoNome}</td></tr>
        <tr><td class=""label"">Descrição:</td><td>{descricao}</td></tr>
    </table>
    <p>Nossa equipe irá analisar sua solicitação e entrar em contato em breve através deste e-mail.</p>
    <div class=""footer"">
        <strong>{AppNome} - Suporte TI</strong><br>
        Este é um e-mail automático. Por favor, não responda a esta mensagem.
    </div>
</body>
</html>";

            var mensagem = new MailMessage
            {
                From = new MailAddress(SmtpFrom, AppNome),
                Subject = $"Confirmação de Solicitação de Suporte - Protocolo #{protocolo}",
                Body = corpo,
                IsBodyHtml = true
            };
            mensagem.To.Add(destinatario);

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = SmtpSecure,
                Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                Timeout = 15000
            };

            await client.SendMailAsync(mensagem);
        }

        /// <summary>
        /// Envia e-mail de resposta da TI ao chamado de suporte
        /// </summary>
        public static async Task EnviarRespostaSuporteAsync(
            string destinatario,
            string nome,
            int protocolo,
            string resposta,
            string status,
            string respondidoPor)
        {
            if (string.IsNullOrWhiteSpace(destinatario)) return;

            var corpo = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; }}
        h2 {{ color: #2f6fed; }}
        table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
        td {{ padding: 10px; border: 1px solid #ddd; }}
        .label {{ background: #f9f9f9; font-weight: bold; }}
        .resposta {{ background: #eef4fb; border-left: 4px solid #2f6fed; padding: 15px; margin: 15px 0; }}
        .footer {{ margin-top: 30px; padding: 15px; background: #eef4fb; border-radius: 5px; font-size: 12px; color: #555; }}
    </style>
</head>
<body>
    <h2>Sua solicitação de suporte foi atualizada</h2>
    <p>Olá, <strong>{nome}</strong>,</p>
    <p>Sua solicitação de suporte recebeu uma resposta da nossa equipe de TI.</p>
    <table>
        <tr><td class=""label"">Protocolo:</td><td>#{protocolo}</td></tr>
        <tr><td class=""label"">Novo status:</td><td>{status}</td></tr>
        <tr><td class=""label"">Respondido por:</td><td>{respondidoPor}</td></tr>
    </table>
    <div class=""resposta"">
        <strong>Resposta da equipe:</strong><br>
        {resposta.Replace("\n", "<br>")}
    </div>
    <div class=""footer"">
        <strong>{AppNome} - Suporte TI</strong><br>
        Este é um e-mail automático. Por favor, não responda a esta mensagem.
    </div>
</body>
</html>";

            var mensagem = new MailMessage
            {
                From = new MailAddress(SmtpFrom, AppNome),
                Subject = $"Sua solicitação de suporte foi atualizada - Protocolo #{protocolo}",
                Body = corpo,
                IsBodyHtml = true
            };
            mensagem.To.Add(destinatario);

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = SmtpSecure,
                Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                Timeout = 15000
            };

            await client.SendMailAsync(mensagem);
        }

        /// <summary>
        /// Envia e-mail de aviso quando o status do suporte é alterado
        /// </summary>
        public static async Task EnviarAlteracaoStatusSuporteAsync(
            string destinatario,
            string nome,
            int protocolo,
            string statusAnterior,
            string statusNovo)
        {
            if (string.IsNullOrWhiteSpace(destinatario)) return;

            var corpo = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; }}
        h2 {{ color: #2f6fed; }}
        table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
        td {{ padding: 10px; border: 1px solid #ddd; }}
        .label {{ background: #f9f9f9; font-weight: bold; }}
        .badge-novo {{ display: inline-block; padding: 4px 10px; background: #eef4fb; border-radius: 4px; color: #2f6fed; font-weight: bold; }}
        .footer {{ margin-top: 30px; padding: 15px; background: #eef4fb; border-radius: 5px; font-size: 12px; color: #555; }}
    </style>
</head>
<body>
    <h2>Status da sua solicitação foi atualizado</h2>
    <p>Olá, <strong>{nome}</strong>,</p>
    <p>O status da sua solicitação de suporte foi alterado.</p>
    <table>
        <tr><td class=""label"">Protocolo:</td><td>#{protocolo}</td></tr>
        <tr><td class=""label"">Status anterior:</td><td>{statusAnterior}</td></tr>
        <tr><td class=""label"">Novo status:</td><td><span class=""badge-novo"">{statusNovo}</span></td></tr>
    </table>
    <p>Acompanhe o andamento da sua solicitação através do protocolo informado.</p>
    <div class=""footer"">
        <strong>{AppNome} - Suporte TI</strong><br>
        Este é um e-mail automático. Por favor, não responda a esta mensagem.
    </div>
</body>
</html>";

            var mensagem = new MailMessage
            {
                From = new MailAddress(SmtpFrom, AppNome),
                Subject = $"Status da sua solicitação foi atualizado - Protocolo #{protocolo}",
                Body = corpo,
                IsBodyHtml = true
            };
            mensagem.To.Add(destinatario);

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = SmtpSecure,
                Credentials = new NetworkCredential(SmtpUser, SmtpPass),
                Timeout = 15000
            };

            await client.SendMailAsync(mensagem);
        }
    }
}
