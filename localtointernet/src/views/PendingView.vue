<script setup lang="ts">
import { ref, onMounted } from 'vue'

interface Entry {
  id: number
  text: string
  photo: string | null
  savedAt: string
}

const entries = ref<Entry[]>([])

onMounted(() => {
  entries.value = JSON.parse(localStorage.getItem('pending') ?? '[]')
})

function remove(id: number) {
  entries.value = entries.value.filter((e) => e.id !== id)
  localStorage.setItem('pending', JSON.stringify(entries.value))
}
</script>

<template>
  <div class="container">
    <h2>Bekleyen Kayıtlar ({{ entries.length }})</h2>

    <p v-if="entries.length === 0" class="empty">Bekleyen kayıt yok.</p>

    <div v-for="entry in entries" :key="entry.id" class="card">
      <p class="date">{{ new Date(entry.savedAt).toLocaleString('tr-TR') }}</p>
      <p v-if="entry.text">{{ entry.text }}</p>
      <img v-if="entry.photo" :src="entry.photo" alt="fotoğraf" />
      <button @click="remove(entry.id)">Sil</button>
    </div>
  </div>
</template>

<style scoped>
.container {
  padding: 1.5rem;
  max-width: 600px;
  margin: 0 auto;
}

.empty {
  color: #888;
}

.card {
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 1rem;
  margin-bottom: 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.card img {
  width: 100%;
  border-radius: 6px;
}

.date {
  font-size: 0.8rem;
  color: #888;
}

button {
  align-self: flex-end;
  background: #dc3545;
  color: white;
  border: none;
  border-radius: 6px;
  padding: 0.4rem 0.8rem;
  cursor: pointer;
}
</style>
