# KMBox NET - Official Protocol Tester & Diagnostics

A high-performance C# (.NET 8.0) application designed to test and diagnose **KMBox NET** hardware devices. This tool uses the **official 2024/2025 protocol** (72-byte packets) to ensure maximum compatibility with the latest firmwares.

Developed by **Ambroise**.

![Preview](preview.png)

## Download & Quick Start (Non-Developers)

If you just want to test your KMBox without installing developer tools:

1. Go to the **[Releases](https://github.com/Krzanowski-Ambroise/kmbox-net-tester/releases)** section.
2. Download the latest `KMBoxTester.exe`.
3. Run it directly! (No installation required).

---

## Features

- **Official Protocol Support**: Implements the official C++ packet structure (72 bytes) and OpCodes (`0xaf3c2828`, `0xaede7345`).
- **Professional Diagnostics**:
  - Real-time **RTT (Round Trip Time)** measurement.
  - **Jitter** analysis (connection stability).
  - **Packet Loss** tracking.
  - Performance rating (Godlike, Excellent, Good, Poor).
- **Movement Validation**:
  - Quick relative move tests.
  - Fluid **Circle Test** to verify polling rate and smoothness.
- **Hardware Integration**:
  - Supports custom IP, Port, and UUID (MAC).
  - **Local IP Binding**: Ensures correct network interface selection for low-latency responses.
  - **Config Persistence**: Automatically saves your last successful configuration.

## Requirements

- **.NET 8.0 SDK**
- **KMBox NET Hardware** (connected via Ethernet)
- **Windows OS** (Firewall must be configured or disabled to allow UDP responses)

## Installation & Usage

1. **Clone the repository**:
   ```powershell
   git clone https://github.com/Krzanowski-Ambroise/kmbox-net-tester.git
   ```
2. **Run the application**:
   ```powershell
   dotnet run
   ```
3. **Configure Connection**:
   - **KMBox IP**: Default is usually `192.168.2.188`.
   - **Port**: Check your KMBox screen (common: `8320`, `8338`, `1234`).
   - **UUID/MAC**: Enter the ID displayed on your hardware.
   - **Local IP**: Enter the IP of your PC's Ethernet card (e.g., `192.168.2.100`).

## Diagnostics Explained

![Diagnostics](diagnostics.png)

This tool is specifically useful for **DMA (Direct Memory Access)** setups. By using the **Professional Diagnostics (Option 4)**, you can verify if your network configuration is optimized for low-latency execution.

| Metric | Target | Description |
| :--- | :--- | :--- |
| **Average Latency** | < 1.0ms | Time for a command to be acknowledged by the KMBox. |
| **Jitter** | < 0.5ms | Consistency of the network transmission. |
| **Packet Loss** | 0% | Reliability of the UDP stream. |

## Legal Disclaimer

This tool is for educational and diagnostic purposes only. The developers are not responsible for any misuse of this software in online gaming environments.

---
**Made with by Ambroise**
