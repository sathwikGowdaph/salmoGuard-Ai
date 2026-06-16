const API_BASE = '/api';

function setAuthState(loggedIn){
  document.getElementById('loginBtn')?.classList.toggle('hidden', loggedIn);
  document.getElementById('registerBtn')?.classList.toggle('hidden', loggedIn);
  document.getElementById('logout')?.classList.toggle('hidden', !loggedIn);
}

async function fetchJson(url, options){
  const token = localStorage.getItem('token');
  options = options || {};
  options.headers = options.headers || {};
  if (token) options.headers['Authorization'] = 'Bearer ' + token;
  const resp = await fetch(url, options);
  if (!resp.ok) throw new Error('Request failed');
  return resp.json();
}

async function getProfile(){
  try{ const p = await fetchJson(API_BASE + '/auth/profile'); return p; }catch(e){ return null; }
}

async function getStats(){
  try{
    const preds = await fetchJson(API_BASE + '/predictions');
    const alerts = await fetchJson(API_BASE + '/alerts');
    const total = preds.length;
    const healthy = preds.filter(p=> p.predictionResult && p.predictionResult.toLowerCase().includes('healthy')).length;
    const abnormal = preds.filter(p=> p.predictionResult && p.predictionResult.toLowerCase().includes('abnormal')).length;
    document.getElementById('totalImages').innerText = total;
    document.getElementById('healthy').innerText = healthy;
    document.getElementById('abnormal').innerText = abnormal;
    renderRecent(preds.slice(0,10));
    renderAlerts(alerts.slice(0,10));
  }catch(e){ console.warn('Stats fetch failed', e); }
}

function readImage(file) {
  const reader = new FileReader();
  reader.onload = (e) => {
    document.getElementById('preview').innerHTML = `<img src="${e.target.result}" class="w-48 h-auto rounded" />`;
  };
  reader.readAsDataURL(file);
}

document.getElementById('uploadForm').addEventListener('submit', async (e) => {
  e.preventDefault();
  const f = document.getElementById('fileInput').files[0];
  if (!f) return alert('Select an image');
  readImage(f);
  const form = new FormData();
  form.append('file', f);
  try{
    const resp = await fetch(API_BASE + '/images/upload', { method: 'POST', body: form, headers: { 'Authorization': 'Bearer ' + (localStorage.getItem('token')||'') } });
    if (!resp.ok) return alert('Upload failed');
    const data = await resp.json();
    document.getElementById('result').innerHTML = `\n      <div class="mt-2 p-3 border rounded">\n        <div><strong>Prediction:</strong> ${data.prediction}</div>\n        <div><strong>Confidence:</strong> ${data.confidence}%</div>\n        <div><strong>Recommendation:</strong> ${data.recommendation}</div>\n      </div>\n    `;
    await getStats();
  }catch(err){ alert('Upload failed'); }
});

function renderRecent(list){
  const el = document.getElementById('recent');
  if(!el) return;
  if (!list || list.length===0){ el.innerHTML = '<div class="text-sm text-gray-500">No analyses yet</div>'; return; }
  el.innerHTML = '<ul class="space-y-2">' + list.map(p=> `<li class="p-2 border rounded"><div class="text-sm">${p.predictionResult} — ${p.confidence}%</div><div class="text-xs text-gray-500">${new Date(p.createdAt).toLocaleString()}</div></li>`).join('') + '</ul>';
}

function renderAlerts(list){
  const container = document.getElementById('alerts');
  if(!container) return;
  if (!list || list.length===0){ container.innerHTML = '<div class="text-sm text-gray-500">No alerts</div>'; return; }
  container.innerHTML = '<ul class="space-y-2">' + list.map(a=> `<li class="p-2 border rounded text-sm text-red-600">${a.alertType} — ${new Date(a.createdAt).toLocaleString()}</li>`).join('') + '</ul>';
}

document.getElementById('logout').addEventListener('click', ()=>{ localStorage.removeItem('token'); setAuthState(false); window.location.href = '/frontend/login.html'; });

async function init(){
  const profile = await getProfile();
  setAuthState(!!profile);
  if(profile) getStats();
}

init();
