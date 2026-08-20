using Med3Core.IAMNC.Business.Queries.IAMNC4030;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC4030
{
    public class GetRuleLwodDto
    {
        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public int PassMinLen { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassNoSameIdName { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassNoSpecChar { get; set; }

        /// <summary>
        /// 密碼最短長度限制    
        /// </summary>
        public string? PassMixCharNum { get; set; }

        /// <summary>
        /// 變更之密碼不可與歷次記錄重複次數    
        /// </summary>
        public int PassNoSameTimes { get; set; }

        /// <summary>
        /// 密碼不可與預設密碼相同    
        /// </summary>
        public string? PassNoDefault { get; set; }

        /// <summary>
        /// 預設密碼    
        /// </summary>
        public string? Lwod { get; set; }

        public static GetRuleLwodDto Make(RuleLWODEntity ruleLWODEntity)
        {
            return new GetRuleLwodDto
            {
                PassMinLen = ruleLWODEntity.PASS_MIN_LEN,
                PassNoSameIdName = ruleLWODEntity.PASS_NO_SAME_ID_NAME,
                PassNoSpecChar = ruleLWODEntity.PASS_NO_SPEC_CHAR,
                PassMixCharNum = ruleLWODEntity.PASS_MIX_CHAR_NUM,
                PassNoSameTimes = ruleLWODEntity.PASS_NO_SAME_TIMES,
                PassNoDefault = ruleLWODEntity.PASS_NO_DEFAULT,
                Lwod = ruleLWODEntity.LWOD,
            };
        }
    }
}
