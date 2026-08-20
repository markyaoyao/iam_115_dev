import DefaultLayout from '../layouts/DefaultLayout.vue';

const routes = [
  {
    path: 'main',
    component: 'home/index',
    name: 'Main',
    meta: { title: '公告事項' }
    // requiresAuth: true
  },
  {
    path: 'IAMNC1010S01',
    name: 'IAMNC1010S01',
    component: 'IAMNC1010/IAMNC1010S01',
    meta: { title: '應用系統定義', keepAlive: true, moduleCode: '1010', permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Back'] }
  },
  {
    path: 'IAMNC1010S02',
    name: 'IAMNC1010S02',
    component: 'IAMNC1010/IAMNC1010S02',
    meta: { title: '應用系統定義查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1020S01',
    name: 'IAMNC1020S01',
    component: 'IAMNC1020/IAMNC1020S01',
    meta: { title: '程式功能設定', keepAlive: true, moduleCode: '1020', permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Import', 'PowerImport', 'Back'] }
  },
  {
    path: 'IAMNC1020S02',
    name: 'IAMNC1020S02',
    component: 'IAMNC1020/IAMNC1020S02',
    meta: { title: '程式功能設定查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1020S03',
    name: 'IAMNC1020S03',
    component: 'IAMNC1020/IAMNC1020S03',
    meta: { title: '父功能選擇', hideInMenu: true }
  },
  {
    path: 'IAMNC1020S04',
    name: 'IAMNC1020S04',
    component: 'IAMNC1020/IAMNC1020S04',
    meta: { title: '程式功能匯入', hideInMenu: true, permissionsInfo: ['Confirm', 'Back'] }
  },
  {
    path: 'IAMNC1030S01',
    name: 'IAMNC1030S01',
    component: 'IAMNC1030/IAMNC1030S01',
    meta: { title: '角色基本資料', keepAlive: true, moduleCode: '1030', permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'RoleImport', 'Back'] }
  },
  {
    path: 'IAMNC1030S02',
    name: 'IAMNC1030S02',
    component: 'IAMNC1030/IAMNC1030S02',
    meta: { title: '角色列表', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1030S03',
    name: 'IAMNC1030S03',
    component: 'IAMNC1030/IAMNC1030S03',
    meta: { title: '角色匯入', hideInMenu: true, permissionsInfo: ['Confirm', 'Cancel'] }
  },
  {
    path: 'IAMNC1031S01',
    name: 'IAMNC1031S01',
    component: 'IAMNC1031/IAMNC1031S01',
    meta: { title: '角色與程式功能對照', keepAlive: true, moduleCode: '1031', permissionsInfo: ['Update', 'Query', 'Clear', 'Import'] }
  },
  {
    path: 'IAMNC1031S02',
    name: 'IAMNC1031S02',
    component: 'IAMNC1031/IAMNC1031S02',
    meta: { title: '角色功能對照匯入', hideInMenu: true, permissionsInfo: ['Confirm', 'Back'] }
  },
  {
    path: 'IAMNC1031S03',
    name: 'IAMNC1031S03',
    component: 'IAMNC1031/IAMNC1031S03',
    meta: { title: '角色與程式功能查詢', hideInMenu: true, keepAlive: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1040S01',
    name: 'IAMNC1040S01',
    component: 'IAMNC1040/IAMNC1040S01',
    meta: { title: '組織基本資料', keepAlive: true, moduleCode: '1040', permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Back'] }
  },
  {
    path: 'IAMNC1040S02',
    name: 'IAMNC1040S02',
    component: 'IAMNC1040/IAMNC1040S02',
    meta: { title: '組織基本資料查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1050S01',
    name: 'IAMNC1050S01',
    component: 'IAMNC1050/IAMNC1050S01',
    meta: {
      title: '使用者資料',
      keepAlive: true,
      moduleCode: '1050',
      permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Import', 'Back']
    }
  },
  {
    path: 'IAMNC1050S02',
    name: 'IAMNC1050S02',
    component: 'IAMNC1050/IAMNC1050S02',
    meta: { title: '使用者資料查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1050S03',
    name: 'IAMNC1050S03',
    component: 'IAMNC1050/IAMNC1050S03',
    meta: {
      title: '使用者資料匯入',
      hideInMenu: true,
      keepAlive: false,
      permissionsInfo: ['Confirm', 'Back']
    }
  },
  {
    path: 'IAMNC1051S01',
    name: 'IAMNC1051S01',
    component: 'IAMNC1051/IAMNC1051S01',
    meta: {
      title: '使用者資料(管理者頁面)',
      keepAlive: true,
      moduleCode: '1051',
      permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Import', 'Back']
    }
  },
  {
    path: 'IAMNC1051S02',
    name: 'IAMNC1051S02',
    component: 'IAMNC1051/IAMNC1051S02',
    meta: { title: '使用者資料(管理者頁面)查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1051S03',
    name: 'IAMNC1051S03',
    component: 'IAMNC1051/IAMNC1051S03',
    meta: {
      title: '使用者資料(管理者頁面)匯入',
      hideInMenu: true,
      keepAlive: false,
      permissionsInfo: ['Confirm', 'Back']
    }
  },
  {
    path: 'IAMNC1060S01',
    name: 'IAMNC1060S01',
    component: 'IAMNC1060/IAMNC1060S01',
    meta: {
      title: '代理人設定',
      keepAlive: true,
      moduleCode: '1060'
      // permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Back']
    }
  },
  {
    path: 'IAMNC1061S01',
    name: 'IAMNC1061S01',
    component: 'IAMNC1061/IAMNC1061S01',
    meta: {
      title: '代理人設定(管理者頁面)',
      keepAlive: true,
      // permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Copy', 'Clear', 'Back']
    }
  },
  {
    path: 'IAMNC1060S02',
    name: 'IAMNC1060S02',
    component: 'IAMNC1060/IAMNC1060S02',
    meta: { title: '代理人設定查詢結果', hideInMenu: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC1060S03',
    name: 'IAMNC1060S03',
    component: 'IAMNC1060/IAMNC1060S03',
    meta: {
      title: '代理人/審核人更換選取',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '1060',
      permissionsInfo: ['Refresh', 'Back']
    }
  },
  {
    path: 'IAMNC2010S01',
    name: 'IAMNC2010S01',
    component: 'IAMNC2010/IAMNC2010S01',
    meta: {
      title: '(自訂)角色與功能權利申請作業',
      keepAlive: true,
      permissionsInfo: ['Add', 'Back', 'Clear', 'Delete', 'Query']
    }
  },
  {
    path: 'IAMNC2010S02',
    name: 'IAMNC2010S02',
    component: 'IAMNC2010/IAMNC2010S02',
    meta: {
      title: '(自訂)角色與功能權利申請作業',
      hideInMenu: true,
      keepAlive: false,
      permissionsInfo: ['Back', 'Refresh']
    }
  },
  {
    path: 'IAMNC2010S03',
    name: 'IAMNC2010S03',
    component: 'IAMNC2010/IAMNC2010S03',
    meta: { title: '(自訂)角色與功能權利申請作業', hideInMenu: true }
  },
  {
    path: 'IAMNC2020S01',
    name: 'IAMNC2020S01',
    component: 'IAMNC2020/IAMNC2020S01',
    meta: {
      title: '使用者權限申請作業',
      keepAlive: true,
      moduleCode: '2020',
      permissionsInfo: ['Add', 'Back', 'Clear', 'Delete', 'Query']
    }
  },
  {
    path: 'IAMNC2020S02',
    name: 'IAMNC2020S02',
    component: 'IAMNC2020/IAMNC2020S02',
    meta: {
      title: '使用者權限申請作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2020',
      permissionsInfo: ['Refresh', 'Back']
    }
  },
  {
    path: 'IAMNC2020S03',
    name: 'IAMNC2020S03',
    component: 'IAMNC2020/IAMNC2020S03',
    meta: {
      title: '申請使用者更換選取',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2020',
      permissionsInfo: ['Refresh', 'Back']
    }
  },
  {
    path: 'IAMNC2030S01',
    name: 'IAMNC2030S01',
    component: 'IAMNC2030/IAMNC2030S01',
    meta: {
      title: '使用者帳號新增異動申請作業',
      keepAlive: true,
      moduleCode: '2030',
      permissionsInfo: ['Add', 'Back', 'Query', 'Clear', 'Delete']
    }
  },
  {
    path: 'IAMNC2030S02',
    name: 'IAMNC2030S02',
    component: 'IAMNC2030/IAMNC2030S02',
    meta: {
      title: '使用者帳號新增異動申請作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2030'
    }
  },
  {
    path: 'IAMNC2040S01',
    name: 'IAMNC2040S01',
    component: 'IAMNC2040/IAMNC2040S01',
    meta: {
      title: '人員延長使用期限申請作業',
      keepAlive: true,
      moduleCode: '2040',
      permissionsInfo: ['Delete', 'Clear', 'Back', 'Add', 'Query']
    }
  },
  {
    path: 'IAMNC2040S02',
    name: 'IAMNC2040S02',
    component: 'IAMNC2040/IAMNC2040S02',
    meta: {
      title: '人員延長使用期限申請作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2040',
      permissionsInfo: ['Back', 'Refresh']
    }
  },
  {
    path: 'IAMNC2050S01',
    name: 'IAMNC2050S01',
    component: 'IAMNC2050/IAMNC2050S01',
    meta: {
      title: '複製他人權限申請作業',
      keepAlive: true,
      moduleCode: '2050',
      permissionsInfo: ['Add', 'Back', 'Clear', 'Delete', 'Query']
    }
  },
  {
    path: 'IAMNC2050S02',
    name: 'IAMNC2050S02',
    component: 'IAMNC2050/IAMNC2050S02',
    meta: {
      title: '複製他人權限申請作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2050',
      permissionsInfo: ['Back', 'Refresh']
    }
  },
  {
    path: 'IAMNC2060S01',
    name: 'IAMNC2060S01',
    component: 'IAMNC2060/IAMNC2060S01',
    meta: {
      title: '使用者帳號申請恢復使用申請作業',
      keepAlive: true,
      moduleCode: '2060',
      permissionsInfo: ['Add', 'Back', 'Clear', 'Delete', 'Query']
    }
  },
  {
    path: 'IAMNC2060S02',
    name: 'IAMNC2060S02',
    component: 'IAMNC2060/IAMNC2060S02',
    meta: {
      title: '使用者帳號申請恢復使用申請作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '2060',
      permissionsInfo: ['Back', 'Refresh']
    }
  },
  {
    path: 'IAMNC2070S01',
    name: 'IAMNC2070S01',
    component: 'IAMNC2070/IAMNC2070S01',
    meta: {
      title: '程式功能稽核與權責申請作業',
      keepAlive: true,
      moduleCode: '2070',
      permissionsInfo: ['Add', 'Back', 'Clear', 'Delete', 'Query']
    }
  },
  {
    path: 'IAMNC3000S01',
    name: 'IAMNC3000S01',
    component: 'IAMNC3000/IAMNC3000S01',
    meta: { title: '電子化權限審查入口網頁', permissionsInfo: ['Query', 'Clear'] }
  },
  {
    path: 'IAMNC3001S01',
    name: 'IAMNC3001S01',
    component: 'IAMNC3001/IAMNC3001S01',
    meta: {
      title: '權限申請審查案件查詢作業',
      hideInMenu: false,
      keepAlive: true,
      moduleCode: '3001',
      permissionsInfo: ['Confirm', 'Clear']
    }
  },
  {
    path: 'IAMNC3001S02',
    name: 'IAMNC3001S02',
    component: 'IAMNC3001/IAMNC3001S02',
    meta: {
      title: '權限申請審查案件查詢作業',
      hideInMenu: true,
      keepAlive: true,
      moduleCode: '3001'
    }
  },
  {
    path: 'IAMNC3010S01',
    name: 'IAMNC3010S01',
    component: 'IAMNC3010/IAMNC3010S01',
    meta: {
      title: '權限申請審查案件查詢作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC3020S01',
    name: 'IAMNC3020S01',
    component: 'IAMNC3020/IAMNC3020S01',
    meta: { title: '使用者權限審查作業', hideInMenu: true, permissionsInfo: ['Approve', 'Reject', 'Back'] }
  },
  {
    path: 'IAMNC3030S01',
    name: 'IAMNC3030S01',
    component: 'IAMNC3030/IAMNC3030S01',
    meta: {
      title: '使用者帳號新增異動審查作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC3040S01',
    name: 'IAMNC3040S01',
    component: 'IAMNC3040/IAMNC3040S01',
    meta: {
      title: '人員延長使用期限審查作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC3050S01',
    name: 'IAMNC3050S01',
    component: 'IAMNC3050/IAMNC3050S01',
    meta: {
      title: '複製他人權限審查作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC3060S01',
    name: 'IAMNC3060S01',
    component: 'IAMNC3060/IAMNC3060S01',
    meta: {
      title: '使用者帳號申請恢復使用審查作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC3070S01',
    name: 'IAMNC3070S01',
    component: 'IAMNC3070/IAMNC3070S01',
    meta: {
      title: '程式功能稽核與權責審查作業',
      hideInMenu: true,
      permissionsInfo: ['Approve', 'Reject', 'Back']
    }
  },
  {
    path: 'IAMNC4010S01',
    name: 'IAMNC4010S01',
    component: 'IAMNC4010/IAMNC4010S01',
    meta: { title: '公告事項管理作業', permissionsInfo: ['Add', 'Query', 'Clear'] }
  },
  {
    path: 'IAMNC4010S02',
    name: 'IAMNC4010S02',
    component: 'IAMNC4010/IAMNC4010S02',
    meta: { title: '公告事項管理作業', hideInMenu: true, permissionsInfo: ['Add', 'Change', 'Back'] }
  },
  {
    path: 'IAMNC4010S03',
    name: 'IAMNC4010S03',
    component: 'IAMNC4010/IAMNC4010S03',
    meta: {
      title: '公告事項管理作業',
      hideInMenu: true,
      permissionsInfo: ['Add', 'Update', 'Delete', 'Clear', 'Copy', 'Back', 'Query']
    }
  },
  {
    path: 'IAMNC4020S01',
    name: 'IAMNC4020S01',
    component: 'IAMNC4020/IAMNC4020S01',
    meta: { title: '作業畫面使用規定說明設定', keepAlive: true, permissionsInfo: ['Add', 'Update', 'Delete', 'Query', 'Clear', 'Back'] }
  },
  {
    path: 'IAMNC4020S02',
    name: 'IAMNC4020S02',
    component: 'IAMNC4020/IAMNC4020S02',
    meta: { title: '作業畫面使用規定說明設定', hideInMenu: true, keepAlive: true, permissionsInfo: ['Back', 'Refresh'] }
  },
  {
    path: 'IAMNC4030S01',
    name: 'IAMNC4030S01',
    component: 'IAMNC4030/IAMNC4030S01',
    meta: { title: '使用者帳戶原則', permissionsInfo: ['Update', 'Clear', 'Refresh'] }
  },
  {
    path: 'IAMNC4040S01',
    name: 'IAMNC4040S01',
    component: 'IAMNC4040/IAMNC4040S01',
    meta: { title: 'LOG紀錄查詢作業', hideInMenu: true }
  },
  {
    path: 'IAMNC4040S02',
    name: 'IAMNC4040S02',
    component: 'IAMNC4040/IAMNC4040S02',
    meta: { title: 'LOG紀錄查詢作業（查詢）', hideInMenu: true }
  }
];

export default routes;
