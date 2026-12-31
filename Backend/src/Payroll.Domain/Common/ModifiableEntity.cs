namespace Payroll.Domain.Common
{
    public abstract class ModifiableEntity : BaseEntity
    {
        protected ModifiableEntity(Guid creatorUserId)
        {
            CreatorUserId = creatorUserId;
            CreatedOn = DateTimeOffset.UtcNow;
        }

        // Used by EF Core when loading an entity from the database.
        protected ModifiableEntity()
        {
        }

        public Guid CreatorUserId { get; private set; }
        public DateTimeOffset CreatedOn { get; private set; }
        public Guid? ModifierUserId { get; private set; }
        public DateTimeOffset? ModifiedOn { get; private set; }
        public Guid? DeletingUserId { get; private set; }
        public DateTimeOffset? DeletedOn { get; private set; }
        public bool IsDeleted { get; private set; }

        public bool Delete(Guid userId)
        {
            if (IsDeleted)
            {
                return false;
            }

            IsDeleted = true;
            DeletingUserId = userId;
            DeletedOn = DateTimeOffset.UtcNow;
            return true;
        }

        protected void MarkAsModified(Guid userId)
        {
            ModifierUserId = userId;
            ModifiedOn = DateTimeOffset.UtcNow;
        }
    }
}
