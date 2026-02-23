// src/pages/admin/variant-option-values/VariantOptionValuesPage.jsx
import React, { useMemo, useState } from "react";
import useVariantOptionValues from "../../../hooks/useVariantOptionValues";

// (Bạn đang dùng MUI + tailwind chung, mình giữ style giống trang ProductManagement)
import {
  Box,
  Chip,
  IconButton,
  TextField,
  Typography,
  Button,
} from "@mui/material";
import { Delete as DeleteIcon, Refresh as RefreshIcon } from "@mui/icons-material";

export default function VariantOptionValuesPage() {
  const {
    variantId,
    setVariantId,
    items,
    isLoading,
    error,
    refreshByVariantId,
    create,
    deleteById,
  } = useVariantOptionValues(null);

  // Form tạo nhanh (bạn chỉnh field theo đúng DTO input của bạn)
  // Controller nhận VariantOptionValueInput_DTO => thường sẽ có variantId + optionalValueId + ...
  const [createForm, setCreateForm] = useState({
    variantId: "",
    optionalValueId: "",
    // thêm field khác nếu DTO có, ví dụ: sortOrder, note, ...
  });

  const canLoad = useMemo(() => Number(variantId) > 0, [variantId]);

  const handleCreate = async () => {
    const payload = {
      variantId: Number(createForm.variantId),
      optionalValueId: Number(createForm.optionalValueId),
    };
    const res = await create(payload);
    if (!res.success) alert(res.message);
    else setCreateForm({ variantId: "", optionalValueId: "" });
  };

  return (
    <div className="p-6 bg-gray-50 min-h-screen font-sans">
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">
            Variant Option Values
          </h1>
          <p className="text-sm text-gray-500">
            Quản lý bảng liên kết Variant - OptionValue
          </p>
        </div>

        <button
          onClick={() => canLoad && refreshByVariantId(Number(variantId))}
          className="flex items-center gap-2 bg-gray-900 hover:bg-black text-white px-4 py-2 rounded shadow transition disabled:opacity-60"
          disabled={!canLoad || isLoading}
        >
          <RefreshIcon fontSize="small" />
          <span className="font-medium">Refresh</span>
        </button>
      </div>

      {/* FILTER: VariantId */}
      <div className="bg-white rounded shadow border border-gray-200 p-4 mb-6 flex gap-3 items-center">
        <TextField
          label="VariantId"
          size="small"
          type="number"
          value={variantId ?? ""}
          onChange={(e) => setVariantId(e.target.value)}
        />
        <Button
          variant="contained"
          disabled={!canLoad || isLoading}
          onClick={() => refreshByVariantId(Number(variantId))}
        >
          Load
        </Button>

        {error && (
          <Typography className="ml-4" color="error" variant="body2">
            {error}
          </Typography>
        )}
      </div>

      {/* CREATE QUICK */}
      <div className="bg-white rounded shadow border border-gray-200 p-4 mb-6">
        <Typography variant="subtitle1" fontWeight={700} gutterBottom>
          Tạo mới
        </Typography>

        <div className="flex gap-3 items-center flex-wrap">
          <TextField
            label="variantId"
            size="small"
            type="number"
            value={createForm.variantId}
            onChange={(e) =>
              setCreateForm((s) => ({ ...s, variantId: e.target.value }))
            }
          />
          <TextField
            label="optionalValueId"
            size="small"
            type="number"
            value={createForm.optionalValueId}
            onChange={(e) =>
              setCreateForm((s) => ({ ...s, optionalValueId: e.target.value }))
            }
          />
          <Button
            variant="contained"
            onClick={handleCreate}
            disabled={isLoading}
          >
            Create
          </Button>
        </div>

        <Typography variant="caption" color="text.secondary" display="block" mt={1}>
          * Nếu DTO của bạn có thêm field, thêm vào form và payload.
        </Typography>
      </div>

      {/* TABLE */}
      <div className="bg-white rounded shadow border border-gray-200 overflow-hidden">
        <table className="w-full text-left border-collapse">
          <thead className="bg-gray-100 text-gray-600 uppercase text-xs font-bold">
            <tr>
              <th className="p-4 border-b">Id</th>
              <th className="p-4 border-b">VariantId</th>
              <th className="p-4 border-b">OptionalValueId</th>
              <th className="p-4 border-b">Status</th>
              <th className="p-4 border-b text-center">Tác vụ</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {isLoading ? (
              <tr>
                <td colSpan="5" className="p-6 text-center text-gray-500">
                  Đang tải dữ liệu...
                </td>
              </tr>
            ) : !items || items.length === 0 ? (
              <tr>
                <td colSpan="5" className="p-6 text-center text-gray-500">
                  Không có dữ liệu.
                </td>
              </tr>
            ) : (
              items.map((x, idx) => (
                <tr key={x.id ?? `${x.variantId}-${x.optionalValueId}-${idx}`}>
                  <td className="p-4 text-gray-500 font-mono text-sm">
                    {x.id ?? "---"}
                  </td>
                  <td className="p-4 font-mono text-sm">{x.variantId}</td>
                  <td className="p-4 font-mono text-sm">{x.optionalValueId}</td>
                  <td className="p-4">
                    <Chip
                      size="small"
                      variant="outlined"
                      label="OK"
                    />
                  </td>
                  <td className="p-4 text-center">
                    <IconButton
                      size="small"
                      onClick={async () => {
                        if (window.confirm("Xóa item này?")) {
                          const res = await deleteById(x.id);
                          if (!res.success) alert(res.message);
                        }
                      }}
                      disabled={!x.id}
                      title={!x.id ? "Không có id để xóa" : "Xóa"}
                    >
                      <DeleteIcon color={!x.id ? "disabled" : "error"} />
                    </IconButton>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>

        {/* Gợi ý: nếu output DTO không có id mà chỉ có composite key,
            bạn nên đổi DELETE theo composite key hoặc backend trả id.
        */}
        <Box p={2}>
          <Typography variant="caption" color="text.secondary">
            Ghi chú: Controller DELETE/PUT đang dùng <b>id</b>. Nếu output DTO của bạn
            không trả về id, bạn cần đảm bảo API trả id hoặc thay endpoint theo composite key.
          </Typography>
        </Box>
      </div>
    </div>
  );
}
