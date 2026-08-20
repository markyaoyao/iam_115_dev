export {};
declare global {
  type PaginationParams<T> = T & {
    PageIndex: number;
    PageSize: number;
  };
}
