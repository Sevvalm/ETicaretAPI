using ETicaretAPI.Domain.Entities.Common;

namespace ETicaretAPI.Domain.Entities
{
    public class Order: BaseEntity
    {
        //public Guid CustomerId { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string OrderCode { get; set; }

        //relations
        public Basket Basket { get; set; }

        // OrderId yerini BasketId dolduruyor yeni bir ıd uretilmiyor
    }
}