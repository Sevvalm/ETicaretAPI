using MediatR;

namespace ETicaretAPI.Application.Features.Commands.ChangeShowCase
{
    public class ChangeShowCaseCommandRequest : IRequest<ChangeShowCaseCommandResponse>
    {
        public string ImageId { get; set; }
        public string ProductId { get; set; }
    }
}
