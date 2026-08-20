namespace Med3Core.IAMNC.Domain.Entity
{
    public class FunctionEntity
    {
        public string SYSTEM_CODE { get; set; } = string.Empty;
        public string FUN_ID { get; set; } = string.Empty;
        public string FUN_NAME { get; set; } = string.Empty;
        public string FUN_VISIBLE { get; set; } = string.Empty;
        public string PRG_PATH { get; set; } = string.Empty;
        public string FUN_DESC { get; set; } = string.Empty;
        public string PARENT_FUN_ID { get; set; } = string.Empty;
        public string SORT_ORDER { get; set; } = string.Empty;
        public string BUS_CODE { get; set; } = string.Empty;
        public string FUN_CATEGORY { get; set; } = string.Empty;
        public string SENSITIVE_FUN_FLAG { get; set; } = string.Empty;
        public string IS_AUTH_FUNCTION { get; set; } = string.Empty;
        public string IS_SINGLE_AUTH { get; set; } = string.Empty;
        public string TARGET_USER_MARK { get; set; } = string.Empty;
        public string REMOTE_CALL_FLAG { get; set; } = string.Empty;
        public string REMOTE_BUS_CODE { get; set; } = string.Empty;
        public string REMOTE_FUN_CODE { get; set; } = string.Empty;
        public string MGR_OU_ID { get; set; } = string.Empty;
        public string MGR_OU_ID1 { get; set; } = string.Empty;
        public string MGR_OU_ID2 { get; set; } = string.Empty;
        public string MGR_OU_ID3 { get; set; } = string.Empty;
        public string MGR_OU_ID4 { get; set; } = string.Empty;
        public string MGR_OU_ID5 { get; set; } = string.Empty;
        public string MGR_OU_ID6 { get; set; } = string.Empty;

        public string? CREATE_DATE { get; set; }
        public string? CREATE_USER_ID { get; set; } = string.Empty;
        public string? TXT_DATE { get; set; }
        public string? TXT_USER_ID { get; set; } = string.Empty;

        public string? FUN_TYPE { get; set; }
        public string LEVEL { get; set; } = string.Empty;

        public string? OU_ID { get; set; } //2026-5-6 新增科別欄位 

        public string? AUDIT_TYPE { get; set; } // 2026-5-6 新增稽核種類 

        public string? AUDIT_REASON { get; set; }= string.Empty; //  2026-5-6 新增稽核原因 

        public  List<string>? CODE_ENAME{get;set;}  //2026-06-11 button 英文
        public List<string>? CODE_CNAME { get; set; }  //2026-06-11 button 中文
 
        /// <summary>
        /// 稽核擴充欄位1~3，提供稽核使用
        /// </summary>
        public string? EXPAND1 { get; set; } = string.Empty;
        public string? EXPAND2 { get; set; } = string.Empty;
        public string? EXPAND3 { get; set; } = string.Empty;



    }

    public class FunctionEntityDto
    {
        public string BusCode { get; set; } = string.Empty;
        public string FunId { get; set; } = string.Empty;
        public string FunName { get; set; } = string.Empty;
        public string PermissionsId { get; set; } = string.Empty;
        public string PermissionsName { get; set; } = string.Empty;
    }

    public class GetFunctionsByPermissionsDto
    {
        public string BusCode { get; set; } = string.Empty;
        public string FunId { get; set; } = string.Empty;
        public string FunName { get; set; } = string.Empty;
        public List<ButtonPermissionsDto> PermissionsList { get; set; } = new List<ButtonPermissionsDto>();
    }

    public class ButtonPermissionsDto
    {
        public string PermissionsId { get; set; } = string.Empty;
        public string PermissionsName { get; set; } = string.Empty;
        public bool IsChecked { get; set; }
    }

    public class FunctionsPermissionsDto
    {
        public string BusCode { get; set; }
        public string FunId { get; set; }
        public string BtnId { get; set; }
        public string FunName { get; set; }
        public string FunDesc { get; set; }
        public string SensitiveFunFlag { get; set; }
    }
}
