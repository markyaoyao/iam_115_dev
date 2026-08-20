namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class CustomRoleApplicationDto<T>
    {
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public List<T> Records { get; set; } = new();
    }

    public class CustomRoleApplicationList
    {
        public string ApplyNo { get; set; }
        public string ApplyDate { get; set; }
        public string ApplyType { get; set; }
        public string FlowStatus { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
    }
}