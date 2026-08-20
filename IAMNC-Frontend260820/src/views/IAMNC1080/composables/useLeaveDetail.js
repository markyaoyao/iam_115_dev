/** @typedef {import('../types').LeaveDetail} LeaveDetail */

import { reactive } from 'vue';

export function useLeaveDetail() {
  const defaultLeaveDetail = {
    createDate: '',
    createUserId: '',
    createUserName: '',
    txtDate: '',
    txtUserId: '',
    txtUserName: ''
  };

  const leaveDetail = reactive(structuredClone(defaultLeaveDetail));

  /** @type {(detailData: LeaveDetail) => void} */
  function setLeaveDetail(detailData) {
    leaveDetail.createDate = detailData?.createDate ?? '';
    leaveDetail.createUserId = detailData?.createUserId ?? '';
    leaveDetail.createUserName = detailData?.createUserName ?? '';
    leaveDetail.txtDate = detailData?.txtDate ?? '';
    leaveDetail.txtUserId = detailData?.txtUserId ?? '';
    leaveDetail.txtUserName = detailData?.txtUserName ?? '';
  }

  function resetDetailData() {
    Object.assign(leaveDetail, defaultLeaveDetail);
  }

  return {
    leaveDetail,
    setLeaveDetail,
    resetDetailData
  };
}
