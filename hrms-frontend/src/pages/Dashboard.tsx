import { useEffect, useState } from 'react';
import { Users, UserPlus, DollarSign, Package } from 'lucide-react';
import { employeeService, candidateService, equipmentService } from '../services/api';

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
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const [empStats, candStats, eqStats] = await Promise.all([
        employeeService.getStats(),
        candidateService.getStats(),
        equipmentService.getStats(),
      ]);
      
      setStats({
        employees: empStats.data,
        candidates: candStats.data,
        equipment: eqStats.data,
      });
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

      <div className="mt-8 grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Quick Stats</h3>
          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <span className="text-gray-600">Active Employees</span>
              <span className="font-semibold text-gray-900">{stats.employees.active}</span>
            </div>
            <div className="flex justify-between items-center">
              <span className="text-gray-600">On Leave</span>
              <span className="font-semibold text-gray-900">{stats.employees.onLeave}</span>
            </div>
            <div className="flex justify-between items-center">
              <span className="text-gray-600">New Applications</span>
              <span className="font-semibold text-gray-900">{stats.candidates.applied}</span>
            </div>
            <div className="flex justify-between items-center">
              <span className="text-gray-600">Assigned Equipment</span>
              <span className="font-semibold text-gray-900">{stats.equipment.assigned}</span>
            </div>
          </div>
        </div>

        <div className="bg-white rounded-lg shadow-sm p-6 border border-gray-200">
          <h3 className="text-lg font-semibold text-gray-900 mb-4">Recent Activity</h3>
          <div className="space-y-3">
            <div className="text-sm text-gray-600">
              <p className="font-medium text-gray-900">System ready</p>
              <p className="text-xs text-gray-500">All modules operational</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;
