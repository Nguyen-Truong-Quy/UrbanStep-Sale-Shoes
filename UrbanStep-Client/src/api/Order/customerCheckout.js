import axios from "../../config/axios";

const authConfig = (accessToken) => (
  accessToken
    ? { headers: { Authorization: `Bearer ${accessToken}` } }
    : {}
);

export const customerCheckoutApi = {
  checkoutCod: (accessToken, body = {}) => {
    return axios.post("/orders/checkout-cod", body, authConfig(accessToken));
  },
  getOrderDetails: (orderId, accessToken) => {
    return axios.get(`/orders/${orderId}`, authConfig(accessToken));
  }
};

