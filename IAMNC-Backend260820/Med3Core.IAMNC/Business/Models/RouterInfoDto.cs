namespace Med3Core.IAMNC.Business.Models
{
    public class RouterInfoByChildrenDto
    {
        public string SysCode { get; set; }
        public string RoleId { get; set; }
        public string Path { get; set; }
        public string Component { get; set; }
        public string Name { get; set; }
        public MetaInfoDto Meta { get; set; }
    }

    public class RoleFunBtnInfoDto
    {
        /// <summary>
        public string RoleId { get; set; }
        /// </summary>
        public string SysCode { get; set; }
        public string FunId { get; set; }       
        public string Name { get; set; }
        public string Type { get; set; }

        public string Visiable { get; set; }
        
        public string PrgPath { get; set; }
        public List<string> PermissionsInfo { get; set; }
    }

    public class MetaInfoDto
    {
        public string Title { get; set; }
        public bool KeepAlive { get; set; }
        public string ModuleCode { get; set; }
        public bool HideInMenu { get; set; }
        public List<string> PermissionsInfo { get; set; }
    }

    public class RouterSubDomain
    {
        public string Path { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public bool KeepAlive { get; set; }
    }

    public class RouterModuleInfo
    {
        public bool KeepAlive { get; set; }

        public string ModuleCode { get; set; } = string.Empty;

        public List<RouterSubDomain> Subdomain { get; set; } = new();
    }

    public class RouterInfoOptions
    {
        public Dictionary<string, RouterModuleInfo> RouterInfo { get; set; } = new();
    }
}
