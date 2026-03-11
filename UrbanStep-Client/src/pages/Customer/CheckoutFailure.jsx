import React from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import Header from "../../components/header";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function CheckoutFailure() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const reason = searchParams.get("reason") || "Thanh toan that bai. Vui long thu lai.";

  return (
    <div className="min-h-screen bg-slate-50">
      <Header />
      <main className="mx-auto flex min-h-[70vh] w-full max-w-2xl items-center px-6 py-10">
        <Card className="w-full border-red-200 shadow-sm">
          <CardHeader>
            <CardTitle className="text-2xl font-bold text-red-700">Dat hang that bai</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="rounded-lg border border-red-200 bg-red-50 p-4 text-red-700">{reason}</div>
            <div className="flex gap-3">
              <Button className="bg-blue-600 hover:bg-blue-700" onClick={() => navigate("/cart")}>
                Quay lai gio hang
              </Button>
              <Button variant="outline" onClick={() => navigate("/home")}>
                Ve trang chu
              </Button>
            </div>
          </CardContent>
        </Card>
      </main>
    </div>
  );
}

