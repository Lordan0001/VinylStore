namespace OrderService.Application.Options
{
    public class RabbitMqOptions
    {
        public string HostName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Port { get; set; }
        public string OrderQueue { get; set; } = string.Empty;
        public string UserQueue { get; set; } = string.Empty;
        public string OrderDlxExchange { get; set; } = string.Empty;
        public string OrderDlqQueue { get; set; } = string.Empty;
        public string UserDlxExchange { get; set; } = string.Empty;
        public string UserDlqQueue { get; set; } = string.Empty;
    }
}
