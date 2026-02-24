import React, { useState, useMemo } from 'react';
import {
  AppBar,
  Toolbar,
  Box,
  Typography,
  Button,
  IconButton,
  Menu,
  MenuItem,
  Container,
  ListItemIcon,
  InputBase,
  Divider
} from '@mui/material';

import MenuIcon from '@mui/icons-material/Menu';
import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import SearchIcon from '@mui/icons-material/Search';

import HomeIcon from '@mui/icons-material/Home';
import ExploreIcon from '@mui/icons-material/Explore';
import ContactSupportIcon from '@mui/icons-material/ContactSupport';
import ShoppingCartIcon from '@mui/icons-material/ShoppingCart';
import ReceiptLongIcon from '@mui/icons-material/ReceiptLong';
import LogoutIcon from '@mui/icons-material/Logout';
import AccountCircleIcon from '@mui/icons-material/AccountCircle';

import useLogout from '../hooks/useLogout';
import { useAuth } from '../Context/AuthProvider';
import { useNavigate } from 'react-router-dom';

const navItems = [
  { label: 'Trang chủ', href: '/home', hasDropdown: false },
  { label: 'Khám phá', href: '/browse', hasDropdown: true },
  { label: 'Liên hệ', href: '/contact', hasDropdown: false },
];

export default function Header() {
  const [anchorUser, setAnchorUser] = useState(null);
  const [anchorMobile, setAnchorMobile] = useState(null);

  const logout = useLogout();
  const { auth } = useAuth();
  console.log(auth);
  const navigate = useNavigate();

  const displayName = useMemo(() => {
    // 1. Nếu chưa có token (chưa đăng nhập) -> Trả về chữ tùy chọn
    if (!auth?.accessToken) return 'Khách hàng';

    // 2. Nếu đã đăng nhập và có dữ liệu user 
    if (typeof auth.user === 'string' && auth.user.trim() !== '') {
      return auth.user; 
    }

    // 3. Trường hợp dự phòng nếu API không trả về user
    return 'Tài khoản của tôi';
  }, [auth]);


  return (
    <AppBar
      position="sticky"
      elevation={0}
      sx={{ 
        bgcolor: '#fdfcfb', // Màu nền hơi ngà giống ảnh mẫu
        borderBottom: '1px solid #f3f4f6' 
      }}
    >
      <Container maxWidth="xl">
        <Toolbar disableGutters sx={{ height: 80, display: 'flex', justifyContent: 'space-between', gap: 2 }}>
          
          {/* LIFT SIDE: Logo + Search */}
<Box sx={{ display: 'flex', alignItems: 'center', gap: { xs: 2, md: 4 } }}>
            
            {/* Logo Hình Ảnh */}
            <Box
              component="img"
              src="https://logo-icons.com/cdn/shop/files/3032-logo-1739063166.302.svg?v=1739221530"
              alt="UrbanStep Logo"
              onClick={() => navigate('/home')}
              sx={{ 
                height: 120, 
                width: 'auto',
                cursor: 'pointer',
                transition: 'transform 0.2s',
                '&:hover': {
                  transform: 'scale(1.05)' 
                }
              }}
            />

            {/* Search Bar (Ẩn trên mobile nhỏ) */}
            <Box
              sx={{
                display: { xs: 'none', sm: 'flex' },
                alignItems: 'center',
                bgcolor: '#ffffff',
                border: '1px solid #e5e7eb',
                borderRadius: '999px',
                px: 2,
                py: 0.75,
                width: { sm: '200px', md: '300px' },
                transition: 'all 0.3s ease',
                '&:hover, &:focus-within': {
                  borderColor: '#a855f7',
                  boxShadow: '0 0 0 2px rgba(168, 85, 247, 0.1)'
                }
              }}
            >
              <SearchIcon sx={{ color: '#9ca3af', mr: 1, fontSize: 20 }} />
              <InputBase 
                placeholder="Search products..." 
                sx={{ width: '100%', fontSize: '0.875rem', color: '#374151' }} 
              />
            </Box>
          </Box>

          {/* MIDDLE: Nav Links (Chỉ hiện trên PC) */}
          <Box sx={{ display: { xs: 'none', md: 'flex' }, alignItems: 'center', gap: 1 }}>
            {navItems.map((item) => (
              <Button
                key={item.label}
                href={item.href}
                endIcon={item.hasDropdown ? <KeyboardArrowDownIcon fontSize="small" sx={{ ml: -0.5 }} /> : null}
                sx={{
                  color: '#4b5563', // Màu xám đậm
                  fontWeight: 600,
                  fontSize: '0.9rem',
                  textTransform: 'none',
                  borderRadius: 2,
                  px: 2,
                  '&:hover': { color: '#111827', bgcolor: 'transparent' }
                }}
              >
                {item.label}
              </Button>
            ))}
          </Box>

          {/* RIGHT SIDE: Auth / Cart */}
          <Box sx={{ display: 'flex', alignItems: 'center', gap: { xs: 1, md: 2 } }}>
            
            {/* Nút Giỏ hàng */}
            <IconButton 
              sx={{ color: '#4b5563', '&:hover': { color: '#9333ea' } }}
              onClick={() => navigate('/cart')}
            >
              <ShoppingCartIcon />
            </IconButton>

            <Divider orientation="vertical" variant="middle" flexItem sx={{ display: { xs: 'none', md: 'block' }, mx: 1 }} />

            {/* Trạng thái Đăng nhập / Chưa đăng nhập */}
            {auth?.accessToken ? (
              // ĐÃ ĐĂNG NHẬP: Hiện User Menu
              <>
                <Button
                  onClick={(e) => setAnchorUser(e.currentTarget)}
                  endIcon={<KeyboardArrowDownIcon fontSize="small" />}
                  sx={{
                    color: '#111827',
                    textTransform: 'none',
                    fontWeight: 700,
                    borderRadius: '999px',
                    px: 2,
                    py: 1,
                    '&:hover': { bgcolor: '#f3f4f6' }
                  }}
                >
                  <Typography sx={{ display: { xs: 'none', sm: 'block' }, fontWeight: 600 }}>
                    Hi, {displayName}
                  </Typography>
                </Button>
                <Menu
                  anchorEl={anchorUser}
                  open={Boolean(anchorUser)}
                  onClose={() => setAnchorUser(null)}
                  PaperProps={{ sx: { mt: 1, borderRadius: 3, minWidth: 200, boxShadow: '0 10px 15px -3px rgba(0, 0, 0, 0.1)' } }}
                >
                  <MenuItem onClick={() => navigate('/order')} sx={{ py: 1.5 }}>
                    <ListItemIcon><ReceiptLongIcon fontSize="small" /></ListItemIcon> Đơn hàng của tôi
                  </MenuItem>
                  <Divider />
                  <MenuItem onClick={() => { logout(); setAnchorUser(null); }} sx={{ py: 1.5, color: '#ef4444' }}>
                    <ListItemIcon><LogoutIcon fontSize="small" sx={{ color: '#ef4444' }} /></ListItemIcon> Đăng xuất
                  </MenuItem>
                </Menu>
              </>
            ) : (
              // CHƯA ĐĂNG NHẬP: Hiện nút Login & Join for Free
              <Box sx={{ display: { xs: 'none', md: 'flex' }, alignItems: 'center', gap: 1 }}>
                <Button
                  onClick={() => navigate('/login')}
                  sx={{
                    color: '#4b5563',
                    fontWeight: 700,
                    textTransform: 'none',
                    px: 3,
                    '&:hover': { color: '#9333ea', bgcolor: 'transparent' }
                  }}
                >
                  Login
                </Button>
                <Button
                  onClick={() => navigate('/register')}
                  variant="contained"
                  disableElevation
                  sx={{
                    bgcolor: '#4f46e5', // Màu xanh tím đậm giống hình
                    color: '#fff',
                    fontWeight: 700,
                    textTransform: 'none',
                    borderRadius: '999px',
                    px: 4,
                    py: 1.2,
                    '&:hover': { bgcolor: '#4338ca' }
                  }}
                >
                  Join for Free
                </Button>
              </Box>
            )}

            {/* HAMBURGER MENU CHO MOBILE */}
            <IconButton
              onClick={(e) => setAnchorMobile(e.currentTarget)}
              sx={{ color: '#111827', display: { xs: 'inline-flex', md: 'none' } }}
            >
              <MenuIcon />
            </IconButton>

            <Menu
              anchorEl={anchorMobile}
              open={Boolean(anchorMobile)}
              onClose={() => setAnchorMobile(null)}
            >
              {navItems.map((item) => (
                <MenuItem key={item.label} onClick={() => { navigate(item.href); setAnchorMobile(null); }}>
                  {item.label}
                </MenuItem>
              ))}
              {!auth?.accessToken && (
                <>
                  <Divider />
                  <MenuItem onClick={() => navigate('/login')}>Đăng nhập</MenuItem>
                  <MenuItem onClick={() => navigate('/register')} sx={{ color: '#4f46e5', fontWeight: 'bold' }}>Đăng ký (Join for Free)</MenuItem>
                </>
              )}
            </Menu>

          </Box>
        </Toolbar>
      </Container>
    </AppBar>
  );
}