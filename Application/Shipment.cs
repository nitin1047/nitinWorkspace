namespace Application
{
    public class Shipment
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime ShipDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string Carrier { get; set; } = string.Empty;
        public int ServiceTypeID { get; set; }       
    }
}
    