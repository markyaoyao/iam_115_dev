import { defineStore } from 'pinia';
export const usePageTagAndHtmlLangStore = defineStore('pageTagAndHtmlLang', () => {
  const changeTitleTag = title => {
    const titleTag = document.querySelector('title');
    if (titleTag != null) {
      titleTag.innerText = `醫療資訊系統` + `|${title}`;
    }
  };
  const getPageClass = () => {
    const pageClass = localStorage.getItem('pageClass')?.toString();
    if (pageClass !== undefined) {
      switch (pageClass) {
        case pageClass:
          document.querySelector('body')?.setAttribute('class', pageClass);
          break;
      }
    }
  };
  return {
    changeTitleTag,
    getPageClass
  };
});
