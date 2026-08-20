export {};
declare global {
  interface AuthStoreUserInfo {
    userId: NullableString;
    userName: NullableString;
    orgId: NullableString;
    orgName: NullableString;
    branchCode: NullableString;
  }
}
