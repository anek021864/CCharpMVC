namespace JobRequestTDM.Controllers
{
    public class ClientInfo
    {
        public string AuthenticationType { get; set; }
        public bool IsAuthenticated { get; set; }
        public string LogonWindowns_FullName { get; set; }
        public string LogonWindowns_Name
        {
            get
            {
                return this.LogonWindowns_FullName.Substring(this.LogonWindowns_FullName.LastIndexOf(@"\") + 1);
            }
        }
        public string LogonWindowns_EMP
        {
            get
            {
                return this.LogonWindowns_Name.Replace("C", "");
            }
        }

        public string HostName { get; set; }
        public string HostIP { get; set; }

        public string ClientName { get; set; }
        public string ClientIP { get; set; }
        public int ClientPort { get; set; }

        public string FilePath { get; set; }
        public string PhysicalApplicationPath { get; set; }
        public string Browser { get; set; }
        public string Browser_Version { get; set; }
        public string Browser_Platform { get; set; }
        public string UserAgent { get; set; }
        public string Url { get; set; }
        public string HttpMethod { get; set; }

    }
}
