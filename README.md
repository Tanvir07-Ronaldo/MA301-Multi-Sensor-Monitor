<div align="center">

<img src="assets/logo.jpg" alt="DOIT Co., Ltd." width="200"/>

<br/><br/>

# MA301 Multi Sensor Monitor
### Real-Time Seismic Monitoring & Analysis System

[![Platform](https://img.shields.io/badge/Platform-Windows-0078D7?style=for-the-badge&logo=windows)](https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor)
[![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp)](https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor)
[![Framework](https://img.shields.io/badge/Framework-.NET%20WinForms-512BD4?style=for-the-badge&logo=dotnet)](https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor)
[![Database](https://img.shields.io/badge/Database-MySQL-4479A1?style=for-the-badge&logo=mysql)](https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor)
[![Status](https://img.shields.io/badge/Status-Active-00C853?style=for-the-badge)](https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor)

> Developed by **Mohammad Tanvir** · AI Software Engineer @ [DOIT Co., Ltd.](https://www.k-doit.com) · Daejeon, South Korea

</div>

---

## 📸 Live System Screenshot

<div align="center">
<img src="assets/screenshot.jpg" alt="MA301 Live Monitor" width="100%"/>

*MA301PLUS live monitoring — Waveform (HGE/HGN axes), FFT Analysis, and Spectrogram running simultaneously at 192.168.0.104:1204*
</div>

---

## 🌟 Overview

**MA301 Multi Sensor Monitor** is a professional-grade desktop application for real-time seismic data acquisition, visualization, and analysis. Built for the **MA301PLUS geophone sensor**, it enables engineers and researchers to monitor ground vibrations with precision — from raw waveform display to frequency-domain analysis.

Designed for smart mining and seismic monitoring applications, this system forms the software backbone of **DOIT Co., Ltd.'s** field-deployable seismic monitoring infrastructure.

---

## ✨ Key Features

| Feature | Description |
|---|---|
| 🔴 **Live Waveform Display** | Real-time multi-axis seismic waveform (HGE / HGN / HGZ) via OxyPlot |
| 📊 **FFT Analysis** | Frequency-domain Fast Fourier Transform with magnitude spectrum |
| 🌈 **Spectrogram View** | Time-frequency heatmap visualization (0–50 Hz range) |
| 🌐 **UDP Data Reception** | High-speed 1220-byte frame parsing on port 1204 |
| 🗄️ **MySQL Integration** | Automatic data logging to MySQL database |
| 📁 **MiniSEED Export** | Standard seismological format export via Python bridge |
| 📡 **Multi-Sensor Grid** | Manage and monitor multiple sensors simultaneously |
| ⚙️ **Device Configuration** | Full sensor command set (Start/Stop/Sampling/Alarm/Reset) |
| 📋 **Event Logger** | Timestamped system log with color-coded severity levels |
| ⏱️ **Stream Health Monitor** | Auto-detects slow/stalled packet streams with real-time alerts |

---

## 🏗️ System Architecture
MA301PLUS Sensor (192.168.0.104:1204)

│

│  UDP · 1220-byte frames · Big-Endian

▼

┌─────────────────────────────────┐

│     UDP Listener (Port 1204)    │

│     Frame Parser & Validator    │

└────────────┬────────────────────┘

│

┌─────────┼──────────┐

▼         ▼          ▼

Waveform    FFT      Spectrogram

(OxyPlot)  Engine    Renderer

│         │          │

└────┬────┴──────────┘

│

┌────▼─────┐     ┌──────────────┐

│  MySQL   │     │  MiniSEED    │

│  Logger  │     │  Exporter    │

│  (8.0)   │     │  (Python)    │

└──────────┘     └──────────────┘
---

## 🛠️ Technology Stack

| Layer | Technology |
|---|---|
| **Language** | C# (.NET Framework / WinForms) |
| **UI Framework** | Windows Forms + OxyPlot 2.x |
| **Visualization** | OxyPlot (Waveform, FFT, Spectrogram) |
| **Protocol** | UDP Socket · 1220-byte Big-Endian frame |
| **Database** | MySQL 8.0 (MySql.Data connector) |
| **Export** | MiniSEED via Python bridge (ObsPy) |
| **IDE** | Visual Studio 2022 |

---

## 📡 Hardware Compatibility

| Parameter | Value |
|---|---|
| **Sensor Model** | MA301PLUS Geophone |
| **IP Address** | 192.168.0.104 |
| **Port** | 1204 (UDP) |
| **Frame Size** | 1220 bytes |
| **Byte Order** | Big-Endian |
| **Channels** | HGE · HGN · HGZ |
| **Frequency Range** | 0 – 50 Hz |

---

## ⚙️ Sensor Command Set

| Command | Description | Request | Response |
|---|---|---|---|
| `StartMeasure` | Begin data streaming | 8 bytes | 12 bytes |
| `EndMeasure` | Stop data streaming | 8 bytes | 12 bytes |
| `GetSysInfo` | Read system configuration | 8 bytes | 12 bytes |
| `SetSysInfo` | Write system configuration | 8 bytes | 12 bytes |
| `GetAlarm` | Read alarm thresholds | 8 bytes | 12 bytes |
| `SetAlarm` | Write alarm thresholds | 8 bytes | 12 bytes |
| `SetSampling` | Configure sample rate | 8 bytes | 12 bytes |
| `Reset` | Hardware reset | 8 bytes | 12 bytes |

---

## 🚀 Getting Started

### Prerequisites

- Windows 10 / 11 (64-bit)
- .NET Framework 4.8 or higher
- Visual Studio 2022
- MySQL 8.0 Server
- Python 3.x + ObsPy (for MiniSEED export)

### Installation

```bash
# 1. Clone the repository
git clone https://github.com/Tanvir07-Ronaldo/MA301-Multi-Sensor-Monitor.git

# 2. Open solution in Visual Studio
# Double-click Ma301+software.sln

# 3. Restore NuGet packages
# Tools → NuGet Package Manager → Restore

# 4. Build and Run
# Press F5
```

### Quick Start
Launch MA301 Multi Sensor Monitor
Click  [+ Add Device]
Enter: IP = 192.168.0.104 | Port = 1204 | Location = Lab-A
Click  [▷ Start]
Waveform · FFT · Spectrogram windows open automatically
---

## 📂 Project Structure
Ma301+software/

├── assets/

│   ├── logo.jpg               # DOIT Co., Ltd. logo

│   ├── screenshot.jpg         # Live system screenshot

│   └── business_card.jpg      # Developer contact card

├── Program.cs                 # Application entry point

├── Form1.cs                   # Main dashboard & device manager

├── Sensor.cs                  # Sensor model & UDP socket logic

├── WaveformWindow.cs          # Real-time waveform (OxyPlot)

├── AnalysisWindow.cs          # FFT + Spectrogram analysis

├── AiEngineClient.cs          # AI Engine integration layer

├── Properties/

├── Ma301+software.csproj

├── packages.config

└── App.config
---

## 🏢 About DOIT Co., Ltd.

<img src="assets/logo.jpg" alt="DOIT Co., Ltd." width="160"/>

**주식회사 두잇 (DOIT Co., Ltd.)** is a South Korean technology company specializing in smart monitoring systems, AI-driven industrial solutions, and seismic monitoring infrastructure.

> *"For Vision, Dream, Future Together!!"*

🌐 [www.k-doit.com](https://www.k-doit.com) · 📍 34210 10-40, Hakhajungang-ro 127, Yuseong-gu, Daejeon, Korea

---

## 👨‍💻 Developer

<div align="center">
<img src="assets/business_card.jpg" alt="Mohammad Tanvir - AI Software Engineer" width="600"/>
</div>

<br/>

| Contact | Details |
|---|---|
| 📧 Email | tanvir710@k-doit.com |
| 📱 Mobile | +82-10-4638-2868 |
| 🌐 Company | [www.k-doit.com](https://www.k-doit.com) |
| 📍 Address | 34210 10-40, Hakhajungang-ro 127, Yuseong-gu, Daejeon, Korea |
| 🐙 GitHub | [Tanvir07-Ronaldo](https://github.com/Tanvir07-Ronaldo) |

---

## 📄 License

This project is proprietary software developed for **DOIT Co., Ltd.**
© 2026 DOIT Co., Ltd. All rights reserved.

---

<div align="center">
<sub>Built with ❤️ for precision seismic monitoring · DOIT Co., Ltd. · Daejeon, South Korea · 2026</sub>
</div>