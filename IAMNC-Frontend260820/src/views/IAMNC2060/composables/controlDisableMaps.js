export const controlDisableMaps = {
  IAMNC2060: {
    Init: {
      cmdIns: false,
      cmdDel: true,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,

      cmdQueryFlow: true,
      cmdApplyDesc: false,
      cmdAccountEnabled: true,
      cmdbtnPhrase: false,
      cmdBtnSearchUser: false,
      cmdSearchUser: false,
      cmdbtnArrow: false,
      cmdCopySourceOuList: false
    },
    SuccessInsert: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,

      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdAccountEnabled: true,
      cmdbtnPhrase: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdCopySourceOuList: true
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
      cmdAccountEnabled: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdOuList: true
    },
    HasDatum: {
      cmdIns: true,
      cmdDel: false,
      cmdQry: false,
      cmdCls: false,
      cmdBack: true,
      // --
      cmdQueryFlow: false,
      cmdApplyDesc: true,
      cmdbtnPhrase: true,
      cmdAccountEnabled: true,
      cmdCopySourceOuList: true,
      cmdCopySourceUserList: true,
      cmdBtnSearchUser: true,
      cmdSearchUser: true,
      cmdbtnArrow: true,
      cmdOuList: true
    }
  }
};
