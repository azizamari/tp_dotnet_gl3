import axios from 'axios';
import { Employee, Department, Candidate, Salary, Equipment, LoginRequest, RegisterRequest, AuthResponse, PaginatedResponse, AuditLog, UserInfo, OrgChartNode } from '../types';

const API_BASE_URL = 'http://localhost:5091/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests if available
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Handle 401 responses
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Employees
export const employeeService = {
  getAll: (params?: { page?: number; pageSize?: number; search?: string; departmentId?: number; status?: number; sortBy?: string; sortDesc?: boolean }) =>
    api.get<PaginatedResponse<Employee>>('/employees', { params }),
  getById: (id: number) => api.get<Employee>(`/employees/${id}`),
  create: (data: Partial<Employee>) => api.post<Employee>('/employees', data),
  update: (id: number, data: Partial<Employee>) => api.put(`/employees/${id}`, data),
  delete: (id: number) => api.delete(`/employees/${id}`),
  getStats: () => api.get('/employees/stats'),
};

// Departments
export const departmentService = {
  getAll: () => api.get<Department[]>('/departments'),
  getById: (id: number) => api.get<Department>(`/departments/${id}`),
  create: (data: Partial<Department>) => api.post<Department>('/departments', data),
  update: (id: number, data: Partial<Department>) => api.put(`/departments/${id}`, data),
  delete: (id: number) => api.delete(`/departments/${id}`),
  getOrgChart: () => api.get<OrgChartNode[]>('/departments/orgchart'),
};

// Candidates
export const candidateService = {
  getAll: (params?: { page?: number; pageSize?: number; search?: string; status?: number; sortBy?: string; sortDesc?: boolean }) =>
    api.get<PaginatedResponse<Candidate>>('/candidates', { params }),
  getById: (id: number) => api.get<Candidate>(`/candidates/${id}`),
  create: (data: Partial<Candidate>) => api.post<Candidate>('/candidates', data),
  update: (id: number, data: Partial<Candidate>) => api.put(`/candidates/${id}`, data),
  delete: (id: number) => api.delete(`/candidates/${id}`),
  getStats: () => api.get('/candidates/stats'),
  convert: (id: number, data: { candidateId: number; departmentId: number; hireDate: string; initialSalary: number; currency: string }) =>
    api.post<Employee>(`/candidates/${id}/convert`, data),
};

// Salaries
export const salaryService = {
  getAll: (params?: { page?: number; pageSize?: number; search?: string; sortBy?: string; sortDesc?: boolean }) =>
    api.get<PaginatedResponse<Salary>>('/salaries', { params }),
  getByEmployee: (employeeId: number) => api.get<Salary[]>(`/salaries/employee/${employeeId}`),
  create: (data: Partial<Salary>) => api.post<Salary>('/salaries', data),
  update: (id: number, data: Partial<Salary>) => api.put(`/salaries/${id}`, data),
  delete: (id: number) => api.delete(`/salaries/${id}`),
};

// Equipment
export const equipmentService = {
  getAll: (params?: { page?: number; pageSize?: number; search?: string; status?: number; sortBy?: string; sortDesc?: boolean }) =>
    api.get<PaginatedResponse<Equipment>>('/equipments', { params }),
  getById: (id: number) => api.get<Equipment>(`/equipments/${id}`),
  create: (data: any) => api.post<Equipment>('/equipments', data),
  update: (id: number, data: any) => api.put(`/equipments/${id}`, data),
  assign: (id: number, employeeId: number) => api.post(`/equipments/${id}/assign`, { employeeId, assignedDate: new Date().toISOString() }),
  return: (id: number) => api.post(`/equipments/${id}/return`),
  delete: (id: number) => api.delete(`/equipments/${id}`),
  getStats: () => api.get('/equipments/stats'),
};

// Audit Logs
export const auditLogService = {
  getAll: (params?: { page?: number; pageSize?: number; entityType?: string; action?: string; search?: string }) =>
    api.get<PaginatedResponse<AuditLog>>('/auditlogs', { params }),
  getByEntity: (entityType: string, entityId: number) =>
    api.get<AuditLog[]>(`/auditlogs/entity/${entityType}/${entityId}`),
};

// Admin
export const adminService = {
  getUsers: () => api.get<UserInfo[]>('/admin/users'),
  updateUserRole: (id: number, role: string) => {
    // Convert role string to enum value: "User" = 0, "Admin" = 1
    const roleValue = role === 'Admin' ? 1 : 0;
    return api.put(`/admin/users/${id}/role`, { role: roleValue });
  },
  deleteUser: (id: number) => api.delete(`/admin/users/${id}`),
  getDashboardStats: () => api.get('/admin/dashboard'),
};

// Authentication
export const authService = {
  login: (data: LoginRequest) => api.post<AuthResponse>('/auth/login', data),
  register: (data: RegisterRequest) => api.post<AuthResponse>('/auth/register', data),
};

export default api;
