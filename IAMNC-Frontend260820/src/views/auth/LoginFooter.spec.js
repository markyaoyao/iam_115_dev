import { describe, it, expect } from 'vitest';
import { mount } from '@vue/test-utils';
import LoginFooter from './LoginFooter.vue';

describe('LoginFooter', async () => {
  it('頁尾,由登入頁傳入的sendCopyright', () => {
    const props = {
      sendCopyright: '版權所有 非經授權禁止轉載'
    };
    const wrapper = mount(LoginFooter, { props });
    expect(wrapper.html()).toContain('版權所有 非經授權禁止轉載');
  });

  it('登入頁尾,由登入頁傳入的footerLists', () => {
    const footerList = [
      { id: '001', subject: '隱私權政策', href: '' },
      { id: '002', subject: '資訊安全政策', href: '' },
      { id: '003', subject: '政府網站資料開放宣告', href: '' }
    ];
    const props = {
      sendFooterList: footerList
    };
    const wrapper = mount(LoginFooter, { props });
    expect(wrapper.html()).toContain(footerList);
  });
});
