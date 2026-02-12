import { useState, useEffect } from 'react';
import { GitBranch, Users, Crown, User } from 'lucide-react';
import { departmentService } from '../services/api';
import { OrgChartNode } from '../types';

function OrgNode({ node, depth = 0 }: { node: OrgChartNode; depth?: number }) {
  const [expanded, setExpanded] = useState(depth < 2);
  
  const typeStyles = {
    department: { bg: 'bg-indigo-50 border-indigo-300', icon: <Users className="w-5 h-5 text-indigo-600" />, badge: 'bg-indigo-100 text-indigo-800' },
    manager: { bg: 'bg-amber-50 border-amber-300', icon: <Crown className="w-5 h-5 text-amber-600" />, badge: 'bg-amber-100 text-amber-800' },
    employee: { bg: 'bg-green-50 border-green-300', icon: <User className="w-5 h-5 text-green-600" />, badge: 'bg-green-100 text-green-800' },
  };

  const style = typeStyles[node.type] || typeStyles.employee;

  return (
    <div className="flex flex-col items-center">
      <div
        onClick={() => node.children.length > 0 && setExpanded(!expanded)}
        className={`relative border-2 rounded-xl px-6 py-4 ${style.bg} shadow-sm hover:shadow-md transition-all cursor-pointer min-w-[200px] text-center`}
      >
        <div className="flex items-center justify-center gap-2 mb-1">
          {style.icon}
          <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${style.badge}`}>
            {node.type}
          </span>
        </div>
        <h3 className="font-bold text-gray-900 text-sm">{node.name}</h3>
        <p className="text-xs text-gray-600 mt-0.5">{node.position}</p>
        {node.department && <p className="text-xs text-gray-500">{node.department}</p>}
        {node.children.length > 0 && (
          <div className="absolute -bottom-3 left-1/2 -translate-x-1/2 bg-white border border-gray-300 rounded-full w-6 h-6 flex items-center justify-center text-xs text-gray-500 shadow-sm">
            {expanded ? '−' : `+${node.children.length}`}
          </div>
        )}
      </div>

      {expanded && node.children.length > 0 && (
        <>
          <div className="w-px h-8 bg-gray-300" />
          <div className="relative flex gap-6">
            {node.children.length > 1 && (
              <div className="absolute top-0 left-[calc(50%/(${node.children.length}))] right-[calc(50%/(${node.children.length}))] h-px bg-gray-300" 
                   style={{ left: `calc(100% / ${node.children.length * 2})`, right: `calc(100% / ${node.children.length * 2})` }} />
            )}
            {node.children.map((child) => (
              <div key={`${child.type}-${child.id}`} className="flex flex-col items-center">
                <div className="w-px h-4 bg-gray-300" />
                <OrgNode node={child} depth={depth + 1} />
              </div>
            ))}
          </div>
        </>
      )}
    </div>
  );
}

export default function OrgChart() {
  const [orgData, setOrgData] = useState<OrgChartNode[]>([]);
  const [loading, setLoading] = useState(true);
  const [view, setView] = useState<'tree' | 'grid'>('tree');

  useEffect(() => {
    loadOrgChart();
  }, []);

  const loadOrgChart = async () => {
    try {
      const response = await departmentService.getOrgChart();
      setOrgData(response.data);
    } catch (error) {
      console.error('Failed to load org chart:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-96">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-indigo-600"></div>
      </div>
    );
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Organization Chart</h1>
          <p className="text-gray-500 mt-1">Visual hierarchy of departments and employees</p>
        </div>
        <div className="flex gap-2">
          <button
            onClick={() => setView('tree')}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
              view === 'tree' ? 'bg-indigo-600 text-white' : 'bg-white text-gray-700 border border-gray-300 hover:bg-gray-50'
            }`}
          >
            <GitBranch className="w-4 h-4 inline mr-2" />Tree View
          </button>
          <button
            onClick={() => setView('grid')}
            className={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
              view === 'grid' ? 'bg-indigo-600 text-white' : 'bg-white text-gray-700 border border-gray-300 hover:bg-gray-50'
            }`}
          >
            <Users className="w-4 h-4 inline mr-2" />Card View
          </button>
        </div>
      </div>

      {view === 'tree' ? (
        <div className="bg-white rounded-lg shadow-sm border border-gray-200 p-8 overflow-x-auto">
          <div className="flex flex-col items-center gap-6 min-w-max">
            {/* Company Root */}
            <div className="bg-gradient-to-r from-indigo-600 to-purple-600 text-white rounded-xl px-8 py-4 shadow-lg text-center">
              <h2 className="text-lg font-bold">HR Management System</h2>
              <p className="text-indigo-200 text-sm">{orgData.length} Departments</p>
            </div>
            <div className="w-px h-6 bg-gray-300" />
            <div className="flex gap-8 flex-wrap justify-center">
              {orgData.map((dept) => (
                <OrgNode key={dept.id} node={dept} depth={0} />
              ))}
            </div>
          </div>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {orgData.map((dept) => (
            <div key={dept.id} className="bg-white rounded-lg shadow-sm border border-gray-200 overflow-hidden">
              <div className="bg-gradient-to-r from-indigo-500 to-purple-500 px-6 py-4">
                <h3 className="text-lg font-bold text-white">{dept.name}</h3>
                <p className="text-indigo-200 text-sm">{dept.position}</p>
              </div>
              <div className="p-4">
                {dept.children.length === 0 ? (
                  <p className="text-gray-500 text-sm text-center py-4">No employees</p>
                ) : (
                  <div className="space-y-2">
                    {dept.children.map((member) => (
                      <div key={`${member.type}-${member.id}`} className="flex items-center gap-3 p-3 rounded-lg hover:bg-gray-50 transition-colors">
                        <div className={`w-10 h-10 rounded-full flex items-center justify-center ${
                          member.type === 'manager' ? 'bg-amber-100' : 'bg-green-100'
                        }`}>
                          {member.type === 'manager' ? (
                            <Crown className="w-5 h-5 text-amber-600" />
                          ) : (
                            <User className="w-5 h-5 text-green-600" />
                          )}
                        </div>
                        <div className="flex-1">
                          <p className="text-sm font-medium text-gray-900">{member.name}</p>
                          <p className="text-xs text-gray-500">{member.position}</p>
                        </div>
                        <span className={`text-xs px-2 py-0.5 rounded-full ${
                          member.type === 'manager' ? 'bg-amber-100 text-amber-800' : 'bg-green-100 text-green-800'
                        }`}>
                          {member.type}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
