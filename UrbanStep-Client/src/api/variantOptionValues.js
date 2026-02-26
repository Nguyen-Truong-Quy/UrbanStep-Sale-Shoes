// src/api/variantOptionValues.js
import axios from "../config/axios";

const variantOptionValuesApi = {
  // GET: /variant-option-values/by-variant/{variantId}
  getByVariantId: async (variantId, accessToken) => {
    return await axios.get(`/variant-option-values/by-variant/${variantId}`, {
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },

  // GET: /variant-option-values/by-key?variantId=1&optionalValueId=2
  getByCompositeKey: async (variantId, optionalValueId, accessToken) => {
    return await axios.get(`/variant-option-values/by-key`, {
      params: { variantId, optionalValueId },
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },

  // POST: /variant-option-values
  create: async (data, accessToken) => {
    return await axios.post(`/variant-option-values`, data, {
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },

  // PUT: /variant-option-values/{id}
  // body là number variantId (theo controller của bạn)
  updateVariantIdById: async (id, variantId, accessToken) => {
    return await axios.put(`/variant-option-values/${id}`, variantId, {
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },

  // DELETE: /variant-option-values/{id}
  deleteById: async (id, accessToken) => {
    return await axios.delete(`/variant-option-values/${id}`, {
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },

  // DELETE: /variant-option-values/by-key?variantId=1&optionalValueId=2
  deleteByCompositeKey: async (variantId, optionalValueId, accessToken) => {
    return await axios.delete(`/variant-option-values/by-key`, {
      params: { variantId, optionalValueId },
      headers: { Authorization: `Bearer ${accessToken}` },
    });
  },
};

export default variantOptionValuesApi;
