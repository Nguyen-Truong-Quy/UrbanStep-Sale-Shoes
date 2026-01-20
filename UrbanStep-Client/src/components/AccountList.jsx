import "../styles/AccountList.css";

export function AccountList({ accounts, loading, onDelete }) {
  if (loading) {
    return <div className="loading">Đang tải dữ liệu...</div>;
  }

  if (!accounts || accounts.length === 0) {
    return <div className="empty">Không có account nào</div>;
  }

  return (
    <div className="account-list">
      <h2>Danh sách Account</h2>
      <table className="accounts-table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Username</th>
            <th>Email</th>
            <th>Vai trò</th>
            <th>Hành động</th>
          </tr>
        </thead>
        <tbody>
          {accounts.map((account) => (
            <tr key={account.idAccount}>
              <td>{account.idAccount}</td>
              <td>{account.username || "N/A"}</td>
              <td>{account.email}</td>
              <td>
                {account.idRole === 1
                  ? "Admin"
                  : account.idRole === 2
                  ? "User"
                  : "Staff"}
              </td>
              <td>
                <button
                  className="btn-delete"
                  onClick={() => {
                    if (
                      window.confirm(
                        `Bạn có chắc muốn xóa account ${account.email}?`
                      )
                    ) {
                      onDelete(account.idAccount);
                    }
                  }}
                >
                  Xóa
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
