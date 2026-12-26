# LLVM_ESPB Translator — Commercial License

**`llvm_espb`** (the LLVM IR `.bc` → `.espb` bytecode compiler/translator) is **dual-licensed**:

1. **Open Source — GNU Affero General Public License v3.0 (GNU AGPLv3)** — see [`LICENSE`](LICENSE).
2. **Commercial License** — governed by the terms summarized below and executed per customer/product agreement.

---

## Why Dual Licensing?

Under **GNU AGPLv3**, if you embed `llvm_espb`, integrate it into a proprietary SDK/IDE/build tool, or deploy it as part of a hosted translation API or SaaS platform, you must release the corresponding source code of your combined application or network service under **GNU AGPLv3** (including Section 13 network-service source-disclosure obligations).

A **Commercial License** removes AGPLv3 copyleft and source-disclosure obligations so you can:

* Integrate `llvm_espb` into **private/proprietary CI/CD pipelines**, closed-source firmware build systems, IDEs, or developer SDKs without open-sourcing your proprietary toolchain.
* Distribute **commercial developer tools or desktop products** (including bundled `.bc → .espb` compilation pipelines) under your own EULA.
* Operate **private or commercial SaaS / cloud `.bc → .espb` translation services** without Section 13 source disclosure.

---

## License-Only Model (No Support Included)

`llvm_espb` is independently maintained. To keep licensing accessible and predictable:

* **License-Only by default**: A Commercial License grants compilation, embedding, and proprietary distribution/hosting rights **AS IS**, with **no support obligations, custom engineering, or SLA** included.
* **Optional consulting**: Dedicated toolchain customization, opcode extensions, or priority bugfixes are only provided if separately agreed in writing.

---

## Typical Commercial Tiers

| Tier | Intended Scope |
| --- | --- |
| **Indie / Single Product** | One commercial product/SDK or internal company build pipeline without AGPLv3 source disclosure. |
| **Business / Multi-Product** | Multiple products, commercial IDEs/SDKs, or developer teams within one company. |
| **Enterprise / Hosted SaaS** | Organization-wide use, hosted cloud `.bc → .espb` compilation services, and custom enterprise terms. |

*(Pair this with an ESPB Runtime/Firmware Commercial License when shipping proprietary ESP32 firmware — see [`smersh1307n2/ESPB`](https://github.com/smersh1307n2/ESPB).)*

---

## Third-Party Components

Commercial licensing covers original `llvm_espb` code authored by Smersh. Third-party NuGet/native dependencies remain subject to their respective upstream open-source licenses:

* **`LLVMSharp` / `libLLVM` / `ClangSharp.Interop`**: Apache License 2.0 with LLVM Exception / MIT.
* **`.NET` Runtime**: MIT License.

---

## Contact & Licensing Inquiries

* **Email**: `smersh@bk.ru` (include company/name, target product or service, and desired tier)
* **Project / Boosty**: https://boosty.to/espb
* **Web Translator**: http://espb.runasp.net/

Copyright (c) 2025-2026 Smersh. All rights reserved for commercial licensing.
