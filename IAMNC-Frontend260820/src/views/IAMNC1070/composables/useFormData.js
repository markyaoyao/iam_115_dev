import { reactive } from 'vue';

export function useFormData() {
  const defaultFormData = {
    typeId: '',
    typeName: '',
    typeCode: ''
  };

  const formData = reactive(structuredClone(defaultFormData));

  const defaultValidationErrors = {
    typeId: false,
    typeName: false,
    typeCode: false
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

  function resetFormData() {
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
    resetFormData,
    resetValidation
  };
}
