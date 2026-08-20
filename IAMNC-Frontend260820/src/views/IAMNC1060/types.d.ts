export type AgentTypeOptionItem = OptionItem & {
  rowId?: string;
};

export type SelectedAgentTypes = AgentTypeOptionItem;

export interface InitData {
  functionIdList: AgentTypeOptionItem[];
  ouIdList: OptionItem[];
}

export interface UserOption {
  branchCode: NullableString;
  ouId: NullableString;
  ouName: NullableString;
  userId: NullableString;
  userName: NullableString;
}

export interface GetUsersResponse {
  entity: UserOption[];
  totalCount: number;
}

interface FunIdItem {
  row_Id?: string;
  funId: string;
  funName: NullableString;
}

export interface CreateDelegateParams {
  funId: FunIdItem[]; // 業務類別
  reviewUserId: NullableString; // 審查人員ID(申請人)
  reviewUserName: NullableString; // 審查人員(申請人)
  agentUserId: NullableString; // 代理人ID
  agentUserName: NullableString; //代理人
  validSDate: NullableString; // 代理日期起日(轉成民國年月日)
  validEDate: NullableString; // 代理日期迄日(轉成民國年月日)
}

export interface CreateDelegateResponse {
  row_Id: string;
  funIds: Required<FunIdItem>[];
}

export type UpdateDelegateParams = CreateDelegateParams & { row_Id: string };

export interface ButtonLoadingState {
  loadingState: any;
  executeWithLoading: any;
}

export interface DelegateSearchItem {
  row_Id: string;
  funId: Required<FunIdItem>[];
  reviewUserId: string;
  reviewUserName: string;
  agentUserId: string;
  agentUserName: string;
  validSDate: string;
  validEDate: string;
  ouId: string;
  ouName: string;
  createDate: string;
  createUserId: string;
  createUserName: string;
  txtDate: string;
  txtUserId: string;
  txtUserName: string;
}

export type DelegateDetail = DelegateSearchItem;
