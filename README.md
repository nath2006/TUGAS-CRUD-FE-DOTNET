# CRUD Produk — Vue dan ASP.NET Core

Tugas individu membuat satu modul CRUD produk. Frontend menggunakan Vue 3, Tailwind CSS, dan komponen bergaya shadcn-vue dengan Reka UI. Backend menggunakan ASP.NET Core dan MySQL. Ini aplikasi untuk pengembangan lokal dan belum memiliki login.

## Menjalankan di komputer ini

Aktifkan MySQL Laragon (`127.0.0.1:3306`, `root`, password kosong). Database aplikasi `tugas_crud_vue_dotnet` sudah dibuat. Database tersebut berbeda dari database uji `tugas_crud_test_7e28b91c`; pengujian sebelumnya tidak menulis ke database aplikasi.

Buka dua terminal PowerShell.

**Terminal 1 — backend**

```powershell
cd "C:\Users\LOQ\Documents\tugas-kuliah-sms-5\CRUD-Produk-VueDotNet\backend"
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5148
```

**Terminal 2 — frontend**

```powershell
cd "C:\Users\LOQ\Documents\tugas-kuliah-sms-5\CRUD-Produk-VueDotNet\frontend"
npm install
npm run dev
```

Buka http://localhost:5173. Jika port 5173 sudah dipakai, hentikan server lain lebih dahulu; konfigurasi proxy dan CORS ditujukan untuk port ini.

Backend membuat tabel `products` jika tabel itu belum ada, tetapi tidak membuat database. Untuk komputer lain, buat database baru yang belum digunakan terlebih dahulu dan sesuaikan environment variable `ConnectionStrings__Products` jika pengaturannya berbeda. Jangan memakai database orang lain untuk pengujian atau root tanpa password pada server publik.

## Endpoint

`GET /api/products`, `GET /api/products/{id}`, `POST /api/products`, `PUT /api/products/{id}`, dan `DELETE /api/products/{id}`. Request tambah atau ubah:

```json
{"code":"PRD-001","name":"Keyboard Wireless","price":175000,"stock":10}
```

Respons: POST 201, GET dan PUT 200, DELETE 204; data tidak valid 400, kode duplikat 409, id tidak ditemukan 404. Data contoh pada laporan digunakan di database uji terpisah dan telah dihapus setelah pengujian.

## Berkas

- `backend/` — API ASP.NET Core dan konfigurasi MySQL.
- `frontend/` — Vue 3, komponen shadcn-vue dan Vite.
- `evidence/` — screenshot asli browser, API dan query MySQL.
- `Laporan Tugas Individu CRUD Produk - Anathapindika Surja Putra.docx` dan `.pdf` — laporan.

Tes `evidence_check.py` menambah dan menghapus data pada database uji yang ditentukan di skrip; jangan jalankan pada database utama. API harus dijalankan dengan `ConnectionStrings__Products` yang menunjuk ke database uji sebelum menjalankan tes tersebut.
