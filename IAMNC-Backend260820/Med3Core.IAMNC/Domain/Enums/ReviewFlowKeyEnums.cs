using System.ComponentModel;

namespace Med3Core.IAMNC.Domain.Enums
{
    public static class ReviewFlowKey
    {
        public static string GetReviewFlowKey(this ReviewFlowKeyEnums stage)
        {
            return stage switch
            {
                ReviewFlowKeyEnums.ApplicantSubmit => "A0",
                ReviewFlowKeyEnums.DirecManagerReview => "A1",
                ReviewFlowKeyEnums.JointReview => "AX",
                ReviewFlowKeyEnums.SeniorManagerReview => "B1",
                ReviewFlowKeyEnums.Completed => "Z",
                _ => throw new ArgumentNullException(nameof(stage))
            };
        }
    }

    public enum ReviewFlowKeyEnums
    {
        /// <summary>
        /// 申請者(填表人)(A0)
        /// </summary>
        ApplicantSubmit,
        /// <summary>
        /// 上層單位主管(A1)
        /// </summary>
        DirecManagerReview,
        /// <summary>
        /// 會審權屬管理者(AX)
        /// </summary>
        JointReview,
        /// <summary>
        /// 單位級以上主管(B1)
        /// </summary>
        SeniorManagerReview,
        /// <summary>
        /// 結案(Z)
        /// </summary>
        [Description("Z")]
        Completed
    }
}
