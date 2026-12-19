# Produk — Vue 3 frontend

## Menjalankan

```bash
npm install
npm run dev
```

Buka http://localhost:5173. Vite meneruskan `/api` ke `http://localhost:5148`; jalankan backend secara terpisah. `npm run build` menghasilkan `dist` untuk deployment. Untuk production, konfigurasikan reverse proxy `/api` ke backend. Tidak ada data contoh.

API diasumsikan mengembalikan array produk dari GET `/api/products` dan menerima JSON camelCase `{ code, name, price, stock }` pada POST dan PUT `/api/products/{id}`. DELETE menggunakan URL yang sama. Harga ditampilkan dalam rupiah; stok harus bilangan bulat nonnegatif.
