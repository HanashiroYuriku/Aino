# Aino
Template ASP.NET Core MVC, EF Core + MySQL, Serilog.
Build pakai SDK .NET 10 (`global.json`), target framework saat ini `net8.0` (`Directory.Build.props`) — upgrade ke `net10.0` dijadwalkan di Tahap 3.5.

**Status pengerjaan, keputusan yang udah disepakati, dan temuan improvement ada di [docs/ROADMAP.md](docs/ROADMAP.md). Baca itu dulu sebelum kerja.**

## Arsitektur (Clean Architecture)
- Aino.Domain: entity, enum, value object. Tanpa dependensi.
- Aino.Application: interface (port), use case, DTO, validasi. Hanya → Domain.
- Aino.Infrastructure: EF Core, repository, implementasi port. → Application.
- Aino.Web: controller, view, ViewModel. → Application (+ Infrastructure hanya untuk DI).
- tests/Aino.Application.Tests: unit test Application.
- tests/Aino.ArchitectureTests: menegakkan aturan dependensi antar layer di atas. Jangan dilemahkan buat "ngakalin" pelanggaran — perbaiki kodenya.

## Aturan
- Controller tidak boleh mengakses DbContext langsung.
- Use case mengembalikan Result/Result<T>, bukan melempar exception untuk error bisnis.
- Setiap perubahan harus lolos `dotnet build` dan `dotnet test --solution Aino.sln`.
- Commit kecil, pesan format Conventional Commits, **tanpa trailer Co-Authored-By**.
- Library/tool wajib gratis & open-source (MIT/BSD/Apache/sejenis). Jangan pakai yang berlisensi komersial (contoh: Kendo/Telerik, EPPlus 5+, iText, FluentAssertions 8+).
- Kalau nemu hal yang bisa diperbaiki, sampaikan beserta trade-off dan rekomendasinya, lalu catat di ROADMAP. Jangan diselipkan diam-diam di luar scope. File ini boleh diubah kalau ada praktik yang lebih baik dan udah disepakati.
