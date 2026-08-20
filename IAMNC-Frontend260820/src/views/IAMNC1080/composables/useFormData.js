/** @typedef {import('../types').LeaveDetail} LeaveDetail */

/**
 * @typedef {Object} FormData
 * @property {string} userId
 * @property {string} leaveDate
 * @property {'1' | '2' | ''} leaveKind
 * @property {string} ouId
 */
/**
 * @typedef {Object} MetaData
 * @property {string} userName
 * @property {string | null} rowId
 * @property {'Y' | 'N' | null} procMark
 * @property {string | null} selectedUserOuId
 */

import { reactive } from 'vue';

export function useFormData() {
  /** @type {FormData} */
  const defaultFormData = {
    userId: '',
    leaveDate: '',
    leaveKind: '',
    ouId: ''
  };

  /** @type {MetaData} */
  const defaultMetaData = {
    userName: '',
    rowId: null,
    procMark: null,
    selectedUserOuId: null
  };

  const formData = reactive(structuredClone(defaultFormData));
  const metaData = reactive(structuredClone(defaultMetaData));

  const defaultValidationErrors = {
    userId: false,
    leaveDate: false,
    leaveKind: false,
    ouId: false
  };

  const validationErrors = reactive(structuredClone(defaultValidationErrors));

  function isAllValid() {
    return Object.values(formData).every(Boolean);
  }

  /** @type {(field: keyof typeof formData) => void} */
  function validateField(field) {
    validationErrors[field] = typeof formData[field] !== 'string' || formData[field].trim() === '';
  }

  function validateForm() {
    Object.keys(formData).forEach((field) => {
      const _field = /** @type {keyof typeof formData} */ (field);
      validateField(_field);
    });
  }

  /** @type {(data: LeaveDetail) => void} */
  function setData(data) {
    Object.keys(formData).forEach((_field) => {
      const field = /** @type {keyof typeof formData} */ (_field);
      if (field in data) {
        if (field === 'leaveKind') {
          formData.leaveKind = data.leaveKind ?? '';
        } else {
          formData[field] = data[field] ?? '';
        }
      }
    });

    metaData.userName = data.userName ?? '';
    metaData.rowId = data.row_Id;
    metaData.procMark = data.procMark;

    // selectedUserOuId 限定為使用者原本的單位，data.ouId 不一定是原本的單位
    // metaData.selectedUserOuId = data.ouId;
  }

  function resetData() {
    Object.assign(formData, defaultFormData);
    Object.assign(metaData, defaultMetaData);
  }

  function resetValidation() {
    Object.assign(validationErrors, defaultValidationErrors);
  }

  return {
    formData,
    metaData,
    validationErrors,
    isAllValid,
    validateField,
    validateForm,
    setData,
    resetData,
    resetValidation
  };
}
