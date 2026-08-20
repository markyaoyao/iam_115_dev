using Med3Core.IAMNC.Business.Interfaces;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2050;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Oracle.ManagedDataAccess.Client;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC2060N01Repository
    {
        Task<List<UserAccountRecoveryApplicationnEntity>> GetUserAccountRecoveryApplication(UserAccountRecoveryApplicationQuery data);
        Task<bool> InseApplyAcctResetChangeApplication(string applyNo, ApplyAcctResetApplyInsertDto request, ApplyFlowCtrlDto reviewFlow);

        Task<string?> CheckApplyUserIdExist(string userId);
    }
}
