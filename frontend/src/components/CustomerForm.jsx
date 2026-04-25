import React, { useState, useRef } from "react";
import SignaturePad from "./SignaturePad";

const API_URL = `${process.env.REACT_APP_BASE_URL}/customer`;
const emptyForm = {
  firstName: "",
  lastName: "",
  email: "",
  phoneNumber: "",
};

function CustomerForm({ onSuccess }) {
  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState({});
  const [submitting, setSubmitting] = useState(false);
  const [serverError, setServerError] = useState(null);
  const sigRef = useRef(null);

  const validate = () => {
    const e = {};
    if (!form.firstName.trim()) e.firstName = "First name is required.";
    if (!form.lastName.trim()) e.lastName = "Last name is required.";
    if (!form.email.trim() || !/\S+@\S+\.\S+/.test(form.email))
      e.email = "A valid email address is required.";
    if (!/^(\+?63|0)9\d{9}$/.test(form.phoneNumber.trim()))
      e.phoneNumber =
        "Enter a valid PH mobile number (e.g. 09XXXXXXXXX or +639XXXXXXXXX).";
    return e;
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
    setErrors((prev) => ({ ...prev, [name]: undefined }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setServerError(null);

    const validationErrors = validate();
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors);
      return;
    }

    const signature = sigRef.current?.getSignature() ?? null;

    setSubmitting(true);
    try {
      const response = await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ ...form, signature }),
      });

      if (!response.ok) {
        const body = await response.json().catch(() => ({}));
        throw new Error(body.message || `Server error: ${response.status}`);
      }

      const customer = await response.json();
      onSuccess(customer);
    } catch (err) {
      setServerError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  const inputStyle = (field) => ({
    display: "block",
    width: "100%",
    padding: "8px",
    marginTop: "4px",
    marginBottom: errors[field] ? "4px" : "16px",
    border: errors[field] ? "1px solid #c00" : "1px solid #ccc",
    borderRadius: "4px",
    fontSize: "14px",
    boxSizing: "border-box",
  });

  return (
    <form
      onSubmit={handleSubmit}
      style={{ maxWidth: "520px", margin: "0 auto" }}
    >
      <h2 style={{ marginBottom: "24px" }}>Customer Registration</h2>

      {serverError && (
        <p
          style={{
            color: "#c00",
            marginBottom: "16px",
            padding: "8px",
            background: "#fff0f0",
            borderRadius: "4px",
          }}
        >
          {serverError}
        </p>
      )}

      <label>
        First Name
        <input
          name="firstName"
          value={form.firstName}
          onChange={handleChange}
          style={inputStyle("firstName")}
        />
      </label>
      {errors.firstName && (
        <p style={{ color: "#c00", marginBottom: "16px", fontSize: "13px" }}>
          {errors.firstName}
        </p>
      )}

      <label>
        Last Name
        <input
          name="lastName"
          value={form.lastName}
          onChange={handleChange}
          style={inputStyle("lastName")}
        />
      </label>
      {errors.lastName && (
        <p style={{ color: "#c00", marginBottom: "16px", fontSize: "13px" }}>
          {errors.lastName}
        </p>
      )}

      <label>
        Email
        <input
          name="email"
          type="email"
          value={form.email}
          onChange={handleChange}
          style={inputStyle("email")}
        />
      </label>
      {errors.email && (
        <p style={{ color: "#c00", marginBottom: "16px", fontSize: "13px" }}>
          {errors.email}
        </p>
      )}

      <label>
        Phone Number
        <input
          name="phoneNumber"
          value={form.phoneNumber}
          onChange={handleChange}
          style={inputStyle("phoneNumber")}
        />
      </label>
      {errors.phoneNumber && (
        <p style={{ color: "#c00", marginBottom: "16px", fontSize: "13px" }}>
          {errors.phoneNumber}
        </p>
      )}

      <div style={{ marginBottom: "24px" }}>
        <label style={{ display: "block", marginBottom: "8px" }}>
          Signature
        </label>
        <SignaturePad ref={sigRef} width={500} height={150} />
        <button
          type="button"
          onClick={() => sigRef.current?.clear()}
          style={{
            marginTop: "6px",
            fontSize: "12px",
            padding: "4px 10px",
            cursor: "pointer",
          }}
        >
          Clear Signature
        </button>
      </div>

      <button
        type="submit"
        disabled={submitting}
        style={{
          width: "100%",
          padding: "10px",
          background: submitting ? "#999" : "#0066cc",
          color: "#fff",
          border: "none",
          borderRadius: "4px",
          fontSize: "16px",
          cursor: submitting ? "not-allowed" : "pointer",
        }}
      >
        {submitting ? "Registering..." : "Register Customer"}
      </button>
    </form>
  );
}

export default CustomerForm;
