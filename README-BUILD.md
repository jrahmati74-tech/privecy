# Privacy Manager — Automated Cloud Build (No Local Dev Tools)

> **Honest verification status:** This project was authored in a Linux web sandbox that cannot compile .NET 8 WPF binaries or generate/run `Setup.exe`. Use the included **GitHub Actions cloud workflow** below to compile, smoke-test, and download `Setup.exe` on a real Microsoft Windows runner **without installing .NET SDK, Python, or Inno Setup on your computer**.

## Option A — Cloud Build on GitHub Actions (Zero Local Tools)
1. Create a new GitHub repository (private or public).
2. Upload the unzipped contents of this `PrivacyManager` folder (making sure `.github/workflows/build-windows-setup.yml` is included at the repository root).
3. Open the **Actions** tab in GitHub → select **Build Windows Setup.exe** → click **Run workflow**.
4. Wait ~3–5 minutes for the Microsoft `windows-latest` runner to:
   - Publish the self-contained 64-bit `PrivacyManager.exe` (no Python or .NET runtime required for end users)
   - Compile `dist-installer/Setup.exe` with Inno Setup 6
   - Run an automated silent install & uninstall smoke test + SHA-256 checksum
5. Open the completed workflow run and download **`PrivacyManager-Windows-x64-Setup`** under **Artifacts** (contains `Setup.exe` and `Setup.exe.sha256`).

## Option B — Manual Local Build (Optional, Developer Machine Only)
If building locally on Windows 10/11 with .NET 8 SDK + Inno Setup 6:
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\build-setup.ps1
```

## Interactive GUI Verification Checklist on Windows 10 & Windows 11
- [ ] Run `Setup.exe` on a PC with **no Python and no .NET SDK** installed.
- [ ] Confirm automated installation starts after user confirmation and desktop shortcut is created when selected.
- [ ] Verify the app starts as standard user (**no UAC prompt on launch**).
- [ ] Verify Persian (RTL) and English (LTR) UI switching plus Light/Dark themes.
- [ ] Verify Location, Camera, and Microphone statuses match Windows Settings, confirmation appears before every edit, and backups write to `%LocalAppData%\PrivacyManager\Backups`.
- [ ] Verify IP leak protection starts **OFF**, unsupported VPNs explicitly show inactive/unsupported, and UAC triggers only on demand.
- [ ] Verify full uninstall removes app binaries while leaving personal files untouched.
- [ ] Optional before public distribution: Authenticode-sign `PrivacyManager.exe` and `Setup.exe` to prevent Windows SmartScreen warnings.

## روش ساخت خودکار ابری بدون نصب هیچ ابزار روی سیستم (فارسی)
۱. این پروژه را در یک مخزن جدید GitHub (خصوصی یا عمومی) آپلود کنید (فایل `.github/workflows/build-windows-setup.yml` در ریشه مخزن باشد).
۲. وارد تب **Actions** شوید، ورکفلوی **Build Windows Setup.exe** را انتخاب و روی **Run workflow** کلیک کنید.
۳. پس از چند دقیقه، از بخش **Artifacts** فایل آماده و خودبسنده **`Setup.exe`** (به‌همراه هش `SHA256`) را دانلود کنید.
