export interface LoginResponse {
  accessToken: string;
  email: string;
  displayName: string;
}

export interface DashboardDto {
  totalProperties: number;
  occupiedProperties: number;
  openMaintenanceRequests: number;
  averageWeeklyRent: number;
}

export interface PropertyDto {
  id: string;
  address: string;
  suburb: string;
  state: string;
  postCode: string;
  weeklyRent: number;
  status: string;
  activeLeaseCount: number;
  openMaintenanceCount: number;
}

export interface MaintenanceRequestDto {
  id: string;
  propertyId: string;
  propertyAddress: string;
  summary: string;
  description: string;
  priority: string;
  status: string;
  assignedTo?: string | null;
  createdOnUtc: string;
  resolvedOnUtc?: string | null;
}
