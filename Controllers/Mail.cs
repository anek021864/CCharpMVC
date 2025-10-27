using System.Net.Mail;

namespace JobRequestTDM.Controllers
{
    class Mail
    {
        public string Signature
        {
            get
            {
                return "\r\n\r\n--------------------------------------------------------------\r\n" +
                       "System auto Email \r\n" +
                       "Develop by Dept: PDE-RA \r\n" +
                       "Canon Hi-Tech(Thailand) Ltd. \r\n" +
                       //"\r\nUnder\r\n" +
                       //"SOMYOS   PADUNGCHAY       Tel 5383      <somyos@mail.canon>\r\n" +
                       //"JANYA    KHOTPUTORN       Tel 1332      <janya496@mail.canon>\r\n" +
                       //"ANEK     KANSANTHIA       Tel 1332      <anek358@mail.canon>\r\n" +
                       "-----------------------------------------------------------------------\r\n";
            }
        }
        public string Head
        {
            get
            {
                return "This's  Email Auto " +
                       "Generate of " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:yyyy") + "\r\n" +
                       "-----------------------------------------------------------------------\r\n\r\n";
            }

        }
        public string HeadReject
        {
            get
            {
                return "This's Email Reject " +
                       "Generate of " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:yyyy") + "\r\n" +
                       "-------------------------------------\r\n\r\n";
            }

        }
        public string Subject
        {
            get; set;
        }
        public string To
        {

            get; set;


        }
        public string Cc
        {
            get
            {
                return "";
            }
        }
        public string NetworkCredential_User
        {
            get
            {
                return "";
            }
        }
        public string NetworkCredential_Pass
        {
            get
            {
                return "";
            }
        }
        public string Host_POP3_Server
        {
            get
            {
                return "10.129.15.201";
            }
        }
        public string Host_SMTP_Server
        {
            get
            {
                return "nonauth-smtp.global.canon.co.jp";
            }
        }
        public string From
        {
            get
            {
                return "job-tdm@mail.canon";
            }
        }
        public string Body { get; set; }

        public string Send()
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(Host_SMTP_Server);
                SmtpServer.DeliveryMethod = SmtpDeliveryMethod.Network;
                String strMail = String.Empty;
                mail.From = new MailAddress(this.From);
                mail.To.Add(To);
                mail.Subject = Subject;
                mail.BodyEncoding = System.Text.Encoding.UTF8;
                mail.Body = Head;
                mail.Body += Body;
                mail.Body += Signature;
                SmtpServer.Send(mail);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
    }
}
