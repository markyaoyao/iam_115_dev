import type { CheckboxOption, CheckboxValue } from 'bootstrap-vue-next';

export type YesNo = 'Y' | 'N';

export type SystemList = OptionItem[];

export interface RuleLwod {
  passMinLen: number;
  passNoSameIdName: YesNo;
  passNoSpecChar: YesNo;
  passMixCharNum: YesNo;
  passNoSameTimes: number;
  passNoDefault: YesNo;
  lwod: string;
}

export interface RuleAcct {
  apId: string;
  userIdMinLen: number;
  idDisableInDays: number;
  passChangeInDays: number;
  idUnlockInMins: number;
  idLockInContTimes: number;
}

export interface ApiInitData {
  systemList: SystemList;
  ruleLwod: RuleLwod;
  ruleAcct: RuleAcct;
}

export type RuleLwodParams = RuleLwod;

export type RuleAcctParams = Omit<RuleAcct, 'apId'> & {
  apIds: string[];
};

// 在前端以布林值處理
interface ClientBooleans {
  passNoSameIdName: boolean;
  passNoSpecChar: boolean;
  passMixCharNum: boolean;
  passNoDefault: boolean;
}

export type FormData = Omit<RuleLwodParams, keyof ClientBooleans> &
  Omit<ClientBooleans, 'passNoDefault'> & // passNoDefault 另外以 computed 處理
  RuleAcct;

export type StringValueOption = Omit<CheckboxOption, 'value'> & {
  value: string;
};
