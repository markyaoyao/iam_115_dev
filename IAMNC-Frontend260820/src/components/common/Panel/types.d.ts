import type { PropType } from 'vue';

export interface SystemInfo {
  createDate: string;
  createUserId: string;
  modifyDate: string;
  modifyUserId: string;
}

export type SystemInfoObject = PropType<SystemInfo>;

export type PropsSystemInfo = {
  systemInfo: SystemInfo;
};
