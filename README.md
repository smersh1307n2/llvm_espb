# `llvm_espb` — LLVM IR to ESPB Bytecode Translator

A .NET 9 compiler/translator using `LLVMSharp` / `libLLVM` 20.1.2 to convert LLVM IR bitcode (`.bc`) into portable `.espb` bytecode modules for ESP32 / ESP32-C3 devices running the [ESPB](https://github.com/smersh1307n2/ESPB) runtime.

## Features

* **LLVM IR `.bc` → `.espb` Binary Generation**: Emits compact `.espb` sections (`Types`, `Functions`, `Code`, `Imports`, `Exports`, `Data`, `Relocations`, `cbmeta`, `immeta`).
* **Graph-Coloring Register Allocator & Optimizations**:
  * Register allocator (`GraphColoringAllocator.cs`), `alloca`-to-register promotion (enabled by default; `--no-alloca-opt` to disable), call-result forwarding (`--no-call-result-opt`), peephole/LLVM passes, and register patching (`--patch-regs`).
* **FFI & Callback Metadata (`immeta` / `cbmeta`)**:
  * Automatic pointer/parameter/callback analysis (`SmartParameterAnalyzer.cs`, `AdvancedParameterAnalysis.cs`) plus manual overrides via `.hints` files (`-hi <file>`, see [`HINTS_SPECIFICATION.md`](HINTS_SPECIFICATION.md)).
* **Indexed Fast Imports (`.sym`)**:
  * Resolves host symbols into compact `INDEXED|FAST_CUSTOM` / `INDEXED|FAST_IDF` indices via `--custom-fast <file>` and `--idf-fast <file>` (see [`readmi.txt`](readmi.txt)).

## Requirements & Building

* [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (`net9.0`, Windows / Linux x64)

```bash
dotnet build LLVM_ESPB.csproj -c Release
```

## Usage Examples

```bash
# Basic translation
dotnet bin/Release/net9.0/LLVM_ESPB.dll -v linked_module.bc output.espb

# With fast host symbol tables and hints
dotnet bin/Release/net9.0/LLVM_ESPB.dll -v \
  --custom-fast custom_fast.sym \
  --idf-fast idf_fast.sym \
  -hi linked_module.hints \
  linked_module.bc output.espb
```

See [`readmi.txt`](readmi.txt) and [`HINTS_SPECIFICATION.md`](HINTS_SPECIFICATION.md) for detailed flags and `.hints` syntax.

## Related Repositories

* **[ESPB](https://github.com/smersh1307n2/ESPB)**: ESP32/ESP32-C3 runtime (Interpreter, Xtensa/RISC-V JIT, on-device Flash AOT XIP), `espb_manager`, `espb_ctl_coap`, and test suites.
* **[ESPB_Desktop_Client](https://github.com/smersh1307n2/ESPB_Desktop_Client)**: .NET 10 `Espb.ControlClient` CoAP library and Windows WPF desktop client.
* **[ESP32_PRJ_TO_LLVM](https://github.com/smersh1307n2/ESP32_PRJ_TO_LLVM)**: Helper toolchain for compiling ESP-IDF module sources to `.bc`.
* **[ESPB Web Translator](http://espb.runasp.net/)**: Hosted `.bc` → `.espb` translation service.

## License

**`llvm_espb`** is **dual-licensed**:

* **Open Source — GNU AGPLv3 ([`LICENSE`](LICENSE))**: Free to use, modify, and redistribute under the GNU Affero General Public License v3.0 (including Section 13 network-service source-disclosure requirements for hosted/API translation services).
* **Commercial License ([`COMMERCIAL-LICENSE.md`](COMMERCIAL-LICENSE.md))**: Permits embedding in closed-source SDKs/IDEs, proprietary CI/CD pipelines, commercial desktop tools, and private/hosted translation services without AGPLv3 source disclosure. Issued as **License-Only** (no support/SLA included). Contact `smersh@bk.ru` or visit [Boosty](https://boosty.to/espb).
* **Contributing ([`CONTRIBUTING.md`](CONTRIBUTING.md))**: All contributions are accepted under the dual-license Contributor License Agreement (CLA).
* **Third-Party Attribution**: `LLVMSharp`, `libLLVM`, `ClangSharp.Interop`, and `.NET` remain under their respective upstream licenses (Apache-2.0 with LLVM Exception / MIT).
