const btn = document.getElementById("syncBtn");
const statusEl = document.getElementById("status");
const logEl = document.getElementById("log");

async function refreshLogs() {
  const r = await fetch("/api/logs");
  const data = await r.json();
  logEl.textContent = data.join("\n");
  logEl.scrollTop = logEl.scrollHeight;
}

btn.addEventListener("click", async () => {
  try {
    btn.disabled = true;
    statusEl.textContent = "Running...";

    const r = await fetch("/api/sync", { method: "POST" });
    const payload = await r.json().catch(() => ({}));

    if (!r.ok) {
      statusEl.textContent = payload.message || "Already running.";
    } else {
      statusEl.textContent = payload.message || "Finished.";
    }
  } catch (e) {
    statusEl.textContent = "Error calling service.";
  } finally {
    btn.disabled = false;
    await refreshLogs();
    setTimeout(() => (statusEl.textContent = ""), 2500);
  }
});

// Auto-refresh logs every second
setInterval(refreshLogs, 1000);
refreshLogs();
