import { useEffect, useState } from 'react';
import { Users, UserPlus, DollarSign, Package } from 'lucide-react';
import { PieChart, Pie, Cell, BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer } from 'recharts';
import { employeeService, candidateService, equipmentService, departmentService } from '../services/api';

interface Stats {
  employees: { total: number; active: number; onLeave: number };
  candidates: { total: number; applied: number; interview: number; hired: number };
  equipment: { total: number; available: number; assigned: number };
}

function Dashboard() {
  const [stats, setStats] = useState<Stats>({
    employees: { total: 0, active: 0, onLeave: 0 },
    candidates: { total: 0, applied: 0, interview: 0, hired: 0 },
    equipment: { total: 0, available: 0, assigned: 0 },
  });
  const [departments, setDepartments] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const [empStats, candStats, eqStats, depts] = await Promise.all([
        employeeService.getStats(),
        candidateService.getStats(),
        equipmentService.getStats(),
        departmentService.getAll(),
      ]);
      
      setStats({
        employees: empStats.data,
        candidates: candStats.data,
        equipment: eqStats.data,
      });
      setDepartments(depts.data);
    } catch (error) {
      console.error('Error loading stats:', error);
    } finally {
      setLoading(false);
    }
  };

  const cards = [
    {
      title: 'Total Employees',
      value: stats.employees.total,
      subtitle: `${stats.employees.active} active`,
      icon: Users,
      color: 'bg-blue-500',
    },
    {
      title: 'Candidates',
      value: stats.candidates.total,
      subtitle: `${stats.candidates.interview} in interview`,
      icon: UserPlus,
      color: 'bg-green-500',
    },
    {
      title: 'Equipment',
      value: stats.equipment.total,
      subtitle: `${stats.equipment.available} available`,
      icon: Package,
      color: 'bg-purple-500',
    },
    {
      title: 'Active Salaries',
      value: stats.employees.active,
      subtitle: 'Current month',
      icon: DollarSign,
      color: 'bg-yellow-500',
    },
  ];

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-gray-500">Loading...</div>
      </div>
    );
  }

  return (
    <div>
      <h2 className="text-3xl font-bold text-gray-900 mb-8">Dashboard</h2>
      
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        {cards.map((card) => {
          const Icon = card.icon;
          return (
            <div key={card.title} className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
              <div className="flex items-center justify-between">
                <div>
                  <p className="text-sm font-medium text-gray-600">{card.title}</p>
                  <p className="text-3xl font-bold text-gray-900 mt-2">{card.value}</p>
                  <p className="text-sm text-gray-500 mt-1">{card.subtitle}</p>
                </div>
                <div className={`${card.color} p-3 rounded-lg`}>
                  <Icon className="w-6 h-6 text-white" />
                </div>
              </div>
            </div>
          );
        })}
      </div>

      {/* Charts Section */}
      <div className="mt-8 grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Employee Status Pie Chart */}
        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Employee Status Distribution</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={[
                  { name: 'Active', value: stats.employees.active },
                  { name: 'On Leave', value: stats.employees.onLeave },
                ]}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={({ name, percent }) => `${name}: ${((percent || 0) * 100).toFixed(0)}%`}
                outerRadius={80}
                fill="#8884d8"
                dataKey="value"
              >
                <Cell fill="#10b981" />
                <Cell fill="#f59e0b" />
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>

        {/* Recruitment Funnel Bar Chart */}
        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Recruitment Pipeline</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart
              data={[
                { stage: 'Applied', count: stats.candidates.applied },
                { stage: 'Interview', count: stats.candidates.interview },
                { stage: 'Hired', count: stats.candidates.hired },
              ]}
            >
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="stage" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Bar dataKey="count" fill="#6366f1" name="Candidates" />
            </BarChart>
          </ResponsiveContainer>
        </div>

        {/* Department Distribution */}
        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Employees by Department</h3>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={departments.slice(0, 5)}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="name" />
              <YAxis />
              <Tooltip />
              <Legend />
              <Bar dataKey="employeeCount" fill="#8b5cf6" name="Employees" />
            </BarChart>
          </ResponsiveContainer>
        </div>

        {/* Equipment Status Pie Chart */}
        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Equipment Status</h3>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={[
                  { name: 'Available', value: stats.equipment.available },
                  { name: 'Assigned', value: stats.equipment.assigned },
                ]}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={({ name, percent }) => `${name}: ${((percent || 0) * 100).toFixed(0)}%`}
                outerRadius={80}
                fill="#8884d8"
                dataKey="value"
              >
                <Cell fill="#10b981" />
                <Cell fill="#3b82f6" />
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;
