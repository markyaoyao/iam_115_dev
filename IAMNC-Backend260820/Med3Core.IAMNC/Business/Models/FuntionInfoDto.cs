namespace Med3Core.IAMNC.Business.Models
{    
    public class FuntionInfoDto
    {

        /// 系統
        public string SysCode { get; set; }
                                          
                                          
        public string RoleId { get; set; }
        /// <summary>
        /// 程式功能代號
        /// </summary>
        public string FunId { get; set; }
        /// <summary>
        /// 程式功能名稱
        /// </summary>
        public string FunName { get; set; }
        /// <summary>
        /// 程式功能路徑
        /// </summary>
        public string PrgPath { get; set; }
        /// <summary>
        /// 父程式功能代號
        /// </summary>
        public string ParentFunId { get; set; }

        /// <summary>
        /// 是否顯示
        /// </summary>
        public string FunVisible { get; set; }
    }

    public class ButtonPermissionInfoDto
    {
        /// <summary>
        /// 程式功能代號
        /// </summary>
        public string FunId { get; set; }

        /// <summary>
        /// 權限按鈕
        /// </summary>
        public string BtnId { get; set; }
    }

 



}
