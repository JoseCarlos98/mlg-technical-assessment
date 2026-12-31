export interface Store {
  id: number;
  branchName: string;
  address: string;
}

export interface StoreRequest {
  branchName: string;
  address: string;
}