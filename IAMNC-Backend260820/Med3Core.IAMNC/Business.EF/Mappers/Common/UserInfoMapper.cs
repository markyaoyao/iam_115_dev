using Med3Core.IAMNC.Business.EF.Service;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries.IAMNC1050;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC1050;
using Med3Core.IAMNC.Infrastructure;
using Med3Core.IAMNC.Infrastructure.Interface;

namespace Med3Core.IAMNC.Business.EF.Mappers.Common
{
    /// <summary>
    /// 
    /// </summary>
    public static class UserInfoMapper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static UserWithOrgIdDto MapForm(UserInfoEntity entity)
        {
            return new UserWithOrgIdDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserId = entity.USER_ID,
                UserName = entity.USER_NAME,
                OuId = entity.OU_ID,
                OuName = entity.OU_NAME
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="mgrNameDict"></param>
        /// <returns></returns>
        public static UserWithMgrDto ListMapForm(UserListEntity entity, IDateExtentions dateExtentions)
        {
            //return new UserWithMgrDto
            var dto = new UserWithMgrDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserId = entity.USER_ID,
                UserKind = entity.USER_KIND,
                UserName = entity.USER_NAME,
                LastChanPswd = dateExtentions.ConvertToROCDateString(entity.LAST_CHANPSWD),
                OuId = entity.OU_ID,
                MgrId = entity.MGR_ID ?? string.Empty,

            };

            // 對應並轉換多筆應用系統權限清單 (將日期轉換改在子表逐筆處理)
            if (entity.USER_APP != null && entity.USER_APP.Count > 0)
            {
                dto.UserAppList = entity.USER_APP.Select(app => new UserAppDto
                {
                    UserId = app.USER_ID,
                    ApId = app.AP_ID,

                    // 系統生效起迄日:西元轉民國年
                    ValidSDate = dateExtentions.ConvertToROCDateString(app.VALID_S_DATE),
                    ValidEDate = dateExtentions.ConvertToROCDateString(app.VALID_E_DATE),

                    // 白名單資訊
                    WListMark = app.WLIST_MARK,
                    WListSDate = dateExtentions.ConvertToROCDateString(app.WLIST_S_DATE),
                    WListEDate = dateExtentions.ConvertToROCDateString(app.WLIST_E_DATE),

                    // 帳號狀態與鎖定狀態
                    IdLockState = app.ID_LOCK_STATE,

                    // 動態登入紀錄與統計資訊
                    //LastChanPswd = dateExtentions.ConvertToROCDateString(app.LAST_CHANPSWD),
                    LastSuccLogin = dateExtentions.ConvertToROCDateString(app.LAST_SUCCLOGIN),
                    LastFailLogin = dateExtentions.ConvertToROCDateString(app.LAST_FAILLOGIN),
                    LastLockDt = dateExtentions.ConvertToROCDateString(app.LAST_LOCK_DT),
                    CntFault = app.CNT_FAULT,
                    LoginKind = app.LOGIN_KIND,
                    // 子表異動紀錄
                    CreateDate = dateExtentions.ConvertToROCDateString(app.CREATE_DATE),
                    CreateUser = app.CREATE_USER,
                    TxtDate = dateExtentions.ConvertToROCDateString(app.TXT_DATE),
                    TxtUser = app.TXT_USER
                }).ToList();
            }
            else
            {
                dto.UserAppList = new List<UserAppDto>();
            }

            return dto;



        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="mgrName"></param>
        /// <param name="supportBranchCode"></param>
        /// <param name="dateExtentions"></param>
        /// <returns></returns>
        public static UserDetailDto DetailMapForm(UserEntity entity, string? mgrName, string? submitUserName, string? applyUserName, List<SupportBranchCode> supportBranchCode, IDateExtentions dateExtentions)
        {
            // 對應主檔資訊
            var detailDto = new UserDetailDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserKind = entity.USER_KIND,
                UserId = entity.USER_ID,
                UserName = entity.USER_NAME,
                OuId = entity.OU_ID,
                MgrId = entity.MGR_ID ?? string.Empty, // 依據您的 UserEntity.txt 定義修正為 MGR_ID
                PrsnId = entity.PRSN_ID ?? string.Empty,                                        // MgrName = mgrName ?? string.Empty,
                ApproLevel = entity.APPRO_LEVEL ?? string.Empty,
                UserEmail = entity.USER_EMAIL,

                // 這些屬於全域控制旗標或主檔資訊，由傳入參數決定
                //LastChanPswd = dateExtentions.ConvertToROCDateString(app.LAST_CHANPSWD),

                PrinterGroup = entity.PRINTER_GROUP ?? string.Empty,
                LeaveDate = dateExtentions.ConvertToROCDateString(entity.LEAVE_DATE) ?? string.Empty,

                LastChanPswd = dateExtentions.ConvertToROCDateString(entity.LAST_CHANPSWD) ?? string.Empty,
                // 主檔時間轉換
                TxtDate = dateExtentions.ConvertToROCDateString(entity.TXT_DATE),
                //TxtUser = !string.IsNullOrEmpty(entity.TXT_USER) ? $"{entity.TXT_USER}-{submitUserName ?? ""}" : "", // 依據定義修正為 TXT_USER
                TxtUser = submitUserName,
                CreateDate = dateExtentions.ConvertToROCDateString(entity.CREATE_DATE),
                //CreateUser = !string.IsNullOrEmpty(entity.CREATE_USER) ? $"{entity.CREATE_USER}-{mgrName ?? ""}" : ""

                CreateUser = mgrName,
                ApplyUser = applyUserName
            };

            // 對應並轉換多筆應用系統權限清單 (將日期轉換改在子表逐筆處理)
            if (entity.USER_APP != null && entity.USER_APP.Count > 0)
            {
                detailDto.UserAppList = entity.USER_APP.Select(app => new UserAppDto
                {
                    UserId = app.USER_ID,
                    ApId = app.AP_ID,

                    // 系統生效起迄日：西元轉民國年
                    ValidSDate = dateExtentions.ConvertToROCDateString(app.VALID_S_DATE),
                    ValidEDate = dateExtentions.ConvertToROCDateString(app.VALID_E_DATE),

                    // 白名單資訊
                    WListMark = app.WLIST_MARK,
                    WListSDate = dateExtentions.ConvertToROCDateString(app.WLIST_S_DATE),
                    WListEDate = dateExtentions.ConvertToROCDateString(app.WLIST_E_DATE),

                    // 帳號狀態與鎖定狀態
                    IdLockState = app.ID_LOCK_STATE,

                    // 動態登入紀錄與統計資訊
                    // LastChanPswd = dateExtentions.ConvertToROCDateString(app.LAST_CHANPSWD),
                    LastSuccLogin = dateExtentions.ConvertToROCDateString(app.LAST_SUCCLOGIN),
                    LastFailLogin = dateExtentions.ConvertToROCDateString(app.LAST_FAILLOGIN),
                    LastLockDt = dateExtentions.ConvertToROCDateString(app.LAST_LOCK_DT),
                    CntFault = app.CNT_FAULT,
                    LoginKind = app.LOGIN_KIND,

                    // 子表異動紀錄
                    CreateDate = dateExtentions.ConvertToROCDateString(app.CREATE_DATE),
                    CreateUser = app.CREATE_USER,
                    TxtDate = dateExtentions.ConvertToROCDateString(app.TXT_DATE),
                    TxtUser = app.TXT_USER
                }).ToList();
            }
            else
            {
                detailDto.UserAppList = new List<UserAppDto>();
            }

            return detailDto;
        }
    }
}