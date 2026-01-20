import { useEffect, useState } from "react";

const empty = {
  accommodationName: "",
  accommodationDescription: "",
  adressLine: "",
  ward: 0,
  district: 0,
  city: "",
  status: "Active",
};

export default function AccomForm({ mode, initial, onSubmit, onCancel }) {
  const [form, setForm] = useState(empty);

  useEffect(() => {
    if (mode === "edit" && initial) {
      setForm({
        accommodationName: initial.accommodationName ?? initial.AccommodationName ?? "",
        accommodationDescription:
          initial.accommodationDescription ?? initial.AccommodationDescription ?? "",
        adressLine: initial.adressLine ?? initial.AdressLine ?? "",
        ward: Number(initial.ward ?? initial.Ward ?? 0),
        district: Number(initial.district ?? initial.District ?? 0),
        city: initial.city ?? initial.City ?? "",
        status: initial.status ?? initial.Status ?? "Active",
      });
    } else setForm(empty);
  }, [mode, initial]);

  const set = (k) => (e) => {
    const v = e.target.type === "number" ? Number(e.target.value) : e.target.value;
    setForm((p) => ({ ...p, [k]: v }));
  };

  const submit = async (e) => {
    e.preventDefault();
    await onSubmit(form);
    setForm(empty);
  };

  return (
    <form
      onSubmit={submit}
      className="rounded-2xl border border-blue-100 bg-white p-6 shadow-md shadow-slate-900/5 transition duration-300 hover:border-blue-200 hover:shadow-lg hover:shadow-blue-200/20"
    >
      <div className="mb-6 flex items-start justify-between gap-3">
        <div>
          <h3 className="text-xl font-bold text-slate-900">
            {mode === "edit" ? "✎ Update Accommodation" : "➕ Create New"}
          </h3>
          <p className="mt-1 text-sm text-slate-500">
            {mode === "edit"
              ? "Modify the accommodation details below"
              : "Fill in the fields to add a new accommodation"}
          </p>
        </div>
        <span className="inline-flex items-center rounded-full bg-gradient-to-r from-blue-100 to-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700">
          {mode === "edit" ? "EDITING" : "NEW"}
        </span>
      </div>

      <div className="space-y-4">
        {/* Row 1: Name and Status */}
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <label className="flex flex-col gap-2">
            <span className="text-sm font-semibold text-slate-700">Accommodation Name *</span>
            <input
              value={form.accommodationName}
              onChange={set("accommodationName")}
              required
              placeholder="Enter accommodation name"
              className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
            />
          </label>

          <label className="flex flex-col gap-2">
            <span className="text-sm font-semibold text-slate-700">Status</span>
            <select
              value={form.status}
              onChange={set("status")}
              className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
            >
              <option value="Active">Active</option>
              <option value="Inactive">Inactive</option>
              <option value="Pending">Pending</option>
            </select>
          </label>
        </div>

        {/* Description */}
        <label className="flex flex-col gap-2">
          <span className="text-sm font-semibold text-slate-700">Description</span>
          <textarea
            value={form.accommodationDescription}
            onChange={set("accommodationDescription")}
            placeholder="Enter accommodation description"
            rows="3"
            className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
          />
        </label>

        {/* Address Line */}
        <label className="flex flex-col gap-2">
          <span className="text-sm font-semibold text-slate-700">Address Line *</span>
          <input
            value={form.adressLine}
            onChange={set("adressLine")}
            required
            placeholder="Enter full address"
            className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
          />
        </label>

        {/* City, District, Ward */}
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
          <label className="flex flex-col gap-2">
            <span className="text-sm font-semibold text-slate-700">City *</span>
            <input
              value={form.city}
              onChange={set("city")}
              required
              placeholder="Enter city"
              className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
            />
          </label>

          <label className="flex flex-col gap-2">
            <span className="text-sm font-semibold text-slate-700">District</span>
            <input
              type="number"
              value={form.district}
              onChange={set("district")}
              placeholder="0"
              className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
            />
          </label>

          <label className="flex flex-col gap-2">
            <span className="text-sm font-semibold text-slate-700">Ward</span>
            <input
              type="number"
              value={form.ward}
              onChange={set("ward")}
              placeholder="0"
              className="rounded-lg border border-blue-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none transition duration-200 placeholder:text-slate-400 focus:border-blue-400 focus:ring-2 focus:ring-blue-100"
            />
          </label>
        </div>
      </div>

      {/* Action Buttons */}
      <div className="mt-6 flex flex-wrap gap-3">
        <button
          type="submit"
          className="flex-1 rounded-lg bg-gradient-to-r from-blue-600 to-blue-700 px-4 py-2.5 text-sm font-semibold text-white shadow-md transition duration-200 hover:-translate-y-0.5 hover:shadow-lg hover:shadow-blue-600/50 active:translate-y-0"
        >
          {mode === "edit" ? "✓ Update" : "✓ Create"}
        </button>
        {mode === "edit" && (
          <button
            type="button"
            onClick={onCancel}
            className="flex-1 rounded-lg border border-blue-200 bg-white px-4 py-2.5 text-sm font-semibold text-blue-700 shadow-sm transition duration-200 hover:-translate-y-0.5 hover:border-blue-300 hover:bg-blue-50 hover:shadow-md"
          >
            ✕ Cancel
          </button>
        )}
      </div>
    </form>
  );
}
