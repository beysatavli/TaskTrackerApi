import { useState, useEffect } from "react";
import "./App.css";

const API_URL = "http://localhost:5013/api";

export default function App() {
  const [token, setToken] = useState(localStorage.getItem("jwt_token") || "");
  const [username, setUsername] = useState(localStorage.getItem("username") || "");
  const [authForm, setAuthForm] = useState({ username: "", password: "" });
  const [authMsg, setAuthMsg] = useState("");

  const [tasks, setTasks] = useState([]);
  const [overdueTasks, setOverdueTasks] = useState([]);
  const [categories, setCategories] = useState([]);
  const [newCategoryName, setNewCategoryName] = useState("");
  const [stats, setStats] = useState({ totalTasks: 0, completedTasks: 0, completionRate: 0 });
  const [newTask, setNewTask] = useState({ title: "", description: "", categoryId: "", priority: 2, dueDate: "" });

  const [editingTask, setEditingTask] = useState(null);
  const [search, setSearch] = useState("");
  const [filterCat, setFilterCat] = useState("");
  const [filterStatus, setFilterStatus] = useState("");

  useEffect(() => {
    if (token) {
      loadCategories();
      refreshAll();
    }
  }, [token]);

  useEffect(() => {
    if (token) filterTasks();
  }, [search, filterCat, filterStatus]);

  const refreshAll = () => {
    filterTasks();
    loadStats();
    loadOverdue();
  };

  const handleAuth = async (endpoint) => {
    try {
      const res = await fetch(`${API_URL}/Auth/${endpoint}`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(authForm),
      });
      if (endpoint === "register") {
        setAuthMsg(await res.text());
        return;
      }
      if (!res.ok) {
        setAuthMsg("Kullanıcı adı veya şifre hatalı!");
        return;
      }
      const data = await res.json();
      localStorage.setItem("jwt_token", data.token);
      localStorage.setItem("username", data.username);
      setToken(data.token);
      setUsername(data.username);
    } catch (err) {
      setAuthMsg("Sunucuya bağlanılamadı! Backend (5013) çalışıyor mu kontrol edin.");
    }
  };

  const logout = () => {
    localStorage.clear();
    setToken("");
  };

  const loadCategories = async () => {
    const res = await fetch(`${API_URL}/Categories`);
    const data = await res.json();
    setCategories(data);
    if (data.length > 0 && !newTask.categoryId) {
      setNewTask((prev) => ({ ...prev, categoryId: data[0].id }));
    }
  };

  const addCategory = async (e) => {
    e.preventDefault();
    if (!newCategoryName.trim()) return;
    const res = await fetch(`${API_URL}/Categories`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ name: newCategoryName.trim() }),
    });
    if (res.ok) {
      const created = await res.json();
      setNewCategoryName("");
      await loadCategories();
      setNewTask((prev) => ({ ...prev, categoryId: created.id }));
    }
  };

  const filterTasks = async () => {
    const params = new URLSearchParams();
    if (filterCat) params.append("categoryId", filterCat);
    if (filterStatus !== "") params.append("isCompleted", filterStatus);
    if (search.trim()) params.append("search", search);

    const res = await fetch(`${API_URL}/Tasks/filter?${params.toString()}`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (res.status === 401) return logout();
    if (res.ok) setTasks(await res.json());
  };

  const loadStats = async () => {
    const res = await fetch(`${API_URL}/Tasks/stats`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (res.ok) setStats(await res.json());
  };

  const loadOverdue = async () => {
    const res = await fetch(`${API_URL}/Tasks/overdue`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (res.ok) setOverdueTasks(await res.json());
  };

  const addTask = async (e) => {
    e.preventDefault();
    const res = await fetch(`${API_URL}/Tasks`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify({
        title: newTask.title,
        description: newTask.description,
        categoryId: Number(newTask.categoryId),
        priority: Number(newTask.priority),
        dueDate: newTask.dueDate ? new Date(newTask.dueDate).toISOString() : null,
      }),
    });

    if (res.ok) {
      setNewTask({ ...newTask, title: "", description: "", dueDate: "" });
      refreshAll();
    } else {
      alert("Lütfen başlığı en az 3 karakter girin ve geçerli bir kategori seçin.");
    }
  };

  const openEditModal = (task) => {
    const matchedCat = categories.find((c) => c.name === task.categoryName);
    const priorityMap = { Low: 1, Medium: 2, High: 3 };
    setEditingTask({
      id: task.id,
      title: task.title,
      description: task.description || "",
      isCompleted: task.isCompleted,
      categoryId: matchedCat ? matchedCat.id : categories[0]?.id || 1,
      priority: priorityMap[task.priority] || 2,
      dueDate: task.dueDate ? task.dueDate.split("T")[0] : "",
    });
  };

  const saveEditTask = async (e) => {
    e.preventDefault();
    const res = await fetch(`${API_URL}/Tasks`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify({
        id: editingTask.id,
        title: editingTask.title,
        description: editingTask.description,
        isCompleted: editingTask.isCompleted,
        categoryId: Number(editingTask.categoryId),
        priority: Number(editingTask.priority),
        dueDate: editingTask.dueDate ? new Date(editingTask.dueDate).toISOString() : null,
      }),
    });

    if (res.ok) {
      setEditingTask(null);
      refreshAll();
    } else {
      alert("Güncelleme başarısız. Başlık en az 3 karakter olmalıdır.");
    }
  };

  const toggleTask = async (id) => {
    await fetch(`${API_URL}/Tasks/${id}/toggle`, {
      method: "PATCH",
      headers: { Authorization: `Bearer ${token}` },
    });
    refreshAll();
  };

  const deleteTask = async (id) => {
    await fetch(`${API_URL}/Tasks/${id}`, {
      method: "DELETE",
      headers: { Authorization: `Bearer ${token}` },
    });
    refreshAll();
  };

  if (!token) {
    return (
        <div className="auth-wrapper">
          <h2>📋 TaskTracker</h2>
          <p>Görevlerini yönetmek için hesabına giriş yap veya yeni kayıt oluştur.</p>
          <input
              style={{ marginBottom: 12 }}
              placeholder="Kullanıcı Adı"
              value={authForm.username}
              onChange={(e) => setAuthForm({ ...authForm, username: e.target.value })}
          />
          <input
              style={{ marginBottom: 18 }}
              type="password"
              placeholder="Şifre"
              value={authForm.password}
              onChange={(e) => setAuthForm({ ...authForm, password: e.target.value })}
          />
          <div style={{ display: "flex", gap: 10 }}>
            <button className="btn btn-primary" style={{ flex: 1 }} onClick={() => handleAuth("login")}>Giriş Yap</button>
            <button className="btn btn-outline" style={{ flex: 1 }} onClick={() => handleAuth("register")}>Kayıt Ol</button>
          </div>
          {authMsg && <p style={{ color: "#4f46e5", marginTop: 14, marginBottom: 0 }}>{authMsg}</p>}
        </div>
    );
  }

  return (
      <div className="app-shell">
        {/* ÜST BAR */}
        <header className="topbar">
          <div className="brand">📋 TaskTracker <span style={{ fontSize: 12, fontWeight: 500, color: "#64748b" }}>Workspace</span></div>
          <div className="user-pill">
            <div className="avatar">{username.charAt(0)}</div>
            <span>{username}</span>
            <button className="btn btn-outline" onClick={logout}>Çıkış Yap</button>
          </div>
        </header>

        {/* GECİKMİŞ GÖREVLER UYARISI */}
        {overdueTasks.length > 0 && (
            <div className="overdue-banner">
              <strong>⚠️ Dikkat: Son teslim tarihi geçmiş {overdueTasks.length} görevin var!</strong>
              <div className="overdue-list">
                {overdueTasks.map((o) => `${o.title} (${o.daysOverdue} gün gecikti)`).join(" • ")}
              </div>
            </div>
        )}

        {/* 2 SÜTUNLU ANA ÇALIŞMA ALANI */}
        <div className="workspace-grid">
          {/* SOL PANEL: İSTATİSTİK + KATEGORİ + YENİ GÖREV */}
          <aside>
            <div className="card">
              <div className="card-title">📊 İlerleme Özeti</div>
              <div className="stats-mini-grid">
                <div className="stat-pill">
                  <div className="num">{stats.totalTasks}</div>
                  <div className="lbl">Toplam</div>
                </div>
                <div className="stat-pill">
                  <div className="num">{stats.completedTasks}</div>
                  <div className="lbl">Biten</div>
                </div>
                <div className="stat-pill">
                  <div className="num accent">%{stats.completionRate}</div>
                  <div className="lbl">Başarı</div>
                </div>
              </div>
              <div className="progress-wrap">
                <div className="progress-fill" style={{ width: `${stats.completionRate}%` }} />
              </div>
            </div>

            <div className="card">
              <div className="card-title">🏷️ Hızlı Kategori Ekle</div>
              <form className="cat-inline" onSubmit={addCategory}>
                <input
                    placeholder="Örn: Eğitim, İş, Spor..."
                    value={newCategoryName}
                    onChange={(e) => setNewCategoryName(e.target.value)}
                />
                <button className="btn btn-primary" type="submit">Ekle</button>
              </form>
            </div>

            <div className="card">
              <div className="card-title">➕ Yeni Görev Oluştur</div>
              <form onSubmit={addTask}>
                <div className="field">
                  <label>Başlık</label>
                  <input
                      placeholder="Ne yapılacak?"
                      value={newTask.title}
                      onChange={(e) => setNewTask({ ...newTask, title: e.target.value })}
                      required
                  />
                </div>

                <div className="field">
                  <label>Açıklama</label>
                  <input
                      placeholder="Kısa detay (isteğe bağlı)"
                      value={newTask.description}
                      onChange={(e) => setNewTask({ ...newTask, description: e.target.value })}
                  />
                </div>

                <div className="two-col field">
                  <div>
                    <label>Kategori</label>
                    <select value={newTask.categoryId} onChange={(e) => setNewTask({ ...newTask, categoryId: e.target.value })}>
                      {categories.map((c) => (
                          <option key={c.id} value={c.id}>{c.name}</option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label>Öncelik</label>
                    <select value={newTask.priority} onChange={(e) => setNewTask({ ...newTask, priority: e.target.value })}>
                      <option value={1}>🟢 Düşük</option>
                      <option value={2}>🟡 Orta</option>
                      <option value={3}>🔴 Yüksek</option>
                    </select>
                  </div>
                </div>

                <div className="field">
                  <label>Son Teslim Tarihi</label>
                  <input
                      type="date"
                      value={newTask.dueDate}
                      onChange={(e) => setNewTask({ ...newTask, dueDate: e.target.value })}
                  />
                </div>

                <button className="btn btn-primary" style={{ width: "100%", marginTop: 4 }} type="submit">
                  Görevi Listeye Ekle
                </button>
              </form>
            </div>
          </aside>

          {/* SAĞ PANEL: FİLTRE VE GÖREV LİSTESİ */}
          <main className="card">
            <div className="card-title">📌 Görevlerim ({tasks.length})</div>
            <div className="filter-bar">
              <input
                  placeholder="🔍 Başlık veya açıklamada ara..."
                  value={search}
                  onChange={(e) => setSearch(e.target.value)}
              />
              <select value={filterCat} onChange={(e) => setFilterCat(e.target.value)}>
                <option value="">Tüm Kategoriler</option>
                {categories.map((c) => (
                    <option key={c.id} value={c.id}>{c.name}</option>
                ))}
              </select>
              <select value={filterStatus} onChange={(e) => setFilterStatus(e.target.value)}>
                <option value="">Tüm Durumlar</option>
                <option value="false">Devam Edenler</option>
                <option value="true">Tamamlananlar</option>
              </select>
            </div>

            {tasks.length === 0 ? (
                <p style={{ color: "var(--muted)", textAlign: "center", padding: "36px 0" }}>
                  Henüz bu kritere uygun bir görev bulunmuyor.
                </p>
            ) : (
                tasks.map((t) => (
                    <div key={t.id} className={`task-item prio-${t.priority} ${t.isCompleted ? "is-done" : ""}`}>
                      <div>
                        <div className={`task-title ${t.isCompleted ? "done" : ""}`}>{t.title}</div>
                        {t.description && <div className="task-desc">{t.description}</div>}
                        <div className="badges">
                          <span className="badge badge-cat">{t.categoryName}</span>
                          <span className={`badge badge-${t.priority}`}>{t.priority}</span>
                          {t.dueDate && (
                              <span className="badge badge-date">
                        📅 {new Date(t.dueDate).toLocaleDateString("tr-TR")}
                      </span>
                          )}
                        </div>
                      </div>
                      <div className="actions">
                        <button className="btn btn-check" onClick={() => toggleTask(t.id)}>
                          {t.isCompleted ? "Geri Al" : "✓"}
                        </button>
                        <button className="btn btn-edit" onClick={() => openEditModal(t)}>
                          Düzenle
                        </button>
                        <button className="btn btn-danger" onClick={() => deleteTask(t.id)}>
                          Sil
                        </button>
                      </div>
                    </div>
                ))
            )}
          </main>
        </div>

        {/* GÖREV DÜZENLEME MODALI */}
        {editingTask && (
            <div className="modal-backdrop" onClick={() => setEditingTask(null)}>
              <div className="modal-card" onClick={(e) => e.stopPropagation()}>
                <div className="card-title">✏️ Görevi Düzenle</div>
                <form onSubmit={saveEditTask}>
                  <div className="field">
                    <label>Başlık</label>
                    <input
                        value={editingTask.title}
                        onChange={(e) => setEditingTask({ ...editingTask, title: e.target.value })}
                        required
                    />
                  </div>
                  <div className="field">
                    <label>Açıklama</label>
                    <input
                        value={editingTask.description}
                        onChange={(e) => setEditingTask({ ...editingTask, description: e.target.value })}
                    />
                  </div>
                  <div className="two-col field">
                    <div>
                      <label>Kategori</label>
                      <select
                          value={editingTask.categoryId}
                          onChange={(e) => setEditingTask({ ...editingTask, categoryId: e.target.value })}
                      >
                        {categories.map((c) => (
                            <option key={c.id} value={c.id}>{c.name}</option>
                        ))}
                      </select>
                    </div>
                    <div>
                      <label>Öncelik</label>
                      <select
                          value={editingTask.priority}
                          onChange={(e) => setEditingTask({ ...editingTask, priority: e.target.value })}
                      >
                        <option value={1}>🟢 Düşük</option>
                        <option value={2}>🟡 Orta</option>
                        <option value={3}>🔴 Yüksek</option>
                      </select>
                    </div>
                  </div>
                  <div className="field">
                    <label>Son Teslim Tarihi</label>
                    <input
                        type="date"
                        value={editingTask.dueDate}
                        onChange={(e) => setEditingTask({ ...editingTask, dueDate: e.target.value })}
                    />
                  </div>
                  <div style={{ display: "flex", gap: 10, marginTop: 14 }}>
                    <button className="btn btn-primary" style={{ flex: 1 }} type="submit">Kaydet</button>
                    <button className="btn btn-outline" style={{ flex: 1 }} type="button" onClick={() => setEditingTask(null)}>
                      İptal
                    </button>
                  </div>
                </form>
              </div>
            </div>
        )}
      </div>
  );
}
