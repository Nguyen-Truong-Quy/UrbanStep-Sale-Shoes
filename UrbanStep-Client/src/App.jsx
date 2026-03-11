import React from 'react';
import { BrowserRouter, Routes, Route, useLocation } from 'react-router-dom';
import { AnimatePresence } from 'framer-motion';
import { AuthProvider } from './Context/AuthProvider'; 

// Auth
import LoginPage from './pages/Auth/LoginPage'; 
import CustomerHome from './pages/Customer/Home';
import CustomerProductDetail from './pages/Customer/ProductDetail';

// Account
import CustomerManagement from './pages/Admin/Account/CustomerManagement';

// Dashboard
import AdminDashboard from './pages/Admin/Dashbroad/AdminDashboard';
import PersistLogin from './components/PersistLogin';

// Product
import ProductVariantPage from './pages/Admin/Product/ProductVariantPage';   
import VariantImagesPage from './pages/Admin/Product/VariantImagesPage';
import VariantPriceManager from './pages/Admin/Product/VariantPriceManager';
import VariantOptionValuesPage from './pages/Admin/Product/variant-option-values/VariantOptionValuesPage';
import ProductDetailsPage from './pages/Admin/Product/ProductDetailsPage';


//Customer
import Home from './pages/Customer/Home';
import Cart from './pages/Customer/Cart';
import CheckoutSuccess from './pages/Customer/CheckoutSuccess';
import CheckoutFailure from './pages/Customer/CheckoutFailure';
import MyOrders from './pages/Customer/MyOrders';

// --- COMPONENT CHỨA LOGIC CHUYỂN TRANG ---
const AppRoutes = () => {
  const location = useLocation();

  return (
    <AnimatePresence mode="wait">
      <Routes location={location} key={location.pathname}>
        <Route path="/" element={<LoginPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/browse" element={<CustomerHome />} />
        <Route path="/productdetail" element={<CustomerProductDetail />} />
        
        <Route element={<PersistLogin />}>
        {/* TRANG CUSTOMER */}
        <Route path="/home" element={<Home />} />
        <Route path="/cart" element={<Cart />} />
        <Route path="/order" element={<MyOrders />} />
        <Route path="/checkout/success" element={<CheckoutSuccess />} />
        <Route path="/checkout/failure" element={<CheckoutFailure />} />

        {/* Các trang Admin ... */}
          <Route path="/admin-dashboard" element={<AdminDashboard />} />  
          <Route path="/product-variants" element={<ProductVariantPage />} />
          <Route path="/products/:productId/details" element={<ProductDetailsPage />} />
          <Route path="/variants/:variantId/images" element={<VariantImagesPage />} />
          <Route path="/variants/:variantId/price-manager" element={<VariantPriceManager />} />
          <Route path="/variants/:variantId/option-values" element={<VariantOptionValuesPage />} />
          <Route path="/admin/customers" element={<CustomerManagement />} />
        </Route>
      </Routes>
    </AnimatePresence>
  );
};

export default function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <AppRoutes />
      </AuthProvider>
    </BrowserRouter>
  );
}
