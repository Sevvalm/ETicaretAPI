namespace ETicaretAPI.Application.Features.Queries.OrderQuery
{
    public class GetAllOrdersQueryResponse
    {
        public int TotalOrderCount { get; set; }
        public object Orders { get; set; }
    }
}
