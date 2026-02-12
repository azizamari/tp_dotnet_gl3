import { useEffect, useState } from 'react';
import { Plus, Edit, Trash2, X, Search, UserCheck } from 'lucide-react';
import { Candidate, CandidateStatus } from '../types';
import { candidateService, departmentService } from '../services/api';
import Pagination from '../components/Pagination';

function Candidates() {
  const [candidates, setCandidates] = useState<Candidate[]>([]);
  const [departments, setDepartments] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [showConvertModal, setShowConvertModal] = useState(false);
  const [convertingCandidate, setConvertingCandidate] = useState<Candidate | null>(null);
  const [editingCandidate, setEditingCandidate] = useState<Candidate | null>(null);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [totalCount, setTotalCount] = useState(0);
  const [totalPages, setTotalPages] = useState(0);
  const [search, setSearch] = useState('');
  const [filterStatus, setFilterStatus] = useState<number | undefined>();
  const [convertData, setConvertData] = useState({
    departmentId: 0,
    hireDate: new Date().toISOString().split('T')[0],
    initialSalary: 50000,
    currency: 'USD',
  });
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    position: '',
    resume: '',
    status: CandidateStatus.Applied,
    notes: '',
    interviewScore: undefined as number | undefined,
    interviewDate: '',
  });

  useEffect(() => {
    departmentService.getAll().then(res => setDepartments(res.data));
  }, []);

  useEffect(() => {
    loadCandidates();
  }, [page, pageSize, filterStatus]);

  const loadCandidates = async () => {
    try {
      setLoading(true);
      const res = await candidateService.getAll({ page, pageSize, search: search || undefined, status: filterStatus });
      setCandidates(res.data.items);
      setTotalCount(res.data.totalCount);
      setTotalPages(res.data.totalPages);
    } catch (error) {
      console.error('Error loading candidates:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setPage(1);
    loadCandidates();
  };

  const openModal = (candidate?: Candidate) => {
    if (candidate) {
      setEditingCandidate(candidate);
      setFormData({
        firstName: candidate.firstName,
        lastName: candidate.lastName,
        email: candidate.email,
        phone: candidate.phone,
        position: candidate.position,
        resume: candidate.resume || '',
        status: candidate.status,
        notes: candidate.notes || '',
        interviewScore: candidate.interviewScore,
        interviewDate: candidate.interviewDate ? candidate.interviewDate.split('T')[0] : '',
      });
    } else {
      setEditingCandidate(null);
      setFormData({
        firstName: '',
        lastName: '',
        email: '',
        phone: '',
        position: '',
        resume: '',
        status: CandidateStatus.Applied,
        notes: '',
        interviewScore: undefined,
        interviewDate: '',
      });
    }
    setShowModal(true);
  };

  const closeModal = () => {
    setShowModal(false);
    setEditingCandidate(null);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const submitData = {
        ...formData,
        interviewDate: formData.interviewDate || null,
      };
      if (editingCandidate) {
        await candidateService.update(editingCandidate.id, submitData);
      } else {
        await candidateService.create(submitData);
      }
      closeModal();
      loadCandidates();
    } catch (error) {
      console.error('Error saving candidate:', error);
      alert('Error saving candidate. Please check all fields.');
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm('Are you sure you want to delete this candidate?')) {
      try {
        await candidateService.delete(id);
        loadCandidates();
      } catch (error) {
        console.error('Error deleting candidate:', error);
      }
    }
  };

  const getStatusBadge = (status: CandidateStatus) => {
    const colors = {
      [CandidateStatus.Applied]: 'bg-blue-100 text-blue-800',
      [CandidateStatus.Screening]: 'bg-purple-100 text-purple-800',
      [CandidateStatus.Interview]: 'bg-yellow-100 text-yellow-800',
      [CandidateStatus.Offered]: 'bg-green-100 text-green-800',
      [CandidateStatus.Hired]: 'bg-green-600 text-white',
      [CandidateStatus.Rejected]: 'bg-red-100 text-red-800',
    };
    const labels = ['Applied', 'Screening', 'Interview', 'Offered', 'Hired', 'Rejected'];
    return (
      <span className={`px-2 py-1 text-xs font-semibold rounded-full ${colors[status]}`}>
        {labels[status]}
      </span>
    );
  };

  if (loading) return <div className="text-center py-8">Loading...</div>;

  const openConvertModal = (candidate: Candidate) => {
    setConvertingCandidate(candidate);
    setConvertData({
      departmentId: departments[0]?.id || 0,
      hireDate: new Date().toISOString().split('T')[0],
      initialSalary: 50000,
      currency: 'USD',
    });
    setShowConvertModal(true);
  };

  const handleConvert = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!convertingCandidate) return;
    try {
      await candidateService.convert(convertingCandidate.id, {
        candidateId: convertingCandidate.id,
        ...convertData,
      });
      setShowConvertModal(false);
      setConvertingCandidate(null);
      loadCandidates();
      alert('Candidate successfully converted to employee!');
    } catch (error: any) {
      alert(error.response?.data || 'Error converting candidate');
    }
  };

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-3xl font-bold text-gray-900">Recruitment</h2>
        <button onClick={() => openModal()} className="bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700 flex items-center gap-2">
          <Plus className="w-4 h-4" />
          Add Candidate
        </button>
      </div>

      {/* Search & Filters */}
      <div className="bg-white rounded-lg shadow-sm border border-gray-200 p-4 mb-4">
        <div className="flex flex-wrap gap-3 items-end">
          <form onSubmit={handleSearch} className="flex-1 min-w-[200px]">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-gray-400" />
              <input type="text" value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Search by name, email, position..." className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
            </div>
          </form>
          <select value={filterStatus ?? ''} onChange={(e) => { setFilterStatus(e.target.value !== '' ? parseInt(e.target.value) : undefined); setPage(1); }} className="px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent">
            <option value="">All Statuses</option>
            <option value={CandidateStatus.Applied}>Applied</option>
            <option value={CandidateStatus.Screening}>Screening</option>
            <option value={CandidateStatus.Interview}>Interview</option>
            <option value={CandidateStatus.Offered}>Offered</option>
            <option value={CandidateStatus.Hired}>Hired</option>
            <option value={CandidateStatus.Rejected}>Rejected</option>
          </select>
          <button onClick={handleSearch} className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700">Search</button>
        </div>
      </div>

      <div className="bg-white rounded-lg shadow-sm border border-gray-200 overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Name</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Email</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Position</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Application Date</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Status</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">Actions</th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {candidates.map((candidate) => (
              <tr key={candidate.id} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap font-medium text-gray-900">
                  {candidate.firstName} {candidate.lastName}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{candidate.email}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">{candidate.position}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(candidate.applicationDate).toLocaleDateString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">{getStatusBadge(candidate.status)}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm">
                  {candidate.status === CandidateStatus.Hired && (
                    <button onClick={() => openConvertModal(candidate)} className="text-green-600 hover:text-green-900 mr-3" title="Convert to Employee">
                      <UserCheck className="w-4 h-4" />
                    </button>
                  )}
                  <button onClick={() => openModal(candidate)} className="text-indigo-600 hover:text-indigo-900 mr-3">
                    <Edit className="w-4 h-4" />
                  </button>
                  <button onClick={() => handleDelete(candidate.id)} className="text-red-600 hover:text-red-900">
                    <Trash2 className="w-4 h-4" />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {totalPages > 1 && (
          <Pagination page={page} totalPages={totalPages} totalCount={totalCount} pageSize={pageSize} onPageChange={setPage} onPageSizeChange={(s) => { setPageSize(s); setPage(1); }} />
        )}
      </div>

      {/* CRUD Modal */}
      {showModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full max-h-[90vh] overflow-y-auto">
            <div className="flex justify-between items-center p-6 border-b">
              <h3 className="text-xl font-bold">
                {editingCandidate ? 'Edit Candidate' : 'Add New Candidate'}
              </h3>
              <button onClick={closeModal} className="text-gray-400 hover:text-gray-600">
                <X className="w-6 h-6" />
              </button>
            </div>
            
            <form onSubmit={handleSubmit} className="p-6">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">First Name *</label>
                  <input type="text" required value={formData.firstName} onChange={(e) => setFormData({ ...formData, firstName: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Last Name *</label>
                  <input type="text" required value={formData.lastName} onChange={(e) => setFormData({ ...formData, lastName: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Email *</label>
                  <input type="email" required value={formData.email} onChange={(e) => setFormData({ ...formData, email: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Phone *</label>
                  <input type="tel" required value={formData.phone} onChange={(e) => setFormData({ ...formData, phone: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div className="col-span-2">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Position *</label>
                  <input type="text" required value={formData.position} onChange={(e) => setFormData({ ...formData, position: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Status *</label>
                  <select required value={formData.status} onChange={(e) => setFormData({ ...formData, status: parseInt(e.target.value) })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent">
                    <option value={CandidateStatus.Applied}>Applied</option>
                    <option value={CandidateStatus.Screening}>Screening</option>
                    <option value={CandidateStatus.Interview}>Interview</option>
                    <option value={CandidateStatus.Offered}>Offered</option>
                    <option value={CandidateStatus.Hired}>Hired</option>
                    <option value={CandidateStatus.Rejected}>Rejected</option>
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Interview Score</label>
                  <input type="number" min="0" max="100" value={formData.interviewScore || ''} onChange={(e) => setFormData({ ...formData, interviewScore: e.target.value ? parseInt(e.target.value) : undefined })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div className="col-span-2">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Interview Date</label>
                  <input type="date" value={formData.interviewDate} onChange={(e) => setFormData({ ...formData, interviewDate: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div className="col-span-2">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Resume URL</label>
                  <input type="text" value={formData.resume} onChange={(e) => setFormData({ ...formData, resume: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div className="col-span-2">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Notes</label>
                  <textarea rows={3} value={formData.notes} onChange={(e) => setFormData({ ...formData, notes: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
              </div>
              <div className="flex justify-end gap-3 mt-6">
                <button type="button" onClick={closeModal} className="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Cancel</button>
                <button type="submit" className="px-4 py-2 bg-indigo-600 text-white rounded-lg hover:bg-indigo-700">{editingCandidate ? 'Update' : 'Create'}</button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Convert to Employee Modal */}
      {showConvertModal && convertingCandidate && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-lg shadow-xl max-w-lg w-full">
            <div className="flex justify-between items-center p-6 border-b">
              <h3 className="text-xl font-bold text-green-700">Convert to Employee</h3>
              <button onClick={() => setShowConvertModal(false)} className="text-gray-400 hover:text-gray-600">
                <X className="w-6 h-6" />
              </button>
            </div>
            <div className="p-6">
              <div className="bg-green-50 border border-green-200 rounded-lg p-3 mb-4">
                <p className="text-sm text-green-800">Converting <strong>{convertingCandidate.firstName} {convertingCandidate.lastName}</strong> ({convertingCandidate.position}) to a full employee.</p>
              </div>
              <form onSubmit={handleConvert} className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Department *</label>
                  <select required value={convertData.departmentId} onChange={(e) => setConvertData({ ...convertData, departmentId: parseInt(e.target.value) })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent">
                    <option value="">Select Department</option>
                    {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
                  </select>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">Hire Date *</label>
                  <input type="date" required value={convertData.hireDate} onChange={(e) => setConvertData({ ...convertData, hireDate: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                </div>
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Initial Salary *</label>
                    <input type="number" step="0.01" required value={convertData.initialSalary} onChange={(e) => setConvertData({ ...convertData, initialSalary: parseFloat(e.target.value) })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent" />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-1">Currency *</label>
                    <select required value={convertData.currency} onChange={(e) => setConvertData({ ...convertData, currency: e.target.value })} className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent">
                      <option value="USD">USD</option>
                      <option value="EUR">EUR</option>
                      <option value="GBP">GBP</option>
                      <option value="MAD">MAD</option>
                    </select>
                  </div>
                </div>
                <div className="flex justify-end gap-3 mt-6">
                  <button type="button" onClick={() => setShowConvertModal(false)} className="px-4 py-2 border border-gray-300 rounded-lg hover:bg-gray-50">Cancel</button>
                  <button type="submit" className="px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 flex items-center gap-2">
                    <UserCheck className="w-4 h-4" /> Convert
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default Candidates;
