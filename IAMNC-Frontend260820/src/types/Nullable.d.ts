export {};
declare global {
  type Nullable<T> = null | T;
  type NullableString = Nullable<string>;
}
