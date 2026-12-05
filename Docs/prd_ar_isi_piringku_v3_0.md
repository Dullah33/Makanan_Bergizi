# PRODUCT REQUIREMENTS DOCUMENT (PRD)
## AR "ISI PIRINGKU": EDUKASI GIZI SEIMBANG & PENCEGAHAN STUNTING

* **Versi Dokumen:** 3.0 (Final — Terintegrasi Aset 3D Aktual, 20 Kurasi Pangan, & Logika Kalkulator Gizi)
* **Mata Kuliah:** Pemrograman Multimedia Interaktif (PMI) – D3 Teknik Informatika UNS
* **Platform Target:** Android (Minimum Android 8.0 / API Level 26, ARM64)
* **Game Engine:** Unity 6 LTS (Built-in Render Pipeline)
* **AR SDK:** Vuforia Engine (Image Target Database)
* **Bahasa Pemrograman:** C#
* **Kategori:** Augmented Reality – Educational & Health Application

---

## 1. PRODUCT OVERVIEW

### 1.1 Deskripsi Produk
**AR "Isi Piringku"** adalah aplikasi edukasi kesehatan berbasis *marker-based Augmented Reality* pada platform Android yang membantu masyarakat mengenali kelompok zat gizi, menyusun porsi makan seimbang, dan memahami pencegahan stunting pada **Ibu Hamil** serta **Balita**.

Aplikasi terdiri atas dua fitur utama yang saling melengkapi:
1. **Scan AR Edukasi Gizi:** Pemindaian media cetak (**1 Poster Isi Piringku** + **3 Kartu Kelompok Makanan**: Karbohidrat, Protein, Sayur & Buah) untuk memunculkan model 3D makanan beserta panel penjelasan zat gizi dan narasi audio.
2. **Kuis Menyusun Piring Sehat (Tanpa Marker):** Permainan simulasi *drag-and-drop* di mana pengguna memilih profil sasaran (**Ibu Hamil** atau **Balita**), menyusun beberapa bahan makanan dengan takaran saji ke atas piring, lalu mendapatkan evaluasi otomatis berupa skor edukatif, total kalori, rincian zat gizi, dan saran perbaikan menu.

### 1.2 Batasan Edukasi & Disclaimer Medis
* Skor permainan dan evaluasi nutrisi merupakan **media edukasi komposisi menu**, bukan alat diagnosis medis maupun jaminan pencegahan stunting.
* Kebutuhan energi dan zat gizi dibedakan berdasarkan **profil sasaran** (Trimester kehamilan / Kelompok usia balita) dan dikalibrasi untuk **1 kali makan utama** (sekitar $30\%–35\%$ dari kebutuhan harian).

---

## 2. TARGET USERS & PROFIL KEBUTUHAN GIZI

### 2.1 Kategori 1: Orang Tua / Pendamping Balita
Aplikasi dioperasikan oleh orang tua/pengasuh atau kader Posyandu (bukan balita mandiri). Profil target kuis dibagi berdasarkan tahapan usia MPASI & anak (mengacu pada Pedoman PMBA Kemenkes RI & AKG Permenkes No. 28 Tahun 2019):
* **Usia 6–8 Bulan:** ASI + MPASI lumat ($2–3\times$ makan/hari). Target 1 kali makan utama: **$\pm 100–150\text{ kkal}$**, protein $\ge 5\text{ g}$, tekstur halus.
* **Usia 9–11 Bulan:** ASI + MPASI cincang halus ($3–4\times$ makan/hari). Target 1 kali makan utama: **$\pm 150–200\text{ kkal}$**, protein $\ge 7\text{ g}$.
* **Usia 12–23 Bulan:** Makanan keluarga bertahap ($3–4\times$ makan/hari). Target 1 kali makan utama: **$\pm 250–350\text{ kkal}$**, protein $\ge 10\text{ g}$.
* **Usia 24–59 Bulan:** Menu keluarga seimbang. Target 1 kali makan utama: **$\pm 350–450\text{ kkal}$**, protein $\ge 12\text{ g}$.

### 2.2 Kategori 2: Ibu Hamil
Ditujukan bagi ibu hamil untuk memahami pemenuhan energi tambahan, protein hewani/nabati, zat besi, dan kalsium:
* **Trimester 1:** Target 1 kali makan utama **$\pm 550–650\text{ kkal}$**, protein $\ge 20\text{ g}$, zat besi $\ge 6\text{ mg}$.
* **Trimester 2 & 3:** Target 1 kali makan utama **$\pm 650–750\text{ kkal}$**, protein $\ge 25\text{ g}$, zat besi $\ge 9\text{ mg}$.

---

## 3. KURASI 20 BAHAN MAKANAN & PEMETAAN ASET 3D

Dari 80 daftar bahan pangan, ditetapkan **20 bahan makanan yang paling familiar** (5 item per kelompok gizi) yang digunakan secara konsisten pada data kuis maupun visualisasi 3D AR:

### 3.1 Kelompok 1: Karbohidrat (Makanan Pokok – Porsi 1/3 Piring)
1. **Nasi Putih** (1 centong / $100\text{ g}$): $130\text{ kkal}$, Karbo $28\text{ g}$, Protein $2.4\text{ g}$, Lemak $0.3\text{ g}$, Besi $0.2\text{ mg}$, Kalsium $10\text{ mg}$.
2. **Jagung Rebus** (1 buah sedang / $100\text{ g}$): $96\text{ kkal}$, Karbo $21\text{ g}$, Protein $3.4\text{ g}$, Lemak $1.5\text{ g}$, Besi $0.5\text{ mg}$, Kalsium $3\text{ mg}$.
3. **Kentang Rebus** (1 buah sedang / $100\text{ g}$): $87\text{ kkal}$, Karbo $20\text{ g}$, Protein $1.9\text{ g}$, Lemak $0.1\text{ g}$, Besi $0.3\text{ mg}$, Kalsium $5\text{ mg}$.
4. **Roti Tawar / Gandum** (2 lembar / $60\text{ g}$): $150\text{ kkal}$, Karbo $28\text{ g}$, Protein $5.0\text{ g}$, Lemak $2.0\text{ g}$, Besi $1.5\text{ mg}$, Kalsium $40\text{ mg}$.
5. **Mi / Pasta Matang** (1 mangkuk kecil / $100\text{ g}$): $138\text{ kkal}$, Karbo $25\text{ g}$, Protein $4.5\text{ g}$, Lemak $2.1\text{ g}$, Besi $0.7\text{ mg}$, Kalsium $7\text{ mg}$.

### 3.2 Kelompok 2: Protein (Lauk Pauk – Porsi 1/6 Piring)
1. **Telur Ayam Rebus** (1 butir / $55\text{ g}$): $78\text{ kkal}$, Protein $6.3\text{ g}$, Lemak $5.3\text{ g}$, Karbo $0.6\text{ g}$, Besi $0.9\text{ mg}$, Kalsium $25\text{ mg}$.
2. **Daging Ayam** (1 potong sedang / $60\text{ g}$): $145\text{ kkal}$, Protein $16.5\text{ g}$, Lemak $8.2\text{ g}$, Karbo $0\text{ g}$, Besi $0.8\text{ mg}$, Kalsium $9\text{ mg}$.
3. **Ikan Kembung / Ikan Segar** (1 ekor sedang / $75\text{ g}$): $125\text{ kkal}$, Protein $16.0\text{ g}$, Lemak $6.0\text{ g}$, Karbo $0\text{ g}$, Besi $1.2\text{ mg}$, Kalsium $35\text{ mg}$.
4. **Tempe Goreng/Kukus** (2 potong sedang / $50\text{ g}$): $100\text{ kkal}$, Protein $9.5\text{ g}$, Lemak $5.0\text{ g}$, Karbo $4.5\text{ g}$, Besi $1.4\text{ mg}$, Kalsium $55\text{ mg}$.
5. **Tahu Putih** (1 potong besar / $60\text{ g}$): $48\text{ kkal}$, Protein $5.0\text{ g}$, Lemak $2.8\text{ g}$, Karbo $1.1\text{ g}$, Besi $1.0\text{ mg}$, Kalsium $80\text{ mg}$.

### 3.3 Kelompok 3: Sayuran (Porsi 1/3 Piring)
1. **Bayam Rebus** (1 mangkuk kecil / $80\text{ g}$): $18\text{ kkal}$, Karbo $3.0\text{ g}$, Protein $2.2\text{ g}$, Lemak $0.3\text{ g}$, Besi $2.8\text{ mg}$, Kalsium $95\text{ mg}$.
2. **Wortel Rebus** (1 mangkuk kecil / $80\text{ g}$): $28\text{ kkal}$, Karbo $6.5\text{ g}$, Protein $0.6\text{ g}$, Lemak $0.1\text{ g}$, Besi $0.3\text{ mg}$, Kalsium $24\text{ mg}$.
3. **Brokoli Rebus** (1 mangkuk kecil / $80\text{ g}$): $27\text{ kkal}$, Karbo $5.2\text{ g}$, Protein $2.0\text{ g}$, Lemak $0.3\text{ g}$, Besi $0.6\text{ mg}$, Kalsium $35\text{ mg}$.
4. **Tomat Segar** (1 buah sedang / $70\text{ g}$): $14\text{ kkal}$, Karbo $3.0\text{ g}$, Protein $0.7\text{ g}$, Lemak $0.1\text{ g}$, Besi $0.2\text{ mg}$, Kalsium $7\text{ mg}$.
5. **Kubis / Kol** (1 mangkuk kecil / $70\text{ g}$): $17\text{ kkal}$, Karbo $4.0\text{ g}$, Protein $0.9\text{ g}$, Lemak $0.1\text{ g}$, Besi $0.3\text{ mg}$, Kalsium $28\text{ mg}$.

### 3.4 Kelompok 4: Buah-buahan (Porsi 1/6 Piring)
1. **Pisang Ambon/Kepok** (1 buah sedang / $100\text{ g}$): $89\text{ kkal}$, Karbo $22.8\text{ g}$, Protein $1.1\text{ g}$, Lemak $0.3\text{ g}$, Besi $0.3\text{ mg}$, Kalsium $5\text{ mg}$.
2. **Jeruk Manis** (1 buah sedang / $100\text{ g}$): $47\text{ kkal}$, Karbo $11.8\text{ g}$, Protein $0.9\text{ g}$, Lemak $0.1\text{ g}$, Besi $0.1\text{ mg}$, Kalsium $40\text{ mg}$.
3. **Apel Merah** (1 buah sedang / $100\text{ g}$): $52\text{ kkal}$, Karbo $13.8\text{ g}$, Protein $0.3\text{ g}$, Lemak $0.2\text{ g}$, Besi $0.1\text{ mg}$, Kalsium $6\text{ mg}$.
4. **Pepaya Potong** (1 potong sedang / $100\text{ g}$): $43\text{ kkal}$, Karbo $10.8\text{ g}$, Protein $0.5\text{ g}$, Lemak $0.3\text{ g}$, Besi $0.2\text{ mg}$, Kalsium $20\text{ mg}$.
5. **Semangka Potong** (1 potong sedang / $100\text{ g}$): $30\text{ kkal}$, Karbo $7.6\text{ g}$, Protein $0.6\text{ g}$, Lemak $0.2\text{ g}$, Besi $0.2\text{ mg}$, Kalsium $7\text{ mg}$.

### 3.5 Inventaris Aset 3D (Sudah Tersedia vs Pembuatan Kustom)
Berdasarkan paket aset yang sudah diunduh (*Kenney Food Kit*, *LowPolyFoodPack*, dan *Fruits & Vegetables*), berikut pemetaan model 3D yang siap digunakan dan daftar model yang dibuat sendiri (Blender):

| Kelompok | Sudah Ada di Paket Unduhan (`.fbx`) | Perlu Dibuat Sendiri (Custom Low-Poly) |
| :--- | :--- | :--- |
| **Wadah Piring** | `plate.fbx`, `plate-dinner.fbx`, `bowl.fbx` *(Kenney)* | Sekat pembagi 4 porsi Isi Piringku di atas `plate-dinner.fbx` |
| **Karbohidrat** | `corn.fbx` / `corn01.fbx`, `potato01.fbx`, `bread.fbx` / `bread_loaf.fbx`, `onigiri.fbx` / `rice-ball.fbx` | **Semangkuk Nasi Putih** (`nasi_mangkuk.fbx`) |
| **Protein** | `egg.fbx` / `egg-half.fbx` / `fried_egg.fbx`, `drumstick.fbx`, `fish.fbx` *(Kenney)* | **Potongan Tempe** (`tempe.fbx`) & **Potongan Tahu** (`tahu.fbx`) |
| **Sayuran** | `carrot.fbx` / `carrot01.fbx`, `broccoli.fbx` / `broccoli01.fbx`, `tomato.fbx` / `tomato01.fbx`, `cabbage.fbx` / `cabbage01.fbx`, `lettuce01.fbx` | **Ikat/Daun Bayam** (`bayam.fbx`) |
| **Buah-buahan** | `banana.fbx` / `banana01.fbx`, `orange.fbx` / `orange01.fbx`, `apple.fbx` / `applered01.fbx`, `watermelon.fbx` / `watermelon01.fbx`, `papaya01.fbx` *(Fruits & Veg Pack)* | *Sudah lengkap semua di paket unduhan* |

---

## 4. FUNCTIONAL REQUIREMENTS

### F01 – Splash Screen & Main Menu
* **Komponen:** Logo aplikasi & UNS, tombol `[MULAI SCAN AR]`, tombol `[KUIS SUSUN PIRINGMU]`, tombol `[PANDUAN & INFO GIZI]`, dan tombol keluar `[X]`.
* **Acceptance Criteria:** Seluruh tombol merespons dalam $< 0,2\text{ detik}$; tombol keluar menampilkan konfirmasi sebelum menutup aplikasi.

### F02 – Panduan & Info Gizi
* **Komponen:** Sub-tab navigasi untuk **Cara Pakai**, **4 Pilar Gizi Seimbang**, serta **Info Stunting & AKG Kemenkes RI** (dilengkapi *disclaimer* bahwa kebutuhan anak yang sudah stunting wajib dikonsultasikan ke tenaga kesehatan).

### F03 – Scan AR Edukasi Gizi (4 Image Target Vuforia)
Sistem menggunakan `ARCamera` dan `ARInfoManager` untuk memindai 4 marker cetak:
1. **`ImageTarget_Poster` (Simulasi Piring Sehat):** Menampilkan piring 3D terbagi 4 kompartemen (1/3 Nasi, 1/3 Sayur Bayam & Wortel, 1/6 Ikan & Telur, 1/6 Pisang & Pepaya).
2. **`ImageTarget_Karbohidrat` (Kartu 1):** Menampilkan *carousel* objek 3D (`Nasi`, `Jagung`, `Kentang`, `Roti`), info fungsi sumber energi, dan tombol audio narasi.
3. **`ImageTarget_Protein` (Kartu 2):** Menampilkan *carousel* objek 3D (`Ikan`, `Telur`, `Ayam`, `Tempe`, `Tahu`), *badge* **"Kunci Cegah Stunting!"**, penjelasan protein hewani vs nabati, dan audio narasi.
4. **`ImageTarget_SayurBuah` (Kartu 3):** Menampilkan *carousel* objek 3D (`Bayam`, `Wortel`, `Brokoli`, `Pisang`, `Pepaya`, `Jeruk`), info vitamin/mineral/serat, dan audio narasi.
* **Interaksi & Perilaku Tracking:**
  * Mendukung rotasi 1 jari dan *pinch-to-zoom* 2 jari pada objek 3D.
  * Ketika target tidak terdeteksi (`OnTargetLost`), objek 3D dan panel info otomatis disembunyikan, audio berhenti, dan muncul pesan panduan *"Arahkan kamera ke Poster/Kartu Marker"*.

### F04 – Pemilihan Kategori & Sub-Profil Kuis
* **Mekanisme:** Pengguna memilih kategori utama **Ibu Hamil** atau **Balita**, kemudian memilih sub-profil spesifik:
  * **Ibu Hamil:** Trimester 1 / Trimester 2 / Trimester 3.
  * **Balita:** Usia 6–8 Bulan / 9–11 Bulan / 12–23 Bulan / 24–59 Bulan.
* **Acceptance Criteria:** Profil terpilih menetapkan rentang target kalori, protein, dan zat besi yang sesuai untuk sesi kuis tersebut.

### F05 – Gameplay Kuis Menyusun Piring (Multi-Item Drag & Drop)
* **Komponen:** Area piring kosong (`PlateDropArea`), *Scroll View* daftar 20 kartu bahan makanan (dapat difilter per tab: Karbo, Protein, Sayur, Buah), daftar item yang sudah masuk ke piring beserta kontrol **jumlah porsi (`+` / `-` / Hapus)**, indikator progres ringkas, dan tombol `[SELESAI / CEK PIRINGKU]`.
* **Mekanisme:** Pengguna menyeret (*drag-and-drop*) beberapa makanan ke piring dan dapat mengatur takaran porsinya (misal: 1 porsi nasi + 1 porsi ikan + 1 porsi bayam + 1 porsi jeruk).

### F06 – Kalkulasi Gizi, Skor Edukatif & Hasil Evaluasi
* **Mekanisme:** Saat tombol `[SELESAI]` ditekan, `NutritionCalculator` menjumlahkan seluruh nutrisi berdasarkan item $\times$ jumlah porsi, lalu membandingkannya dengan rentang target sub-profil.
* **Komponen Layar Hasil:**
  * Skor total ($0–100$) berdasarkan bobot: **Kesesuaian Kalori ($25\%$), Protein ($25\%$), Zat Besi ($15\%$), Kalsium & Makro lain ($20\%$), dan Keberagaman 4 Kelompok Pangan ($15\%$)**.
  * Rincian angka total **Kalori (kkal), Protein (g), Zat Besi (mg), Kalsium (mg), Karbohidrat (g), dan Lemak (g)**.
  * Status evaluasi per zat gizi (`Kurang`, `Sesuai Target`, atau `Berlebih`) disertai **saran perbaikan menu konkret** (contoh: *"Zat besi masih kurang untuk Ibu Hamil Trimester 2, coba tambahkan Bayam atau Tempe"*).
  * Tombol `[ULANGI KUIS]`, `[GANTI KATEGORI]`, dan `[MENU UTAMA]`.

---

## 5. ARSITEKTUR SCENE & STRUKTUR SCRIPT UNITY 6 LTS

Aplikasi dibangun menggunakan **3 Scene Modular**:
1. **`01_MainMenu.unity`**: Layar utama & panel tab Panduan/Info Gizi.
2. **`02_ARScan.unity`**: `ARCamera`, 4 `ImageTarget` Vuforia, `ARInfoManager`, dan `ARCardInfo`.
3. **`03_QuizScene.unity`**: `CategorySelectionPanel`, `QuizPanel` (`PlateManager`, `DragDropFood`), dan `ResultPanel` (`NutritionCalculator`, `QuizResult`).

---

## 6. DEFINITION OF DONE (DoD) & LUARAN UAS
1. **File APK (`PMI_Kel[No]_ARIsiPiringku.apk`)** berjalan stabil di smartphone Android ($\ge 30\text{ FPS}$).
2. **Project Unity (`.zip`)** bersih tanpa folder `Library`, `Temp`, `Logs`, dan `Build`.
3. **Marker Cetak (`.pdf`)** berukuran A4 (Poster) dan A5 (3 Kartu), rating Vuforia minimal 3 bintang.
4. **Laporan Teknis (`.pdf`)** memuat tabel daftar aset beserta sumber/lisensi (*Kenney CC0*, *Itch.io*, dan *Custom Blender*) sesuai format tata tulis D3 TI UNS.
5. **Slide Presentasi (9 Slide)** & demonstrasi langsung aplikasi.