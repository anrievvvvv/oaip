using System;

namespace WpfApp3
{
    public class Order
    {
        public string Id { get; set; }
        public string ClientLogin { get; set; }
        public string ClientFullName { get; set; }
        public string CardNumber { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
