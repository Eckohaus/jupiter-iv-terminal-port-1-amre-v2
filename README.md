# jupiter-iv-terminal-port-1-amre-v2

**A Greenfield SaaS Migration of the Angular Momentum Reaction Engine (AMRE)**

This repository serves as the Phase 2 evolution of the AMRE platform. It transitions the original static web interface into a multi-tenant, C# DOM-driven SaaS architecture, while preserving the legacy Fortran and Python computational cores.

Registered under the abstract identifier `Jupiter-IV-TERMINAL`.

## Technology Stack
* **Frontend (C# DOM):** Blazor WebAssembly (.NET 8)
* **Backend (SaaS API):** ASP.NET Core Web API
* **Engine Core:** Fortran (gfortran) & Python 3.x
* **Visualization:** Plotly / D3.js (via JS Interop)

## Repository Architecture

```text
jupiter-iv-terminal-port-1-amre-v2/
├── AMRE.sln                                # The Master Shipyard File
│
├── src/                                    # The New SaaS Stack
│   ├── AMRE.Client/                        # (Blazor WebAssembly) The C# DOM UI
│   ├── AMRE.Server/                        # (ASP.NET Core API) The SaaS Gatekeeper
│   └── AMRE.Shared/                        # (C# Models) Data structures like "Formula_A"
│
├── engine/                                 # The Legacy Payload (Migrated from V1)
│   ├── amre/                               # Fortran Binaries (base_equation.f90)
│   ├── tools/                              # Python Data Fetchers (IERS scripts)
│   └── codec/                              # Nucleotide translation logic
│
└── .github/workflows/                      # CI/CD Actions (to build .NET & Fortran)
