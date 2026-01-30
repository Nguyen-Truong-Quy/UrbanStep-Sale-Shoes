import useAccounts from "../hooks/useAccounts"; // ✅ Import default (không có ngoặc nhọn)
import React from "react";

export default function AccountsPage() {
  const { accounts, loading, error } = useAccounts();

  if (loading) return <div className="p-10 text-center">Đang tải danh sách tài khoản...</div>;
  
  if (error) return <div className="p-10 text-center text-red-500">Lỗi: {error}</div>;

  return (
    <div className="p-6">
      <h2 className="mb-4 text-2xl font-bold text-slate-800">Quản lý Tài khoản</h2>
      
      <div className="overflow-hidden bg-white border shadow-sm rounded-xl border-slate-200">
        <table className="w-full text-sm text-left text-slate-600">
          <thead className="font-semibold tracking-wider uppercase border-b bg-slate-50 border-slate-200 text-slate-900">
            <tr>
              <th className="px-6 py-4">ID</th>
              <th className="px-6 py-4">Username</th>
              <th className="px-6 py-4">Email</th>
              <th className="px-6 py-4">Role</th>
              <th className="px-6 py-4">Status</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {accounts.map((acc) => (
              <tr key={acc.id} className="transition-colors hover:bg-slate-50">
                <td className="px-6 py-4 font-medium text-slate-900">#{acc.id}</td>
                <td className="px-6 py-4">{acc.username}</td>
                <td className="px-6 py-4">{acc.email}</td>
                <td className="px-6 py-4">
                  <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium
                    ${acc.role === 'Admin' ? 'bg-purple-100 text-purple-800' : 
                      acc.role === 'Staff' ? 'bg-blue-100 text-blue-800' : 'bg-slate-100 text-slate-800'}`}>
                    {acc.role}
                  </span>
                </td>
                <td className="px-6 py-4">
                  <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium
                    ${acc.status === 'Active' ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-800'}`}>
                    {acc.status}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}