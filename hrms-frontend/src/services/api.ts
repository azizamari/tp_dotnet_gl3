import axios from 'axios';
import { Employee, Department, Candidate, Salary, Equipment, LoginRequest, RegisterRequest, AuthResponse } from '../types';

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

// Employees
export const employeeService = {
  getAll: () => api.get<Employee[]>('/employees'),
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
};

// Candidates
export const candidateService = {
  getAll: () => api.get<Candidate[]>('/candidates'),
  getById: (id: number) => api.get<Candidate>(`/candidates/${id}`),
  create: (data: Partial<Candidate>) => api.post<Candidate>('/candidates', data),
  update: (id: number, data: Partial<Candidate>) => api.put(`/candidates/${id}`, data),
  delete: (id: number) => api.delete(`/candidates/${id}`),
  getStats: () => api.get('/candidates/stats'),
};

// Salaries
export const salaryService = {
  getAll: () => api.get<Salary[]>('/salaries'),
  getByEmployee: (employeeId: number) => api.get<Salary[]>(`/salaries/employee/${employeeId}`),
  create: (data: Partial<Salary>) => api.post<Salary>('/salaries', data),
  delete: (id: number) => api.delete(`/salaries/${id}`),
};

// Equipment
export const equipmentService = {
  getAll: () => api.get<Equipment[]>('/equipments'),
  getById: (id: number) => api.get<Equipment>(`/equipments/${id}`),
  create: (data: any) => api.post<Equipment>('/equipments', data),
  update: (id: number, data: any) => api.put(`/equipments/${id}`, data),
  assign: (id: number, employeeId: number) => api.post(`/equipments/${id}/assign`, { employeeId, assignedDate: new Date().toISOString() }),
  return: (id: number) => api.post(`/equipments/${id}/return`),
  delete: (id: number) => api.delete(`/equipments/${id}`),
  getStats: () => api.get('/equipments/stats'),
};

// Authentication
export const authService = {
  login: (data: LoginRequest) => api.post<AuthResponse>('/auth/login', data),
  register: (data: RegisterRequest) => api.post<AuthResponse>('/auth/register', data),
};

export default api;
