import React, { useMemo, useState } from 'react';
import useRevenueStatistics from '../../../hooks/useRevenueStatistics';

const formatCurrency = (value) =>
  `${Number(value || 0).toLocaleString('vi-VN')}d`;

const formatDate = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('vi-VN');
};

const RevenueStatisticsPage = () => {
  const { data, loading, error, defaultRange, fetchRevenueStats } = useRevenueStatistics();
  const [from, setFrom] = useState(defaultRange.from);
  const [to, setTo] = useState(defaultRange.to);

  const maxRevenue = useMemo(() => {
    if (!data.series.length) return 0;
    return Math.max(...data.series.map((x) => x.revenue));
  }, [data.series]);

  const handleSubmit = async (event) => {
    event.preventDefault();
    await fetchRevenueStats({ from, to });
  };

  return (
    <div className="min-h-screen p-6 bg-slate-50">
      <div className="mb-6">
        <h2 className="text-2xl font-bold text-slate-800">Revenue Statistics</h2>
        <p className="text-sm text-slate-500">
          Doanh thu chỉ tính đơn giao thành công trong khoảng thời gian đã chọn.
        </p>
      </div>

      <form
        onSubmit={handleSubmit}
        className="grid grid-cols-1 gap-4 p-4 mb-6 border md:grid-cols-4 rounded-2xl bg-white/95 border-slate-100"
      >
        <div>
          <label className="block mb-1 text-xs font-semibold uppercase text-slate-500">From</label>
          <input
            type="date"
            value={from}
            onChange={(e) => setFrom(e.target.value)}
            className="w-full px-3 py-2 border rounded-lg border-slate-200 focus:outline-none focus:ring-2 focus:ring-blue-200"
          />
        </div>
        <div>
          <label className="block mb-1 text-xs font-semibold uppercase text-slate-500">To</label>
          <input
            type="date"
            value={to}
            onChange={(e) => setTo(e.target.value)}
            className="w-full px-3 py-2 border rounded-lg border-slate-200 focus:outline-none focus:ring-2 focus:ring-blue-200"
          />
        </div>
        <div className="md:col-span-2 flex items-end">
          <button
            type="submit"
            disabled={loading}
            className="w-full px-4 py-2 font-semibold text-white transition rounded-lg bg-slate-800 hover:bg-slate-700 disabled:opacity-60"
          >
            {loading ? 'Loading...' : 'Apply Filter'}
          </button>
        </div>
      </form>

      {error ? (
        <div className="p-4 mb-6 text-sm border rounded-lg bg-red-50 border-red-100 text-red-700">{error}</div>
      ) : null}

      <div className="grid grid-cols-1 gap-4 mb-6 md:grid-cols-3">
        <div className="p-5 bg-white border rounded-2xl border-slate-100">
          <p className="text-xs font-semibold uppercase text-slate-500">Total Revenue</p>
          <p className="mt-2 text-2xl font-bold text-emerald-600">
            {formatCurrency(data.summary.totalRevenue)}
          </p>
        </div>
        <div className="p-5 bg-white border rounded-2xl border-slate-100">
          <p className="text-xs font-semibold uppercase text-slate-500">Total Orders</p>
          <p className="mt-2 text-2xl font-bold text-slate-800">{data.summary.totalOrders}</p>
        </div>
        <div className="p-5 bg-white border rounded-2xl border-slate-100">
          <p className="text-xs font-semibold uppercase text-slate-500">Average Order Value</p>
          <p className="mt-2 text-2xl font-bold text-blue-600">
            {formatCurrency(data.summary.averageOrderValue)}
          </p>
        </div>
      </div>

      <div className="p-5 mb-6 bg-white border rounded-2xl border-slate-100">
        <div className="flex items-center justify-between mb-4">
          <h3 className="font-semibold text-slate-800">Revenue By Day</h3>
          <span className="text-xs text-slate-500">
            {formatDate(data.range.from)} - {formatDate(data.range.to)}
          </span>
        </div>
        {data.series.length === 0 ? (
          <p className="text-sm text-slate-500">No data in selected range.</p>
        ) : (
          <div className="space-y-3">
            {data.series.map((row) => {
              const width = maxRevenue > 0 ? Math.max((row.revenue / maxRevenue) * 100, 2) : 0;
              return (
                <div key={row.date} className="grid grid-cols-1 gap-2 md:grid-cols-[140px_1fr_180px_120px] md:items-center">
                  <div className="text-sm font-medium text-slate-600">{formatDate(row.date)}</div>
                  <div className="w-full h-3 overflow-hidden rounded-full bg-slate-100">
                    <div className="h-full rounded-full bg-gradient-to-r from-blue-500 to-indigo-500" style={{ width: `${width}%` }} />
                  </div>
                  <div className="text-sm font-semibold text-slate-800 md:text-right">
                    {formatCurrency(row.revenue)}
                  </div>
                  <div className="text-sm text-slate-500 md:text-right">{row.orderCount} orders</div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      <div className="overflow-hidden bg-white border rounded-2xl border-slate-100">
        <table className="w-full text-left">
          <thead className="text-xs font-semibold uppercase bg-slate-50 text-slate-500">
            <tr>
              <th className="px-4 py-3">Date</th>
              <th className="px-4 py-3 text-right">Revenue</th>
              <th className="px-4 py-3 text-right">Orders</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {data.series.map((row) => (
              <tr key={`table-${row.date}`}>
                <td className="px-4 py-3 text-sm text-slate-700">{formatDate(row.date)}</td>
                <td className="px-4 py-3 text-sm font-semibold text-right text-slate-800">
                  {formatCurrency(row.revenue)}
                </td>
                <td className="px-4 py-3 text-sm text-right text-slate-600">{row.orderCount}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default RevenueStatisticsPage;

