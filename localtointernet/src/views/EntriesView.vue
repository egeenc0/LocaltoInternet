<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import axios from 'axios'

const API = 'http://localhost:5112/api'

interface Entry {
  id: number
  text: string | null
  photoBase64: string | null
  savedAt: string
  syncedAt: string
}

const entries = ref<Entry[]>([])
const loading = ref(true)
const error = ref('')
const autoRefresh = ref(true)
let refreshTimer: number | undefined

const stats = computed(() => ({
  total: entries.value.length,
  withPhoto: entries.value.filter((e) => !!e.photoBase64).length,
  withText: entries.value.filter((e) => !!e.text).length,
}))

async function load() {
  try {
    const res = await axios.get<Entry[]>(`${API}/entries`)
    entries.value = res.data
    error.value = ''
  } catch {
    error.value = "Backend'e bağlanılamadı."
  } finally {
    loading.value = false
  }
}

async function remove(id: number) {
  if (!confirm('Bu kaydı silmek istediğine emin misin?')) return
  try {
    await axios.delete(`${API}/entries/${id}`)
    entries.value = entries.value.filter((e) => e.id !== id)
  } catch {
    alert('Silinemedi.')
  }
}

function startAutoRefresh() {
  refreshTimer = window.setInterval(load, 3000)
}

function stopAutoRefresh() {
  if (refreshTimer) clearInterval(refreshTimer)
}

function toggleAutoRefresh() {
  autoRefresh.value = !autoRefresh.value
  if (autoRefresh.value) startAutoRefresh()
  else stopAutoRefresh()
}

onMounted(() => {
  load()
  if (autoRefresh.value) startAutoRefresh()
})

onUnmounted(() => stopAutoRefresh())
</script>

<template>
  <div class="container">
    <div class="header">
      <h2>Sunucu Paneli</h2>
      <div class="controls">
        <label class="toggle">
          <input type="checkbox" :checked="autoRefresh" @change="toggleAutoRefresh" />
          Otomatik yenile (3sn)
        </label>
        <button @click="load" class="refresh">↻ Yenile</button>
      </div>
    </div>

    <div class="stats">
      <div class="stat"><span>{{ stats.total }}</span>Toplam</div>
      <div class="stat"><span>{{ stats.withPhoto }}</span>Fotoğraflı</div>
      <div class="stat"><span>{{ stats.withText }}</span>Metinli</div>
    </div>

    <p v-if="loading">Yükleniyor...</p>
    <p v-else-if="error" class="error">{{ error }}</p>
    <p v-else-if="entries.length === 0" class="empty">Henüz kayıt yok. Ana sayfadan ekle.</p>

    <div v-for="entry in entries" :key="entry.id" class="card">
      <div class="card-head">
        <span class="id">#{{ entry.id }}</span>
        <span class="date">{{ new Date(entry.syncedAt).toLocaleString('tr-TR') }}</span>
        <button class="delete" @click="remove(entry.id)">Sil</button>
      </div>
      <p v-if="entry.text" class="text">{{ entry.text }}</p>
      <img v-if="entry.photoBase64" :src="entry.photoBase64" alt="fotoğraf" />
    </div>
  </div>
</template>

<style scoped>
.container {
  padding: 1.5rem;
  max-width: 800px;
  margin: 0 auto;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.controls {
  display: flex;
  gap: 1rem;
  align-items: center;
}

.toggle {
  font-size: 0.85rem;
  display: flex;
  align-items: center;
  gap: 0.4rem;
  cursor: pointer;
}

.refresh {
  background: #007bff;
  color: white;
  border: none;
  padding: 0.5rem 1rem;
  border-radius: 6px;
  cursor: pointer;
}

.stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1rem;
  margin-bottom: 1.5rem;
}

.stat {
  background: white;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 1rem;
  text-align: center;
  font-size: 0.85rem;
  color: #666;
}

.stat span {
  display: block;
  font-size: 1.8rem;
  font-weight: bold;
  color: #007bff;
  margin-bottom: 0.25rem;
}

.empty, .error { color: #888; }
.error { color: #dc3545; }

.card {
  background: white;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 1rem;
  margin-bottom: 1rem;
}

.card-head {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 0.5rem;
  font-size: 0.85rem;
  color: #888;
}

.id { font-weight: bold; color: #007bff; }

.date { flex: 1; }

.delete {
  background: #dc3545;
  color: white;
  border: none;
  padding: 0.3rem 0.7rem;
  border-radius: 4px;
  font-size: 0.8rem;
  cursor: pointer;
}

.text { margin: 0.5rem 0; }

.card img {
  width: 100%;
  max-width: 400px;
  border-radius: 6px;
  margin-top: 0.5rem;
}
</style>
