GAME DESIGN DOCUMENT (GDD)

BOWLBOUND

Version: 0.3

Genre: 2D Puzzle Platformer

Platform: PC

Theme: Lose to Win

Game Mode: Single Player



1\. GAME CONCEPT

1.1 High Concept

BOWLBOUND adalah game 2D puzzle platformer tentang seekor musang yang harus melewati berbagai rintangan menggunakan kemampuan yang dimilikinya.

Sepanjang perjalanan, pemain akan menemukan Food Bowl yang berfungsi sebagai checkpoint. Setiap kali menyentuh Food Bowl, pemain wajib mengorbankan satu mekanik untuk dapat melanjutkan perjalanan.

Semakin jauh pemain berjalan, semakin sedikit kemampuan yang tersedia. Pemain harus memikirkan kemampuan mana yang sebaiknya dipertahankan untuk menghadapi tantangan berikutnya.

Core Idea:

Setiap makanan memiliki harga. Untuk terus maju, pemain harus rela kehilangan sebagian kemampuannya.

1.2 Game Reference

Primary Reference: Encaged

Elemen yang menjadi referensi:

2D puzzle platformer.

Sistem checkpoint menggunakan flag yang diadaptasi menjadi Food Bowl.

Setiap checkpoint mengharuskan pemain mengorbankan satu mekanik.

Pemain harus beradaptasi dengan kemampuan yang semakin terbatas.

Puzzle dirancang berdasarkan mekanik yang tersedia.

BOWLBOUND mempertahankan pendekatan gameplay tersebut dengan karakter, tema, dan tambahan mekanik yang berbeda.



2\. CORE GAMEPLAY

Alur gameplay utama:

Pemain memulai perjalanan dengan mekanik yang tersedia.

Pemain melewati berbagai platform dan rintangan.

Pemain menggunakan mekanik untuk menyelesaikan puzzle.

Pemain menyentuh Food Bowl.

Pemain memilih satu mekanik untuk dikorbankan.

Mekanik yang dipilih dinonaktifkan.

Pemain melanjutkan perjalanan menggunakan mekanik yang tersisa.

Pengorbanan berlaku untuk sisa permainan dalam satu rangkaian level.

3\. PLAYER MECHANICS

Terdapat lima kelompok mekanik utama.

Mekanik

Fungsi

Movement

Bergerak ke kiri dan kanan

Jump

Melompat

Double Jump

Melakukan lompatan kedua ketika berada di udara

Crawl

Merangkak melewati lorong atau celah sempit

Claw

Mencakar objek tertentu untuk membuka jalan



Contoh penggunaan

Movement: Musang berjalan melewati platform dan rintangan.

Jump: Musang melompati celah kecil.

Double Jump: Musang melakukan lompatan kedua untuk mencapai platform yang lebih tinggi.

Crawl: Musang menyusup melalui lorong rendah yang tidak bisa dilewati dalam posisi berdiri.

Claw: Musang mencakar tali atau penghalang tertentu untuk membuka akses menuju bagian berikutnya.



4\. FOOD BOWL SACRIFICE SYSTEM

Food Bowl merupakan pengganti flag dari game referensi.

Setiap Food Bowl menjadi checkpoint sekaligus tempat pengorbanan kemampuan.

Sacrifice Rules

Pemain menyentuh Food Bowl untuk mengaktifkan checkpoint.

Permainan menampilkan mekanik yang masih tersedia.

Pemain memilih satu mekanik untuk dikorbankan.

Pemain mengonfirmasi pilihannya.

Mekanik yang dipilih dinonaktifkan.

Pemain melanjutkan permainan.

Kemampuan yang sudah dikorbankan tidak dapat digunakan kembali selama permainan berlangsung.

Movement, Jump, Double Jump, Crawl, dan Claw termasuk dalam daftar mekanik yang dapat dipilih untuk dikorbankan.



5\. LEVEL PROGRESSION

STAGE 1: THE BEGINNING

Mekanik:

Movement

Jump

Pemain mempelajari kontrol dasar dengan melewati platform dan rintangan sederhana.

Tujuan stage adalah memperkenalkan kontrol dan dasar platforming.

STAGE 2: HIGHER GROUND

Mekanik baru: Double Jump

Pemain mempelajari Double Jump untuk:

Mencapai platform yang lebih tinggi.

Melewati celah yang lebih lebar.

Menjangkau area yang sebelumnya tidak dapat dicapai.

STAGE 3: THE NARROW PATH

Mekanik baru: Crawl

Pemain menemukan jalan masuk yang terlalu rendah untuk dilewati dalam posisi berdiri.

Pemain harus menggunakan Crawl untuk menyusup melalui lorong sempit dan mencapai bagian berikutnya.

Contoh puzzle: sebuah lorong pendek berada di bawah platform besar. Pemain harus merangkak untuk melewatinya.

STAGE 4: THE SCRATCH

Mekanik baru: Claw

Pemain menemukan penghalang yang tidak dapat dilewati secara langsung.

Pemain harus menggunakan Claw untuk:

Memutus tali yang menahan platform.

Merobek penghalang tertentu.

Membuka akses menuju bagian berikutnya.

Contoh puzzle: sebuah platform menggantung karena ditahan tali. Musang harus mencakar tali tersebut agar platform jatuh dan menjadi jalan.

STAGE 5: THE FINAL CHALLENGE

Stage terakhir menjadi tantangan utama permainan.

Pemain menghadapi kombinasi rintangan yang sudah diperkenalkan:

Platform dan celah.

Platform tinggi.

Lorong sempit.

Penghalang yang membutuhkan Claw.

Namun, kemampuan pemain sudah berkurang akibat pengorbanan di Food Bowl sebelumnya.

Pemain harus menyelesaikan tantangan menggunakan mekanik yang masih tersedia.



6\. GAME ENVIRONMENT

6.1 Environment Theme

Surreal Dreamland

Environment permainan menggunakan satu dunia surreal yang memiliki bentuk, ukuran, dan susunan objek yang tidak biasa.

Dunia dibuat seperti tempat dalam mimpi, dengan beberapa objek yang melayang atau memiliki proporsi tidak realistis.

Walaupun visualnya surreal, seluruh platform dan rintangan harus tetap mudah dikenali dan dipahami pemain.

6.2 Environment Structure

BOWLBOUND menggunakan satu area permainan yang saling terhubung dari awal hingga akhir.

Tidak ada perpindahan ke biome atau dunia yang berbeda.

Perbedaan Stage 1 sampai Stage 5 terletak pada susunan platform, rintangan, dan puzzle, bukan pergantian environment.

6.3 Contoh Environment

Contoh 1: Floating Platforms

Platform dengan bentuk sederhana yang terlihat seperti melayang di dunia mimpi.

Fungsi gameplay: tempat berjalan dan melompat.

Contoh 2: Narrow Passage

Lorong rendah dengan bentuk sedikit melengkung.

Fungsi gameplay: mengharuskan pemain menggunakan Crawl.

Contoh 3: Suspended Platform

Platform yang tergantung menggunakan tali.

Fungsi gameplay: mengharuskan pemain menggunakan Claw untuk memutus tali.

Contoh 4: Oversized Objects

Objek dekorasi dengan ukuran tidak wajar, misalnya jam, cangkir, atau perabot yang terlihat jauh lebih besar dari karakter.

Fungsi: memperkuat kesan dunia mimpi tanpa menambah mekanik baru.

Contoh 5: Food Bowl Checkpoint

Mangkuk makanan ditempatkan di sepanjang jalur sebagai checkpoint pengorbanan.



7\. ART DIRECTION

7.1 Art Style

Cute Whimsical Surrealism

Gaya visual menggunakan pendekatan 2D cartoon yang sederhana, lucu, dan penuh elemen surreal.

Karakter dan objek dibuat dengan bentuk yang mudah dikenali, sementara lingkungan menggunakan elemen aneh dan tidak realistis untuk menciptakan suasana dunia mimpi.

Karakteristik visual:

Karakter memiliki bentuk sederhana dan ekspresif.

Bentuk platform menggunakan desain yang mudah dibaca.

Beberapa objek memiliki ukuran tidak wajar.

Dekorasi dapat melayang atau memiliki bentuk yang tidak biasa.

Warna menggunakan kombinasi pastel dan warna hangat.

Background tidak terlalu ramai agar pemain tetap fokus pada gameplay.

7.2 Character Design

Karakter utama adalah seekor musang dengan desain lucu dan sederhana.

Karakteristik:

Tubuh kecil dan ramping.

Moncong agak panjang.

Ekor panjang.

Warna bulu cokelat dan cream.

Ekspresi wajah sederhana.

Contoh animasi:

Idle.

Walk.

Jump.

Double Jump.

Crawl.

Claw.

Sacrifice Reaction.

7.3 Color Palette

Elemen

Warna

Karakter

Warm Brown dan Cream

Platform

Soft Brown dan Pastel

Background

Soft Blue atau Lavender

Food Bowl

Warm Orange atau Golden Yellow

Objek puzzle

Warna kontras dengan platform

Efek kemampuan

Cream, Orange, dan Light Blue



7.4 Contoh Visual Direction

Karakter: musang cartoon dengan proporsi lucu.

Platform: platform sederhana dengan bentuk sedikit melengkung.

Background: langit pastel dengan objek melayang dan dekorasi dunia mimpi.

Food Bowl: mangkuk sederhana dengan warna hangat yang mudah terlihat.

Objek puzzle: tali, platform, dan lorong dengan visual yang jelas.



8\. UI/UX DESIGN

8.1 UI Theme

Whimsical Storybook UI

UI menggunakan tampilan seperti buku cerita bergambar dengan sentuhan whimsical.

Desain harus sederhana, mudah dibaca, dan sesuai dengan karakter visual BOWLBOUND.

Ciri visual:

Panel seperti kertas dengan warna cream.

Tombol berbentuk rounded.

Ikon kemampuan sederhana.

Dekorasi kecil seperti jejak kaki, bintang, dan doodle.

Warna pastel dan warm colors.

Animasi tombol sederhana.

8.2 HUD (In-Game Interface)

HUD menampilkan mekanik yang tersedia selama permainan.

Posisi: pojok kiri atas layar.

Elemen HUD:

Ikon

Mekanik

Arrow Left

Movement Left

Arrow Right

Movement Right

Up Arrow

Jump

Double Arrow

Double Jump

Paw / Crawl Icon

Crawl

Claw Marks

Claw



Ketentuan:

Mekanik aktif memiliki warna normal.

Mekanik yang dikorbankan berubah menjadi abu-abu.

Ikon dibuat sederhana dan mudah dikenali.

Tidak ada tombol virtual di layar.

Contoh tampilan:

┌─────────────────────────────────────┐

│  ←  →  ↑  ↟  🐾  ✦                 │

│                                     │

│                                     │

│          GAMEPLAY AREA              │

│                                     │

│                            🦡       │

│\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_     │

└─────────────────────────────────────┘

Ilustrasi ini hanya contoh susunan HUD, bukan tampilan final.

8.3 Food Bowl Selection UI

Saat pemain menyentuh Food Bowl, muncul panel pemilihan mekanik.

Judul:

TIME TO EAT!

Deskripsi:

Choose one ability to sacrifice.

Pemain melihat daftar kemampuan yang masih aktif dalam bentuk kartu horizontal.

Contoh tampilan:

┌──────────────────────────────────────┐

│                                      │

│             TIME TO EAT!             │

│       Choose one ability to lose     │

│                                      │

│   ┌─────────┐ ┌─────────┐            │

│   │ DOUBLE  │ │  CRAWL  │            │

│   │  JUMP   │ │         │            │

│   └─────────┘ └─────────┘            │

│              ┌─────────┐             │

│              │  CLAW   │             │

│              └─────────┘             │

│                                      │

│              SACRIFICE               │

│                                      │

└──────────────────────────────────────┘

Pilihan yang ditampilkan mengikuti kemampuan yang masih tersedia.

Setelah memilih kemampuan, pemain mendapat konfirmasi:

ARE YOU SURE?

This ability will be lost.

Tombol:

Cancel

Sacrifice

Navigasi menggunakan mouse atau keyboard.

8.4 Interaction Prompt

Petunjuk kontrol ditampilkan di dekat karakter atau objek yang dapat diinteraksikan.

Contoh:

\[SPACE] JUMP



\[HOLD S] CRAWL



\[E] CLAW

Prompt hanya muncul ketika mekanik tersebut relevan dengan situasi gameplay.

8.5 Main Menu

Main Menu dibuat sederhana dengan tema Whimsical Storybook.

Elemen:

Logo BOWLBOUND.

Play.

How to Play.

Quit.

Background menampilkan ilustrasi musang di dunia Surreal Dreamland.

8.6 Pause Menu

Ketika pemain menekan Escape, tampil panel pause.

Elemen:

Resume.

Restart.

Main Menu.

8.7 UI Color Palette

Elemen

Warna

Panel

Cream

Primary Button

Warm Orange

Secondary Button

Sage Green

Selected State

Lavender

Text

Soft Brown

Disabled State

Grey



Contoh tampilan tombol:

Bentuk rounded rectangle.

Warna cream atau warm orange.

Bayangan lembut.

Sedikit membesar saat dipilih.

Transisi sederhana saat ditekan.

8.8 Display

Platform: PC.

Input: Keyboard dan Mouse.

Orientasi layar: Landscape.

Aspect Ratio: 16:9.

Target resolusi: 1920 × 1080.

Tidak menggunakan joystick virtual atau tombol kontrol layar seperti pada game mobile.



9\. AUDIO DIRECTION

Audio dibuat sederhana dan mendukung suasana dunia mimpi.

Contoh audio:

Background music bernuansa whimsical.

Footstep.

Jump sound.

Double Jump sound.

Crawl sound.

Claw sound.

Food Bowl interaction.

Sacrifice sound effect.

Checkpoint sound.



10\. GAME IDENTITY

Game Title: BOWLBOUND

Main Character: Musang.

Genre: 2D Puzzle Platformer.

Reference: Encaged.

Core Mechanic: Pengorbanan mekanik di setiap Food Bowl.

Art Style: Cute Whimsical Surrealism.

Environment Theme: Surreal Dreamland.

UI Theme: Whimsical Storybook UI.

Platform: PC.

Level Structure: Satu area permainan dengan beberapa bagian tantangan yang saling terhubung.

Core Message:

Every step forward comes with a sacrifice.

Pemain harus rela kehilangan sebagian kemampuan untuk terus melangkah maju.





