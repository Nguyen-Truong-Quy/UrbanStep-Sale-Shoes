import React from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import Header from "../../components/header";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { customerCheckoutApi } from "../../api/customerCheckout";
import { useAuth } from "../../Context/AuthProvider";
import useRefreshToken from "../../hooks/useRefreshToken";

export default function CheckoutSuccess() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const { auth } = useAuth();
  const refresh = useRefreshToken();

  const [loading, setLoading] = React.useState(true);
  const [error, setError] = React.useState("");
  const [order, setOrder] = React.useState(null);

  const orderId = Number(searchParams.get("orderId"));

  const formatPrice = (price) =>
    new Intl.NumberFormat("vi-VN", { style: "currency", currency: "VND" }).format(Number(price) || 0);

  React.useEffect(() => {
    const run = async () => {
      if (!Number.isInteger(orderId) || orderId <= 0) {
        setError("Order ID khong hop le.");
        setLoading(false);
        return;
      }

      try {
        const accessToken = auth?.accessToken || (await refresh())?.accessToken || "";
        const res = await customerCheckoutApi.getOrderDetails(orderId, accessToken);
        setOrder(res.data);
      } catch (err) {
        setError(err?.response?.data?.message || "Khong the tai chi tiet don hang.");
      } finally {
        setLoading(false);
      }
    };

    run();
  }, [auth?.accessToken, orderId, refresh]);

  return (
    <div className="min-h-screen bg-slate-50">
      <Header />
      <main className="mx-auto w-full max-w-4xl px-6 py-10">
        <Card className="border-emerald-200 shadow-sm">
          <CardHeader>
            <CardTitle className="text-2xl font-bold text-emerald-700">Dat hang thanh cong</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            {loading && <p className="text-slate-600">Dang tai thong tin don hang...</p>}

            {!loading && error && (
              <div className="rounded-lg border border-red-200 bg-red-50 p-4 text-red-700">{error}</div>
            )}

            {!loading && !error && order && (
              <div className="space-y-4">
                <div className="rounded-lg border border-slate-200 bg-white p-4 text-sm">
                  <p>
                    <span className="font-semibold">Ma don:</span> #{order.orderID}
                  </p>
                  <p>
                    <span className="font-semibold">Thoi gian:</span>{" "}
                    {order.orderTime ? new Date(order.orderTime).toLocaleString("vi-VN") : "-"}
                  </p>
                  <p>
                    <span className="font-semibold">Tong thanh toan:</span> {formatPrice(order.grandTotal)}
                  </p>
                </div>

                <div className="space-y-3">
                  {(order.details || []).map((item, idx) => (
                    <div key={`${item.productVariantID}-${idx}`} className="flex items-center gap-3 rounded-lg border border-slate-200 bg-white p-3">
                      <img
                        src={item.imageUrl}
                        alt={item.name}
                        className="h-14 w-14 rounded-md border border-slate-200 object-cover"
                      />
                      <div className="flex-1">
                        <p className="font-semibold text-slate-800">{item.name}</p>
                        <p className="text-xs text-slate-500">{item.optionSummary}</p>
                      </div>
                      <div className="text-right text-sm">
                        <p>x{item.quantity}</p>
                        <p className="font-semibold">{formatPrice(item.unitPrice)}</p>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            <div className="flex gap-3 pt-2">
              <Button className="bg-blue-600 hover:bg-blue-700" onClick={() => navigate("/home")}>
                Ve trang chu
              </Button>
              <Button variant="outline" onClick={() => navigate("/cart")}>
                Quay lai gio hang
              </Button>
            </div>
          </CardContent>
        </Card>
      </main>
    </div>
  );
}

