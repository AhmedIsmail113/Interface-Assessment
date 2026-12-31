export interface UserToken {
  Token: string;
  RefreshToken: string;
  ExpiryDate: string;
}

export interface CurrentUser {
  email: string;
  role: string;
  /** Null when the user is not linked to an employee. */
  employeeId: string | null;
}
