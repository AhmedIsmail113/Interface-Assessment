namespace Payroll.Dtos.Common
{
    public class ModifiableEntityDto
    {
        public Guid? CreatorUserId { get; set; }
        public Guid? ModifierUserId { get; set; }
        public Guid? DeletingUserId { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? DeletedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
