
using EState.Domain.Common;

namespace EState.Domain.Modules.Offers;

public sealed class Offer : Entity
{
	public Guid ListingId { get; set; }
	public Guid UserId { get; set; }
	public int AmountEuro { get; set; }
	public OfferStatus Status { get; private set; }
}
