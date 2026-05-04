import type { DashboardDto, LoginResponse, MaintenanceRequestDto, PropertyDto } from '../types';

// This reads frontend/propflow-vue/.env.
// The zip includes .env with: VITE_API_BASE_URL=https://localhost:62250
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:62250';
const TOKEN_KEY = 'propflow_token';

function getToken(): string | null {
  return localStorage.getItem(TOKEN_KEY);
}

function setToken(token: string): void {
  localStorage.setItem(TOKEN_KEY, token);
}

export function isAuthenticated(): boolean {
  return Boolean(getToken());
}

export function logout(): void {
  localStorage.removeItem(TOKEN_KEY);
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const headers = new Headers(options.headers);
  headers.set('Content-Type', 'application/json');

  const token = getToken();
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers
  });

  if (!response.ok) {
    let message = `Request failed with status ${response.status}`;
    try {
      const error = await response.json();
      message = error.message ?? message;
    } catch {
      // Response was not JSON. Keep default message.
    }
    throw new Error(message);
  }

  return response.json() as Promise<T>;
}

export async function login(email: string, password: string): Promise<LoginResponse> {
  const result = await request<LoginResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password })
  });

  setToken(result.accessToken);
  return result;
}

export function getDashboard(): Promise<DashboardDto> {
  return request<DashboardDto>('/api/properties/dashboard');
}

export function getProperties(): Promise<PropertyDto[]> {
  return request<PropertyDto[]>('/api/properties');
}

export function createProperty(input: {
  address: string;
  suburb: string;
  state: string;
  postCode: string;
  weeklyRent: number;
}): Promise<PropertyDto> {
  return request<PropertyDto>('/api/properties', {
    method: 'POST',
    body: JSON.stringify(input)
  });
}

export function getMaintenanceRequests(): Promise<MaintenanceRequestDto[]> {
  return request<MaintenanceRequestDto[]>('/api/maintenance-requests');
}

export function raiseMaintenanceRequest(propertyId: string, input: {
  summary: string;
  description: string;
  priority: string;
}): Promise<MaintenanceRequestDto> {
  return request<MaintenanceRequestDto>(`/api/properties/${propertyId}/maintenance`, {
    method: 'POST',
    body: JSON.stringify(input)
  });
}

export function assignMaintenanceRequest(requestId: string, tradesperson: string): Promise<MaintenanceRequestDto> {
  return request<MaintenanceRequestDto>(`/api/maintenance-requests/${requestId}/assign`, {
    method: 'POST',
    body: JSON.stringify({ tradesperson })
  });
}

export function resolveMaintenanceRequest(requestId: string): Promise<MaintenanceRequestDto> {
  return request<MaintenanceRequestDto>(`/api/maintenance-requests/${requestId}/resolve`, {
    method: 'POST'
  });
}
