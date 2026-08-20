export {};
declare global {
  interface DetailPayload<T, U = null> {
    selectedDetailData: T | null;
    isFromListPage: boolean;
    lastQueryArgs: U | null;
  }
}
