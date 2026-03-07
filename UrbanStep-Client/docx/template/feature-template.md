# Feature Template (FE)

## Muc tieu
Template nhanh de tao mot feature theo style codebase hien tai.

## 1. Tao API module
File: `src/api/<resource>.js`

```js
import axios from "../config/axios";

const BASE_URL = "/<resource>";

export const getAll = async () => (await axios.get(BASE_URL)).data;
export const createOne = async (payload) => (await axios.post(BASE_URL, payload)).data;
export const updateOne = async (id, payload) => (await axios.put(`${BASE_URL}/${id}`, payload)).data;
export const deleteOne = async (id) => (await axios.delete(`${BASE_URL}/${id}`)).data;
```

## 2. Tao hook
File: `src/hooks/use<Resource>.js`

```js
import { useCallback, useEffect, useState } from "react";
import { getAll, createOne, updateOne, deleteOne } from "@/api/<resource>";

export default function useResource() {
  const [items, setItems] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    try {
      const data = await getAll();
      setItems(Array.isArray(data) ? data : []);
      setError(null);
    } catch (err) {
      setError(err?.response?.data?.message || err.message || "Request failed");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    refresh();
  }, [refresh]);

  return { items, loading, error, refresh, createOne, updateOne, deleteOne };
}
```

## 3. Tao page
File: `src/pages/<Area>/<Feature>Page.jsx`

```jsx
import useResource from "@/hooks/useResource";

export default function FeaturePage() {
  const { items, loading, error, refresh } = useResource();

  if (loading) return <div>Dang tai...</div>;

  return (
    <div>
      {error && <p>{error}</p>}
      <button onClick={refresh}>Reload</button>
      {items.map((item) => (
        <div key={item.id}>{item.name}</div>
      ))}
    </div>
  );
}
```

## Checklist truoc khi merge
- Da tach request layer ra `api/`.
- Da tach state/business ra `hook`.
- Da xu ly loading/error.
- Da dung convention import va naming trong docx.
