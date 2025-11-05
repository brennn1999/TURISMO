
const BASE_URL = "https://localhost:7001/swagger/index.html"; 

export async function getReservas() {
  const res = await fetch(`${BASE_URL}/api/reservas`, { mode: "cors" });
  if (!res.ok) throw new Error(`GET /reservas → ${res.status}`);
  return res.json();
}

export async function getClientes() {
    const res = await fetch(`${BASE_URL}/api/clientes`, { mode: "cors" });
    if (!res.ok) throw new Error("Error GET clientes");
    return res.json();
  }
  console.log("[api.js] BASE_URL:", BASE_URL);