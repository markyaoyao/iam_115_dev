namespace Med3Core.IAMNC.Business.Models.Dtos
{
    using Med3Core.IAMNC.Domain.Entity;

    public class RoleFunMappingDetailDto
    {
        public string RoleId { get; set; }
        public string RoleKind { get; set; }
        public string RoleDesc { get; set; }
        public List<FunctionPermissionDetail>? Functions { get; set; }

    }
    public class FunctionPermissionDetail
    {
        public string FunctionId { get; set; }
        public string? FunctionName { get; set; }
        public bool? IsSensitive { get; set; }
        public string MgrBranchCode { get; set; }
        public string? MgrOuId { get; set; }
        public string? MgrOuName { get; set; }
        public string? FunDesc { get; set; }
        /// <summary>
        /// 功能按鈕權限清單
        /// </summary>
        public List<ButtonPermissionsDto>? PermissionsList { get; set; }
    }
}