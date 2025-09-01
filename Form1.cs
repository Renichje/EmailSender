using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CsvHelper;
using CsvHelper.Configuration;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Serilog;
using System.Globalization;
using MailKit.Search;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using System.Security.Principal;
using System.Drawing;
using Serilog.Core;
using ExcelDataReader;
using System.Data;

namespace EmailSender
{
    public partial class MainForm : Form
    {
        private List<EmailAccount> emailAccounts = new List<EmailAccount>();
        private List<string> emailSubjects = new List<string>();
        private List<string> emailBodies = new List<string>();
        private string recipientEmail = "recipient@example.com";
        private string forwardToEmail = "example@mail.ru"; // Почта для пересылки
        private const string smtpServer = "mail.hosting.reg.ru";
        private const int smtpPort = 587;
        private const string imapServer = "mail.hosting.reg.ru";
        private const int imapPort = 993;
        private static readonly Random random = new Random();
        private readonly CsvConfiguration csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false, // Отключает ожидание заголовков
            Delimiter = ",", // Укажи правильный разделитель (",", ";", "|")
            MissingFieldFound = null // Игнорирует отсутствующие поля
        };
        private List<string> keywordFilters = new List<string> ();
        private const string ACCOUNTS = "emailAccounts";
        private const string SUBJECTS = "emailSubjects";
        private const string BODIES = "emailBodies";
        private const string FILTERS = "emailFilters";

        public MainForm()
        {
            InitializeComponent();
            AppConfig.isConfigExist();
            LoadConfig();
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File("logs/email_log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                //Delimiter = ";", // Указываем разделитель
                HeaderValidated = null, // Отключаем проверку заголовков
                MissingFieldFound = null // Отключаем проверку отсутствующих полей
            };
        }

        private void LoadConfig()
        {
            
            recipientEmailTB.Text = AppConfig.GetRecipientEmail();
            forwardToTextBox.Text = AppConfig.GetForwardEmail();
        }

        private void btnSendEmails_Click(object sender, EventArgs e)
        {
            emailAccounts.Clear();
            LoadEmailAccounts(AppConfig.GetEmailsRoot());
            LoadEmailSubjects(AppConfig.GetSubjectRoot());
            LoadEmailBodies(AppConfig.GetTextRoot());

            recipientEmail = recipientEmailTB.Text;
            Task.Run(() => SendEmails());
        }

        private void btnCheckReplies_Click(object sender, EventArgs e)
        {
            emailAccounts.Clear();
            LoadEmailAccounts(AppConfig.GetEmailsRoot());
            keywordFilters.Clear();
            LoadKeywords(AppConfig.GetFilterRoot());
            forwardToEmail = forwardToTextBox.Text;
            Task.Run(() => ReceiveReplies());
        }

        private void LoadKeywords(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не найден: " + filePath);
            string extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv") ReadCsv(filePath, FILTERS);
            else if (extension == ".xlsx" || extension == ".xls") ReadExcel(filePath, FILTERS);
            else throw new NotSupportedException("Формат файла не поддерживается: " + extension);
        }

        private void LoadEmailAccounts(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не найден: " + filePath);
            string extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv") ReadCsv(filePath, ACCOUNTS);
            else if (extension == ".xlsx" || extension == ".xls") ReadExcel(filePath, ACCOUNTS);
            else throw new NotSupportedException("Формат файла не поддерживается: " + extension);
        }
        private void ReadCsv(string filePath, string finalVariable)
        {
            using (StreamReader reader = new StreamReader(filePath))
            using (CsvReader csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                switch (finalVariable)
                {
                    case ACCOUNTS:
                        emailAccounts = csv.GetRecords<EmailAccount>().ToList();
                        break;
                    case SUBJECTS:
                        emailSubjects = csv.GetRecords<string>().ToList();
                        break;
                    case BODIES:
                        emailBodies = csv.GetRecords<string>().ToList();
                        break;
                    case FILTERS:
                        keywordFilters = csv.GetRecords<string>().ToList();
                        break;
                }
            }
        }

        private void ReadExcel(string filePath, string finalVariable)
        {
            using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
            {
                while (reader.Read())
                {
                    switch (finalVariable)
                    {
                        case ACCOUNTS:
                            string email = reader.GetValue(0)?.ToString().Trim();
                            string password = reader.GetValue(1)?.ToString().Trim();

                            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
                            {
                                emailAccounts.Add(new EmailAccount { Email = email, Password = password });
                            }
                            break;
                        case SUBJECTS:
                            string emailSubject = reader.GetValue(0)?.ToString().Trim();
                            emailSubjects.Add(emailSubject);
                            break;
                        case BODIES:
                            string emailBody = reader.GetValue(0)?.ToString().Trim();
                            emailBodies.Add(emailBody);
                            break;
                        case FILTERS:
                            string keyword = reader.GetValue(0)?.ToString().Trim();
                            keywordFilters.Add(keyword);
                            break;
                    }
                }
            }
        }

        private void LoadEmailSubjects(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не найден: " + filePath);
            string extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv") ReadCsv(filePath, SUBJECTS);
            else if (extension == ".xlsx" || extension == ".xls") ReadExcel(filePath, SUBJECTS);
            else throw new NotSupportedException("Формат файла не поддерживается: " + extension);
        }

        private void LoadEmailBodies(string filePath)
        {
            if (!File.Exists(filePath)) throw new FileNotFoundException("Файл не найден: " + filePath);
            string extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv") ReadCsv(filePath, BODIES);
            else if (extension == ".xlsx" || extension == ".xls") ReadExcel(filePath, BODIES);
            else throw new NotSupportedException("Формат файла не поддерживается: " + extension);
        }

        private async Task SendEmails()
        {
            if (emailSubjects.Count == 0 || emailBodies.Count == 0)
            {
                MessageBox.Show("No email subjects or bodies loaded.");
                return;
            }

            foreach (var account in emailAccounts)
            {
                string randomSubject = emailSubjects[random.Next(emailSubjects.Count)];
                string randomBody = emailBodies[random.Next(emailBodies.Count)];

                try
                {
                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress(account.Email, account.Email));
                    message.To.Add(new MailboxAddress("Recipient", recipientEmail));
                    message.Subject = randomSubject;
                    message.Body = new TextPart("plain") { Text = randomBody };

                    using (var smtpClient = new SmtpClient())
                    {
                        await smtpClient.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.None); //, SecureSocketOptions.StartTls
                        await smtpClient.AuthenticateAsync(account.Email, account.Password);
                        await smtpClient.SendAsync(message);
                        await smtpClient.DisconnectAsync(true);
                    }
                    Logger(LogBox, $"Письмо отправлено из {account.Email} в {recipientEmail}", typeMessage.ItoO);
                    Log.Information($"Email sent from {account.Email} to {recipientEmail}");
                }
                catch (Exception ex)
                {
                    Logger(LogBox, $"Ошибка отправки из {account.Email}: {ex.Message}", typeMessage.ItoO);
                    Log.Error($"Error sending email from {account.Email}: {ex.Message}");
                }
                await Task.Delay(1000);
            }
        }


        private async Task ReceiveReplies()
        {
            DateTime filterDate = DateTime.UtcNow.AddDays(-1 * int.Parse(AppConfig.GetFilterDate())); // Фильтр по свежести писем

            foreach (var account in emailAccounts)
            {
                try
                {
                    using (var imapClient = new ImapClient())
                    {
                        await imapClient.ConnectAsync(imapServer, imapPort, SecureSocketOptions.SslOnConnect);
                        await imapClient.AuthenticateAsync(account.Email, account.Password);

                        var inbox = imapClient.Inbox;
                        await inbox.OpenAsync(MailKit.FolderAccess.ReadOnly);

                        var recentMessages = await inbox.SearchAsync(SearchQuery.DeliveredAfter(filterDate));

                        foreach (var uid in recentMessages.Reverse().Take(10))
                        {
                            var message = await inbox.GetMessageAsync(uid);

                            // Извлекаем текст письма (учитывая HTML и текстовый вариант)
                            string emailBody = GetMessageBody(message);

                            bool containsKeyword = keywordFilters.Any(keyword =>
                                (emailBody?.ToLower().Contains(keyword.ToLower()) == true) ||
                                (message.Subject?.ToLower().Contains(keyword.ToLower()) == true));

                            if (containsKeyword)
                            {
                                Logger(LogBox, $"В {account.Email} найдено письмо удовлетворяющее условие", typeMessage.defaultT);
                                Log.Information($"Filtered Reply from {account.Email}: {message.Date}: {message.Subject}: {emailBody}");
                                await ForwardEmail(account.Email, account.Password, message);
                            }
                        }

                        await imapClient.DisconnectAsync(true);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"Error receiving emails for {account.Email}: {ex.Message}");
                }
            }
        }

        // Функция для извлечения тела письма
        private string GetMessageBody(MimeMessage message)
        {
            if (!string.IsNullOrWhiteSpace(message.TextBody))
                return message.TextBody.Trim();

            if (!string.IsNullOrWhiteSpace(message.HtmlBody))
                return StripHtml(message.HtmlBody).Trim();

            return "[Нет содержимого]";
        }

        // Функция для удаления HTML-тегов, если письмо в HTML-формате
        private string StripHtml(string html)
        {
            return System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", " "); // Удаляем HTML-теги
        }


        private async Task ForwardEmail(string senderEmail, string senderPassword, MimeMessage originalMessage)
        {
            try
            {
                using (var smtpClient = new SmtpClient())
                {
                    await smtpClient.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                    await smtpClient.AuthenticateAsync(senderEmail, senderPassword);

                    var forwardMessage = new MimeMessage();
                    forwardMessage.From.Add(new MailboxAddress(senderEmail, senderEmail));
                    forwardMessage.To.Add(new MailboxAddress(forwardToEmail, forwardToEmail));
                    forwardMessage.Subject = "FWD: " + originalMessage.Subject;
                    forwardMessage.Body = new TextPart("plain")
                    {
                        Text = $"Пересланное сообщение:\n\nОт: {originalMessage.From}\nДата: {originalMessage.Date}\nТема: {originalMessage.Subject}\n\n{originalMessage.TextBody}"
                    };

                    await smtpClient.SendAsync(forwardMessage);
                    await smtpClient.DisconnectAsync(true);

                    Log.Information($"✅ Письмо от {senderEmail} переслано на {forwardToEmail}: {originalMessage.Subject}");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"❌ Ошибка пересылки письма от {senderEmail}: {ex.Message}");
            }
        }

        private void LogBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        public enum typeMessage { defaultT = 1, ItoO = 2, OtoI = 3, warn = 4, error = 5 };
        public enum source { defaultS = 1, COM = 2, TCP = 3 };
        public static void Logger(RichTextBox logBox, string log, typeMessage typeLog = typeMessage.defaultT, source src = source.defaultS)
        {
            if (logBox == null) return;

            string type = "";
            Color bg = Color.White;

            switch (typeLog)
            {
                case typeMessage.defaultT: type = "[INFO]"; bg = Color.LightGray; break;
                case typeMessage.ItoO: type = "📤 [SENDED]"; bg = Color.LimeGreen; break;
                case typeMessage.OtoI: type = "📥 [RECEIVED]"; bg = Color.DodgerBlue; break;
                case typeMessage.warn: type = "⚠️ [WARN]"; bg = Color.Gold; break;
                case typeMessage.error: type = "❌ [ERROR]"; bg = Color.Crimson; break;
            }

            if (logBox.InvokeRequired)
            {
                logBox.Invoke(new Action(() => AppendLog(logBox, log, type, bg, src)));
            }
            else
            {
                AppendLog(logBox, log, type, bg, src);
            }
        }

        private static void AppendLog(RichTextBox logBox, string log, string type, Color bg, source src)
        {
            string srcMessage = "";
            Color srcColor = Color.Black;

            switch (src)
            {
                case source.COM:
                    srcMessage = "COM";
                    srcColor = Color.RoyalBlue;
                    break;

                case source.TCP:
                    srcMessage = "TCP";
                    srcColor = Color.DarkOrange;
                    break;
            }

            logBox.Select(0, 0);
            logBox.SelectionFont = new Font("Cascadia Code", 12F);
            logBox.SelectionColor = Color.Wheat;
            logBox.SelectedText = $"{DateTime.Now:T}: ";

            logBox.SelectionColor = srcColor;
            logBox.SelectedText = $"{srcMessage} ";

            logBox.SelectionColor = bg;
            logBox.SelectedText = $"{type} {log}\n";
        }

        private void настройкиToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        

        private void recipientEmailTB_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "recipientEmail", recipientEmailTB.Text);
        }

        private void forwardToTextBox_TextChanged(object sender, EventArgs e)
        {
            AppConfig.UpdateSetting("mainSettings", "forwardEmail", forwardToTextBox.Text);
        }

        private void настройкиToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SettingsForm myForm = new SettingsForm();
            myForm.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }

    public class EmailAccount
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class EmailSubject
    {
        public string Subject { get; set; }
    }

    public class EmailBody
    {
        public string Body { get; set; }
    }
}
