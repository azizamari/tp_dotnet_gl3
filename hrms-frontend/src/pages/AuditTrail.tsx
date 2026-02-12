import { useState, useEffect } from 'react';
import { ClipboardList, Search, Filter, User, Plus, Pencil, Trash2, ArrowRight, UserCheck } from 'lucide-react';
import { auditLogService } from '../services/api';
import { AuditLog } from '../types';
import Pagination from '../components/Pagination';

const actionColors: Record<string, { bg: string; text: string; icon: any }> = {
  Created: { bg: 'bg-green-100', text: 'text-green-800', icon: Plus },
  Updated: { bg: 'bg-blue-100', text: 'text-blue-800', icon: Pencil },
  Deleted: { bg: 'bg-red-100', text: 'text-red-800', icon: Trash2 },
  Assigned: { bg: 'bg-purple-100', text: 'text-purple-800', icon: ArrowRight },
  Returned: { bg: 'bg-yellow-100', text: 'text-yellow-800', icon: ArrowRight },
  Converted: { bg: 'bg-indigo-100', text: 'text-indigo-800', icon: UserCheck },
};

const entityColors: Record<string, string> = {
  Employee: 'bg-blue-500',
  Candidate: 'bg-green-500',
  Department: 'bg-purple-500',
  Equipment: 'bg-orange-500',
  Salary: 'bg-yellow-500',
};

function formatDate(dateStr: string): string {
  const date = new Date(dateStr);
  const now = new Date();
  const diffMs = now.getTime() - date.getTime();
  const diffMins = Math.floor(diffMs / 60000);
  const diffHours = Math.floor(diffMs / 3600000);
  const diffDays = Math.floor(diffMs / 86400000);

  if (diffMins < 1) return 'Just now';
  if (diffMins < 60) return `${diffMins}m ago`;
  if (diffHours < 24) return `${diffHours}h ago`;
  if (diffDays < 7) return `${diffDays}d ago`;
  return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric', hour: '2-digit', minute: '2-digit' });
}

export default function AuditTrail() {
  const [logs, setLogs] = useState<AuditLog[]>([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState('');
  const [entityFilter, setEntityFilter] = useState('');
  const [actionFilter, setActionFilter] = useState('');

  useEffect(() => {
    loadLogs();
  }, [page, pageSize, entityFilter, actionFilter]);

  const loadLogs = async () => {
    try {
      setLoading(true);
      const response = await auditLogService.getAll({
        page,
        pageSize,
        entityType: entityFilter || undefined,
        action: actionFilter || undefined,
        search: search || undefined,
      });
      setLogs(response.data.items);
      setTotalCount(response.data.totalCount);
      setTotalPages(response.data.totalPages);
    } catch (error) {
      console.error('Failed to load audit logs:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    loadLogs();
  };

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">Activity Timeline</h1>
          <p className="text-gray-500 mt-1">Complete audit trail of all system actions</p>
        </div>
        <div className="flex items-center gap-2 text-sm text-gray-500">
          <ClipboardList className="w-5 h-5" />
          <span>{totalCount} total events</span>
        </div>
      </div>

      {/* Filters */}
      <div className="bg-white rounded-lg shadow-sm border border-gray-200 p-4 mb-6">
        <div className="flex flex-wrap gap-4 items-end">
          <form onSubmit={handleSearch} className="flex-1 min-w-[200px]">
            <label className="block text-sm font-medium text-gray-700 mb-1">Search</label>
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-400" />
              <input
                type="text"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search descriptions, users..."
                className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
              />
            </div>
          </form>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Entity</label>
            <select
              value={entityFilter}
              onChange={(e) => { setEntityFilter(e.target.value); setPage(1); }}
              className="px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
            >
              <option value="">All Entities</option>
              <option value="Employee">Employee</option>
              <option value="Candidate">Candidate</option>
              <option value="Department">Department</option>
              <option value="Equipment">Equipment</option>
              <option value="Salary">Salary</option>
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Action</label>
            <select
              value={actionFilter}
              onChange={(e) => { setActionFilter(e.target.value); setPage(1); }}
              className="px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
            >
              <option value="">All Actions</option>
              <option value="Created">Created</option>
              <option value="Updated">Updated</option>
              <option value="Deleted">Deleted</option>
              <option value="Assigned">Assigned</option>
              <option value="Returned">Returned</option>
              <option value="Converted">Converted</option>
            </select>
          </div>
          <button onClick={handleSearch} className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700 flex items-center gap-2">
            <Filter className="w-4 h-4" /> Apply
          </button>
        </div>
      </div>

      {/* Timeline */}
      <div className="bg-white rounded-lg shadow-sm border border-gray-200">
        {loading ? (
          <div className="flex items-center justify-center h-64">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-indigo-600"></div>
          </div>
        ) : logs.length === 0 ? (
          <div className="text-center py-16 text-gray-500">
            <ClipboardList className="w-16 h-16 mx-auto mb-4 text-gray-300" />
            <p className="text-lg font-medium">No activity yet</p>
            <p className="text-sm">Actions will appear here as you use the system</p>
          </div>
        ) : (
          <div className="relative">
            {/* Timeline line */}
            <div className="absolute left-8 top-0 bottom-0 w-px bg-gray-200" />

            {logs.map((log) => {
              const actionStyle = actionColors[log.action] || { bg: 'bg-gray-100', text: 'text-gray-800', icon: ClipboardList };
              const ActionIcon = actionStyle.icon;
              const entityColor = entityColors[log.entityType] || 'bg-gray-500';

              return (
                <div key={log.id} className="relative flex items-start gap-4 px-6 py-4 hover:bg-gray-50 transition-colors">
                  {/* Timeline dot */}
                  <div className={`relative z-10 w-4 h-4 rounded-full ${entityColor} ring-4 ring-white mt-1`} />

                  {/* Content */}
                  <div className="flex-1 min-w-0">
                    <div className="flex items-center gap-2 flex-wrap">
                      <span className={`inline-flex items-center gap-1 px-2 py-0.5 rounded-full text-xs font-medium ${actionStyle.bg} ${actionStyle.text}`}>
                        <ActionIcon className="w-3 h-3" />
                        {log.action}
                      </span>
                      <span className="text-xs px-2 py-0.5 bg-gray-100 text-gray-700 rounded-full font-medium">
                        {log.entityType} #{log.entityId}
                      </span>
                      <span className="text-xs text-gray-400">{formatDate(log.timestamp)}</span>
                    </div>
                    {log.description && (
                      <p className="text-sm text-gray-700 mt-1">{log.description}</p>
                    )}
                    {log.performedBy && (
                      <div className="flex items-center gap-1 mt-1.5">
                        <User className="w-3 h-3 text-gray-400" />
                        <span className="text-xs text-gray-500">by {log.performedBy}</span>
                      </div>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
        {totalPages > 1 && (
          <Pagination
            page={page}
            totalPages={totalPages}
            totalCount={totalCount}
            pageSize={pageSize}
            onPageChange={setPage}
            onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
          />
        )}
      </div>
    </div>
  );
}
