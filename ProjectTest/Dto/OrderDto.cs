using ProjectTest.Model;

namespace ProjectTest.Dto
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string OrderName { get; set; }
        public string OrderSurname { get; set; }
        public string OrderAdress { get; set; }
        public List<OrderLineDto> OrderLines { get; set; }

    }
}
