import React, { useCallback, useEffect, useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Box, IconButton, Tooltip } from "@mui/material";
import {
  ArrowBack as ArrowBackIcon,
  AttachMoney as PriceIcon,
  Delete as DeleteIcon,
  Image as ImageIcon,
  Menu as MenuIcon,
  Refresh as RefreshIcon,
  Tune as OptionValueIcon,
} from "@mui/icons-material";

import Sidebar from "../../../../components/Sidebar";
import { useAuth } from "../../../../Context/AuthProvider";
import optionalValuesApi from "../../../../api/optionalValues";
import { createVariantImage, getImagesByVariantId } from "../../../../api/variantImages";
import useVariantOptionValues from "../../../../hooks/useVariantOptionValues";

// Danh sách màu hiển thị cho Variant OptionValue.
// Bạn muốn thêm/bớt màu thì sửa trực tiếp mảng này.
const COLOR_OPTION_VALUES = [
  { key: "black", label: "Đen", hex: "#111827" },
  { key: "white", label: "Trắng", hex: "#F9FAFB" },
  { key: "red", label: "Đỏ", hex: "#DC2626" },
  { key: "blue", label: "Xanh dương", hex: "#2563EB" },
  { key: "green", label: "Xanh lá", hex: "#16A34A" },
  { key: "yellow", label: "Vàng", hex: "#EAB308" },
  { key: "pink", label: "Hồng", hex: "#EC4899" },
  { key: "gray", label: "Xám", hex: "#6B7280" },
  { key: "orange", label: "Cam", hex: "#F97316" },
  { key: "purple", label: "Tím", hex: "#7C3AED" },
  { key: "brown", label: "Nâu", hex: "#92400E" },
  { key: "beige", label: "Be", hex: "#D6D3D1" },
  { key: "teal", label: "Xanh ngọc", hex: "#14B8A6" },
  { key: "navy", label: "Xanh navy", hex: "#1E3A8A" },
  { key: "silver", label: "Bạc", hex: "#94A3B8" },
  { key: "gold", label: "Vàng gold", hex: "#CA8A04" },
  { key: "maroon", label: "Đỏ đô", hex: "#991B1B" },
  { key: "olive", label: "Xanh rêu", hex: "#3F6212" },
  { key: "pastel-pink", label: "Hồng pastel", hex: "#F9A8D4" },
  { key: "lavender", label: "Tím lavender", hex: "#C4B5FD" },
  { key: "mint", label: "Xanh mint", hex: "#6EE7B7" },
  { key: "cyan", label: "Xanh cyan", hex: "#06B6D4" },
  { key: "charcoal", label: "Than chì", hex: "#374151" },
  { key: "cream", label: "Kem", hex: "#FEF3C7" },
];

const DEFAULT_COLOR_OPTION_TYPE_ID = 1;

const parsePositiveInt = (value, fallback = 0) => {
  const n = Number(value);
  return Number.isFinite(n) && n > 0 ? Math.floor(n) : fallback;
};

const normalizeText = (value) => String(value || "").trim().toLowerCase();

const getOptionalValueId = (row) => Number(row?.id ?? row?.Id ?? 0);
const getOptionalValueLabel = (row) => String(row?.value ?? row?.Value ?? "").trim();
const getOptionalValueOptionTypeId = (row) => Number(row?.optionTypeId ?? row?.OptionTypeId ?? 0);
const PAGE_LOG_SCOPE = "[VariantOptionValuesPage]";

const VariantOptionValuesPage = () => {
  const { variantId: routeVariantId } = useParams();
  const navigate = useNavigate();
  const { auth } = useAuth();

  const [isMobileOpen, setIsMobileOpen] = useState(false);
  const [activeTab, setActiveTab] = useState("products");

  const {
    setVariantId,
    items,
    isLoading,
    error,
    refreshByVariantId,
    create,
    deleteById,
    deleteByCompositeKey,
  } = useVariantOptionValues(null);

  const numericVariantId = useMemo(() => parsePositiveInt(routeVariantId, 0), [routeVariantId]);

  const [optionalValues, setOptionalValues] = useState([]);
  const [colorOptionTypeId, setColorOptionTypeId] = useState(DEFAULT_COLOR_OPTION_TYPE_ID);

  const [selectedColorKeys, setSelectedColorKeys] = useState([]);
  const [selectedColorFileByKey, setSelectedColorFileByKey] = useState({});
  const [uiError, setUiError] = useState("");
  const [uiMessage, setUiMessage] = useState("");

  const token = auth?.accessToken;

  const colorByKey = useMemo(() => {
    const map = new Map();
    for (const color of COLOR_OPTION_VALUES) {
      map.set(color.key, color);
    }
    return map;
  }, []);

  const colorNameSet = useMemo(
    () => new Set(COLOR_OPTION_VALUES.map((x) => normalizeText(x.label))),
    []
  );

  const optionalValueByName = useMemo(() => {
    const map = new Map();
    for (const row of optionalValues || []) {
      const key = normalizeText(getOptionalValueLabel(row));
      if (key) map.set(key, row);
    }
    return map;
  }, [optionalValues]);

  const optionalValueById = useMemo(() => {
    const map = new Map();
    for (const row of optionalValues || []) {
      const id = getOptionalValueId(row);
      if (id > 0) map.set(id, row);
    }
    return map;
  }, [optionalValues]);

  const linkedOptionValueIdSet = useMemo(() => {
    const set = new Set();
    for (const x of items || []) {
      const id = Number(x?.optionalValueId ?? x?.OptionalValueId ?? 0);
      if (id > 0) set.add(id);
    }
    return set;
  }, [items]);

  const linkedColorNameSet = useMemo(() => {
    const set = new Set();
    for (const id of linkedOptionValueIdSet) {
      const row = optionalValueById.get(id);
      if (!row) continue;
      const colorName = normalizeText(getOptionalValueLabel(row));
      if (colorName) set.add(colorName);
    }
    return set;
  }, [linkedOptionValueIdSet, optionalValueById]);

  const missingImageColorLabels = useMemo(
    () =>
      selectedColorKeys
        .filter((colorKey) => !selectedColorFileByKey[colorKey])
        .map((colorKey) => colorByKey.get(colorKey)?.label)
        .filter(Boolean),
    [colorByKey, selectedColorFileByKey, selectedColorKeys]
  );

  const loadOptionalValues = useCallback(async () => {
    if (!token) return [];

    const res = await optionalValuesApi.getAll(token);
    const list = Array.isArray(res?.data) ? res.data : [];
    setOptionalValues(list);

    const detected = list.find((x) => colorNameSet.has(normalizeText(getOptionalValueLabel(x))));
    if (detected) {
      const detectedTypeId = getOptionalValueOptionTypeId(detected);
      if (detectedTypeId > 0) {
        setColorOptionTypeId(detectedTypeId);
      }
    }

    return list;
  }, [colorNameSet, token]);

  useEffect(() => {
    if (numericVariantId > 0) {
      setVariantId(numericVariantId);
      // eslint-disable-next-line react-hooks/set-state-in-effect
      setSelectedColorKeys([]);
      // eslint-disable-next-line react-hooks/set-state-in-effect
      setSelectedColorFileByKey({});
      setUiError("");
      setUiMessage("");
    }
  }, [numericVariantId, setVariantId]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    loadOptionalValues().catch(() => {
      setUiError("Không tải được danh sách OptionValue màu.");
    });
  }, [loadOptionalValues]);

  const toggleColorSelection = (colorKey) => {
    const color = colorByKey.get(colorKey);
    if (!color) return;

    const normalized = normalizeText(color.label);
    if (linkedColorNameSet.has(normalized)) return;

    setSelectedColorKeys((prev) => {
      const isSelected = prev.includes(colorKey);
      if (isSelected) {
        setSelectedColorFileByKey((prevFileMap) => {
          if (!prevFileMap[colorKey]) return prevFileMap;
          const next = { ...prevFileMap };
          delete next[colorKey];
          return next;
        });
        return prev.filter((x) => x !== colorKey);
      }

      return [...prev, colorKey];
    });
  };

  const handleSelectAllMissing = () => {
    const missingKeys = COLOR_OPTION_VALUES
      .filter((x) => !linkedColorNameSet.has(normalizeText(x.label)))
      .map((x) => x.key);
    setSelectedColorKeys(missingKeys);
    setSelectedColorFileByKey((prev) => {
      const next = {};
      missingKeys.forEach((key) => {
        if (prev[key]) next[key] = prev[key];
      });
      return next;
    });
  };

  const handleClearSelected = () => {
    setSelectedColorKeys([]);
    setSelectedColorFileByKey({});
  };

  const handleColorFileChange = (colorKey, file) => {
    setSelectedColorFileByKey((prev) => {
      const next = { ...prev };
      if (file) {
        next[colorKey] = file;
      } else {
        delete next[colorKey];
      }
      return next;
    });
  };

  const createOptionalValueIfMissing = async (color, sortOrder) => {
    const existing = optionalValueByName.get(normalizeText(color.label));
    if (existing) return existing;

    if (!token) return null;

    try {
      const payload = {
        optionTypeId: parsePositiveInt(colorOptionTypeId, DEFAULT_COLOR_OPTION_TYPE_ID),
        value: color.label,
        sortOrder,
        price: 0,
      };

      const created = await optionalValuesApi.create(payload, token);
      const row = created?.data ?? null;
      if (row) return row;
    } catch {
      // Có thể bị trùng ở backend -> load lại và tìm theo tên.
    }

    const list = await loadOptionalValues();
    return list.find((x) => normalizeText(getOptionalValueLabel(x)) === normalizeText(color.label)) || null;
  };

  const handleCreateSelected = async () => {
    setUiError("");
    setUiMessage("");
    console.log(`${PAGE_LOG_SCOPE}[CREATE] click`, {
      variantId: numericVariantId,
      selectedColorKeys,
      colorOptionTypeId,
    });

    if (!numericVariantId) {
      setUiError("Không tìm thấy Variant ID hợp lệ.");
      return;
    }

    if (!token) {
      setUiError("Bạn chưa đăng nhập hoặc token đã hết hạn.");
      return;
    }

    if (selectedColorKeys.length === 0) {
      setUiError("Vui lòng chọn ít nhất 1 màu trước khi thêm.");
      return;
    }

    if (missingImageColorLabels.length > 0) {
      setUiError(
        `Bạn phải chọn ảnh cho tất cả màu đã chọn. Thiếu ảnh: ${missingImageColorLabels.join(", ")}.`
      );
      return;
    }

    const ok = window.confirm(
      `Tạo OptionValue còn thiếu và gán màu đã chọn cho biến thể #${numericVariantId}?`
    );
    if (!ok) return;

    let createdOptionalValueCount = 0;
    let linkedCount = 0;
    let uploadedImageCount = 0;
    const failedColors = [];
    const failedImageColors = [];

    const currentLinkedIdSet = new Set(linkedOptionValueIdSet);
    let nextSortOrder = 1;

    try {
      const existingImages = await getImagesByVariantId(numericVariantId);
      const maxSort = (Array.isArray(existingImages) ? existingImages : []).reduce(
        (max, img) => Math.max(max, Number(img?.sortOrder ?? 0) || 0),
        0
      );
      nextSortOrder = maxSort + 1;
    } catch {
      nextSortOrder = 1;
    }

    for (let i = 0; i < selectedColorKeys.length; i += 1) {
      const colorKey = selectedColorKeys[i];
      const color = colorByKey.get(colorKey);
      if (!color) continue;

      const row = await createOptionalValueIfMissing(color, i + 1);
      const optionalValueId = getOptionalValueId(row);

      if (!optionalValueId) {
        failedColors.push(color.label);
        continue;
      }

      const existedBefore = optionalValueByName.has(normalizeText(color.label));
      if (!existedBefore) createdOptionalValueCount += 1;

      if (currentLinkedIdSet.has(optionalValueId)) {
        continue;
      }

      const res = await create({
        variantId: numericVariantId,
        optionalValueId,
      });
      console.log(`${PAGE_LOG_SCOPE}[CREATE] create-link result`, {
        colorKey,
        colorLabel: color.label,
        optionalValueId,
        response: res,
      });

      if (res.success) {
        const imageFile = selectedColorFileByKey[colorKey];
        try {
          await createVariantImage({
            variantId: numericVariantId,
            optionalValueId,
            imageFile,
            sortOrder: nextSortOrder,
            descriptionImg: `${color.label} - OptionValue #${optionalValueId}`,
          });
          linkedCount += 1;
          uploadedImageCount += 1;
          currentLinkedIdSet.add(optionalValueId);
          nextSortOrder += 1;
        } catch {
          // Khong de ton tai link OptionValue ma khong co anh.
          await deleteByCompositeKey(numericVariantId, optionalValueId);
          failedImageColors.push(color.label);
        }
      } else {
        failedColors.push(color.label);
      }
    }

    await Promise.all([refreshByVariantId(numericVariantId), loadOptionalValues()]);

    if (linkedCount > 0 || createdOptionalValueCount > 0) {
      setSelectedColorKeys([]);
      setSelectedColorFileByKey({});
      let msg = `Đã gán màu cho biến thể.`;
      if (createdOptionalValueCount > 0) {
        msg += ` Đã tạo mới ${createdOptionalValueCount} OptionValue màu.`;
      }
      if (uploadedImageCount > 0) {
        msg += ` Đã tải ${uploadedImageCount} ảnh theo OptionValue.`;
      }
      if (failedColors.length > 0) {
        msg += ` Màu lỗi: ${[...new Set(failedColors)].join(", ")}.`;
      }
      if (failedImageColors.length > 0) {
        msg += ` Ảnh lỗi: ${[...new Set(failedImageColors)].join(", ")}.`;
      }
      setUiMessage(msg);
      return;
    }

    setUiError("Không thêm được màu nào. Vui lòng kiểm tra OptionTypeId màu và dữ liệu backend.");
  };

  const handleDelete = async ({ id, variantId, optionalValueId }) => {
    const linkId = Number(id || 0);
    const rowVariantId = Number(variantId || 0);
    const rowOptionalValueId = Number(optionalValueId || 0);
    const canDeleteByKey = rowVariantId > 0 && rowOptionalValueId > 0;
    const canDelete = linkId > 0 || canDeleteByKey;
    if (!canDelete) return;

    const ok = window.confirm("Bạn có chắc muốn xóa liên kết OptionValue này?");
    if (!ok) return;

    console.log(`${PAGE_LOG_SCOPE}[DELETE] click`, {
      id: linkId,
      variantId: rowVariantId,
      optionalValueId: rowOptionalValueId,
      mode: linkId > 0 ? "by-id" : "by-key",
    });
    const res = linkId > 0
      ? await deleteById(linkId)
      : await deleteByCompositeKey(rowVariantId, rowOptionalValueId);
    console.log(`${PAGE_LOG_SCOPE}[DELETE] result`, {
      id: linkId,
      variantId: rowVariantId,
      optionalValueId: rowOptionalValueId,
      response: res,
    });
    if (!res.success) {
      setUiError(res.message || "Xóa thất bại.");
      return;
    }

    setUiMessage("Đã xóa liên kết OptionValue.");
  };

  const getColorInfoByOptionValueId = (optionalValueId) => {
    const row = optionalValueById.get(Number(optionalValueId));
    if (!row) {
      return {
        label: `OptionValue #${optionalValueId}`,
        hex: "#CBD5E1",
      };
    }

    const label = getOptionalValueLabel(row) || `OptionValue #${optionalValueId}`;
    const matched = COLOR_OPTION_VALUES.find((x) => normalizeText(x.label) === normalizeText(label));

    return {
      label,
      hex: matched?.hex || "#CBD5E1",
    };
  };

  return (
    <div className="flex min-h-screen bg-gray-50 font-sans">
      <Sidebar
        activeTab={activeTab}
        onSelectTab={setActiveTab}
        isMobileOpen={isMobileOpen}
        setIsMobileOpen={setIsMobileOpen}
        basePath="/admin-dashboard"
      />

      <main className="flex-1 w-full transition-all duration-300">
        <Box sx={{ display: { xs: "block", lg: "none" }, p: 2, pb: 0 }}>
          <IconButton onClick={() => setIsMobileOpen(true)}>
            <MenuIcon />
          </IconButton>
        </Box>

        <div className="p-6">
          <div className="max-w-6xl mx-auto">
            <div className="mb-4">
              <button
                onClick={() => navigate(-1)}
                className="flex items-center text-gray-500 hover:text-indigo-600 transition-colors font-medium text-sm group"
              >
                <ArrowBackIcon
                  fontSize="small"
                  className="mr-1 group-hover:-translate-x-1 transition-transform"
                />
                Quay lại trang trước
              </button>
            </div>

            <div className="flex flex-wrap items-start justify-between gap-3 mb-6">
              <div>
                <h1 className="text-3xl font-bold text-gray-800 tracking-tight">OptionValue màu của biến thể</h1>
                <p className="text-gray-500 mt-1">
                  Chọn nhiều màu trong code, bấm thêm để tự tạo OptionValue (nếu chưa có) và gán vào Variant.
                  <span className="font-mono font-bold text-indigo-600"> Variant #{numericVariantId || "---"}</span>
                </p>
              </div>

              <div className="flex flex-wrap gap-2">
                <button
                  type="button"
                  onClick={() => navigate(`/variants/${numericVariantId}/images`)}
                  disabled={!numericVariantId}
                  className="inline-flex items-center gap-2 rounded-lg border border-teal-200 bg-white px-3 py-2 text-sm font-semibold text-teal-700 hover:bg-teal-50 transition disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <ImageIcon sx={{ fontSize: 18 }} />
                  Ảnh
                </button>

                <button
                  type="button"
                  onClick={() => navigate(`/variants/${numericVariantId}/price-manager`)}
                  disabled={!numericVariantId}
                  className="inline-flex items-center gap-2 rounded-lg border border-amber-200 bg-white px-3 py-2 text-sm font-semibold text-amber-700 hover:bg-amber-50 transition disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <PriceIcon sx={{ fontSize: 18 }} />
                  Giá
                </button>

                <button
                  type="button"
                  onClick={() => Promise.all([refreshByVariantId(numericVariantId), loadOptionalValues()])}
                  disabled={!numericVariantId || isLoading}
                  className="inline-flex items-center gap-2 rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 transition disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  <RefreshIcon sx={{ fontSize: 18 }} />
                  Tải lại
                </button>
              </div>
            </div>

            {(error || uiError) && (
              <div className="bg-red-50 border-l-4 border-red-500 p-4 mb-6 rounded-r shadow-sm">
                <p className="text-sm text-red-700 font-medium">{uiError || error}</p>
              </div>
            )}

            {uiMessage && (
              <div className="bg-emerald-50 border-l-4 border-emerald-500 p-4 mb-6 rounded-r shadow-sm">
                <p className="text-sm text-emerald-700 font-medium">{uiMessage}</p>
              </div>
            )}

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
              <div className="lg:col-span-1">
                <div className="bg-white rounded-2xl shadow-xl border border-gray-100 overflow-hidden sticky top-6">
                  <div className="p-4 border-b bg-cyan-50 border-cyan-100">
                    <h3 className="font-bold text-lg text-cyan-700 flex items-center gap-2">
                      <OptionValueIcon fontSize="small" />
                      Chọn màu để thêm
                    </h3>
                  </div>

                  <div className="p-6 space-y-5">
                    <div>
                      <label className="block text-sm font-semibold text-gray-700 mb-2">Variant ID</label>
                      <input
                        type="text"
                        readOnly
                        value={numericVariantId || ""}
                        className="w-full px-4 py-2 rounded-lg border border-gray-300 bg-gray-100 text-gray-500 cursor-not-allowed focus:outline-none"
                      />
                    </div>

                    <div>
                      <label className="block text-sm font-semibold text-gray-700 mb-2">OptionTypeId cho màu</label>
                      <input
                        type="number"
                        min="1"
                        value={colorOptionTypeId}
                        onChange={(e) => setColorOptionTypeId(parsePositiveInt(e.target.value, DEFAULT_COLOR_OPTION_TYPE_ID))}
                        className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-cyan-500 focus:border-transparent outline-none transition-all duration-200"
                      />
                      <p className="text-xs text-gray-400 mt-1">
                        Nếu tạo màu báo lỗi khóa ngoại, đổi OptionTypeId này cho đúng nhóm Màu trong DB.
                      </p>
                    </div>

                    <div className="flex items-center justify-between">
                      <p className="text-sm font-semibold text-gray-700">Danh sách màu trong code</p>
                      <p className="text-xs text-cyan-700 font-semibold">Đã chọn: {selectedColorKeys.length}</p>
                    </div>

                    <div className="flex flex-wrap gap-2">
                      {COLOR_OPTION_VALUES.map((color) => {
                        const isLinked = linkedColorNameSet.has(normalizeText(color.label));
                        const isSelected = selectedColorKeys.includes(color.key);

                        return (
                          <button
                            key={color.key}
                            type="button"
                            onClick={() => toggleColorSelection(color.key)}
                            disabled={isLinked}
                            className={`rounded-lg px-3 py-2 text-sm font-semibold border transition inline-flex items-center gap-2 ${
                              isLinked
                                ? "cursor-not-allowed border-slate-200 bg-slate-100 text-slate-400"
                                : isSelected
                                ? "border-cyan-600 bg-cyan-600 text-white"
                                : "border-cyan-200 bg-white text-cyan-700 hover:bg-cyan-50"
                            }`}
                          >
                            <span
                              className="inline-block h-3 w-3 rounded-full border border-white/60"
                              style={{ backgroundColor: color.hex }}
                            />
                            {color.label}
                          </button>
                        );
                      })}
                    </div>

                    {selectedColorKeys.length > 0 && (
                      <div className="rounded-xl border border-cyan-100 bg-cyan-50/40 p-3 space-y-2">
                        <p className="text-xs font-semibold text-cyan-800">Ảnh cho từng màu (bắt buộc)</p>
                        <p className="text-[11px] text-cyan-700">
                          Mỗi màu được chọn phải có 1 ảnh. Ảnh sẽ tự gắn với OptionValue tương ứng.
                        </p>
                        <div className="space-y-2">
                          {selectedColorKeys.map((colorKey) => {
                            const color = colorByKey.get(colorKey);
                            if (!color) return null;
                            const selectedFile = selectedColorFileByKey[colorKey];
                            return (
                              <div
                                key={`file-${colorKey}`}
                                className={`rounded-lg border bg-white p-2 ${
                                  selectedFile ? "border-cyan-100" : "border-rose-200"
                                }`}
                              >
                                <div className="mb-1 inline-flex items-center gap-2 text-xs font-semibold text-slate-700">
                                  <span
                                    className="inline-block h-3 w-3 rounded-full border border-slate-300"
                                    style={{ backgroundColor: color.hex }}
                                  />
                                  {color.label}
                                </div>
                                <input
                                  type="file"
                                  accept="image/*"
                                  onChange={(e) => handleColorFileChange(colorKey, e.target.files?.[0] || null)}
                                  className="block w-full text-xs text-slate-600 file:mr-2 file:rounded-md file:border-0 file:bg-cyan-100 file:px-2 file:py-1 file:font-semibold file:text-cyan-700"
                                />
                                {selectedFile ? (
                                  <p className="mt-1 truncate text-[11px] text-slate-500">Đã chọn: {selectedFile.name}</p>
                                ) : (
                                  <p className="mt-1 text-[11px] font-semibold text-rose-600">Chưa chọn ảnh</p>
                                )}
                              </div>
                            );
                          })}
                        </div>
                      </div>
                    )}

                    <div className="flex flex-wrap gap-2 pt-1">
                      <button
                        type="button"
                        onClick={handleSelectAllMissing}
                        className="rounded-lg border border-cyan-200 bg-white px-3 py-1.5 text-xs font-semibold text-cyan-700 hover:bg-cyan-50 transition"
                      >
                        Chọn tất cả màu thiếu
                      </button>

                      <button
                        type="button"
                        onClick={handleClearSelected}
                        className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 transition"
                      >
                        Bỏ chọn
                      </button>

                      <button
                        type="button"
                        onClick={handleCreateSelected}
                        disabled={
                          isLoading ||
                          !numericVariantId ||
                          selectedColorKeys.length === 0 ||
                          missingImageColorLabels.length > 0
                        }
                        className="inline-flex items-center gap-2 rounded-lg bg-cyan-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-cyan-700 disabled:opacity-50 disabled:cursor-not-allowed transition"
                      >
                        Tạo và gán màu đã chọn
                      </button>
                    </div>
                  </div>
                </div>
              </div>

              <div className="lg:col-span-2">
                <div className="bg-white rounded-2xl shadow-xl border border-gray-100 overflow-hidden">
                  <div className="px-4 py-3 border-b border-gray-100 bg-gray-50 flex items-center justify-between">
                    <h3 className="font-bold text-gray-800">Danh sách màu đã gắn</h3>
                    <span className="text-sm font-semibold text-cyan-700 bg-cyan-50 border border-cyan-100 rounded-full px-3 py-1">
                      Tổng: {items?.length || 0}
                    </span>
                  </div>

                  <div className="overflow-x-auto">
                    <table className="w-full text-left border-collapse">
                      <thead>
                        <tr className="bg-gray-50 border-b border-gray-200 text-xs uppercase text-gray-500 font-bold tracking-wider">
                          <th className="p-4">Liên kết ID</th>
                          <th className="p-4">Màu</th>
                          <th className="p-4">OptionValue ID</th>
                          <th className="p-4 text-right">Hành động</th>
                        </tr>
                      </thead>

                      <tbody className="divide-y divide-gray-100">
                        {isLoading ? (
                          <tr>
                            <td colSpan="4" className="p-8 text-center text-gray-400">
                              Đang tải dữ liệu...
                            </td>
                          </tr>
                        ) : !items || items.length === 0 ? (
                          <tr>
                            <td colSpan="4" className="p-8 text-center text-gray-400 italic">
                              Chưa có OptionValue nào cho biến thể này.
                            </td>
                          </tr>
                        ) : (
                          items.map((x, index) => {
                            const linkId = Number(x?.id ?? x?.Id ?? 0);
                            const rowVariantId = Number(x?.variantId ?? x?.VariantId ?? numericVariantId ?? 0);
                            const optionalValueId = Number(x?.optionalValueId ?? x?.OptionalValueId ?? 0);
                            const canDelete = linkId > 0 || (rowVariantId > 0 && optionalValueId > 0);
                            const colorInfo = getColorInfoByOptionValueId(optionalValueId);

                            return (
                              <tr
                                key={linkId > 0 ? linkId : `${rowVariantId}-${optionalValueId}-${index}`}
                                className="group hover:bg-cyan-50/40 transition-colors duration-200"
                              >
                                <td className="p-4 font-mono text-sm text-gray-500">#{linkId > 0 ? linkId : "---"}</td>

                                <td className="p-4">
                                  <span className="inline-flex items-center gap-2 font-semibold text-gray-700">
                                    <span
                                      className="inline-block h-3.5 w-3.5 rounded-full border border-slate-300"
                                      style={{ backgroundColor: colorInfo.hex }}
                                    />
                                    {colorInfo.label}
                                  </span>
                                </td>

                                <td className="p-4">
                                  <span className="inline-flex items-center px-2.5 py-1 rounded-md text-xs font-mono font-semibold bg-cyan-50 text-cyan-700 border border-cyan-100">
                                    {optionalValueId}
                                  </span>
                                </td>

                                <td className="p-4 text-right">
                                  <Tooltip title={canDelete ? "Xóa liên kết" : "Bản ghi không có đủ khóa để xóa"}>
                                    <span>
                                      <button
                                        onClick={() =>
                                          handleDelete({
                                            id: linkId,
                                            variantId: rowVariantId,
                                            optionalValueId,
                                          })
                                        }
                                        disabled={!canDelete}
                                        className="p-2 bg-white text-red-500 rounded-lg shadow-sm border border-gray-200 hover:bg-red-500 hover:text-white hover:border-red-500 transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed"
                                      >
                                        <DeleteIcon fontSize="small" />
                                      </button>
                                    </span>
                                  </Tooltip>
                                </td>
                              </tr>
                            );
                          })
                        )}
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </main>
    </div>
  );
};

export default VariantOptionValuesPage;
