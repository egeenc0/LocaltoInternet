<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import { ref, onMounted, onUnmounted, watch } from 'vue'
import axios from 'axios'

const API = 'http://localhost:5112/api'

const isOnline = ref(navigator.onLine)
const pendingCount = ref(0)
const syncing = ref(false)
let intervalId: number

function refreshPendingCount() {
  const pending = JSON.parse(localStorage.getItem('pending') ?? '[]')
  pendingCount.value = pending.length
}

async function checkInternet() {
  try {
    await fetch('https://www.google.com/favicon.ico', {
      mode: 'no-cors',
      cache: 'no-store',
    })
    isOnline.value = true
  } catch {
    isOnline.value = false
  }
}

async function syncPending() {
  const pending = JSON.parse(localStorage.getItem('pending') ?? '[]')
  if (pending.length === 0 || syncing.value) return

  syncing.value = true
  try {
    const payload = pending.map((p: any) => ({
      text: p.text,
      photoBase64: p.photoBase64,
      savedAt: p.savedAt,
    }))
    await axios.post(`${API}/entries/bulk`, payload)
    localStorage.removeItem('pending')
    refreshPendingCount()
  } catch (e) {
    console.error('Sync hatası:', e)
  } finally {
    syncing.value = false
  }
}

watch(isOnline, (online) => {
  if (online) syncPending()
})

onMounted(() => {
  refreshPendingCount()
  checkInternet()
  intervalId = window.setInterval(() => {
    checkInternet()
    refreshPendingCount()
  }, 2000)
  window.addEventListener('storage', refreshPendingCount)
  window.addEventListener('pending-updated', refreshPendingCount)
})

onUnmounted(() => {
  clearInterval(intervalId)
  window.removeEventListener('storage', refreshPendingCount)
  window.removeEventListener('pending-updated', refreshPendingCount)
})
</script>

<template>
  <header>
    <nav>
      <RouterLink to="/">Kaydet</RouterLink>
      <RouterLink to="/pending">
        Bekleyenler<span v-if="pendingCount" class="badge-count">{{ pendingCount }}</span>
      </RouterLink>
      <RouterLink to="/entries">Sunucu Paneli</RouterLink>
    </nav>

    <div class="status-area">
      <span v-if="syncing" class="syncing">↻ Senkronize ediliyor...</span>
      <div class="status" :class="isOnline ? 'online' : 'offline'">
        {{ isOnline ? '● Çevrimiçi' : '● Çevrimdışı' }}
      </div>
    </div>
  </header>

  <main>
    <RouterView />
  </main>
</template>

<style scoped>
header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1rem;
  border-bottom: 1px solid #ccc;
  background: white;
}

nav {
  display: flex;
  gap: 1.2rem;
}

nav a {
  color: #333;
  font-weight: 500;
  position: relative;
}

nav a.router-link-active {
  color: #007bff;
}

.badge-count {
  background: #ffc107;
  color: #333;
  font-size: 0.7rem;
  padding: 1px 6px;
  border-radius: 10px;
  margin-left: 4px;
  font-weight: bold;
}

.status-area {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.syncing {
  font-size: 0.85rem;
  color: #007bff;
}

.status {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 0.85rem;
  font-weight: bold;
}

.online  { background: #d4edda; color: #155724; }
.offline { background: #f8d7da; color: #721c24; }
</style>
