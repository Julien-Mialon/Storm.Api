namespace Storm.Squall.Entities;

public interface IDateTrackingEntity
{
	DateTime EntityCreatedDate { get; set; }

	DateTime? EntityUpdatedDate { get; set; }
}
