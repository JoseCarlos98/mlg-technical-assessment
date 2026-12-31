import { Customer } from "../../pages/customers/interfaces/customer.interface";

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  user: Customer;
}