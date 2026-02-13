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
  ListItemIcon
} from '@mui/material';

import MenuIcon from '@mui/icons-material/Menu';
import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
import AccountCircleIcon from '@mui/icons-material/AccountCircle';

import HomeIcon from '@mui/icons-material/Home';
import ExploreIcon from '@mui/icons-material/Explore';
import ContactSupportIcon from '@mui/icons-material/ContactSupport';
import ShoppingCartIcon from '@mui/icons-material/ShoppingCart';
import ReceiptLongIcon from '@mui/icons-material/ReceiptLong';
import LogoutIcon from '@mui/icons-material/Logout';

import useLogout from '../hooks/useLogout';
import { useAuth } from '../Context/AuthProvider';

const navItems = [
  { label: 'Trang chủ', href: '/home', icon: <HomeIcon fontSize="small" /> },
  { label: 'Khám phá', href: '/browse', icon: <ExploreIcon fontSize="small" /> },
  { label: 'Liên hệ', href: '/contact', icon: <ContactSupportIcon fontSize="small" /> },
  { label: 'Giỏ hàng', href: '/cart', icon: <ShoppingCartIcon fontSize="small" /> }
];

export default function Header() {
  const [anchorUser, setAnchorUser] = useState(null);
  const [anchorMobile, setAnchorMobile] = useState(null);

  const logout = useLogout();
  const { auth } = useAuth();

  const displayName = useMemo(() => {
    if (!auth?.accessToken) return 'Tài khoản';

    if (typeof auth.user === 'string' && auth.user.trim() !== '') {
      return auth.user.includes('@')
        ? auth.user.split('@')[0]   
        : auth.user;               
    }

    return 'Tài khoản';
  }, [auth]);

  return (
    <AppBar
      position="sticky"
      elevation={0}
      sx={{ bgcolor: '#ffffff', borderBottom: '1px solid #e5e7eb' }}
    >
      <Container maxWidth="xl">
        <Toolbar sx={{ height: 72, display: 'flex', justifyContent: 'space-between' }}>
          
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
            <Box
              sx={{
                width: 36,
                height: 36,
                bgcolor: '#2563eb',
                color: 'white',
                borderRadius: 2,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontWeight: 800,
                fontSize: 14
              }}
            >
              US
            </Box>

            <Typography
              fontWeight={700}
              color="#1f2937"
              sx={{ display: { xs: 'none', sm: 'block' } }}
            >
              UrbanStep
            </Typography>
          </Box>

          <Box sx={{ display: { xs: 'none', md: 'flex' }, gap: 0.5 }}>
            {navItems.map((item) => (
              <Button
                key={item.label}
                href={item.href}
                startIcon={item.icon}
                sx={{
                  color: '#2563eb',
                  fontWeight: 600,
                  textTransform: 'none',
                  borderRadius: 2,
                  px: 2,
                  '&:hover': { bgcolor: '#eff6ff' }
                }}
              >
                {item.label}
              </Button>
            ))}
          </Box>

          <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5 }}>
            
            <Button
              onClick={(e) => setAnchorUser(e.currentTarget)}
              startIcon={<AccountCircleIcon />}
              endIcon={<KeyboardArrowDownIcon fontSize="small" />}
              sx={{
                color: '#2563eb',
                textTransform: 'none',
                fontWeight: 600,
                borderRadius: 2,
                px: 1.5,
                '&:hover': { bgcolor: '#eff6ff' }
              }}
            >
              <Typography sx={{ display: { xs: 'none', sm: 'block' } }}>
                {displayName}
              </Typography>
            </Button>

            <Menu
              anchorEl={anchorUser}
              open={Boolean(anchorUser)}
              onClose={() => setAnchorUser(null)}
              anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
              transformOrigin={{ vertical: 'top', horizontal: 'right' }}
            >
              {auth?.accessToken && (
                <MenuItem component="a" href="/order">
                  <ListItemIcon>
                    <ReceiptLongIcon fontSize="small" />
                  </ListItemIcon>
                  Đơn hàng của tôi
                </MenuItem>
              )}

              {auth?.accessToken ? (
                <MenuItem
                  onClick={() => {
                    logout();
                    setAnchorUser(null);
                  }}
                >
                  <ListItemIcon>
                    <LogoutIcon fontSize="small" />
                  </ListItemIcon>
                  Đăng xuất
                </MenuItem>
              ) : (
                <MenuItem component="a" href="/login">
                  Đăng nhập
                </MenuItem>
              )}
            </Menu>

            <IconButton
              onClick={(e) => setAnchorMobile(e.currentTarget)}
              sx={{ color: '#2563eb', display: { xs: 'inline-flex', md: 'none' } }}
            >
              <MenuIcon />
            </IconButton>

            <Menu
              anchorEl={anchorMobile}
              open={Boolean(anchorMobile)}
              onClose={() => setAnchorMobile(null)}
              anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
              transformOrigin={{ vertical: 'top', horizontal: 'right' }}
            >
              {navItems.map((item) => (
                <MenuItem
                  key={item.label}
                  component="a"
                  href={item.href}
                  onClick={() => setAnchorMobile(null)}
                >
                  <ListItemIcon>{item.icon}</ListItemIcon>
                  {item.label}
                </MenuItem>
              ))}
            </Menu>

          </Box>
        </Toolbar>
      </Container>
    </AppBar>
  );
}
