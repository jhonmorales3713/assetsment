import { useRef, useState } from "react";
import SignatureCanvas from "react-signature-canvas";

const API_URL = "http://localhost:5041/api/customers";

function CustomerForm() {
  const sigRef = useRef();

  const [form, setForm] = useState({
    firstName: "",
    lastName: "",
    email: "",
    phoneNumber: "",
  });

  const [success, setSuccess] = useState(false);

  const handleChange = (e) => {
    setForm({
      ...form,
      [e.target.name]: e.target.value,
    });
  };
  const submit = async () => {
    if (!form.firstName.trim()) {
      alert("First name is required");
      return;
    }

    if (!form.lastName.trim()) {
      alert("Last name is required");
      return;
    }

    if (!form.email.trim()) {
      alert("Email is required");
      return;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailRegex.test(form.email)) {
      alert("Invalid email format");
      return;
    }

    if (!form.phoneNumber.trim()) {
      alert("Phone number required");
      return;
    }

    if (sigRef.current.isEmpty()) {
      alert("Please provide signature");
      return;
    }

    const signature = sigRef.current.getCanvas().toDataURL();

    const payload = { ...form, signature };

    await fetch(API_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });

    setSuccess(true);
  };

  if (success) {
    return (
      <div className="success">
        <h2>✅ Customer Registered</h2>
        <p>The onboarding process was successful.</p>
      </div>
    );
  }

  return (
    <div className="card">
      <input
        name="firstName"
        placeholder="First Name"
        onChange={handleChange}
      />

      <input name="lastName" placeholder="Last Name" onChange={handleChange} />

      <input name="email" placeholder="Email" onChange={handleChange} />

      <input
        name="phoneNumber"
        placeholder="Phone Number"
        onChange={handleChange}
      />

      <h3>Signature</h3>

      <SignatureCanvas
        ref={sigRef}
        penColor="black"
        canvasProps={{
          width: 400,
          height: 150,
          className: "signature",
        }}
      />

      <div className="buttons">
        <button onClick={() => sigRef.current.clear()}>Clear</button>

        <button onClick={submit}>Register Customer</button>
      </div>
    </div>
  );
}

export default CustomerForm;
