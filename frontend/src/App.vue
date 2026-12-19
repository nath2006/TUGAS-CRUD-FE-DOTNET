<script setup>
import { ref, computed, onMounted } from 'vue'
import { DialogRoot, DialogTitle, DialogDescription, ToastProvider, ToastRoot, ToastTitle, ToastDescription, ToastViewport } from 'reka-ui'
import { Package, Plus, Search, Pencil, Trash2, RefreshCw, Boxes, AlertCircle, ArrowUpRight, LoaderCircle } from 'lucide-vue-next'
import Button from '@/components/ui/button/Button.vue'
import Input from '@/components/ui/input/Input.vue'
import DialogContent from '@/components/ui/dialog/DialogContent.vue'

const products = ref([]), loading = ref(false), error = ref(''), query = ref('')
const formOpen = ref(false), deleteOpen = ref(false), saving = ref(false), editing = ref(null), selected = ref(null)
const form = ref({ code: '', name: '', price: '', stock: '' }), errors = ref({}), formError = ref('')
const toastOpen = ref(false), toastTitle = ref(''), toastMessage = ref('')
const filtered = computed(() => { const q = query.value.trim().toLowerCase(); return products.value.filter(p => String(p.code).toLowerCase().includes(q) || String(p.name).toLowerCase().includes(q)) })
const totalStock = computed(() => products.value.reduce((sum, p) => sum + Number(p.stock || 0), 0))
const rupiah = n => new Intl.NumberFormat('id-ID', { style: 'currency', currency: 'IDR', maximumFractionDigits: 2 }).format(Number(n) || 0)
function notify(title, message) { toastOpen.value = false; toastTitle.value = title; toastMessage.value = message; requestAnimationFrame(() => { toastOpen.value = true }) }
async function request(url, options = {}) {
  const response = await fetch(url, options)
  if (!response.ok) {
    let message = `Permintaan gagal (${response.status}).`
    try { const data = await response.json(); message = data.detail || data.title || data.message || message } catch { /* non-JSON response */ }
    throw new Error(message)
  }
  if (response.status === 204) return null
  const text = await response.text()
  return text ? JSON.parse(text) : null
}
async function load() {
  loading.value = true; error.value = ''
  try { const data = await request('/api/products'); if (!Array.isArray(data)) throw new Error('Format data produk tidak valid.'); products.value = data }
  catch (e) { error.value = e.message === 'Failed to fetch' ? 'Tidak dapat terhubung ke server. Pastikan backend berjalan.' : e.message }
  finally { loading.value = false }
}
function openForm(product = null) {
  editing.value = product
  form.value = product ? { code: product.code, name: product.name, price: String(product.price), stock: String(product.stock) } : { code: '', name: '', price: '', stock: '' }
  errors.value = {}; formError.value = ''; formOpen.value = true
}
function validate() {
  const e = {}, f = form.value
  if (!String(f.code).trim()) e.code = 'Kode produk wajib diisi.'
  if (!String(f.name).trim()) e.name = 'Nama produk wajib diisi.'
  if (String(f.price).trim() === '' || !Number.isFinite(Number(f.price)) || Number(f.price) < 0 || Number(f.price) > 999999999999.99 || !/^\d+(\.\d{1,2})?$/.test(String(f.price))) e.price = 'Harga maksimal 999.999.999.999,99 dengan dua angka desimal.'
  if (String(f.stock).trim() === '' || !Number.isSafeInteger(Number(f.stock)) || Number(f.stock) < 0 || Number(f.stock) > 2147483647) e.stock = 'Masukkan stok bilangan bulat antara 0 dan 2.147.483.647.'
  errors.value = e; return Object.keys(e).length === 0
}
async function save() {
  if (saving.value || !validate()) return
  saving.value = true; formError.value = ''
  const f = form.value, data = { code: String(f.code).trim(), name: String(f.name).trim(), price: Number(f.price), stock: Number(f.stock) }
  try {
    await request(editing.value ? `/api/products/${encodeURIComponent(editing.value.id)}` : '/api/products', { method: editing.value ? 'PUT' : 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) })
    formOpen.value = false; notify('Produk tersimpan', editing.value ? 'Perubahan produk berhasil disimpan.' : 'Produk baru berhasil ditambahkan.'); await load()
  } catch (e) { formError.value = e.message }
  finally { saving.value = false }
}
function askDelete(product) { selected.value = product; formError.value = ''; deleteOpen.value = true }
async function remove() {
  if (saving.value || !selected.value) return
  saving.value = true; formError.value = ''
  try { await request(`/api/products/${encodeURIComponent(selected.value.id)}`, { method: 'DELETE' }); deleteOpen.value = false; notify('Produk dihapus', 'Produk berhasil dihapus dari daftar.'); await load() }
  catch (e) { formError.value = e.message }
  finally { saving.value = false }
}
onMounted(load)
</script>

<template>
  <ToastProvider :duration="4000" swipe-direction="right">
    <div class="app-shell">
      <header class="topbar"><div class="topbar-inner"><div class="brand"><span class="brand-icon"><Package :size="20" stroke-width="2"/></span><div><strong>ruang<span>produk</span></strong><small>INVENTORY MANAGER</small></div></div><div class="topbar-right"><span class="status-dot"></span> Sistem inventaris</div></div></header>
      <main class="page">
        <div class="breadcrumb">Inventaris <span>/</span> <strong>Daftar produk</strong></div>
        <section class="page-heading"><div><div class="eyebrow">MANAJEMEN INVENTARIS</div><h1>Daftar produk<span class="heading-dot">.</span></h1><p>Kelola informasi dan stok produk Anda di satu tempat.</p></div><Button class="add-button" @click="openForm()"><Plus :size="18"/> Tambah produk</Button></section>
        <section class="overview" aria-label="Ringkasan inventaris"><div class="overview-intro"><span class="overview-symbol"><Boxes :size="21"/></span><div><strong>Ringkasan inventaris</strong><p>Gambaran produk saat ini</p></div></div><div class="overview-stat"><span>Total produk</span><strong>{{ error ? '—' : products.length }}</strong></div><div class="overview-stat"><span>Total stok</span><strong>{{ error ? '—' : totalStock.toLocaleString('id-ID') }}</strong></div><div class="overview-note">Data inventaris <ArrowUpRight :size="16"/></div></section>
        <section class="catalog"><div class="catalog-head"><div><h2>Semua produk <span class="count">{{ error ? '—' : products.length }}</span></h2><p>Daftar produk yang tercatat dalam inventaris.</p></div><div class="toolbar"><div class="search"><Search :size="17"/><Input v-model="query" aria-label="Cari produk" placeholder="Cari nama atau kode..." /></div><Button variant="outline" size="icon" aria-label="Muat ulang produk" :disabled="loading" @click="load"><RefreshCw :size="17" :class="{ 'animate-spin': loading }"/></Button></div></div>
          <div v-if="loading" class="state" role="status"><LoaderCircle class="animate-spin state-icon" :size="24"/><strong>Memuat produk...</strong><p>Mohon tunggu sebentar.</p></div>
          <div v-else-if="error" class="state" role="alert"><AlertCircle class="state-error" :size="25"/><strong>Produk belum dapat dimuat</strong><p>{{ error }}</p><Button variant="outline" size="sm" @click="load">Coba lagi</Button></div>
          <div v-else-if="!filtered.length" class="state"><span class="empty-icon"><Package :size="23"/></span><strong>{{ query ? 'Produk tidak ditemukan' : 'Belum ada produk' }}</strong><p>{{ query ? 'Coba kata kunci lain untuk pencarian Anda.' : 'Mulai dengan menambahkan produk pertama Anda.' }}</p><Button v-if="!query" size="sm" @click="openForm()"><Plus :size="16"/> Tambah produk</Button></div>
          <div v-else class="table-wrap"><table><thead><tr><th>PRODUK</th><th>KODE</th><th>HARGA</th><th>STOK</th><th class="action-heading">AKSI</th></tr></thead><tbody><tr v-for="product in filtered" :key="product.id"><td><div class="product-cell"><span class="product-icon"><Package :size="18"/></span><div><strong>{{ product.name }}</strong><small>Produk inventaris</small></div></div></td><td><span class="code">{{ product.code }}</span></td><td class="price">{{ rupiah(product.price) }}</td><td><span class="stock" :class="{ 'stock-zero': Number(product.stock) === 0 }"><i></i>{{ Number(product.stock) === 0 ? 'Habis' : `${Number(product.stock).toLocaleString('id-ID')} tersedia` }}</span></td><td><div class="actions"><Button variant="ghost" size="icon" :aria-label="`Edit ${product.name}`" @click="openForm(product)"><Pencil :size="16"/></Button><Button variant="ghost" size="icon" :aria-label="`Hapus ${product.name}`" @click="askDelete(product)"><Trash2 :size="16"/></Button></div></td></tr></tbody></table></div>
          <div class="catalog-footer">Menampilkan <strong>{{ error ? '—' : filtered.length }}</strong> dari <strong>{{ error ? '—' : products.length }}</strong> produk <span>INVENTARIS PRODUK</span></div>
        </section><footer>© {{ new Date().getFullYear() }} ruangproduk <span>Kelola inventaris dengan lebih mudah.</span></footer>
      </main>
    </div>
    <DialogRoot v-model:open="formOpen"><DialogContent><DialogTitle class="dialog-title">{{ editing ? 'Edit produk' : 'Tambah produk' }}</DialogTitle><DialogDescription class="dialog-description">{{ editing ? 'Perbarui informasi produk di bawah ini.' : 'Isi detail berikut untuk menambahkan produk baru.' }}</DialogDescription><form class="product-form" novalidate @submit.prevent="save"><div v-for="field in [{ key:'code', label:'Kode produk', placeholder:'Contoh: PRD-001', type:'text' }, { key:'name', label:'Nama produk', placeholder:'Masukkan nama produk', type:'text' }, { key:'price', label:'Harga (Rp)', placeholder:'0', type:'number' }, { key:'stock', label:'Stok', placeholder:'0', type:'number' }]" :key="field.key" class="field"><label :for="field.key">{{ field.label }} <span>*</span></label><Input :id="field.key" v-model="form[field.key]" @input="delete errors[field.key]" :type="field.type" :placeholder="field.placeholder" :min="field.type === 'number' ? 0 : undefined" :step="field.key === 'price' ? 'any' : field.key === 'stock' ? '1' : undefined" :aria-invalid="!!errors[field.key]" :aria-describedby="errors[field.key] ? `${field.key}-error` : undefined"/><p v-if="errors[field.key]" :id="`${field.key}-error`" class="field-error">{{ errors[field.key] }}</p></div><p v-if="formError" class="form-error" role="alert">{{ formError }}</p><div class="dialog-actions"><Button type="button" variant="outline" :disabled="saving" @click="formOpen = false">Batal</Button><Button type="submit" :disabled="saving"><LoaderCircle v-if="saving" class="animate-spin" :size="16"/> {{ saving ? 'Menyimpan...' : 'Simpan produk' }}</Button></div></form></DialogContent></DialogRoot>
    <DialogRoot v-model:open="deleteOpen"><DialogContent><DialogTitle class="dialog-title">Hapus produk?</DialogTitle><DialogDescription class="dialog-description">Produk <strong>{{ selected?.name }}</strong> ({{ selected?.code }}) akan dihapus secara permanen. Tindakan ini tidak dapat dibatalkan.</DialogDescription><p v-if="formError" class="form-error mt-4" role="alert">{{ formError }}</p><div class="dialog-actions mt-7"><Button variant="outline" :disabled="saving" @click="deleteOpen = false">Batal</Button><Button variant="destructive" :disabled="saving" @click="remove"><LoaderCircle v-if="saving" class="animate-spin" :size="16"/> {{ saving ? 'Menghapus...' : 'Ya, hapus produk' }}</Button></div></DialogContent></DialogRoot>
    <ToastRoot v-model:open="toastOpen" class="toast"><ToastTitle class="toast-title">{{ toastTitle }}</ToastTitle><ToastDescription class="toast-description">{{ toastMessage }}</ToastDescription></ToastRoot><ToastViewport class="toast-viewport"/>
  </ToastProvider>
</template>