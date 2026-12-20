using EState.Domain.Common;

namespace EState.Domain.Modules.Users;

public sealed class BuyerProfile : Entity
{
	public Guid UserId { get; set; }
	public BuyerType? BuyerType { get; set; }
	public BuyingPosition? BuyingPosition { get; set; }
}
