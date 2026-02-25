# Aplikasi Keluhan Pelanggan

Aplikasi desktop sederhana untuk mengelola data keluhan pelanggan.  
Dibuat menggunakan C# Windows Forms dan database Microsoft Access.

---

## Fitur

### Master Data
- Data Pelanggan (CRUD)
- Data Kategori Keluhan (CRUD)
- Data Petugas (CRUD)

### Transaksi
- Input Ticket Keluhan
- Relasi antar tabel (Foreign Key)
- Update dan Hapus Ticket
- Status Ticket: Open / Proses / Selesai

### Laporan
- Filter laporan berdasarkan status ticket
- Menampilkan data hasil relasi antar tabel

---

## Struktur Database

Database menggunakan Microsoft Access (.accdb) dengan tabel:

- `m_pelanggan`
- `m_kategori_keluhan`
- `m_petugas`
- `t_ticket_keluhan`

Relasi menggunakan Primary Key dan Foreign Key.

---

## Teknologi

- C#
- Windows Forms (.NET Framework)
- Microsoft Access
- OleDb
- Git

---

## Cara Menjalankan

1. Clone repository ini
2. Buka file `.sln` di Visual Studio
3. Pastikan file `db_keluhan.accdb` ada di folder project
4. Build dan Run

---

## Catatan

Project ini dibuat sebagai latihan implementasi:
- CRUD
- Relasi database
- Filtering data
- Pembuatan laporan sederhana
