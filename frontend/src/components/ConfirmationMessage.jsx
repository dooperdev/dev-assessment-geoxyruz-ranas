import React from "react";

function ConfirmationMessage({ customer, onRegisterAnother }) {
  return (
    <div style={{ maxWidth: "520px", margin: "0 auto", textAlign: "center" }}>
      <div
        style={{
          background: "#f0fff4",
          border: "1px solid #38a169",
          borderRadius: "8px",
          padding: "32px",
          marginBottom: "24px",
        }}
      >
        <h2 style={{ color: "#276749", marginBottom: "8px" }}>
          Registration Successful!
        </h2>
        <p style={{ color: "#2f855a" }}>
          Welcome,{" "}
          <strong>
            {customer.firstName} {customer.lastName}
          </strong>
          . Your account has been created.
        </p>
      </div>

      <table
        style={{
          width: "100%",
          borderCollapse: "collapse",
          textAlign: "left",
          marginBottom: "24px",
        }}
      >
        <tbody>
          {[
            ["ID", customer.id],
            ["First Name", customer.firstName],
            ["Last Name", customer.lastName],
            ["Email", customer.email],
            ["Phone", customer.phoneNumber],
            ["Registered", new Date(customer.dateCreated).toLocaleString()],
          ].map(([label, value]) => (
            <tr key={label} style={{ borderBottom: "1px solid #eee" }}>
              <td
                style={{
                  padding: "8px",
                  fontWeight: "bold",
                  width: "40%",
                  color: "#555",
                }}
              >
                {label}
              </td>
              <td style={{ padding: "8px", wordBreak: "break-all" }}>
                {value}
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {customer.signature && (
        <div style={{ marginBottom: "24px" }}>
          <p style={{ fontWeight: "bold", marginBottom: "8px" }}>
            Signature on file:
          </p>
          <img
            src={customer.signature}
            alt="Customer signature"
            style={{
              border: "1px solid #ccc",
              borderRadius: "4px",
              maxWidth: "100%",
            }}
          />
        </div>
      )}

      <button
        onClick={onRegisterAnother}
        style={{
          padding: "10px 24px",
          background: "#0066cc",
          color: "#fff",
          border: "none",
          borderRadius: "4px",
          fontSize: "16px",
          cursor: "pointer",
        }}
      >
        Register Another Customer
      </button>
    </div>
  );
}

export default ConfirmationMessage;
