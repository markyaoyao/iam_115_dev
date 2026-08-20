import type { ComponentProps } from '@/types/ComponentProps';
import SystemCreatePanel from '@/components/common/Panel/SystemCreatePanel.vue';

export type PropsSystemInfo = ComponentProps<typeof SystemCreatePanel>;

export type RowId = string;

export interface ApiInitDataResponse {
  leaveKindList: OptionItem[];
  ouIdList: OptionItem[];
}

export interface GetDetailParams {
  UserId: string;
  LeaveDate: string;
  LeaveKind: string;
}

export interface LeaveDetail {
  row_Id: NullableString;
  userId: NullableString;
  userName: NullableString;
  leaveKind: Nullable<'1' | '2'>;
  leaveDate: NullableString;
  ouId: NullableString;
  ouName: NullableString;
  procMark: Nullable<'Y' | 'N'>;
  createDate: NullableString;
  createUserId: NullableString;
  createUserName: NullableString;
  txtDate: NullableString;
  txtUserId: NullableString;
  txtUserName: NullableString;
  procUserId: NullableString;
  procDate: NullableString;
}

export interface SearchParams {
  UserId?: string;
  LEAVE_KIND?: string;
  OU_ID?: string;
}

export interface QueryModalForm {
  userId: string;
  leaveKind: string;
  ouId: string;
}

export type SearchPaginationParams = PaginationParams<SearchParams>;

export interface SearchResponse {
  totalCount: number;
  pageIndex: number;
  items: LeaveDetail[];
}

export interface CreateParams {
  userId: string;
  leaveKind: string;
  leaveDate: string;
  ouId: string;
}

export type CreateResponse = LeaveDetail;

export type UpdateParams = CreateParams;

export type UpdateResponse = LeaveDetail;

export interface UserOption {
  // systemId: NullableString;
  userId: NullableString;
  userName: NullableString;
  // branchCode: NullableString;
  ouId: NullableString;
  ouName: NullableString;
  // orgLevelId: NullableString;
}

type GetUsersParams = { OuId: string };

export type GetUsersFunction = (params: GetUsersParams) => Promise<UserOption[] | null>;

export type HandleQuerySelectionFunction = (
  selectedData: DetailPayload<LeaveDetail>['selectedDetailData']
) => void;

export interface ControlDisabled {
  cmdQry: boolean;
  cmdCls: boolean;
  cmdSearchUser: boolean;
  cmdIns: boolean;
  cmdUpdate: boolean;
  cmdDel: boolean;
}
