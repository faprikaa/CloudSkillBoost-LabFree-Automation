# CSB LabFree Automation

Automation tool untuk menyelesaikan kursus di Google Cloud Skills Boost secara otomatis menggunakan Playwright dan OpenAI.

## 🚀 Fitur

- ✅ Otomatis menyelesaikan quiz menggunakan AI (OpenAI/OpenRouter)
- ✅ Otomatis mengisi survey
- ✅ Support multiple course links
- ✅ Login otomatis menggunakan cookies
- ✅ Logging progress yang detail

## 📋 Prasyarat

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Google Cloud Skills Boost account
- OpenAI API Key atau OpenRouter API Key

## 🔧 Instalasi

1. Clone repository ini:
```bash
git clone <repository-url>
cd csb-labfree-automation
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Install Playwright browsers:
```bash
cd csb-labfree-automation
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install
```
Atau jika menggunakan PowerShell:
```powershell
.\bin\Debug\net8.0\playwright.ps1 install
```

## ⚙️ Konfigurasi

1. Copy file `appsettings.example.json` menjadi `appsettings.json`:
```bash
copy csb-labfree-automation\appsettings.example.json csb-labfree-automation\appsettings.json
```

2. Edit `appsettings.json` dengan konfigurasi Anda:

```json
{
  "App": {
    "Cookies": "[cookie-json-array]",
    "CoursesLink": [
      "https://www.cloudskillsboost.google/course_templates/1266",
      "https://www.cloudskillsboost.google/course_templates/539"
    ],
    "OpenAI": {
      "ApiKey": "your-api-key-here",
      "BaseUrl": "https://openrouter.ai/api/v1",
      "ModelName": "z-ai/glm-4.5-air:free"
    }
  }
}
```

### Mendapatkan Cookies

1. Login ke [Google Cloud Skills Boost](https://www.cloudskillsboost.google/)
2. Buka Developer Tools (F12) di browser
3. Install ekstensi browser seperti "Cookie Editor" atau "EditThisCookie"
4. Export cookies dalam format JSON
5. Pastikan cookies minimal mengandung:
   - `user.id`
   - `_cvl-4_1_14_session`
   - `browser.timezone`
   - `user.expires_at`

6. Copy JSON array cookies ke field `App:Cookies` (sebagai string JSON yang di-escape)

### Mendapatkan API Key

#### OpenRouter (Gratis)
1. Daftar di [OpenRouter](https://openrouter.ai/)
2. Buat API key di dashboard
3. Gunakan model gratis seperti `z-ai/glm-4.5-air:free`

#### OpenAI
1. Daftar di [OpenAI](https://platform.openai.com/)
2. Buat API key
3. Ubah `BaseUrl` menjadi `https://api.openai.com/v1`
4. Ubah `ModelName` menjadi model OpenAI seperti `gpt-3.5-turbo` atau `gpt-4`

### Mendapatkan Course Links

1. Buka course yang ingin diselesaikan di Google Cloud Skills Boost
2. Copy URL course tersebut (contoh: `https://www.cloudskillsboost.google/course_templates/1266`)
3. Tambahkan ke array `CoursesLink` di `appsettings.json`

## 🚀 Cara Menjalankan

1. Build project:
```bash
dotnet build
```

2. Jalankan aplikasi:
```bash
dotnet run --project csb-labfree-automation
```

Atau jalankan dari direktori project:
```bash
cd csb-labfree-automation
dotnet run
```

## 📁 Struktur Project

```
csb-labfree-automation/
├── csb-labfree-automation/
│   ├── Models/
│   │   └── QuizQuestion.cs          # Model untuk quiz question
│   ├── utils/
│   │   └── CourseLogger.cs          # Utility untuk logging
│   ├── CookieHelper.cs              # Helper untuk handle cookies
│   ├── CoursesHandler.cs            # Handler untuk proses course
│   ├── QuizSolver.cs                # AI-powered quiz solver
│   ├── SurveyHandler.cs             # Handler untuk survey
│   ├── Program.cs                   # Entry point aplikasi
│   ├── appsettings.example.json     # Template konfigurasi
│   └── appsettings.json             # Konfigurasi (tidak di-commit)
├── .gitignore
└── README.md
```

## 🛠️ Dependencies

- **Microsoft.Playwright** - Browser automation
- **AngleSharp** - HTML parsing
- **OpenAI** - OpenAI API client
- **Azure.AI.OpenAI** - Azure OpenAI integration
- **Spectre.Console** - Console UI
- **Microsoft.Extensions.Configuration** - Configuration management

## ⚠️ Disclaimer

Tool ini dibuat untuk tujuan edukasi dan otomasi pribadi. Penggunaan tool ini sepenuhnya menjadi tanggung jawab pengguna. Pastikan untuk mematuhi Terms of Service dari Google Cloud Skills Boost.

## 📝 Notes

- Browser akan terbuka dalam mode non-headless dengan slow motion 500ms untuk debugging
- Progress akan ditampilkan di console
- Jika terjadi error, pastikan cookies masih valid (tidak expired)
- Untuk mengganti course, cukup update array `CoursesLink` di `appsettings.json`

## 🐛 Troubleshooting

### Error: "App:CookiesFile not found in appsettings.json"
- Pastikan Anda sudah membuat file `appsettings.json` dari `appsettings.example.json`
- Pastikan field `App:Cookies` ada dan berisi cookie JSON yang valid

### Error: "App:OpenAI:ApiKey not found in appsettings.json"
- Pastikan API key sudah diisi di `appsettings.json`

### Browser tidak bisa membuka halaman
- Pastikan cookies masih valid
- Coba login ulang dan export cookies baru
- Periksa koneksi internet

### Quiz tidak terjawab dengan benar
- Model AI gratis mungkin tidak selalu akurat
- Pertimbangkan menggunakan model yang lebih powerful seperti GPT-4
- Periksa API key dan quota

## 📄 License

MIT License - Gunakan dengan bijak!

## 🤝 Contributing

Pull requests are welcome! Untuk perubahan besar, silakan buka issue terlebih dahulu untuk diskusi.

