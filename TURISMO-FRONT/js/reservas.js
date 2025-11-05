// js/reservas.js
import { getReservas, getClientes } from "./api.js";
console.log("[reservas.js] módulo cargado");

const $ = (s) => document.querySelector(s);

// SELECTS
const cboClienteFiltro = $("#resClienteFiltro");
const cboClienteCab    = $("#resCliente");

// TABLA
const tbody = document.querySelector("#tblReservas tbody");

function td(v) {
  const c = document.createElement("td");
  c.textContent = v ?? "—";
  return c;
}

function addOption(sel, value, text){
  const o = document.createElement("option");
  o.value = value;
  o.textContent = text;
  sel.appendChild(o);
}

async function cargarClientes() {
  console.log("[reservas.js] cargarClientes()");
  try {
    const clientes = await getClientes();
    console.log("[reservas.js] clientes =", clientes);

    // limpiar (dejar la 1ra opción)
    [...cboClienteFiltro.querySelectorAll("option")].forEach((o,i)=>{ if(i>0) o.remove(); });
    [...cboClienteCab.querySelectorAll("option")].forEach((o,i)=>{ if(i>0) o.remove(); });

    clientes.forEach(c => {
      const id   = c.idCliente ?? c.IdCliente ?? c.id;
      const nom  = c.nombre   ?? c.Nombre;
      const ape  = c.apellido ?? c.Apellido;
      const label = [nom, ape].filter(Boolean).join(" ") || `Cliente ${id}`;
      addOption(cboClienteFiltro, id, label);
      addOption(cboClienteCab, id, label);
    });

  } catch (e) {
    console.error("[reservas.js] Error cargando clientes:", e);
  }
}

async function cargarReservas() {
  console.log("[reservas.js] cargarReservas()");
  tbody.innerHTML = `<tr><td colspan="7" style="text-align:center;">Cargando...</td></tr>`;
  try {
    const data = await getReservas();
    console.log("[reservas.js] reservas =", data);

    tbody.innerHTML = "";
    if (!Array.isArray(data) || !data.length) {
      tbody.innerHTML = `<tr><td colspan="7" style="text-align:center;">Sin datos</td></tr>`;
      return;
    }

    data.forEach(r => {
      const tr = document.createElement("tr");
      tr.append(
        td(r.idReserva ?? r.IdReserva),
        td(r.fechaCheckin ?? r.fecha ?? r.Fecha),
        td(r.idCliente   ?? r.IdCliente),
        td(r.estado      ?? r.idEstadoReserva ?? r.Estado),
        td(r.total       ?? r.Total),
        td("🖊")
      );
      tbody.appendChild(tr);
    });

  } catch (e) {
    tbody.innerHTML = `<tr><td colspan="7" style="color:#b00;">${e?.message ?? "Error"}</td></tr>`;
    console.error("[reservas.js] Error cargando reservas:", e);
  }
}

// init sin top-level await
(async function init(){
  console.log("[reservas.js] init()");
  await cargarClientes();
  await cargarReservas();
})();

