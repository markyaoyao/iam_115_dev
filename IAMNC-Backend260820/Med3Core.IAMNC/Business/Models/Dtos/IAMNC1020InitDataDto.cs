namespace Med3Core.IAMNC.Business.Models.Dtos
{
    /// <summary>
    /// IAMNC1020 功能權利管理初始化資料 DTO
    /// </summary>
    public class IAMNC1020InitDataDto
    {
        public List<OptionDto> SystemList { get; set; } 
        public List<OptionDto> RemoteCallFlag { get; set; }
        public List<OptionDto> TargetUserMark { get; set; }
        public UserWithOrgIdDto UserInfo { get; set; }
        public List<BranchOuId> BranchOuOptions { get; set; }
        
        public List<OptionDto> OrganizationList { get; set; } = new();  //2026-5-11 先remove //2026.5.8 新增科別
    }

    public class BranchOuId
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public List<OptionDto> OuOptions { get; set; }
    }
}