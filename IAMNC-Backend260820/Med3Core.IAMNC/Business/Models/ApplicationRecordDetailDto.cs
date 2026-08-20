using Med3Core.IAMNC.Business.Models.Dtos;

namespace Med3Core.IAMNC.Business.Models
{
    public class ApplicationRecordDetailDto
    {
        public string ApplyNo { get; set; }
        public string ApplyDate { get; set; }
        public string ApplyType { get; set; }
        public string ApplyDesc { get; set; }
        public string SubmitBranchCode { get; set; }
        public string SubmitterId { get; set; }
        public string SubmitterName { get; set; }
        public string SubmitOuId { get; set; }
        public string SubmitOuName { get; set; }
        public string SystemId { get; set; }
        public string currentFlowOrder { get; set; }
        public string? currentFlowOrderName { get; set; }
        public string ApplyerId { get; set; }
        public string ApplyerName { get; set; }
        public string ApplyOuId { get; set; }
        public string ApplyBranchCode { get; set; }
        public bool MultiUserMark { get; set; }
        public string? DecideDate { get; set; }
        public string? DecideMark { get; set; }
        public string? DecideMarkName { get; set; }
        public List<AppiedRoleDto> AppliedRoles { get; set; } = new List<AppiedRoleDto>();
        public List<OptionDto> AppliedUsers { get; set; } = new List<OptionDto>();
        public string? UserRoleBranchCode { get; set; }
    }
}