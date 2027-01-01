export interface CustomerRequest {
  firstName: string;
  lastName: string;
  address: string;
  email: string;
}

export interface Customer extends CustomerRequest {
  id: number;
   isAdmin: boolean;
}

export interface CustomerCreateRequest extends CustomerRequest {
  password: string;
}

