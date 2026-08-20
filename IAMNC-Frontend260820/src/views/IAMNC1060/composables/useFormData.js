/** @typedef {import('../types').SelectedAgentTypes} SelectedAgentTypes */

/**
 * @typedef {Object} FormData
 * @property {SelectedAgentTypes[]} selectedAgentTypes
 * @property {NullableString} reviewUserId
 * @property {NullableString} reviewUserName
 * @property {NullableString} agentUserId
 * @property {NullableString} agentUserName
 * @property {string} StartDate
 * @property {string} EndDate
 */

import { reactive } from 'vue';
import { useAuthStore } from '@/stores/auth';

export function useFormData() {
  const authStore = useAuthStore();
  const { userId, userName } = /** @type {AuthStoreUserInfo} */ (
    /** @type {unknown} */ (authStore.getUserInfo)
  );

  /** @type {FormData} */
  const defaultFormData = {
    selectedAgentTypes: [],
    reviewUserId: userId,
    reviewUserName: userName,
    agentUserId: null,
    agentUserName: null,
    StartDate: '',
    EndDate: ''
  };

  const formData = reactive(structuredClone(defaultFormData));

  const defaultValidationErrors = {
    user: false,
    agent: false,
    period: false,
    agentTypes: false
  };

  const validationErrors = reactive(structuredClone(defaultValidationErrors));

  function isAllValid() {
    return !Object.values(validationErrors).some(Boolean);
  }

  /** @type {(field: keyof typeof validationErrors) => void} */
  function validateField(field) {
    switch (field) {
      case 'user':
        validationErrors[field] =
          formData.reviewUserId == null ||
          formData.reviewUserId === '' ||
          formData.reviewUserName == null ||
          formData.reviewUserName === '';
        break;
      case 'agent':
        validationErrors[field] =
          formData.agentUserId == null ||
          formData.agentUserId === '' ||
          formData.agentUserName == null ||
          formData.agentUserName === '';
        break;
      case 'period':
        validationErrors[field] = formData.StartDate === '' || formData.EndDate === '';
        break;
      case 'agentTypes':
        validationErrors[field] = formData.selectedAgentTypes.length === 0;
    }
  }

  function validateForm() {
    Object.keys(validationErrors).forEach((field) => {
      const _field = /** @type {keyof typeof validationErrors} */ (field);
      validateField(_field);
    });
  }

  function resetData() {
    Object.assign(formData, defaultFormData);
  }

  function resetValidation() {
    Object.assign(validationErrors, defaultValidationErrors);
  }

  return {
    formData,
    validationErrors,
    isAllValid,
    validateField,
    validateForm,
    // setData,
    resetData,
    resetValidation
  };
}
