<p align="center">
  <img src="docs/images/cover.png" alt="OJT Tracker: time in, time out, and your Daily Time Record fills itself in. Developed by Logan M. Panucat. Three phones show the Records, Today and Form 48 screens.">
</p>

<p align="center">
  <a href="https://github.com/Ezgaminglogan/OJT-Tracker/releases/latest"><img src="docs/images/download.svg" width="260" height="60" alt="Download APK"></a><br>
  <sub>For Android 7 or newer</sub>
</p>

<p align="center">
  <img alt="Android 7 or newer" src="https://img.shields.io/badge/Android-7%2B-0E4A47?logo=android&logoColor=F5A623">
  <img alt=".NET 10 MAUI Blazor Hybrid" src="https://img.shields.io/badge/.NET_10-MAUI_Blazor_Hybrid-0E4A47?logo=dotnet&logoColor=F5A623">
  <img alt="Tailwind CSS 4" src="https://img.shields.io/badge/Tailwind_CSS-4-0E4A47?logo=tailwindcss&logoColor=F5A623">
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-on_device-0E4A47?logo=sqlite&logoColor=F5A623">
  <img alt="Built with bun" src="https://img.shields.io/badge/bun-front_end-0E4A47?logo=bun&logoColor=F5A623">
  <img alt="Works offline" src="https://img.shields.io/badge/Internet-not_needed-F5A623">
</p>

<p align="center">
  <a href="#features">Features</a> |
  <a href="#screenshots">Screenshots</a> |
  <a href="#how-hours-are-counted">How hours are counted</a> |
  <a href="#build-it-yourself">Build it yourself</a> |
  <a href="#project-structure">Project structure</a>
</p>

OJT Tracker is an offline Android app for students recording their on-the-job training hours. It works like a bundy clock: tap once to time in, tap again to time out. The app adds up your hours and fills in **Civil Service Form No. 48 (Daily Time Record)**, ready to print and sign.

## Features

<table>
  <tr>
    <td width="64"><img src="docs/images/icons/clock.svg" width="48" height="48" alt=""></td>
    <td><strong>One-tap time in and out</strong><br>A live clock and one large button. Each time is stamped onto your time card, and you can undo a mistake.</td>
    <td width="64"><img src="docs/images/icons/form.svg" width="48" height="48" alt=""></td>
    <td><strong>Form 48, filled in for you</strong><br>Arrivals, departures and undertime for the whole month, laid out like the paper form.</td>
  </tr>
  <tr>
    <td><img src="docs/images/icons/print.svg" width="48" height="48" alt=""></td>
    <td><strong>Print or save as PDF</strong><br>Two copies side by side on one A4 page, through Android's own print screen.</td>
    <td><img src="docs/images/icons/calendar.svg" width="48" height="48" alt=""></td>
    <td><strong>Fix any day</strong><br>Forgot to time out? Tap the day to correct it, or add a note such as "Holiday".</td>
  </tr>
  <tr>
    <td><img src="docs/images/icons/done.svg" width="48" height="48" alt=""></td>
    <td><strong>See what's left</strong><br>A progress bar shows the hours you've completed and how many remain.</td>
    <td><img src="docs/images/icons/settings.svg" width="48" height="48" alt=""></td>
    <td><strong>Your own schedule</strong><br>Set your required hours, official hours, and whether times count by the minute or to the nearest 15 or 30.</td>
  </tr>
</table>

**Private and offline.** There is no account, and the app makes no network requests. Records are stored in a database on the phone.

## Screenshots

<table>
  <tr>
    <th>Splash</th>
    <th>Today</th>
    <th>Records</th>
    <th>Edit a day</th>
    <th>Form 48</th>
  </tr>
  <tr>
    <td><img src="docs/images/splash.png" width="168" alt="Splash screen with the logo on a clock dial and a card reading Developed by Logan M. Panucat, with Portfolio and GitHub buttons"></td>
    <td><img src="docs/images/today.png" width="168" alt="Today screen with a clock, a Time in button, the day's time card and a progress bar"></td>
    <td><img src="docs/images/records.png" width="168" alt="Records screen listing each day of December with its times and total"></td>
    <td><img src="docs/images/day.png" width="168" alt="Day editor with morning and afternoon arrival and departure times, and a note"></td>
    <td><img src="docs/images/form-48.png" width="168" alt="Form 48 screen with the month's arrivals, departures and undertime"></td>
  </tr>
</table>

The layout adapts to small phones, landscape and tablets:

<p align="center">
  <img src="docs/images/tablet.png" width="720" alt="Tablet layout with the menu on the left, the clock in the middle and the time card on the right">
</p>

<sub>The trainee names and times in these images are made up.</sub>

## How hours are counted

| | Rule |
|---|---|
| **Rendered hours** | The actual time from each arrival to its departure, including time outside official hours. |
| **Minutes** | Every minute counts, unless you choose the nearest 15 or 30 minutes in Settings. The actual times are always kept. |
| **Undertime** | The official time you were not present. Staying late does not cancel it. |
| **Weekends** | Sundays never have undertime. Saturdays have it only if you set official hours for them. |
| **Days with no times** | No undertime is shown, so add a note for absences. |

> [!NOTE]
> Schools and companies differ on what they credit. Check with your coordinator, especially about time outside official hours.

## Build it yourself

You need:

- the [.NET 10 SDK](https://dotnet.microsoft.com/download) with the MAUI Android workload: `dotnet workload install maui-android`
- [bun](https://bun.sh)
- a JDK and the Android SDK, with `JAVA_HOME` and `ANDROID_HOME` set

Get the code and run the tests:

```powershell
git clone https://github.com/Ezgaminglogan/OJT-Tracker.git
cd OJT-Tracker
dotnet test tests/OjtTracker.Core.Tests
```

Build the APK. This also runs bun to build the styles, scripts and icons:

```powershell
dotnet publish src/OjtTracker -c Release
```

Copy `com.ojttracker.app-Signed.apk` from `src/OjtTracker/bin/Release/net10.0-android/publish/` to your phone and open it. It is signed with a debug key, which is fine for your own phone.

To sign with your own key instead, create one with the alias `ojt-tracker`, then set these before building. Keep the keystore outside this folder, and back it up: without it you can't update an app you've already shared.

```powershell
$env:OJT_KEYSTORE = "C:\path\to\your.keystore"
$env:OJT_KEYSTORE_PASSWORD = "your password"
```

> [!TIP]
> If the app looks unstyled on an older phone, update **Android System WebView** in the Play Store.

## Built with

| Part | Choice |
|---|---|
| App | [.NET MAUI Blazor Hybrid](https://learn.microsoft.com/aspnet/core/blazor/hybrid/), Android only |
| Database | SQLite with the [sqlite-net](https://github.com/praeclarum/sqlite-net) ORM |
| Styles | [Tailwind CSS](https://tailwindcss.com) |
| Icons | [HugeIcons](https://hugeicons.com) free set |
| Animation | [Motion](https://motion.dev) |
| Font | [Archivo](https://github.com/Omnibus-Type/Archivo), under the [SIL Open Font License](src/OjtTracker/wwwroot/fonts/archivo-LICENSE.txt) |
| Front-end tools | [bun](https://bun.sh) |

The whole app uses four colors:

| Pine | Amber | Mist | Ink |
|:---:|:---:|:---:|:---:|
| ![Pine](https://img.shields.io/badge/-%230E4A47-0E4A47?style=for-the-badge) | ![Amber](https://img.shields.io/badge/-%23F5A623-F5A623?style=for-the-badge) | ![Mist](https://img.shields.io/badge/-%23F3F8F5-F3F8F5?style=for-the-badge) | ![Ink](https://img.shields.io/badge/-%2310272B-10272B?style=for-the-badge) |

## Project structure

```
src/
  OjtTracker/              The Android app
    Components/
      Layout/              App frame and navigation
      Pages/               One folder per screen: Today, Records, Form48, Settings
      Shared/              Parts used by several screens
    Frontend/              Source for everything bun builds
      scripts/             Animations
      styles/              Tailwind CSS and the four colors
      icons.json           The HugeIcons the app uses
      build.js             Builds the CSS, JavaScript, fonts and icons
    Platforms/Android/     Manifest and Android entry points
    Resources/             App icon and splash screen
    Services/              Android printing
    wwwroot/               Built files. Edit Frontend/ instead.
  OjtTracker.Core/         Everything that needs no Android
    Data/                  SQLite storage
    Models/                Day records and settings
    Time/                  Hour and undertime rules
tests/
  OjtTracker.Core.Tests/   Tests for the rules and storage
docs/images/               Images used on this page
```

To use another icon, add it to `Frontend/icons.json`, build, and show it with `<Icon Name="..." />`.

---

<p align="center">
  <img src="docs/images/logo.svg" width="56" height="56" alt="OJT Tracker logo"><br>
  Made by <a href="https://github.com/Ezgaminglogan">@Ezgaminglogan</a>
</p>
