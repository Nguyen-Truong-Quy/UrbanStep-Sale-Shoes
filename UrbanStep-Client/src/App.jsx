import React from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { AuthProvider } from './Context/AuthProvider'; 

//authu
import LoginPage from './pages/Auth/LoginPage'; 

//Account
import  CustomerManagement from './pages/Admin/Account/CustomerManagement'

//Dashbroadd
import AdminDashboard from './pages/Admin/Dashbroad/AdminDashboard';

import PersistLogin from './components/PersistLogin';

//Product
import ProductVariantPage from './pages/Admin/Product/ProductVariantPage';   
import VariantImagesPage from './pages/Admin/Product/VariantImagesPage';
import VariantPriceManager from './pages/Admin/Product/VariantPriceManager';
import { Login } from '@mui/icons-material';
import RegisterPage from './pages/Auth/RegisterPage';

  

export default function App() {
  return (
    // 1. Phải có Router bọc ngoài cùng để dùng useNavigate
    <BrowserRouter>
      {/* 2. Phải có AuthProvider để dùng context lưu token */}
        <AuthProvider>
          
          <Routes>
             {/* Default = LoginPage */}


             <Route path="/" element={<LoginPage />} />
            <Route path="/login" element={<LoginPage />} />

            <Route path="/register" element={<RegisterPage />} />
            
            <Route element = {<PersistLogin/>}>

                {/* Admin Route Path*/}
               <Route path="/admin-dashboard" element={<AdminDashboard />} />  

               {/* Product Variant Route Path */}
               <Route path="/product-variants" element={<ProductVariantPage />} />

               <Route path="/variants/:variantId/images" element={<VariantImagesPage />} />

                <Route path="/variants/:variantId/price-manager" element={<VariantPriceManager />} />

                <Route path="/admin-dashboard" element={<AdminDashboard />} />  
               
                <Route path="/admin/customers" element={<CustomerManagement />} />

            </Route>

          </Routes>

        </AuthProvider>
    </BrowserRouter>
  );
}