export enum EmploymentStatus {
  Active = 0,
  OnLeave = 1,
  Terminated = 2,
  Retired = 3
}

export enum CandidateStatus {
  Applied = 0,
  Screening = 1,
  Interview = 2,
  Offered = 3,
  Hired = 4,
  Rejected = 5
}

export enum EquipmentStatus {
  Available = 0,
  Assigned = 1,
  UnderMaintenance = 2,
  Retired = 3
}

export interface Employee {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  dateOfBirth: string;
  address: string;
  position: string;
  departmentId: number;
  departmentName?: string;
  hireDate: string;
  status: EmploymentStatus;
  profilePicture?: string;
  emergencyContact?: string;
  emergencyPhone?: string;
}

export interface Department {
  id: number;
  name: string;
  description: string;
  managerId?: number;
  managerName?: string;
  employeeCount: number;
}

export interface Candidate {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  position: string;
  resume?: string;
  status: CandidateStatus;
  applicationDate: string;
  notes?: string;
  interviewScore?: number;
  interviewDate?: string;
}

export interface Salary {
  id: number;
  employeeId: number;
  employeeName?: string;
  amount: number;
  currency: string;
  effectiveDate: string;
  endDate?: string;
  reason?: string;
  bonus?: number;
  benefits?: string;
}

export interface Equipment {
  id: number;
  name: string;
  type: string;
  serialNumber?: string;
  employeeId?: number;
  employeeName?: string;
  assignedDate?: string;
  returnDate?: string;
  status: EquipmentStatus;
  notes?: string;
  purchasePrice?: number;
  purchaseDate?: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  email: string;
  role: string;
}

export interface User {
  username: string;
  email: string;
  role: string;
}
