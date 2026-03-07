import axios from "axios";

const BASE_URL = "http://localhost:5000/api/products";

export const getAllProducts = async () => {
  const response = await axios.get(BASE_URL);
  return response.data;
};

export const createProduct = async (productData) => {
  const response = await axios.post(BASE_URL, productData);
  return response.data;
};

export const updateProduct = async (id, productData) => {
  const response = await axios.put(`${BASE_URL}/${id}`, productData);
  return response.data;
};

export const deleteProduct = async (id, deleteInput) => {
  const response = await axios.delete(`${BASE_URL}/${id}`, {
    data: deleteInput,
  });
  return response.data;
};

export const deleteProductPermanent = async (id, deleteInput) => {
  const response = await axios.delete(`${BASE_URL}/${id}/permanent`, {
    data: deleteInput,
  });
  return response.data;
};
