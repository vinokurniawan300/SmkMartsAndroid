# SMK Mart Mobile

Aplikasi kasir dan gudang SMK Mart untuk Android, dibuat dengan .NET MAUI dan tampilan Material 3 Expressive.

## Fitur
- Login berdasarkan peran (Admin, Kasir, Gudang)
- Penjualan dengan keranjang, pembayaran, dan struk
- Data barang, riwayat harga, barang masuk dan keluar
- Laporan penjualan, laba/rugi, dan stok; peringatan stok menipis
- Manajemen pengguna

Akun awal: `admin / admin123`, `kasir1 / kasir123`, `gudang1 / gudang123`.

## Build
APK dibuat otomatis oleh GitHub Actions. Push tag `v*` (misalnya `v1.0.6`) untuk menerbitkan APK di halaman Releases.

Build lokal: `dotnet workload install maui-android` lalu `dotnet publish SmkMart.Mobile.csproj -c Release -f net11.0-android`.

Folder `Shared/` berisi model dan logika data yang sama dengan versi Windows (repo SmkMarts).
