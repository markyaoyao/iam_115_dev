import type { ComponentProps } from '@/types/ComponentProps';
import SystemCreatePanel from '@/components/common/Panel/SystemCreatePanel.vue';

export type PropsSystemInfo = ComponentProps<typeof SystemCreatePanel>;

export type TypeId = string;

export interface AgentTypeItem {
  typeId: TypeId; // 業務代碼
  typeName: string; // 業務名稱
  typeCode: string; // 程式代號
  createDate: string;
  createUserId: string;
  createUserName: string;
  txtDate: string;
  txtUserId: string;
  txtUserName: string;
}

export interface AgentTypeDetailParams {
  TypeId: TypeId;
}

export interface AgentTypeSearchParams {
  typeId?: string;
  typeName?: string;
  PageIndex: number;
  PageSize: number;
}

export interface AgentTypeSearchResponse {
  totalCount: number;
  pageIndex: number;
  items: AgentTypeItem[];
}

export interface AgentTypeMutateParams {
  typeId: TypeId;
  typeName: string;
  typeCode: string;
}

export type AgentTypeDetail = Omit<AgentTypeItem, keyof AgentTypeMutateParams>;

export type AgentTypeCreateResponse = AgentTypeItem;

export type AgentTypeUpdateResponse = TypeId;
