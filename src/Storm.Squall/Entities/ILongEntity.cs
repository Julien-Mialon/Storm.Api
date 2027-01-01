namespace Storm.Squall.Entities;

public interface ILongEntity
{
	long Id { get; set; }

	Guid CollationId { get; set; }
}
