namespace Med3Core.IAMNC.Domain.Entity
{
    public class CopyPermissionsDetailEntity
    {
        public string BranchCode { get; set; }
        public string CopyUserID { get; set; }
        public List<string> selectedUserList { get; set; }
    }
}
