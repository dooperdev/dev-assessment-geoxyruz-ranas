import { useState } from "react";
import CustomerForm from "./components/CustomerForm";
import ConfirmationMessage from "./components/ConfirmationMessage";

function App() {
  const [registeredCustomer, setRegisteredCustomer] = useState(null);

  const containerStyle = {
    fontFamily: "system-ui, sans-serif",
    maxWidth: "600px",
    margin: "40px auto",
    padding: "0 16px",
  };

  return (
    <div style={containerStyle}>
      <h1
        style={{ textAlign: "center", marginBottom: "32px", color: "#1a202c" }}
      >
        Customer Onboarding
      </h1>

      {registeredCustomer ? (
        <ConfirmationMessage
          customer={registeredCustomer}
          onRegisterAnother={() => setRegisteredCustomer(null)}
        />
      ) : (
        <CustomerForm onSuccess={setRegisteredCustomer} />
      )}
    </div>
  );
}

export default App;
