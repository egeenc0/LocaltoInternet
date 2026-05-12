<script setup lang="ts">
import { ref, onUnmounted } from 'vue'
import axios from 'axios'

const API = 'http://localhost:5112/api'

const text = ref('')
const photo = ref<string | null>(null)
const message = ref('')

const videoRef = ref<HTMLVideoElement | null>(null)
const canvasRef = ref<HTMLCanvasElement | null>(null)
const cameraActive = ref(false)
let stream: MediaStream | null = null

async function startCamera() {
  try {
    stream = await navigator.mediaDevices.getUserMedia({
      video: { facingMode: 'environment' },
      audio: false,
    })
    cameraActive.value = true
    await new Promise((r) => requestAnimationFrame(r))
    if (videoRef.value) {
      videoRef.value.srcObject = stream
      await videoRef.value.play()
    }
  } catch (e) {
    console.error(e)
    message.value = 'Kameraya erişilemedi. İzin verdin mi?'
  }
}

function stopCamera() {
  stream?.getTracks().forEach((t) => t.stop())
  stream = null
  cameraActive.value = false
}

function capture() {
  const video = videoRef.value
  const canvas = canvasRef.value
  if (!video || !canvas) return
  canvas.width = video.videoWidth
  canvas.height = video.videoHeight
  const ctx = canvas.getContext('2d')
  ctx?.drawImage(video, 0, 0)
  photo.value = canvas.toDataURL('image/jpeg', 0.8)
  stopCamera()
}

function retake() {
  photo.value = null
  startCamera()
}

function queueLocally(entry: { text: string; photoBase64: string | null; savedAt: string }) {
  const pending = JSON.parse(localStorage.getItem('pending') ?? '[]')
  pending.push({ ...entry, id: Date.now() })
  localStorage.setItem('pending', JSON.stringify(pending))
  window.dispatchEvent(new Event('pending-updated'))
}

async function checkInternet(): Promise<boolean> {
  try {
    await fetch('https://www.google.com/favicon.ico', {
      mode: 'no-cors',
      cache: 'no-store',
    })
    return true
  } catch {
    return false
  }
}

async function save() {
  if (!text.value && !photo.value) return

  const entry = {
    text: text.value,
    photoBase64: photo.value,
    savedAt: new Date().toISOString(),
  }

  const online = await checkInternet()

  if (online) {
    try {
      await axios.post(`${API}/entries`, entry)
      message.value = '✓ Sunucuya kaydedildi'
    } catch {
      queueLocally(entry)
      message.value = '⏳ Sunucu erişilemedi — kuyruğa eklendi'
    }
  } else {
    queueLocally(entry)
    message.value = '⏳ Çevrimdışı — kuyruğa eklendi'
  }

  text.value = ''
  photo.value = null
  setTimeout(() => (message.value = ''), 3000)
}

onUnmounted(stopCamera)
</script>

<template>
  <div class="container">
    <textarea v-model="text" placeholder="Ne yaptığını yaz..." rows="5" />

    <div v-if="cameraActive" class="camera-view">
      <video ref="videoRef" autoplay playsinline />
      <div class="camera-controls">
        <button class="cancel-btn" @click="stopCamera">İptal</button>
        <button class="capture-btn" @click="capture">📸 Çek</button>
      </div>
    </div>

    <div v-else-if="photo" class="preview">
      <img :src="photo" alt="Çekilen fotoğraf" />
      <div class="preview-controls">
        <button class="retake-btn" @click="retake">↻ Tekrar çek</button>
        <button class="remove" @click="photo = null">✕ Sil</button>
      </div>
    </div>

    <div class="actions" v-if="!cameraActive">
      <button v-if="!photo" class="camera-btn" @click="startCamera">📷 Fotoğraf Çek</button>
      <button class="save-btn" @click="save" :disabled="!text && !photo">Kaydet</button>
    </div>

    <p v-if="message" class="message">{{ message }}</p>

    <canvas ref="canvasRef" style="display: none" />
  </div>
</template>

<style scoped>
.container {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  padding: 1.5rem;
  max-width: 600px;
  margin: 0 auto;
}

textarea {
  width: 100%;
  padding: 0.75rem;
  font-size: 1rem;
  border: 1px solid #ccc;
  border-radius: 8px;
  resize: vertical;
  font-family: inherit;
}

.camera-view {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  background: #000;
  border-radius: 8px;
  overflow: hidden;
}

.camera-view video {
  width: 100%;
  display: block;
}

.camera-controls {
  display: flex;
  gap: 0.5rem;
  padding: 0.5rem;
  background: #000;
}

.capture-btn {
  flex: 1;
  background: #dc3545;
  color: white;
  border: none;
  padding: 0.7rem;
  font-size: 1rem;
  border-radius: 6px;
  cursor: pointer;
  font-weight: bold;
}

.cancel-btn {
  background: #6c757d;
  color: white;
  border: none;
  padding: 0.7rem 1rem;
  border-radius: 6px;
  cursor: pointer;
}

.preview {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.preview img {
  width: 100%;
  border-radius: 8px;
}

.preview-controls {
  display: flex;
  gap: 0.5rem;
}

.retake-btn, .remove {
  flex: 1;
  padding: 0.5rem;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.9rem;
}

.retake-btn { background: #e9ecef; }
.remove     { background: #dc3545; color: white; }

.actions {
  display: flex;
  gap: 0.75rem;
}

.camera-btn, .save-btn {
  padding: 0.6rem 1.2rem;
  border: none;
  border-radius: 8px;
  font-size: 1rem;
  cursor: pointer;
}

.camera-btn { background: #e9ecef; }
.save-btn   { background: #007bff; color: white; flex: 1; }
.save-btn:disabled { background: #ccc; cursor: not-allowed; }

.message {
  padding: 0.5rem 1rem;
  background: #f0f0f0;
  border-radius: 6px;
  font-size: 0.9rem;
}
</style>
