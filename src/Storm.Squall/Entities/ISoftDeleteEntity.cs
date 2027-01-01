namespace Storm.Squall.Entities;

public interface ISoftDeleteEntity
{
	bool IsDeleted { get; set; }

	DateTime? EntityDeletedDate { get; set; }
}
