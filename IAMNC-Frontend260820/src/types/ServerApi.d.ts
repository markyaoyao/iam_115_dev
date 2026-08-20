export {};
declare global {
  interface ServerApi<T> {
    result: boolean;
    data: T;
    message: string;
  }

  type ServerApiReturn = ServerApi<any>;

  type ServerApiFunction = (...args: any[]) => Promise<ServerApiReturn>;
}
