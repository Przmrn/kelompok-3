# FrontEnd

Frontend CodeAcademia menggunakan Angular 21 dan TypeScript 5.9. Gunakan Node.js 20.19+, 22.12+, atau 24+, lalu jalankan `npm ci` untuk memasang versi dependency dari lockfile.

## Development server

Jalankan backend dari folder `BackEnd` dengan `dotnet run --launch-profile http` setelah koneksi PostgreSQL dan pengaturan JWT tersedia. Dari folder `FrontEnd`, jalankan `npm start` lalu buka `http://localhost:4200`. Angular meneruskan permintaan `/api` ke backend di port 5035 melalui `proxy.conf.json`.

Untuk deployment, arahkan `/api/` pada domain frontend ke layanan backend melalui reverse proxy. Gunakan HTTPS untuk halaman dan API autentikasi.

## Login, cicilan, dan refund

- Halaman `/login` menerima `returnUrl` internal dari route guard. Pengguna kembali ke halaman tujuan setelah login berhasil; hak akses berdasarkan peran tetap diperiksa.
- Cicilan pertama jatuh tempo pada tanggal registrasi. Tanggal berikutnya menggunakan penambahan bulan kalender UTC dengan penyesuaian akhir bulan. Jumlah cicilan tidak boleh melebihi sisa tagihan; cicilan bernilai nol tidak menjadi utang tambahan.
- Preview pembatalan diambil dari backend. Saat pembatalan dikonfirmasi, backend menghitung ulang dan menyimpan tanggal, alasan, persentase, dan nominal refund. Nominal tersebut belum berarti uang sudah ditransfer.
- Admin membuka rincian refund dari dashboard, melakukan pengembalian dana, lalu memasukkan referensi transfer untuk mengonfirmasinya. Peserta dapat melihat status dan referensi pada rincian pembayaran. Pembatalan lama yang tidak memiliki catatan refund tidak diberi nominal rekaan.
- Backend memeriksa keterlambatan saat service berjalan dan setiap satu jam. Admin juga dapat memilih **Periksa keterlambatan**. Keterlambatan lebih dari 14 hari membatalkan pendaftaran sesuai aturan yang sudah ada.

Database memerlukan migrasi `20261121141858_RegistrationRefund`. Pada instalasi lain, jalankan `dotnet ef database update` dari folder `BackEnd` dengan konfigurasi PostgreSQL dan JWT yang valid sebelum menjalankan aplikasi versi ini. Migrasi menambahkan kolom nullable sehingga data lama tetap tersedia.

## Code scaffolding

Run `ng generate component component-name` to generate a new component. You can also use `ng generate directive|pipe|service|class|guard|interface|enum|module`.

## Build

Run `ng build` to build the project. The build artifacts will be stored in the `dist/` directory.

## Running unit tests

Run `ng test` to execute the unit tests via [Karma](https://karma-runner.github.io).

Pengujian tanpa browser terlihat di Windows dapat menggunakan Edge:

```powershell
$env:CHROME_BIN = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
npm test -- --watch=false --browsers=ChromeHeadless --progress=false
```

Tes aturan bisnis backend menggunakan SQLite in-memory yang terisolasi, termasuk batas refund, penyimpanan pembatalan, konfirmasi refund, dan konflik pembayaran. Jalankan dari folder `BackEnd`:

```powershell
dotnet run --project ../FrontEnd/tests/backend/BusinessChecks.csproj -p:UseAppHost=false
```

Jalankan `npm audit --omit=dev` untuk audit paket produksi dan `npm audit` untuk menyertakan alat pengembangan. Tes ini tidak menggantikan pengujian menyeluruh dengan PostgreSQL dan browser pada deployment tujuan.

## Running end-to-end tests

Runner end-to-end belum dikonfigurasi. Pengujian yang tersedia adalah unit test frontend dan pengujian aturan bisnis backend di atas.

## Further help

To get more help on the Angular CLI use `ng help` or go check out the [Angular CLI Overview and Command Reference](https://angular.io/cli) page.
