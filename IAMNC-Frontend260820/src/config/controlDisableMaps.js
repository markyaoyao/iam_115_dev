export const controlDisableMaps = {
  IAMNC1010: {
    Init: {
      cmdIns: false,
      cmdUpdate: true,
      cmdDel: true,
      cmdQry: false,
      cmdCopy: true,
      cmdCls: false,
      cmdBack: true,

      cmdSystemId: false
    },
    HasData: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdCls: false,
      cmdBack: false,

      cmdSystemId: true
    },
    HasDatum: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdCls: false,
      cmdBack: true, // 與 HasData 的唯一差異：回前畫面按鈕被鎖住

      cmdSystemId: true
    }
  },
  IAMNC1020: {
    Init: {
      cmdIns: false, // 新增按鈕啟用
      cmdUpdate: true, // 更正按鈕停用
      cmdDel: true, // 刪除按鈕停用
      cmdQry: false, // 查詢按鈕啟用
      cmdCopy: true, // 資料複製按鈕停用
      cmdCls: false, // 清除按鈕啟用
      cmdBack: true, // 回前畫面按鈕停用
      cmdImport: false, // 匯入按鈕啟用
      cmdCorrespondingRole: true, // 對應角色按鈕初始為停用
      cmdOpenFun: false, // 父功能選擇按鈕啟用

      // 輸入欄位控制 - 對應 ASP.NET EnablePrimaryKeyField(True)
      cmdSystemId: false, // 系統下拉選單啟用
      cmdFunctionId: false, // 程式功能代號啟用
      cmdFunctionName: false, // 程式功能名稱啟用
      cmdFunctionPath: false, // 程式功能路徑啟用
      cmdParentFunctionId: false, // 父程式功能代號啟用
      cmdSortOrder: false, // 排序編號啟用
      cmdIsVisible: false, // 顯示與否啟用
      cmdIsSingleAuth: false, // 單一授權功能啟用
      cmdUserTargetMark: false, // 使用對象註記啟用
      cmdRemoteCallMark: false // 遠端呼叫註記啟用
    },
    HasData: {
      cmdIns: true, // 新增按鈕停用
      cmdUpdate: false, // 更正按鈕啟用
      cmdDel: false, // 刪除按鈕啟用
      cmdQry: false, // 查詢按鈕啟用
      cmdCopy: false, // 資料複製按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdBack: false, // 回前畫面按鈕啟用 - ⭐ 可回列表頁
      cmdImport: false, // 匯入按鈕啟用
      cmdCorrespondingRole: false, // 有資料後，對應角色按鈕啟用
      cmdOpenFun: false, // 父功能選擇按鈕啟用

      // 輸入欄位控制 - 對應 ASP.NET EnablePrimaryKeyField(False)
      cmdSystemId: true, // 系統下拉選單停用 (主鍵欄位)
      cmdFunctionId: true, // 程式功能代號停用 (主鍵欄位)
      cmdFunctionName: false, // 程式功能名稱啟用
      cmdFunctionPath: false, // 程式功能路徑啟用
      cmdParentFunctionId: false, // 父程式功能代號啟用
      cmdSortOrder: false, // 排序編號啟用
      cmdIsVisible: false, // 顯示與否啟用
      cmdIsSingleAuth: false, // 單一授權功能啟用
      cmdUserTargetMark: false, // 使用對象註記啟用
      cmdRemoteCallMark: false // 遠端呼叫註記啟用
    },
    HasDatum: {
      cmdIns: true, // 新增按鈕停用
      cmdUpdate: false, // 更正按鈕啟用
      cmdDel: false, // 刪除按鈕啟用
      cmdQry: false, // 查詢按鈕啟用
      cmdCopy: false, // 資料複製按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdBack: true, // 回前畫面按鈕停用 - ⭐ 無列表頁可回
      cmdImport: false, // 匯入按鈕啟用
      cmdCorrespondingRole: false, // 有資料後，對應角色按鈕啟用
      cmdOpenFun: false, // 父功能選擇按鈕啟用

      // 輸入欄位控制 - 對應 ASP.NET EnablePrimaryKeyField(False)
      cmdSystemId: true, // 系統下拉選單停用 (主鍵欄位)
      cmdFunctionId: true, // 程式功能代號停用 (主鍵欄位)
      cmdFunctionName: false, // 程式功能名稱啟用
      cmdFunctionPath: false, // 程式功能路徑啟用
      cmdParentFunctionId: false, // 父程式功能代號啟用
      cmdSortOrder: false, // 排序編號啟用
      cmdIsVisible: false, // 顯示與否啟用
      cmdIsSingleAuth: false, // 單一授權功能啟用
      cmdUserTargetMark: false, // 使用對象註記啟用
      cmdRemoteCallMark: false // 遠端呼叫註記啟用
    }
  },
  IAMNC1030: {
    Init: {
      cmdIns: false,
      cmdUpdate: true,
      cmdDel: true,
      cmdQry: false,
      cmdCopy: true,
      cmdOwn: true,
      cmdRoleImport: false,
      cmdCls: false,
      cmdBack: true,
      cmdUserMapping: true,

      cboSystemList: false,
      txtRolID: false
    },
    HasData: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdOwn: false,
      cmdRoleImport: false,
      cmdCls: false,
      cmdBack: false,
      cmdUserMapping: false,

      cboSystemList: true,
      txtRolID: true
    },
    HasDatum: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdOwn: false,
      cmdRoleImport: false,
      cmdCls: false,
      cmdBack: true,
      cmdUserMapping: false,

      cboSystemList: true,
      txtRolID: true
    }
  },
  IAMNC1040: {
    Init: {
      cmdIns: false,
      cmdUpdate: true,
      cmdDel: true,
      cmdQry: false,
      cmdCopy: true,
      cmdCls: false,
      cmdBack: true,
      cmdOuId: false,
      cmdBranchCode: true
    },
    HasData: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdCls: false,
      cmdBack: false,
      cmdOuId: true,
      cmdBranchCode: true
    },
    HasDatum: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCopy: false,
      cmdCls: false,
      cmdBack: true,
      cmdOuId: true,
      cmdBranchCode: true
    }
  },
  IAMNC1050: {
    Init: {
      cmdIns: false,
      cmdUpdate: true,
      cmdDel: true,
      cmdQry: false,
      cmdCopy: true,
      cmdCls: false,
      cmdBack: true,
      cmdImport: true,
      txtUserId: false,
      btnPasswordReset: true
    },
    HasData: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdCopy: false,
      cmdBack: false,
      cmdImport: false,
      txtUserId: true,
      btnPasswordReset: false
    },
    HasDatum: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdCopy: false,
      cmdBack: false,
      cmdImport: false,
      txtUserId: true,
      btnPasswordReset: false
    }
  },
  IAMNC1051: {
    Init: {
      cmdIns: false,
      cmdUpdate: true,
      cmdDel: true,
      cmdQry: false,
      cmdCopy: true,
      cmdCls: false,
      cmdBack: true,
      cmdImport: false,
      txtUserId: false,
      btnPasswordReset: true
    },
    HasData: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdCopy: false,
      cmdBack: false,
      cmdImport: false,
      txtUserId: true,
      btnPasswordReset: false
    },
    HasDatum: {
      cmdIns: true,
      cmdUpdate: false,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdCopy: false,
      cmdBack: true,
      cmdImport: false,
      txtUserId: true,
      btnPasswordReset: false
    }
  },
  IAMNC1060: {
    /** 初始狀態 */
    Init: {
      cmdBranchCode: true,
      cmdFunId: false,
      txtReviewUserId: true, // 審核人員 ID
      txtReviewUserName: true, // 審核人員名稱
      txtAgentUserId: true, // 代理人員 ID
      txtAgentUserName: true, // 代理人員名稱

      cmdQry: false, // 查詢按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdSearchUser: false, // 尋找使用者
      cmdIns: false, // 新增按鈕啟用
      cmdUpdate: true, // 更正按鈕停用
      cmdDel: true // 刪除按鈕停用
    },
    /** 有資料 */
    HasData: {
      cmdBranchCode: true,
      txtReviewUserId: true, // 審核人員 ID
      txtReviewUserName: true, // 審核人員名稱
      txtAgentUserId: true, // 代理人員 ID
      txtAgentUserName: true, // 代理人員名稱

      cmdSearchUser: false, // 尋找使用者啟用
      cmdIns: true, // 新增按鈕
      cmdUpdate: false, // 更正按鈕啟用
      cmdDel: false // 刪除按鈕啟用
    }
  },
  IAMNC1070: {
    Init: {
      typeId: false,

      cmdQry: false, // 查詢按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdSearchUser: false, // 尋找使用者
      cmdIns: false, // 新增按鈕啟用
      cmdUpdate: true, // 更正按鈕停用
      cmdDel: true // 刪除按鈕停用
    },
    HasData: {
      typeId: true,

      cmdQry: false, // 查詢按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdSearchUser: false, // 尋找使用者
      cmdIns: true, // 新增按鈕啟用
      cmdUpdate: false, // 更正按鈕停用
      cmdDel: false // 刪除按鈕停用
    }
  },
  IAMNC1080: {
    Init: {
      cmdQry: false, // 查詢按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdSearchUser: false, // 尋找使用者
      cmdIns: false, // 新增按鈕啟用
      cmdUpdate: true, // 更正按鈕停用
      cmdDel: true // 刪除按鈕停用
    },
    HasData: {
      cmdQry: false, // 查詢按鈕啟用
      cmdCls: false, // 清除按鈕啟用
      cmdSearchUser: false, // 尋找使用者
      cmdIns: true, // 新增按鈕啟用
      cmdUpdate: false, // 更正按鈕停用
      cmdDel: false // 刪除按鈕停用
    }
  },
  IAMNC2010: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // 其他欄位控制

      cmdQueryFlow: true,
      cmdSystemList: false,
      cmdRoleType: false,
      cmdApplyType: false,
      cmdRoleKind: false,
      cmdRoleId: true,
      cmdRoleName: true,
      cmdRoleDesc: true,
      cmdApplyDesc: true,
      cmdApplyItem: false
    },
    HasData: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: false,

      cmdQueryFlow: false,
      cmdSystemList: true,
      cmdRoleType: true,
      cmdApplyType: true,
      cmdRoleKind: true,
      cmdRoleId: true,
      cmdRoleName: true,
      cmdRoleDesc: true,
      cmdApplyDesc: true,
      cmdApplyItem: true
    },
    HasDatum: {
      cmdIns: true,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,

      cmdQueryFlow: false,
      cmdSystemList: true,
      cmdRoleType: true,
      cmdApplyType: true,
      cmdRoleKind: true,
      cmdRoleId: true,
      cmdRoleName: true,
      cmdRoleDesc: true,
      cmdApplyDesc: true,
      cmdApplyItem: true
    }
  },
  IAMNC2020: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      cmdSearchUser: false,
      cmdAuthorizedSearch: false,
      cmdQueryFlow: true,
      cmdQueryFuns: true,
      cmdShowPhrases: false,
      cmdMutiUserMark: false,
      cmdSystemList: false,
      cmdRoleKind: true,
      cmdRadioApplyType: false,
      cmdbtnPhrase: false,
      cmdbtnArrow: false,
      cmdRoleFunMapping: true
    },
    HasData: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: false,
      cmdSearchUser: true,
      cmdAuthorizedSearch: true,
      cmdQueryFlow: false,
      cmdQueryFuns: false,
      cmdShowPhrases: true,
      cmdMutiUserMark: true,
      cmdSystemList: true,
      cmdRoleKind: true,
      cmdRadioApplyType: true,
      cmdbtnPhrase: true,
      cmdbtnArrow: true
    },
    HasDatum: {
      cmdIns: true,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      cmdSearchUser: true,
      cmdAuthorizedSearch: true,
      cmdQueryFlow: false,
      cmdQueryFuns: false,
      cmdRoleKind: true,
      cmdShowPhrases: true,
      cmdMutiUserMark: true,
      cmdSystemList: true,
      cmdRadioApplyType: true,
      cmdbtnPhrase: true,
      cmdbtnArrow: true,
      cmdRoleFunMapping: false
    }
  },
  IAMNC2030: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // --
      cmdbtnPhrase: false,
      cmdApplyId: false,
      cmdApplyName: false,
      cmdApplyDesc: false,
      cmdUserKind: false,
      cmdSDate: false,
      cmdEDate: false,
      cmdWhiteFlagMark: false
      // cmdQueryFlow: true,
      // cmdApplyType: false,
      // cmdApplyOuId: false,
      // cmdUserMgrId: false,
      // cmdUserMgrName: true,
      // cmdDesc: false,
      // cmdAccountDate: false,
      // cmdPasswordReset: true,
      // cmdWhiteFlagDateRange: false
    },
    // InitApplyTypeForU: {
    //   cmdIns: false,
    //   cmdDel: true,
    //   cmdQry: false,
    //   cmdCls: false,
    //   cmdBack: true,
    //   // --
    //   cmdQueryFlow: true,
    //   cmdApplyType: false,
    //   cmdbtnPhrase: false,
    //   cmdApplyerId: true,
    //   cmdApplyerName: false,
    //   cmdApplyDesc: false,
    //   cmdApplyOuId: false,
    //   cmdUserKind: false,
    //   cmdUserMgrId: false,
    //   cmdUserMgrName: true,
    //   cmdDesc: false,
    //   cmdSDate: false,
    //   cmdEDate: false,
    //   cmdAccountDate: false,
    //   cmdPasswordReset: false,
    //   cmdWhiteFlagMark: false,
    //   cmdWhiteFlagDateRange: false
    // },
    HasData: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: false,
      // --
      cmdbtnPhrase: true,
      cmdApplyId: true,
      cmdApplyName: true,
      cmdApplyDesc: true,
      cmdUserKind: true,
      cmdSDate: true,
      cmdEDate: true,
      cmdWhiteFlagMark: true
      // cmdQueryFlow: false,
      // --
      // cmdApplyType: true,
      // --
      //
      // cmdApplyOuId: true,
      // cmdUserMgrId: true,
      // cmdUserMgrName: true,
      // cmdDesc: true,
      // --
      // cmdAccountDate: true,
      // cmdPasswordReset: true,
      // cmdWhiteFlagDateRange: true,
      // cmdWListSDate: true,
      // cmdWListEDate: true
    }
    // HasDatum: {
    //   cmdIns: true,
    //   cmdDel: true,
    //   cmdQry: false,
    //   cmdCls: false,
    //   cmdBack: true,
    //   // --
    //   cmdbtnPhrase: true,
    //   cmdApplyId: true,
    //   cmdApplyName: true,
    //   cmdApplyDesc: true,
    //   cmdUserKind: true,
    //   cmdSDate: true,
    //   cmdEDate: true,
    //   cmdWhiteFlagMark: true
    //   // cmdQueryFlow: false,
    //   // --
    //   // cmdApplyType: true,
    //   // --
    //   //
    //   // cmdApplyOuId: true,
    //   // cmdUserMgrId: true,
    //   // cmdUserMgrName: true,
    //   // cmdDesc: true,
    //   // --
    //   // cmdAccountDate: true,
    //   // cmdPasswordReset: true,
    //   // cmdWhiteFlagDateRange: true,
    //   // cmdWListSDate: true,
    //   // cmdWListEDate: true
    // }
  },
  IAMNC2040: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // --
      cmdQueryFlow: true,
      cmdApplyDesc: false,
      cmdbtnPhrase: false,
      cmdBtnSearchUser: false,
      cmdSearchUser: false,
      cmdbtnArrow: false,
      cmdSDate: false,
      cmdEDate: false,
      cmdAccountEnabled: true,
      cmdCopySourceOuList: false
    },
    HasData: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: false,
      // --
      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdbtnPhrase: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdSDate: true,
      cmdEDate: true,
      cmdAccountEnabled: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdOuList: true
    },
    HasDatum: {
      cmdIns: true,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // --
      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdbtnPhrase: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdSDate: true,
      cmdEDate: true,
      cmdAccountEnabled: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdOuList: true
    }
  },
  IAMNC2050: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,

      // --
      cmdQueryFlow: true,
      cmdApplyDesc: false,
      cmdbtnPhrase: false,
      cmdCopySourceOuList: false,
      cmdCopySourceUserList: false,
      cmdBtnSearchUser: false,
      cmdSearchUser: false,
      cmdbtnArrow: false,
      cmdOuList: false,
      cmdAuthorizedSearch: false,
      cmdSystemList: false
    },
    HasData: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: false,
      // --
      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdbtnPhrase: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdOuList: true,
      cmdAuthorizedSearch: false,
      cmdSystemList: true
    },
    HasDatum: {
      cmdIns: true,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // --
      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdbtnPhrase: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdOuList: true,
      cmdAuthorizedSearch: false,
      cmdSystemList: true
    }
  },
  IAMNC3010: {
    Init: {
      cmdSearchUser: false,
      cmdQueryFlow: false,
      cmdQueryFuns: true,
      cmdMutiUserMark: true,
      cmdSystemList: true,
      cmdRoleKind: true,
      cmdRadioApplyTypeA: true,
      cmdRadioApplyTypeD: true,
      cmdRoleFunMapping: true
    }
  }
};
