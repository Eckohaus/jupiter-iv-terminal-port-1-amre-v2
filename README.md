# jupiter-iv-terminal-port-1-amre-v2

**C# / .NET 8 Staging Feasibility Test for the Angular Momentum Reaction Engine (AMRE)**

This repository is a baseline Blazor WebAssembly (.NET 8) and ASP.NET Core build created to test whether a C# DOM-driven architecture could serve as a staging foundation for AMRE xlsx transliterations alongside the legacy Fortran and Python cores. At this vector, that staging track is paused.

Registered under the abstract identifier Jupiter-IV-TERMINAL.

## Technology Stack
* Frontend (C# DOM): Blazor WebAssembly (.NET 8)
* Backend (SaaS API): ASP.NET Core Web API
* Engine Core: Fortran (gfortran) & Python 3.x
* Visualization: Plotly / D3.js (via JS Interop)

## Staging Status & Alternative Track
While evaluating languages and server topologies suited to staging xlsx transliterations, this build was used to test the underlying C# / .NET 8 layout as a potential base for AMRE. That staging work is currently paused on this branch.

As an alternative candidate track to revisit later alongside the Fortran and Python cores, Rust (via Wasm/Spin) is supported on Akamai Functions (alongside Go, JavaScript/TypeScript, and Python) and remains an option for deterministic parsing/staging adjuncts rather than replacing native Fortran execution.
