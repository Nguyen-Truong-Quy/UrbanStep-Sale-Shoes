  import React, { useState } from 'react';
  import { 
    AppBar, 
    Toolbar, 
    Typography, 
    InputBase, 
    Box, 
    Button, 
    IconButton, 
    Badge, 
    Menu, 
    MenuItem, 
    Container, 
    ThemeProvider, 
    createTheme, 
    styled,
    alpha,
    Tooltip
  } from '@mui/material';

  // Import Icons
  import SearchIcon from '@mui/icons-material/Search';
  import ShoppingCartIcon from '@mui/icons-material/ShoppingCart';
  import AccountCircleIcon from '@mui/icons-material/AccountCircle';
  import LoginIcon from '@mui/icons-material/Login';
  import PersonAddIcon from '@mui/icons-material/PersonAdd';
  import KeyboardArrowDownIcon from '@mui/icons-material/KeyboardArrowDown';
  import ContactSupportIcon from '@mui/icons-material/ContactSupport';

  // --- 1. CẤU HÌNH THEME ---
  const theme = createTheme({
    palette: {
      primary: {
        main: '#0a437f', // Màu xanh chủ đạo
      },
      secondary: {
        main: '#f50057', 
      },
      background: {
        default: '#f4f6f8',
      }
    },
    typography: {
      fontFamily: '"Roboto", "Helvetica", "Arial", sans-serif',
      button: {
        textTransform: 'none',
        fontWeight: 600,
      }
    },
    components: {
      MuiButton: {
        styleOverrides: {
          root: { borderRadius: 8 }
        }
      }
    }
  });

  // --- 2. STYLED COMPONENTS ---

  const Search = styled('div')(({ theme }) => ({
    position: 'relative',
    borderRadius: theme.shape.borderRadius,
    backgroundColor: alpha(theme.palette.common.white, 0.15),
    '&:hover': {
      backgroundColor: alpha(theme.palette.common.white, 0.25),
    },
    marginRight: 0,
    marginLeft: 0,
    width: '100%',
    [theme.breakpoints.up('sm')]: {
      width: 'auto',
      // Giảm minWidth xuống một chút để nhường chỗ cho text menu trên màn hình vừa
      minWidth: '350px', 
    },
  }));

  const SearchIconWrapper = styled('div')(({ theme }) => ({
    padding: theme.spacing(0, 2),
    height: '100%',
    position: 'absolute',
    pointerEvents: 'none',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'center',
  }));

  const StyledInputBase = styled(InputBase)(({ theme }) => ({
    color: 'inherit',
    width: '100%',
    '& .MuiInputBase-input': {
      padding: theme.spacing(1, 1, 1, 0),
      paddingLeft: `calc(1em + ${theme.spacing(4)})`,
      transition: theme.transitions.create('width'),
      width: '100%',
    },
  }));

  // Style chung cho các nút trên Header
  const navButtonStyle = {
    textTransform: 'none',
    px: 1, 
    py: 0.5, 
    height: '48px', 
    color: 'inherit',
    transition: 'all 0.3s ease',
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'flex-start',
    gap: 1.5,
    '&:hover': {
      bgcolor: alpha('#fff', 0.15),
      color: '#ffeb3b',
      '& .MuiBadge-badge': { 
        color: '#fff' 
      }
    }
  };

  // --- 3. MAIN COMPONENT ---
  export default function App() {
    const [anchorElUser, setAnchorElUser] = useState(null);

    const handleOpenUserMenu = (event) => {
      setAnchorElUser(event.currentTarget);
    };

    const handleCloseUserMenu = () => {
      setAnchorElUser(null);
    };

    return (
      <ThemeProvider theme={theme}>
        <Box sx={{ flexGrow: 1, minHeight: '100vh', bgcolor: 'background.default' }}>
          
          {/* HEADER CHÍNH */}
          <AppBar position="sticky" elevation={4}>
            <Container maxWidth="xl">
              <Toolbar disableGutters sx={{ height: 80, justifyContent: 'space-between' }}>

                {/* === 1. LOGO & TÊN THƯƠNG HIỆU === */}
                <Box sx={{ display: 'flex', alignItems: 'center', minWidth: 'fit-content' }}>
                  <Box 
                      sx={{ 
                        bgcolor: 'white', 
                        color: 'primary.main', 
                        p: 1, 
                        borderRadius: 2, 
                        mr: 1.5,
                        fontWeight: 'bold',
                        boxShadow: 2,
                        fontSize: '1.2rem'
                      }}
                    >
                      S&R
                  </Box>
                  <Box sx={{ display: { xs: 'none', sm: 'block' } }}>
                    <Typography variant="h6" noWrap component="div" sx={{ lineHeight: 1, fontWeight: 700 }}>
                      SmartManager
                    </Typography>
                    <Typography variant="caption" sx={{ color: alpha('#fff', 0.8) }}>
                      Giày dép & Phòng trọ
                    </Typography>
                  </Box>
                </Box>

                {/* === 2. THANH TÌM KIẾM (TRUNG TÂM) === */}
                <Box sx={{ flexGrow: 1, display: 'flex', justifyContent: 'center', px: 2 }}>
                  <Search sx={{ display: { xs: 'none', md: 'block' } }}>
                    <SearchIconWrapper>
                      <SearchIcon />
                    </SearchIconWrapper>
                    <StyledInputBase
                      placeholder="Tìm kiếm sản phẩm, mã phòng..."
                      inputProps={{ 'aria-label': 'search' }}
                    />
                  </Search>
                </Box>

                {/* === 3. KHU VỰC CHỨC NĂNG (BÊN PHẢI) === */}
                {/* Giảm gap xuống 3 để đảm bảo đủ chỗ cho Text trên màn hình laptop nhỏ */}
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 3, minWidth: 'fit-content' }}>
                  
                  {/* --- A. MỤC TÀI KHOẢN --- */}
                  <Box sx={{ position: 'relative' }}>
                    <Button onClick={handleOpenUserMenu} sx={navButtonStyle}>
                      <AccountCircleIcon sx={{ width: 30, height: 30 }} />
                      
                      {/* Đã đổi từ lg: 'block' sang md: 'block' để hiện chữ sớm hơn */}
                      <Box sx={{ textAlign: 'left', display: { xs: 'none', md: 'block' } }}>
                          <Typography variant="caption" display="block" sx={{ opacity: 0.9, lineHeight: 1 }}>
                              Xin chào,
                          </Typography>
                          <Typography variant="body2" sx={{ fontWeight: 700, lineHeight: 1.2 }}>
                              Đăng nhập
                          </Typography>
                      </Box>
                      <KeyboardArrowDownIcon sx={{ fontSize: '1rem', ml: 0.5 }} />
                    </Button>

                    <Menu
                      sx={{ mt: '50px' }}
                      id="menu-appbar"
                      anchorEl={anchorElUser}
                      anchorOrigin={{ vertical: 'top', horizontal: 'left' }}
                      transformOrigin={{ vertical: 'top', horizontal: 'left' }}
                      open={Boolean(anchorElUser)}
                      onClose={handleCloseUserMenu}
                      PaperProps={{
                        elevation: 0,
                        sx: {
                          overflow: 'visible',
                          filter: 'drop-shadow(0px 2px 8px rgba(0,0,0,0.32))',
                          mt: 1.5,
                          width: 280,
                          borderRadius: 2,
                          '&:before': {
                            content: '""',
                            display: 'block',
                            position: 'absolute',
                            top: 0,
                            left: 20,
                            width: 10,
                            height: 10,
                            bgcolor: 'background.paper',
                            transform: 'translateY(-50%) rotate(45deg)',
                            zIndex: 0,
                          },
                        },
                      }}
                    >
                      <Box sx={{ p: 2, textAlign: 'center' }}>
                          <Typography variant="body2" color="text.secondary" gutterBottom>
                              Vui lòng đăng nhập để quản lý.
                          </Typography>
                      </Box>
                      <MenuItem onClick={handleCloseUserMenu}><Button variant="contained" fullWidth color="warning">Đăng Nhập</Button></MenuItem>
                      <MenuItem onClick={handleCloseUserMenu}><Button variant="outlined" fullWidth>Đăng Ký</Button></MenuItem>
                    </Menu>
                  </Box>

                  {/* --- B. MỤC GIỎ HÀNG --- */}
                  <Tooltip title="Giỏ hàng">
                      <Button sx={navButtonStyle}>
                          <Badge badgeContent={0} color="error" sx={{ '& .MuiBadge-badge': { right: -3, top: 3 } }}>
                              <ShoppingCartIcon sx={{ width: 28, height: 28 }} />
                          </Badge>
                          
                          {/* Đã đổi từ lg: 'block' sang md: 'block' để hiện chữ GIỎ HÀNG */}
                          <Box sx={{ textAlign: 'left', display: { xs: 'none', md: 'block' } }}>
                              <Typography variant="caption" display="block" sx={{ opacity: 0.9, lineHeight: 1 }}>
                                  Đơn hàng
                              </Typography>
                              <Typography variant="body2" sx={{ fontWeight: 700, lineHeight: 1.2 }}>
                                  Giỏ hàng
                              </Typography>
                          </Box>
                      </Button>
                  </Tooltip>

                  {/* --- C. MỤC LIÊN HỆ --- */}
                  <Tooltip title="Liên hệ hỗ trợ">
                      <Button sx={navButtonStyle}>
                          <ContactSupportIcon sx={{ width: 28, height: 28 }} />
                          
                          {/* Đã đổi từ lg: 'block' sang md: 'block' để hiện chữ LIÊN HỆ */}
                          <Box sx={{ textAlign: 'left', display: { xs: 'none', md: 'block' } }}>
                              <Typography variant="caption" display="block" sx={{ opacity: 0.9, lineHeight: 1 }}>
                                  Hỗ trợ
                              </Typography>
                              <Typography variant="body2" sx={{ fontWeight: 700, lineHeight: 1.2 }}>
                                  Liên hệ
                              </Typography>
                          </Box>
                      </Button>
                  </Tooltip>

                </Box>

              </Toolbar>
            </Container>
          </AppBar>
        </Box>
      </ThemeProvider>
    );
  }