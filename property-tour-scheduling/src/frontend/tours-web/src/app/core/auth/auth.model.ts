export interface User {
  id: number;
  email: string;
  fullName: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: User;
}
