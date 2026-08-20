// 導入 authContext 以支援動態預設值
import { authContext } from '@/stores/auth';

export const fieldMap = {
  IAMNC1010S01: [
    {
      label: '系統代號',
      key: 'systemId',
      type: 'text'
    },
    {
      label: '系統名稱',
      key: 'systemName',
      type: 'text'
    }
  ],
  IAMNC1020S01: [
    {
      label: '系統',
      key: 'systemId',
      type: 'select',
      required: true
    },
    {
      label: '程式功能代號',
      key: 'functionId',
      type: 'text'
    },
    {
      label: '程式功能名稱',
      key: 'functionName',
      type: 'text'
    },
    {
      label: '父程式功能代號',
      key: 'parentFunctionId',
      type: 'text'
    },
    {
      label: '使用對象註記',
      key: 'targetUserMark',
      type: 'select',
      required: true
    },
    {
      label: '遠端呼叫註記',
      key: 'remoteCallMark',
      type: 'select'
    }
  ],
  IAMNC1030S01: [
    {
      label: '系統',
      key: 'apId',
      type: 'select',
      required: true
    },
    {
      label: '角色類型',
      key: 'roleType',
      type: 'select',
      required: true
    },
    {
      label: '角色代號',
      key: 'roleId',
      type: 'text'
    },
    {
      label: '角色名稱',
      key: 'roleName',
      type: 'text'
    }
  ],
  IAMNC1040S01: [
    {
      label: '業務組別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [], // 將在組件中動態填入
      defaultValue: () => authContext.loginBranchCode || '0' // 動態取得登入者分區別
    },
    {
      label: '組織代號',
      key: 'ouId',
      type: 'text',
      maxLength: 5,
      transform: true
    },
    {
      label: '組織名稱',
      key: 'ouName',
      type: 'text'
    }
  ],
  IAMNC1050S01: [
    {
      label: '使用者代號',
      key: 'userId',
      type: 'text'
    },
    {
      label: '使用者名稱',
      key: 'userName',
      type: 'text'
    },
    {
      label: '業務組別',
      key: 'branchCode',
      type: 'select',
      options: [],
      required: true,
      defaultValue: () => authContext.loginBranchCode || '0',
      disable: true
    },
    {
      label: '使用者隸屬組織單位',
      key: 'ouId',
      type: 'select',
      options: [],
      defaultValue: () => authContext.ouId,
      disable: true
    },
    {
      label: '使用者身分別',
      key: 'userKind',
      type: 'select',
      options: []
    },
    {
      label: '主管代碼',
      key: 'mgrId',
      type: 'text',
      required: true
    },
    {
      label: '帳號啟用註記',
      key: 'isAccountEnabled',
      type: 'select',
      options: [
        { value: '', label: '全部' },
        { value: 'enable', label: '啟用' },
        { value: 'disable', label: '停用' }
      ],
      required: true,
      defaultValue: ''
    },
    {
      label: '帳號有效期限',
      key: 'accountValidDate',
      type: 'date',
      required: true,
      defaultValue: () => {
        // 取得當前日期並轉換為 ROC（民國年）格式 YYY/MM/DD
        const today = new Date();
        const taiwanYear = today.getFullYear() - 1911;
        const month = String(today.getMonth() + 1).padStart(2, '0');
        const day = String(today.getDate()).padStart(2, '0');
        return `${String(taiwanYear).padStart(3, '0')}/${month}/${day}`;
      }
    }
  ],
  IAMNC1051S01: [
    {
      label: '使用者代號',
      key: 'userId',
      type: 'text'
    },
    {
      label: '使用者名稱',
      key: 'userName',
      type: 'text'
    },
    {
      label: '業務組別',
      key: 'branchCode',
      type: 'select',
      options: [],
      required: true,
      defaultValue: authContext.loginBranchCode || '0'
    },
    {
      label: '使用者隸屬組織單位',
      key: 'ouId',
      type: 'select',
      options: [],
      defaultValue: authContext.ouId || ''
    },
    {
      label: '使用者身分別',
      key: 'userKind',
      type: 'select',
      options: []
    },
    {
      label: '主管代碼',
      key: 'mgrId',
      type: 'text',
      required: true
    },
    {
      label: '帳號啟用註記',
      key: 'isAccountEnabled',
      type: 'select',
      options: [
        { value: '', label: '全部' },
        { value: 'enable', label: '啟用' },
        { value: 'disable', label: '停用' }
      ],
      required: true,
      defaultValue: ''
    },
    {
      label: '帳號有效期限',
      key: 'accountValidDate',
      type: 'date',
      required: true,
      defaultValue: () => {
        // 取得當前日期並轉換為 ROC（民國年）格式 YYY/MM/DD
        const today = new Date();
        const taiwanYear = today.getFullYear() - 1911;
        const month = String(today.getMonth() + 1).padStart(2, '0');
        const day = String(today.getDate()).padStart(2, '0');
        return `${String(taiwanYear).padStart(3, '0')}/${month}/${day}`;
      }
    }
  ],
  IAMNC1060S01: [
    {
      label: '代理人代號',
      key: 'agentUserId',
      type: 'text'
    },
    {
      label: '代理人名稱',
      key: 'agentUserName',
      type: 'text'
    },
    {
      label: '代理日期',
      key: 'date',
      type: 'date',
      //required: true,
      range: false,
      defaultValue: ''
    }
  ],
  IAMNC1061S01: [
    // {
    //   label: '程式ID',
    //   key: 'funId',
    //   type: 'select',
    //   options: []// 將在組件中動態填入
    // },
    {
      label: '被代理人代號',
      key: 'reviewUserId',
      type: 'text'
    },
    {
      label: '被代理人名稱',
      key: 'reviewUserName',
      type: 'text'
    },
    {
      label: '代理人代號',
      key: 'agentUserId',
      type: 'text'
    },
    {
      label: '代理人名稱',
      key: 'agentUserName',
      type: 'text'
    },
    {
      label: '代理日期',
      key: 'date',
      type: 'date',
      range: false,
      defaultValue: ''
    }
  ],
  IAMNC1070S01: [
    {
      label: '業務類別代號',
      key: 'typeId',
      type: 'text'
    },
    {
      label: '業務名稱',
      key: 'typeName',
      type: 'text'
    }
  ],
  IAMNC1080S01: [
    {
      label: '使用者代號',
      key: 'userId',
      type: 'text'
    },
    {
      label: '轉調/離職類別',
      key: 'leaveKind',
      type: 'text'
    },
    {
      label: '組織單位',
      key: 'ouId',
      type: 'text'
    }
  ],
  IAMNC2010S01: [
    {
      label: '分區別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [],
      required: true,
      defaultValue: () => authContext.loginBranchCode || '0' // 動態取得登入者分區別
    },
    { label: '申請單號', key: 'applyNo', type: 'text', required: false },
    {
      label: '申請類別',
      key: 'applyType',
      type: 'select',
      options: [
        { value: 'A', label: 'A-新增' },
        { value: 'D', label: 'D-異動' }
      ],
      required: false
    },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'applySDate',
      endKey: 'applyEDate',
      required: true
    },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC2020S01: [
    {
      label: '系統',
      key: 'systemId',
      type: 'select',
      options: [],
      defaultValue: 'MED3', // ✅ 預設為 MED3
      required: false
    },
    {
      label: '分區別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [{ value: '1', label: '1' }],
      defaultValue: () => authContext.loginBranchCode,
      required: true
    },
    {
      label: '申請類別',
      key: 'applyType',
      type: 'select',
      options: [
        { value: '', label: '' },
        { value: 'A', label: '新增權限' },
        { value: 'D', label: '移除權限' }
      ],
      defaultValue: '', // 預設為空（查詢全部）
      required: false
    },
    { label: '申請單號', key: 'applyNo', type: 'text', defaultValue: '', required: false },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'applySDate',
      endKey: 'applyEDate',
      defaultValue: { start: '', end: '' },
      required: true
    },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC2030S01: [
    {
      label: '業務組別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [{ value: 1, label: '1' }],
      defaultValue: () => authContext.loginBranchCode || 1, // 動態取得登入者分區別
      required: true
    },
    {
      label: '申請單號',
      key: 'applyNo',
      type: 'text',
      defaultValue: '',
      required: false
    },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'ApplySDay',
      endKey: 'ApplyEDay',
      defaultValue: { start: '', end: '' },
      required: true
    },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC2040S01: [
    {
      label: '分區別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [{ value: 1, label: '1' }],
      defaultValue: () => authContext.loginBranchCode || 1, // 動態取得登入者分區別
      required: true
    },
    {
      label: '申請單號',
      key: 'applyNo',
      type: 'text',
      defaultValue: '',
      required: false
    },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'ApplySDay',
      endKey: 'ApplyEDay',
      defaultValue: { start: '', end: '' },
      required: true
    },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC2050S01: [
    {
      label: '分區別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [{ value: 1, label: '1' }],
      defaultValue: () => authContext.loginBranchCode || 1, // 動態取得登入者分區別
      required: true
    },
    {
      label: '申請單號',
      key: 'applyNo',
      type: 'text',
      defaultValue: '',
      required: false
    },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'ApplySDay',
      endKey: 'ApplyEDay',
      defaultValue: { start: '', end: '' },
      required: true
    },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC2060S01: [
    {
      label: '分區別',
      key: 'branchCode',
      type: 'select',
      disable: true,
      options: [{ value: 1, label: '1' }],
      defaultValue: () => authContext.loginBranchCode || 1, // 動態取得登入者分區別
      required: true
    },
    {
      label: '申請單號',
      key: 'applyNo',
      type: 'text',
      defaultValue: '',
      required: false
    },
    {
      label: '申請日期',
      key: 'apply',
      type: 'date',
      range: true,
      startKey: 'ApplySDay',
      endKey: 'ApplyEDay',
      defaultValue: { start: '', end: '' },
      required: true
    },
    // {
    //   label: '申請日期',
    //   key: 'apply',
    //   type: 'date',
    //   range: false,
    //   defaultValue: '',
    //   required: true
    // },
    {
      label: '已核定選取',
      key: 'isApproved',
      type: 'checkbox',
      options: [{ value: true, label: '包含已核定資料' }],
      defaultValue: true,
      required: false
    }
  ],
  IAMNC4020S01: [
    {
      label: '系統代號',
      key: 'systemCode',
      type: 'select',
      disable: false,
      options: [{ value: 'IAM', label: '1' }],
      defaultValue: () => 'IAM',
      required: true
    },
    {
      label: '作業畫面代碼',
      key: 'procCode',
      type: 'select',
      disable: false,
      options: [{ value: '', label: '' }],
      defaultValue: () => '',
      required: true
    }
  ]
};
