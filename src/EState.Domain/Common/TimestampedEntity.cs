namespace EState.Domain.Common;

public abstract class TimestampedEntity : ITimestampedEntity
{
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
	public DateTime? DeletedAt { get; set; }
}
