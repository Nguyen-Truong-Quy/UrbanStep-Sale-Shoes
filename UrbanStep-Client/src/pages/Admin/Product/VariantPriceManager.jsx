import React, { useEffect, useState, forwardRef } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { NumericFormat } from "react-number-format";
import {
  Button,
  Card,
  CardContent,
  Chip,
  Fade,
  IconButton,
  MenuItem,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Typography,
  Paper,
} from "@mui/material";
import {
  AccessTime as TimeIcon,
  ArrowBack as ArrowBackIcon,
  CalendarMonth as CalendarIcon,
  Calculate as CalculateIcon,
  Delete as DeleteIcon,
  Discount as DiscountIcon,
  History as HistoryIcon,
  Image as ImageIcon,
  Money as MoneyIcon,
  Save as SaveIcon,
  Tune as OptionValueIcon,
} from "@mui/icons-material";

import Sidebar from "../../../components/Sidebar";
import useVariantPrices from "../../../hooks/useVariantPrices";

const RANK_PREVIEW = [
  { value: 0, label: "Standard", color: "text-slate-700", bg: "bg-slate-50 border-slate-200" },
  { value: 1, label: "Silver", color: "text-cyan-700", bg: "bg-cyan-50 border-cyan-200" },
  { value: 2, label: "Gold", color: "text-amber-700", bg: "bg-amber-50 border-amber-200" },
  { value: 3, label: "Diamond", color: "text-fuchsia-700", bg: "bg-fuchsia-50 border-fuchsia-200" },
];

const NumericFormatCustom = forwardRef(function NumericFormatCustom(props, ref) {
  const { onChange, ...other } = props;
  return (
    <NumericFormat
      {...other}
      getInputRef={ref}
      onValueChange={(values) => {
        onChange({
          target: { name: props.name, value: values.value },
        });
      }}
      thousandSeparator="," decimalSeparator="."
      isAllowed={(values) => {
        const { floatValue } = values;
        return floatValue === undefined || floatValue >= 0;
      }}
      valueIsNumericString allowNegative={false}
    />
  );
});

const VariantPriceManager = () => {
  const { variantId } = useParams();
  const navigate = useNavigate();

  const [isMobileOpen, setIsMobileOpen] = useState(false);
  const [activeTab, setActiveTab] = useState("products");

  const {
    loading,
    calculatedData,
    priceHistory,
    createPrice,
    fetchCalculatedPrice,
    fetchCalculatedPriceByRank,
    fetchPriceHistory,
    deletePrice,
  } = useVariantPrices();

  const [formData, setFormData] = useState({
    variantId: parseInt(variantId, 10),
    currency: "VND",
    price: 0,
    discountPrice: 0,
    status: 0,
    validFrom: "",
    validTo: "",
  });

  const [createdPriceId, setCreatedPriceId] = useState(null);
  const [rankPricePreview, setRankPricePreview] = useState({});
  const [loadingRankPreview, setLoadingRankPreview] = useState(false);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    if (variantId) {
      fetchPriceHistory(variantId);
    }
  }, [variantId, fetchPriceHistory]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === "price" || name === "discountPrice" ? Number(value) : value,
    }));

    if (errors[name] || errors.timeRange) {
      setErrors((prev) => ({ ...prev, [name]: null, timeRange: null }));
    }
  };

  const toDateSafe = (value) => {
    if (!value) return null;
    const parsed = new Date(value);
    return Number.isNaN(parsed.getTime()) ? null : parsed;
  };

  const toDateTimeLocalValue = (date) => {
    return new Date(date.getTime() - date.getTimezoneOffset() * 60000)
      .toISOString()
      .slice(0, 16);
  };

  const toIsoOrNull = (value) => {
    const date = toDateSafe(value);
    return date ? date.toISOString() : null;
  };

  const normalizeRange = (from, to) => {
    const MIN_DATE = new Date("1970-01-01T00:00:00.000Z");
    const MAX_DATE = new Date("9999-12-31T23:59:59.999Z");
    return {
      start: toDateSafe(from) || MIN_DATE,
      end: toDateSafe(to) || MAX_DATE,
    };
  };

  const isRangeOverlap = (left, right) => {
    // [start, end): cho phép mốc kết thúc trùng mốc bắt đầu của mốc tiếp theo.
    return left.start.getTime() < right.end.getTime() && right.start.getTime() < left.end.getTime();
  };

  const findOverlappedPriceConfig = (from, to) => {
    const incoming = normalizeRange(from, to);
    return (
      (priceHistory || []).find((row) => {
        if (Number(row.status) === 0) return false;
        const existing = normalizeRange(row.validFrom, row.validTo);
        return isRangeOverlap(incoming, existing);
      }) || null
    );
  };

  const formatDateDisplay = (dateString) => {
    if (!dateString) return "Không giới hạn";
    const date = new Date(dateString);
    if (Number.isNaN(date.getTime())) return "Không hợp lệ";
    return new Intl.DateTimeFormat("vi-VN", {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    }).format(date);
  };

  const formatCurrency = (amount) => {
    return new Intl.NumberFormat("vi-VN", { style: "currency", currency: "VND" }).format(amount || 0);
  };

  const getPriceStatus = (from, to, statusDB) => {
    if (Number(statusDB) !== 0) {
      return { label: "Đã hủy", bg: "bg-gray-100 text-gray-500 border-gray-200" };
    }

    const now = new Date();
    const start = from ? new Date(from) : new Date("1970-01-01");
    const end = to ? new Date(to) : new Date("2099-12-31");

    if (now < start) {
      return { label: "Sắp diễn ra", bg: "bg-amber-50 text-amber-700 border border-amber-200" };
    }
    if (now >= start && now <= end) {
      return { label: "Đang áp dụng", bg: "bg-green-50 text-green-700 border border-green-200" };
    }
    return { label: "Đã kết thúc", bg: "bg-red-50 text-red-700 border border-red-200" };
  };

  const handleSubmitSafe = async () => {
    const newErrors = {};

    if (Number(formData.price) <= 0) {
      newErrors.price = "Giá gốc phải lớn hơn 0.";
    }

    if (Number(formData.discountPrice) > Number(formData.price)) {
      newErrors.discountPrice = "Giảm giá không được lớn hơn giá gốc.";
    }

    let finalValidFrom = formData.validFrom;
    let finalValidTo = formData.validTo;

    const now = new Date();
    if (!finalValidFrom) {
      finalValidFrom = toDateTimeLocalValue(now);
    }

    if (!finalValidTo) {
      const endDate = new Date(finalValidFrom);
      endDate.setMonth(endDate.getMonth() + 6);
      finalValidTo = toDateTimeLocalValue(endDate);
    }

    const startDate = toDateSafe(finalValidFrom);
    const endDate = toDateSafe(finalValidTo);

    if (!startDate) newErrors.validFrom = "Thời gian bắt đầu không hợp lệ.";
    if (!endDate) newErrors.validTo = "Thời gian kết thúc không hợp lệ.";
    if (startDate && endDate && startDate >= endDate) {
      newErrors.timeRange = "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.";
    }

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    const conflictConfig =
      Number(formData.status) === 0 ? findOverlappedPriceConfig(finalValidFrom, finalValidTo) : null;

    if (conflictConfig) {
      setErrors({
        timeRange: `Khung thời gian bị trùng với cấu hình #${conflictConfig.id} (${formatDateDisplay(
          conflictConfig.validFrom
        )} - ${formatDateDisplay(conflictConfig.validTo)}).`,
      });
      return;
    }

    const apiPayload = {
      ...formData,
      variantId: parseInt(variantId, 10),
      validFrom: toIsoOrNull(finalValidFrom),
      validTo: toIsoOrNull(finalValidTo),
    };

    const result = await createPrice(apiPayload);
    if (result.success) {
      setErrors({});
      setFormData((prev) => ({ ...prev, validFrom: finalValidFrom, validTo: finalValidTo }));

      if (result.data && result.data.id) {
        setCreatedPriceId(result.data.id);
        fetchCalculatedPrice(result.data.id);

        setLoadingRankPreview(true);
        const rankEntries = await Promise.all(
          RANK_PREVIEW.map(async (rankMeta) => {
            try {
              const data = await fetchCalculatedPriceByRank(result.data.id, rankMeta.value);
              return [rankMeta.value, data];
            } catch (error) {
              console.error(`Khong tinh duoc gia theo rank=${rankMeta.value}`, error);
              return [rankMeta.value, null];
            }
          })
        );

        setRankPricePreview(Object.fromEntries(rankEntries));
        setLoadingRankPreview(false);
      }
    }
  };

  const previewBasePrice = formData.price;
  const previewDiscountHard = formData.discountPrice;
  const previewAfterHardDiscount = Math.max(0, previewBasePrice - previewDiscountHard);

  return (
    <div className="flex min-h-screen bg-gray-50 font-sans">
      <Sidebar
        activeTab={activeTab}
        onSelectTab={setActiveTab}
        isMobileOpen={isMobileOpen}
        setIsMobileOpen={setIsMobileOpen}
        basePath="/admin-dashboard"
      />

      <main className="flex-1 p-6 transition-all duration-300">
        <div className="max-w-7xl mx-auto">
          <div className="mb-6 flex flex-col gap-3">
            <div className="flex items-center gap-4">
              <button onClick={() => navigate(-1)} className="text-gray-500 hover:text-indigo-600">
                <ArrowBackIcon /> Quay lại
              </button>
              <h1 className="text-2xl font-bold text-gray-800">
                Thiết lập giá cho Biến thể <span className="text-indigo-600">#{variantId}</span>
              </h1>
            </div>

            <div className="flex flex-wrap gap-2">
              <button
                type="button"
                onClick={() => navigate(`/variants/${variantId}/images`)}
                className="inline-flex items-center gap-2 rounded-lg border border-teal-200 bg-white px-3 py-2 text-sm font-semibold text-teal-700 hover:bg-teal-50 transition"
              >
                <ImageIcon sx={{ fontSize: 18 }} />
                Ảnh
              </button>

              <button
                type="button"
                onClick={() => navigate(`/variants/${variantId}/option-values`)}
                className="inline-flex items-center gap-2 rounded-lg border border-cyan-200 bg-white px-3 py-2 text-sm font-semibold text-cyan-700 hover:bg-cyan-50 transition"
              >
                <OptionValueIcon sx={{ fontSize: 18 }} />
                OptionValue
              </button>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 mb-10">
            <div className="lg:col-span-2">
              <Card className="shadow-lg rounded-xl border-0 overflow-hidden">
                <div className="bg-indigo-600 p-4 text-white font-bold flex items-center gap-2">
                  <MoneyIcon /> Cấu hình giá niêm yết
                </div>

                <CardContent className="p-6 space-y-6">
                  <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    <TextField
                      label="Giá gốc (Niêm yết)"
                      name="price"
                      fullWidth
                      value={formData.price}
                      onChange={handleChange}
                      error={!!errors.price}
                      helperText={errors.price || "Nhập 10000 sẽ hiển thị 10,000"}
                      InputProps={{
                        inputComponent: NumericFormatCustom,
                        endAdornment: <span className="text-gray-400 text-xs font-bold">VND</span>,
                      }}
                    />

                    <TextField
                      label="Giảm giá cứng (Discount)"
                      name="discountPrice"
                      fullWidth
                      value={formData.discountPrice}
                      onChange={handleChange}
                      error={!!errors.discountPrice}
                      helperText={errors.discountPrice || "Số tiền giảm trực tiếp"}
                      InputProps={{
                        inputComponent: NumericFormatCustom,
                        endAdornment: <span className="text-gray-400 text-xs font-bold">VND</span>,
                      }}
                    />
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    <TextField
                      label="Hiệu lực từ"
                      name="validFrom"
                      type="datetime-local"
                      fullWidth
                      InputLabelProps={{ shrink: true }}
                      value={formData.validFrom}
                      onChange={handleChange}
                      error={!!(errors.validFrom || errors.timeRange)}
                      helperText={errors.validFrom || errors.timeRange || "Để trống sẽ lấy thời điểm hiện tại"}
                    />

                    <TextField
                      label="Hiệu lực đến"
                      name="validTo"
                      type="datetime-local"
                      fullWidth
                      InputLabelProps={{ shrink: true }}
                      value={formData.validTo}
                      onChange={handleChange}
                      error={!!(errors.validTo || errors.timeRange)}
                      helperText={errors.validTo || errors.timeRange || "Để trống hệ thống tự cộng 6 tháng"}
                    />
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    <TextField select label="Trạng thái" name="status" fullWidth value={formData.status} onChange={handleChange}>
                      <MenuItem value={0}>Đang hoạt động</MenuItem>
                      <MenuItem value={1}>Ngừng áp dụng</MenuItem>
                    </TextField>

                    <TextField label="Đơn vị tiền tệ" name="currency" fullWidth value={formData.currency} disabled />
                  </div>

                  <Button
                    variant="contained"
                    size="large"
                    fullWidth
                    onClick={handleSubmitSafe}
                    disabled={loading}
                    startIcon={<SaveIcon />}
                    className="bg-indigo-600 hover:bg-indigo-700 py-3 text-lg font-bold shadow-md"
                  >
                    {loading ? "Đang xử lý..." : "LƯU CẤU HÌNH MỚI"}
                  </Button>
                </CardContent>
              </Card>
            </div>

            <div className="lg:col-span-1">
              <div className="sticky top-6 space-y-6">
                <Card className="shadow-md rounded-xl border border-indigo-100">
                  <div className="bg-white p-4 border-b border-gray-100 font-bold text-gray-700 flex justify-between items-center">
                    <span>Xem trước tính giá</span>
                    <Chip label="Real-time" size="small" color="primary" variant="outlined" />
                  </div>

                  <CardContent className="p-0">
                    <div className="p-4 border-b border-dashed border-gray-200">
                      <div className="flex justify-between items-center mb-2">
                        <span className="text-gray-500">Giá gốc</span>
                        <span className="font-medium text-lg text-gray-800 line-through decoration-gray-400">
                          {formatCurrency(previewBasePrice)}
                        </span>
                      </div>

                      <div className="flex justify-between items-center bg-red-50 p-2 rounded text-red-700">
                        <span className="flex items-center gap-1 text-sm font-bold">
                          <DiscountIcon fontSize="small" /> Giảm giá cứng
                        </span>
                        <span className="font-bold">- {formatCurrency(previewDiscountHard)}</span>
                      </div>
                    </div>

                    <div className="p-4 bg-indigo-50">
                      <div className="flex justify-between items-center">
                        <span className="text-indigo-800 font-medium">Giá áp dụng (Base)</span>
                        <span className="font-bold text-xl text-indigo-700">{formatCurrency(previewAfterHardDiscount)}</span>
                      </div>
                    </div>

                    <div className="p-4 border-t border-gray-100 text-xs text-gray-500 bg-gray-50">
                      <p className="flex items-center gap-1 mb-1">
                        <CalendarIcon fontSize="inherit" /> Bắt đầu: <b>{formatDateDisplay(formData.validFrom || new Date())}</b>
                      </p>
                      <p className="flex items-center gap-1">
                        <CalendarIcon fontSize="inherit" /> Kết thúc: <b>{formatDateDisplay(formData.validTo)}</b>
                      </p>
                    </div>
                  </CardContent>
                </Card>

                {createdPriceId && (
                  <Fade in>
                    <Card className="shadow-xl rounded-xl border-2 border-amber-400 relative overflow-hidden">
                      <div className="absolute top-0 right-0 bg-amber-400 text-white text-xs px-2 py-1 font-bold rounded-bl-lg">
                        USER RANK PREVIEW
                      </div>
                      <CardContent className="p-5">
                        <Typography variant="h6" className="text-gray-800 font-bold mb-2 flex items-center gap-2">
                          <CalculateIcon className="text-amber-500" /> Giá khách nhìn thấy
                        </Typography>
                        <div className="text-center">
                          <div className="text-4xl font-extrabold text-green-600 mt-2 tracking-tight">
                            {calculatedData ? formatCurrency(calculatedData.price) : "..."}
                          </div>
                          {calculatedData?.appliedRank && (
                            <div className="mt-2 text-sm font-semibold text-amber-700">
                              Rank áp dụng: {calculatedData.appliedRank}
                            </div>
                          )}
                        </div>

                        <div className="mt-4 border-t border-gray-100 pt-4">
                          <p className="mb-2 text-xs font-bold uppercase tracking-wide text-gray-500">
                            Bang gia theo rank
                          </p>
                          <div className="space-y-2">
                            {RANK_PREVIEW.map((rankMeta) => {
                              const row = rankPricePreview?.[rankMeta.value];
                              return (
                                <div
                                  key={rankMeta.value}
                                  className={`rounded-lg border px-3 py-2 ${rankMeta.bg}`}
                                >
                                  <div className="flex items-center justify-between gap-2">
                                    <span className={`text-sm font-semibold ${rankMeta.color}`}>
                                      {rankMeta.label}
                                    </span>
                                    <span className="text-sm font-bold text-gray-900">
                                      {loadingRankPreview
                                        ? "..."
                                        : row?.price != null
                                        ? formatCurrency(row.price)
                                        : "Khong co du lieu"}
                                    </span>
                                  </div>
                                </div>
                              );
                            })}
                          </div>
                        </div>
                      </CardContent>
                    </Card>
                  </Fade>
                )}
              </div>
            </div>
          </div>

          <Card className="shadow-xl rounded-2xl border border-gray-200 overflow-hidden mb-10">
            <div className="bg-white p-5 border-b border-gray-200 flex justify-between items-center">
              <h3 className="font-bold text-xl text-gray-800 flex items-center gap-2">
                <HistoryIcon className="text-indigo-600" />
                Lịch sử và kế hoạch giá
              </h3>
              <span className="bg-gray-100 text-gray-600 text-xs px-3 py-1 rounded-full font-medium">
                {priceHistory ? priceHistory.length : 0} bản ghi
              </span>
            </div>

            <TableContainer component={Paper} elevation={0}>
              <Table sx={{ minWidth: 650 }} aria-label="price history table">
                <TableHead className="bg-gray-50">
                  <TableRow>
                    <TableCell className="font-bold text-gray-600">ID</TableCell>
                    <TableCell className="font-bold text-gray-600">Thời gian áp dụng</TableCell>
                    <TableCell align="right" className="font-bold text-gray-600">Giá gốc</TableCell>
                    <TableCell align="right" className="font-bold text-gray-600">Giảm giá</TableCell>
                    <TableCell align="right" className="font-bold text-gray-600">Giá bán (Base)</TableCell>
                    <TableCell align="center" className="font-bold text-gray-600">Trạng thái</TableCell>
                    <TableCell align="right" className="font-bold text-gray-600">Hành động</TableCell>
                  </TableRow>
                </TableHead>

                <TableBody>
                  {!priceHistory || priceHistory.length === 0 ? (
                    <TableRow>
                      <TableCell colSpan={7} align="center" className="py-8 text-gray-400 italic">
                        Chưa có cấu hình giá nào cho biến thể này.
                      </TableCell>
                    </TableRow>
                  ) : (
                    priceHistory.map((row) => {
                      const statusInfo = getPriceStatus(row.validFrom, row.validTo, row.status);
                      const sellPrice = row.price - row.discountPrice;

                      return (
                        <TableRow key={row.id} className="hover:bg-indigo-50/30 transition-colors">
                          <TableCell component="th" scope="row" className="font-mono text-xs text-gray-500">
                            #{row.id}
                          </TableCell>

                          <TableCell>
                            <div className="flex flex-col text-sm">
                              <span className="flex items-center gap-1 text-gray-700">
                                <TimeIcon fontSize="inherit" className="text-green-600" />
                                Từ: {formatDateDisplay(row.validFrom)}
                              </span>
                              <span className="flex items-center gap-1 text-gray-700 mt-1">
                                <TimeIcon fontSize="inherit" className="text-red-500" />
                                Đến: {formatDateDisplay(row.validTo)}
                              </span>
                            </div>
                          </TableCell>

                          <TableCell align="right" className="text-gray-500 line-through">
                            {formatCurrency(row.price)}
                          </TableCell>

                          <TableCell align="right" className="text-red-500 font-medium">
                            - {formatCurrency(row.discountPrice)}
                          </TableCell>

                          <TableCell align="right" className="font-bold text-indigo-700 text-lg">
                            {formatCurrency(sellPrice < 0 ? 0 : sellPrice)}
                          </TableCell>

                          <TableCell align="center">
                            <div className={`inline-flex items-center px-3 py-1 rounded-full text-xs font-bold border ${statusInfo.bg}`}>
                              {statusInfo.label}
                            </div>
                          </TableCell>

                          <TableCell align="right">
                            <IconButton
                              size="small"
                              color="error"
                              onClick={() => deletePrice(row.id, variantId)}
                              title="Xóa cấu hình này"
                            >
                              <DeleteIcon fontSize="small" />
                            </IconButton>
                          </TableCell>
                        </TableRow>
                      );
                    })
                  )}
                </TableBody>
              </Table>
            </TableContainer>
          </Card>
        </div>
      </main>
    </div>
  );
};

export default VariantPriceManager;
