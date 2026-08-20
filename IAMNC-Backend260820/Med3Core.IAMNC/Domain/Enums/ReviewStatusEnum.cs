namespace Med3Core.IAMNC.Domain.Enums
{
    public enum ReviewStatusEnum
    {
        approved,   // 0送件成功, 1同意, H送上級決行
        rejected,   // 不同意
        canceled,   // 申請單位取消
        returned,   // 退件
        pending     // 預設為 pending
    }
}