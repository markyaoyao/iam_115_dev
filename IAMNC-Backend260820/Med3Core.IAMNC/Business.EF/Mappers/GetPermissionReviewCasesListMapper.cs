using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3001;
using Med3Core.IAMNC.Domain.Entity;
using System;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class GetPermissionReviewCasesListMapper
    {
        public static List<PermissionReviewCaseDto> MapFrom(
            IEnumerable<Dictionary<string, object>> dict
            , List<OptionDto> BranchCodeList
            , List<OptionDto> OrganizationList
            , IEnumerable<PxxtCodeEntity?> ReviewOrderNameList)
        {
            var name = "";
            var result = new List<PermissionReviewCaseDto>();
            foreach (var row in dict)
            {
                var Seq = row.GetStringOrEmpty("SEQ");
                var RemoveMark = row.GetStringOrEmpty("REMOVEMARK");
                var ReviewOrder = row.GetStringOrEmpty("REVIEWORDER");
                var ReviewOrderName = ReviewOrderNameList.FirstOrDefault(x => x.CODE == ReviewOrder)?.CODE_CNAME;
                var ApplyBranchCode = row.GetStringOrEmpty("APPLYBRANCHCODE");
                var ApplyBranchName = BranchCodeList.FirstOrDefault(x => x.Value == ApplyBranchCode)?.Label;
                var FlowProcNo = row.GetStringOrEmpty("FLOWPROCNO");
                var ApplyUserId = row.GetStringOrEmpty("APPLYUSERID");
                var ApplyUserName = row.GetStringOrEmpty("APPLYUSERNAME");
                var ApplyOuId = row.GetStringOrEmpty("APPLYOUID");
                var ApplyOuName = row.GetStringOrEmpty("APPLYOUNAME");
                var MstReviewDate = row.GetStringOrEmpty("MSTREVIEWDATE");
                var MgrUserId = row.GetStringOrEmpty("MGRUSERID");
                var MgrUserName = row.GetStringOrEmpty("MGRUSERNAME");
                var MgrReviewDate = row.GetStringOrEmpty("MGRREVIEWDATE");
                var PmReviewDate = row.GetStringOrEmpty("PMREVIEWDATE");
                var RoleCnt = row.GetStringOrEmpty("ROLECNT");
                var FunCnt = row.GetStringOrEmpty("FUNCNT");
                var WlistSDate = row.GetStringOrEmpty("WLISTSDATE");
                var WlistEDate = row.GetStringOrEmpty("WLISTEDATE");


                result.Add(new PermissionReviewCaseDto
                {
                    Seq = Seq,
                    RemoveMark = RemoveMark,
                    ReviewOrder = ReviewOrder,
                    ReviewOrderName = ReviewOrderName,
                    ApplyBranchCode = ApplyBranchCode,
                    ApplyBranchName = ApplyBranchName,
                    FlowProcNo = FlowProcNo,
                    ApplyUserId = ApplyUserId,
                    ApplyUserName = ApplyUserName,
                    ApplyOuId = ApplyOuId,
                    ApplyOuName = ApplyOuName,
                    MstReviewDate = MstReviewDate,
                    MgrUserId = MgrUserId,
                    MgrUserName = MgrUserName,
                    MgrReviewDate = MgrReviewDate,
                    PmReviewDate = PmReviewDate,
                    RoleCnt = RoleCnt,
                    FunCnt = FunCnt,
                    WlistSDate = WlistSDate,
                    WlistEDate = WlistEDate,
                }); 
            }

            return result;
        }
    }
}
