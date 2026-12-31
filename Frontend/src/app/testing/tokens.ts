import { UserToken } from '../models/user';

/** A token with the given claims. The signature is fake because only the API checks it. */
export function createTokens(
  role: string,
  employeeId?: string,
  refreshToken = 'refresh-1',
): UserToken {
  const claims = { email: 'user@example.com', role, employee_id: employeeId };
  return {
    Token: `header.${btoa(JSON.stringify(claims))}.${refreshToken}`,
    RefreshToken: refreshToken,
    ExpiryDate: '2026-03-01T10:00:00Z',
  };
}

export function storeTokens(tokens: UserToken): void {
  sessionStorage.setItem('payroll-tokens', JSON.stringify(tokens));
}
