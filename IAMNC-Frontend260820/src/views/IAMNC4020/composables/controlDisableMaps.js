export const controlDisableMaps = {
  IAMNC4020: {
    Init: {
      cmdIns: false, // 新增
      cmdUpdate: true, // 更正
      cmdDel: true, // 刪除
      cmdQry: false, // 查詢
      cmdCls: false, // 清除
      cmdBack: true, // 回前畫面
      selSystemCode: false, // 系統代號 ddl
      selProcCode: false // 作業畫面代碼 ddl
    },
    successAdd: {
      cmdIns: true, // 新增
      cmdUpdate: false, // 更正
      cmdDel: false, // 刪除
      cmdQry: false, // 查詢
      cmdCls: false, // 清除
      cmdBack: true, // 回前畫面
      selSystemCode: true, // 系統代號 ddl
      selProcCode: true // 作業畫面代碼 ddl
    },
    HasData: {
      cmdIns: true, // 新增
      cmdUpdate: false, // 更正
      cmdDel: false, // 刪除
      cmdQry: false, // 查詢
      cmdCls: false, // 清除
      cmdBack: false, // 回前畫面
      selSystemCode: true, // 系統代號 ddl
      selProcCode: true // 作業畫面代碼 ddl
    },
    HasDatum: {
      cmdIns: true, // 新增
      cmdUpdate: false, // 更正
      cmdDel: false, // 刪除
      cmdQry: false, // 查詢
      cmdCls: false, // 清除
      cmdBack: true, // 回前畫面
      selSystemCode: true, // 系統代號 ddl
      selProcCode: true // 作業畫面代碼 ddl
    }
  }
};
