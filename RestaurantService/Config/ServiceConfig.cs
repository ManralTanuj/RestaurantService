namespace RestaurantService.Config
{
    public class ServiceConfig
    {
        public string ServiceName { get; set; } = string.Empty;
        public string ServiceId { get; set; } = string.Empty;
        public string ServiceAddress { get; set; } = "http://localhost";
        public int ServicePort { get; set; }
    }

    public class ConsulConfig
    {
        public string Address { get; set; } = "http://localhost:8500";
    }
}
