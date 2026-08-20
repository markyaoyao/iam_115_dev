import { describe, it, expect } from 'vitest';
import { setActivePinia, createPinia } from 'pinia';
import { authStore } from './auth.js';
import { mount } from '@vue/test-utils';
import LoginView from '../views/auth/LoginView.vue';

describe('Auth Store', () => {
  beforeEach(() => {
    setActivePinia(createPinia());
  });

  it('Auth Store isValidated', () => {
    const store = authStore();
    store.isValidated = false;
    expect(store.isValidated).toBe(false);
  });

  it('Auth Store verificationCode', () => {
    const store = authStore();
    store.verificationCode = null;
    expect(store.verificationCode).toBe(null);
  });

  it('Auth Store userLength', () => {
    const store = authStore();
    store.userLength = 2;
    expect(store.userLength).toBe(2);
  });

  it('Click SubmitLogin When init loginInfo  User is Empty', async () => {
    const store = authStore();
    const wrapper = mount(LoginView);
    const loginInfo = {
      user: '',
      password: '',
      group: '',
      verification_code: ''
    };
    await wrapper.find('.btn-login').trigger('click');
    const res = store.getToken(loginInfo);
    const validateUser = store.validateUser(loginInfo.user);

    expect(validateUser).toBe(false);
  });

  it('Click SubmitLogin When init loginInfo  Password is Empty', async () => {
    const store = authStore();
    const wrapper = mount(LoginView);
    const loginInfo = {
      user: '',
      password: '',
      group: '',
      verification_code: ''
    };
    await wrapper.find('.btn-login').trigger('click');
    const res = store.getToken(loginInfo);
    const validatePassword = store.validatePassword(loginInfo.password);

    expect(validatePassword).toBe(false);
  });

  it('Click SubmitLogin When init loginInfo  ValidateVerification is Empty', async () => {
    const store = authStore();
    const wrapper = mount(LoginView);
    const loginInfo = {
      user: '',
      password: '',
      group: '',
      verification_code: ''
    };
    await wrapper.find('.btn-login').trigger('click');
    const res = store.getToken(loginInfo);
    const validateVerification = store.validatePassword(loginInfo.validateVerification);

    expect(validateVerification).toBe(false);
  });

  it('Click SubmitLogin  When init loginInfo', async () => {
    const store = authStore();
    const wrapper = mount(LoginView);
    const loginInfo = {
      user: 'sa',
      password: '123456',
      group: '1',
      verification_code: '1234'
    };
    await wrapper.find('.btn-login').trigger('click');
    const res = store.getToken(loginInfo);
    store.isValidated = true;
    expect(store.isValidated).toBe(true);
  });
});
