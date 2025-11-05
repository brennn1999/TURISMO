document.addEventListener('DOMContentLoaded', () => {
  // ----- KPIs (mock)
  const kpis = {
    totalReservas: 128,
    ingresosMes: 1250000,   // ARS
    inactivos: 7,
    nochesProm: 4.6
  };

  setText('kpiTotalReservas', kpis.totalReservas);
  setText('kpiIngresosMes', formatoMoneda(kpis.ingresosMes));
  setText('kpiInactivos', kpis.inactivos);
  setText('kpiNochesProm', kpis.nochesProm);

  // ----- Tabla Top Destinos (mock)
  const topDestinos = [
    { destino: 'Bariloche', reservas: 40 },
    { destino: 'Iguazú', reservas: 28 },
    { destino: 'Mendoza', reservas: 22 },
    { destino: 'Ushuaia', reservas: 20 },
    { destino: 'Córdoba', reservas: 18 }
  ];
  fillTable('tbTopDestinos', topDestinos);

  // ----- Gráfico de barras (Top destinos)
  makeBarChart(
    'chartTopDestinos',
    topDestinos.map(x => x.destino),
    topDestinos.map(x => x.reservas)
  );

  // ----- Gráfico doughnut (% por estado) (mock)
  const labelsEstados = ['Pendiente', 'Confirmada', 'Cancelada'];
  const valoresEstados = [18, 72, 10];
  makeDoughnutChart('chartEstados', labelsEstados, valoresEstados);
});

// Helpers seguros
function setText(id, value) {
  const el = document.getElementById(id);
  if (el) el.textContent = value;
}

function fillTable(tbodyId, rows) {
  const tb = document.getElementById(tbodyId);
  if (!tb) return;
  tb.innerHTML = rows.map(r => `<tr><td>${r.destino}</td><td>${r.reservas}</td></tr>`).join('');
}

function formatoMoneda(n) {
  try {
    return n.toLocaleString('es-AR', { style: 'currency', currency: 'ARS', maximumFractionDigits: 0 });
  } catch {
    return `$ ${n}`;
  }
}

function makeBarChart(canvasId, labels, data) {
  const canvas = document.getElementById(canvasId);
  if (!canvas || typeof Chart === 'undefined') return;
  const ctx = canvas.getContext('2d');
  new Chart(ctx, {
    type: 'bar',
    data: { labels, datasets: [{ label: 'Reservas', data }] },
    options: {
      responsive: true, maintainAspectRatio: false,
      scales: { y: { beginAtZero: true, ticks: { precision: 0 } } }
    }
  });
}

function makeDoughnutChart(canvasId, labels, data) {
  const canvas = document.getElementById(canvasId);
  if (!canvas || typeof Chart === 'undefined') return;
  const ctx = canvas.getContext('2d');
  new Chart(ctx, {
    type: 'doughnut',
    data: { labels, datasets: [{ data }] },
    options: { responsive: true, maintainAspectRatio: false }
  });
}

