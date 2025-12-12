# AegisRecon

[![Build Status](https://github.com/kareemharimech7-max/AegisRecon/actions/workflows/build.yml/badge.svg)](https://github.com/kareemharimech7-max/AegisRecon/actions)
[![Release](https://img.shields.io/github/v/release/kareemharimech7-max/AegisRecon?color=blue)](https://github.com/kareemharimech7-max/AegisRecon/releases)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![dotnet](https://img.shields.io/badge/dotnet-net10.0-512BD4.svg)](https://dotnet.microsoft.com/)

AegisRecon is a lightweight, modular network reconnaissance and vulnerability scanning tool written in C# targeting .NET. It performs fast port scanning and simple banner-based vulnerability analysis.

## Features
- Concurrent port scanning with a configurable thread cap
- Banner grabbing and simple vulnerability heuristics (examples: vsftpd 2.3.4 backdoor, Telnet, legacy IIS, PHP 5.x)
- Minimal, console-based UI for quick local use

## Requirements
- .NET SDK targeting `net10.0` (install from https://dotnet.microsoft.com if needed)

## Build
From the repository root run:

```bash
dotnet build
```

## Run
Run the project from the repo root:

```bash
dotnet run --project AegisRecon.csproj
```

The program will prompt for a target IP (default: `127.0.0.1`) and then scan ports 1–1024 by default.

## Usage Notes
- Default scanning range is defined in `Program.cs` (startPort/endPort). Modify there to change ranges or add CLI parsing.
- The project includes a `ScanController` that limits concurrency (default 100 threads) and a `VulnAnalyzer` with simple banner checks. You can extend `VulnAnalyzer` to add more checks or integrate external vulnerability feeds.

## Contributing
- Fork the repo, make changes on a feature branch, and open a pull request. Please include tests for new analysis rules when applicable.

## License
This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.

## Contact
For questions or suggestions, open an issue in the repository.

---
