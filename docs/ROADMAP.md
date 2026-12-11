# Roadmap Aino

Dokumen ini sumber kebenaran soal **status pengerjaan** dan **keputusan yang udah disepakati**.
Kalau lanjut dari laptop/sesi lain: baca `CLAUDE.md` lalu file ini, terus lanjut dari tahap yang statusnya ⏳ paling atas.

Branch kerja: `feat/restructure` (di-merge ke `main` setelah Tahap 4 selesai).
Versi asli dikunci di tag `v1.0.0` + branch `v1`.

## Status tahap

| Tahap | Isi | Status |
|---|---|---|
| 0 | Tag `v1.0.0` + branch `v1`, branch kerja `feat/restructure` | ✅ |
| 1 | `.gitignore` .NET + hapus `obj/` dari git | ✅ `8db4de4` |
| 2 | Pecah `Aino.Core` → `Aino.Domain` + `Aino.Application`, `Directory.Build.props` | ✅ `26fda92` |
| 3 | `Aino.Application.Tests` + `Aino.ArchitectureTests` (xUnit v3, NetArchTest) | ✅ `26c5765` |
| — | Handoff: ROADMAP, CLAUDE.md, `global.json` pin SDK 10 | ✅ |
| 3.5 | Upgrade ke .NET 10 + ganti provider MySQL + Central Package Management | ✅ |
| 4 | README, CLAUDE.md final, ADR, panduan alur MVC, `.gitattributes` | ⏳ |
| 5 | Fitur Register & Login (dikerjakan bertahap ala tutorial) | 🔜 |
| 6+ | Modul opsional: Email → Export Excel → dst. | 🔜 |

## Tahap 3.5 — Upgrade .NET 10 (✅ selesai)

Hasil: `net10.0`, EF Core 10.0.16, `MySql.EntityFrameworkCore` 10.0.12 (driver `MySql.Data` 26.10.0), Serilog.AspNetCore 10.0.0 + enricher Environment/Thread, versi terpusat di `Directory.Packages.props`.
Terverifikasi: build 0 warning, test 8/8, gak ada package rentan/deprecated, app start tanpa MySQL (`/` dan `/health` 200), log berisi MachineName + ThreadId.

Alasan: runtime .NET 8 EOL sejak 10 Nov 2026; .NET 10 LTS sampai Nov 2028. Pomelo mentok di EF Core 9 (rilis terakhir 9.0.0, Agustus 2025), jadi provider harus diganti apa pun versi .NET-nya.

Kenapa "semua 10" (bukan .NET 10 + EF Core 9 + Pomelo 9): Aino itu template buat belajar arsitektur, belum dipakai produksi. Jadi kelemahan provider Oracle (kurang populer, mungkin ada quirk) risikonya kecil, sementara untungnya gede: belajar stack yang sekarang (dokumentasi/tutorial EF Core udah versi 10), gak ada beban EOL, gak perlu override package.

Jalur cadangan kalau provider Oracle bikin buntu: **.NET 10 + EF Core 9 + Pomelo 9.0.0 + `MySqlConnector` dipasang eksplisit ≥ 2.6.1** (udah diuji build di `net10.0`, 2026-12-11).
- Wajib override `MySqlConnector`: Pomelo 9 narik 2.4.0 yang kena [GHSA-473q-m89c-ghf8](https://github.com/advisories/GHSA-473q-m89c-ghf8) (password bisa bocor ke MITM di mode TLS tanpa konfigurasi), ditambal di 2.6.1.
- Jangan override ke `MySqlConnector` 3.x: beda major, Pomelo 9 di-compile buat 2.x → rawan error runtime.
- Konsekuensi: EF Core 9 EOL (10 Nov 2026) dan Pomelo udah lama gak rilis. Database-nya tetap MySQL yang sama, jadi bolak-balik provider gak perlu migrasi data — cukup ganti provider di Infrastructure, cek mapping tipe (mis. Guid), generate ulang snapshot migration.

Catatan lingkungan: di laptop kantor gak ada MySQL/Docker dan gak bisa dipasang. Yang bisa diverifikasi tanpa DB: build, test, generate migration, dan generate script SQL migration. Koneksi beneran (apply migration, jalanin app) dicek di laptop pribadi.

Langkah:
1. `Directory.Build.props`: `net8.0` → `net10.0`.
2. Tambah `Directory.Packages.props` (Central Package Management, sama kayak Columbina); hapus `Version` dari tiap `PackageReference`.
3. `Aino.Infrastructure`: EF Core + Tools → 10.0.x; `Pomelo.EntityFrameworkCore.MySql` → `MySql.EntityFrameworkCore` 10.0.x (Oracle, GPL-2.0 + Universal FOSS Exception, gratis).
4. `DependencyInjection.cs`: `UseMySql(cs, ServerVersion.AutoDetect(cs))` → `UseMySQL(cs)` (sekalian hilang: koneksi DB saat startup).
5. `Aino.Web`: `Microsoft.EntityFrameworkCore.Design` 10.x, Serilog.AspNetCore versi yang cocok .NET 10.
6. Serilog: `appsettings.json` pakai enricher `WithMachineName`/`WithThreadId` tapi package-nya gak ada → tambah package (`Serilog.Enrichers.Environment`, `Serilog.Enrichers.Thread`) atau hapus dari config.
7. Cek: `dotnet build` + `dotnet test --solution Aino.sln` hijau, `dotnet list package --vulnerable --include-transitive` bersih, C# Doctor hijau. Commit.

## Keputusan yang udah disepakati (nanti dibakukan jadi ADR di Tahap 4)

**Arsitektur**
- Clean Architecture + Vertical Slice + DDD ringan.
- CQRS pakai **Cortex.Mediator** (MIT, 3.1.2, support .NET 10) — disamakan dengan repo Columbina. Pipeline behavior: validasi (FluentValidation) + logging.
- DDD ringan = setter private, factory method (`User.Register(...)`), invariant dijaga di entity, value object kalau berguna.
- Repository spesifik per entity (`IUserRepository`) di Application, implementasi di Infrastructure. Handler gak pakai `DbContext` langsung (arch test melarang Application bergantung ke EF Core).
- Bounded context: cukup folder `Features/<Modul>/`; modul gak boleh akses entity modul lain langsung. Dipecah beneran kalau domain membesar.
- Domain events: dikerjakan di tahap modul Email (dispatch in-process setelah `SaveChanges`); outbox pattern dicatat sebagai upgrade.
- Specification pattern: **tidak dipakai** dulu; dievaluasi lagi saat bikin komponen tabel (kalau method repository meledak karena kombinasi filter).

**Error handling (MVC)**
- Use case mengembalikan **Result** (bukan exception) karena form MVC perlu render ulang view + isi ulang dropdown — exception filter gak bisa itu dengan rapi.
- Result diperkaya di Tahap 5: `ErrorType` (Validation/NotFound/Conflict/Unauthorized) + error per field (`Field`, `Message`); sukses → `ErrorMessage` null (bukan `string.Empty`).
- `AddErrors(result)` ke `ModelState` ditaruh di `BaseController` di Aino.Web.
- Validation behavior mengembalikan Result gagal, bukan throw.
- Error tak terduga tetap global (`UseExceptionHandler` + halaman error), 5xx di-log error.

**Frontend**
- Razor Views + Bootstrap 5 + **htmx**. Tanpa SPA, tanpa Kendo/library berbayar.
- Aturan anti-"KiK": gak ada JS inline besar di cshtml, gak ada `$.ajax` manual, wajib partial untuk bagian yang dipakai ulang, cek sesi lewat `[Authorize]` + cookie (bukan disalin per halaman), notifikasi lewat satu partial di layout.
- `Controllers/` + `Views/` standar MVC (familiar); slice-nya ada di Application (`Features/<Modul>/<UseCase>`).
- Komponen tabel sendiri (partial + paging/sort/search server-side via htmx) sebagai pengganti grid berbayar.

**Database**
- Tetap **MySQL** (provider Oracle mulai Tahap 3.5). ORM tetap EF Core; provider cuma lapisan penerjemah LINQ → SQL MySQL.
- **Code-first**, migration di Infrastructure. Entity Domain bebas atribut EF; semua mapping lewat Fluent API (`IEntityTypeConfiguration`) di Infrastructure — biar kalau suatu saat DB-first, cukup sesuaikan konfigurasi (scaffold cuma buat contekan).
- Aturan portabel (biar pindah MySQL ↔ PostgreSQL murah):
  1. semua string wajib `HasMaxLength`;
  2. perbandingan teks gak bergantung collation (simpan `NormalizedEmail` dll., aturannya di entity);
  3. waktu selalu UTC;
  4. Guid dibuat di aplikasi;
  5. SQL mentah / fungsi khusus DB cuma di Infrastructure;
  6. hindari `HasColumnType(...)` kecuali perlu (kasih komentar alasannya).

**Modul opsional** (Email, Export, dll.)
- Pola: interface di Application, implementasi asli + implementasi "mati" (null object, cuma log) di Infrastructure, `Add<Modul>(config)` milih berdasarkan `Modules:<Nama>:Enabled` di appsettings.
- Satu Infrastructure, folder per modul (bukan project per modul).
- Kandidat library gratis: Email → MailKit (MIT); Excel → ClosedXML (MIT); PDF, background job, file storage → diputuskan saat dikerjakan.
- Dihindari karena berlisensi: EPPlus 5+ (komersial), iText 7 (AGPL/komersial), FluentAssertions 8+ (komersial), Kendo/Telerik.

**SDK & tooling**
- `global.json` pin SDK `10.0.400` + `latestFeature` (C# Dev Kit butuh SDK ≥ 10.0.400). Target framework diatur terpisah di `Directory.Build.props`.
- Test runner: Microsoft.Testing.Platform (opt-in di `global.json`), jalankan pakai `dotnet test --solution Aino.sln`.

## Temuan improvement (belum dikerjakan)

| # | Temuan | Kapan |
|---|---|---|
| 1 | Soft delete belum difilter (`IsDeleted` ada, belum ada `HasQueryFilter`) | Tahap 5 |
| 2 | Audit dobel & gak lengkap: `UpdatedAt` diisi di entity dan DbContext; DbContext cuma kenal `BaseEntity<Guid>`; `CreatedBy/UpdatedBy` gak diisi otomatis | Tahap 5 |
| 3 | `BaseEntity` setter publik (`Id`, `CreatedAt`, `IsDeleted`) | Tahap 5 |
| 4 | Anti-forgery belum global → pasang `AutoValidateAntiforgeryToken` | Tahap 5 |
| 5 | Cookie auth: set `SecurePolicy`, `SameSite`, `HttpOnly` secara eksplisit | Tahap 5 |
| 6 | `DbTransactionManager` cuma `IDisposable` sinkron, belum siap execution strategy (retry) | Tahap 5 |
| 7 | `Program.cs` `catch (Exception)` ikut nangkep `HostAbortedException` saat `dotnet ef` | Tahap 5 |
| 8 | Password DB di `appsettings.json` → dokumentasikan `dotnet user-secrets` | Tahap 4 |
| 9 | ~~Enricher Serilog tanpa package~~ | ✅ Tahap 3.5 |
| 10 | Belum ada `.gitattributes` (warning LF/CRLF) | Tahap 4 |
| 11 | `/health` nampilin detail ke publik | nanti |
| 12 | `User.MyProperty` sisa scaffold + stub `IAuthService.RegisterAsync()` | Tahap 5 |
| 13 | Catatan dari Columbina: cek unik di validator rawan race → penjaga utama tetap unique index DB; constructor `User` belum jaga invariant | Tahap 5 (Aino) |
| 14 | `appsettings.Development.json` masih pakai section `Logging` bawaan template, padahal logging udah diurus Serilog → section itu gak ngaruh apa-apa; ganti jadi override `Serilog:MinimumLevel` buat development | Tahap 4 |
| 15 | `AspNetCore.HealthChecks.UI.Client` masih 9.0.0 (belum ada rilis 10); jalan normal di .NET 10, pantau rilis barunya | nanti |

## Catatan buat Tahap 5 (Register & Login)

- Ini MVC pertama yang dibangun dari nol oleh pemilik repo → kerjakan **bertahap ala tutorial**: jelaskan konsep dulu (model binding, ViewModel, validasi, anti-forgery, Post-Redirect-Get, cookie sign-in, migration), baru kode, lalu review.
- Tahap 4 nambah `docs/guides/alur-request-mvc.md` (alur request + cara bikin fitur baru) sebagai contekan.
