using Med3Core.IAMNC.Business.Models.Dtos;

namespace Med3Core.IAMNC.Business.Models.Common
{

    public class AuthorizedRoleFunUserDto
    {
        public List<AuthorizedItemDto> AuthorizedItems { get; set; }
    }

    /// <summary>
    /// 已授權項目(Role/Function)資料傳輸物件
    /// </summary>
    public class AuthorizedItemDto
    {
        public string SystemId { get; set; }
        public List<OptionDto> Functions { get; set; } = [];
        public List<OptionDto> Roles { get; set; } = [];

    }
}
