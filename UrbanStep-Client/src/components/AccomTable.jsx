import { useMemo, useState } from "react";

const get = (x, camel, pascal) => x?.[camel] ?? x?.[pascal];
const getId = (x) => get(x, "accommodationID", "AccommodationID") ?? get(x, "id", "Id");

export default function AccomTable({ items, onEdit, onDelete }) {
  const [hoveredId, setHoveredId] = useState(null);
  const rows = useMemo(() => items ?? [], [items]);

  return (
    <div className="rounded-2xl border border-blue-100 bg-white shadow-md shadow-slate-900/5 transition duration-300 hover:border-blue-200 hover:shadow-lg hover:shadow-blue-200/20">
      {/* Table Header */}
      <div className="border-b border-blue-100 px-6 py-4">
        <div className="flex items-center justify-between">
          <div>
            <h3 className="text-lg font-bold text-slate-900">📋 Accommodations List</h3>
            <p className="mt-1 text-sm text-slate-500">Manage and organize all your accommodations</p>
          </div>
          <div className="inline-flex items-center rounded-full bg-gradient-to-r from-blue-100 to-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700">
            {rows.length} items
          </div>
        </div>
      </div>

      {/* Table Content */}
      <div className="overflow-x-auto">
        <table className="w-full border-separate border-spacing-0 text-sm [&_input]:w-full [&_input]:rounded-lg [&_input]:border [&_input]:border-blue-200 [&_input]:bg-white [&_input]:px-3 [&_input]:py-2 [&_input]:text-sm [&_input]:text-slate-700 [&_input]:outline-none [&_input]:transition [&_input]:focus:border-blue-400 [&_input]:focus:ring-2 [&_input]:focus:ring-blue-100">
          <thead className="bg-gradient-to-r from-blue-600 to-blue-500 text-left text-xs font-semibold uppercase tracking-wider text-white">
            <tr>
              <th className="px-6 py-4">ID</th>
              <th className="px-6 py-4">Name</th>
              <th className="px-6 py-4">City</th>
              <th className="px-6 py-4">Status</th>
              <th className="px-6 py-4 text-right">Actions</th>
            </tr>
          </thead>

          <tbody className="text-slate-700">
            {rows.map((x) => {
              const id = getId(x);
              const isHovered = hoveredId === id;
              const status = get(x, "status", "Status");
              const statusColors = {
                active: "bg-emerald-100 text-emerald-700",
                pending: "bg-amber-100 text-amber-700",
                inactive: "bg-slate-100 text-slate-700",
              };
              const statusColor = statusColors[status?.toLowerCase()] || "bg-slate-100 text-slate-700";

              return (
                <tr
                  key={id}
                  onMouseEnter={() => setHoveredId(id)}
                  onMouseLeave={() => setHoveredId(null)}
                  className={`border-b border-blue-50 transition duration-200 ${
                    isHovered ? "bg-blue-50/70" : "bg-white even:bg-slate-50/30"
                  }`}
                >
                  <td className="px-6 py-4 font-semibold text-slate-900">{id}</td>
                  <td className="px-6 py-4 font-medium">{get(x, "accommodationName", "AccommodationName")}</td>
                  <td className="px-6 py-4">{get(x, "city", "City")}</td>
                  <td className="px-6 py-4">
                    <span
                      className={`inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold transition duration-200 ${statusColor}`}
                    >
                      {status || "unknown"}
                    </span>
                  </td>
                  <td className="px-6 py-4 text-right">
                    <div className="flex justify-end gap-2">
                      <button
                        onClick={() => onEdit(x)}
                        className="rounded-lg border border-blue-200 bg-white px-3 py-1.5 text-xs font-semibold text-blue-700 shadow-sm transition duration-200 hover:-translate-y-0.5 hover:border-blue-300 hover:bg-blue-50 hover:shadow-md"
                      >
                        ✎ Edit
                      </button>
                      <button
                        onClick={() => onDelete(id)}
                        className="rounded-lg bg-gradient-to-r from-rose-600 to-rose-600 px-3 py-1.5 text-xs font-semibold text-white shadow-sm transition duration-200 hover:-translate-y-0.5 hover:from-rose-700 hover:to-rose-700 hover:shadow-md"
                      >
                        🗑 Delete
                      </button>
                    </div>
                  </td>
                </tr>
              );
            })}

            {rows.length === 0 && (
              <tr>
                <td colSpan="5" className="px-6 py-12 text-center">
                  <div className="space-y-2">
                    <p className="text-sm font-medium text-slate-500">📭 No accommodations yet</p>
                    <p className="text-xs text-slate-400">Create your first accommodation using the form on the left</p>
                  </div>
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
