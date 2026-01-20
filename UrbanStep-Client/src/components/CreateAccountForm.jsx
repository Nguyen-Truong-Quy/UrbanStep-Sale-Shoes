import { useState } from "react";
import "../styles/CreateAccountForm.css";

export function CreateAccountForm({ onAccountCreated }) {
  const [form, setForm] = useState({
    email: "",
    pass: "",
    idRole: 1,
    username: "",
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm({
      ...form,
      [name]: name === "idRole" ? parseInt(value) : value,
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      await onAccountCreated({
        email: form.email,
        pass: form.pass,
        idRole: form.idRole,
        username: form.username,
      });
      setForm({ email: "", pass: "", idRole: 1, username: "" });
      alert("Tạo account thành công!");
    } catch (err) {
      setError(err.message || "Lỗi khi tạo account");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="create-account-form">
      <h2>Tạo Account Mới</h2>
      {error && <div className="error-message">{error}</div>}
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label htmlFor="username">Username:</label>
          <input
            type="text"
            id="username"
            name="username"
            value={form.username}
            onChange={handleChange}
            placeholder="Nhập username"
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="email">Email:</label>
          <input
            type="email"
            id="email"
            name="email"
            value={form.email}
            onChange={handleChange}
            placeholder="Nhập email"
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="pass">Mật khẩu:</label>
          <input
            type="password"
            id="pass"
            name="pass"
            value={form.pass}
            onChange={handleChange}
            placeholder="Nhập mật khẩu"
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="idRole">Vai trò:</label>
          <select
            id="idRole"
            name="idRole"
            value={form.idRole}
            onChange={handleChange}
          >
            <option value={1}>Admin</option>
            <option value={2}>User</option>
            <option value={3}>Staff</option>
          </select>
        </div>

        <button type="submit" disabled={loading}>
          {loading ? "Đang tạo..." : "Tạo Account"}
        </button>
      </form>
    </div>
  );
}
