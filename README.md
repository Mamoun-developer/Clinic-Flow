# 🏥 ClinicFlow API

A modern, domain-driven **Clinic Appointment & Operations Management Backend** built with **ASP.NET Core**, **Clean Architecture**, and **Tactical Domain-Driven Design (DDD)**.

---

## 🏗️ Architecture Overview

ClinicFlow follows **Clean Architecture** principles to maintain strict separation of concerns, high testability, and independence from external frameworks:

```text
ClinicFlow/
├── ClinicFlow.Domain          # Enterprise business logic, Aggregates, Entities, Value Objects, Domain Events & Result Pattern
├── ClinicFlow.Application     # Use cases (CQRS with MediatR), DTOs, Validators (FluentValidation) & Interfaces
├── ClinicFlow.Infrastructure  # EF Core persistence, Interceptors, Repositories & External integrations
└── ClinicFlow.Api             # RESTful endpoints, Middlewares, Dependency Injection & Swagger/OpenAPI
```

---

## 🧠 Domain-Driven Design (Tactical DDD) Highlights

The `ClinicFlow.Domain` layer encapsulates all core clinic invariants without external dependencies:

- **Aggregates & Entities:**
  - **`Appointment` (Aggregate Root):** Manages the full appointment lifecycle (`Scheduled` -> `Confirmed` -> `Completed` / `Cancelled` / `NoShow`), rescheduling, time-overlap detection, and dynamic calculation of total fees and duration across multiple medical procedures.
  - **`AppointmentService` (Child Entity):** Represents individual medical services attached to an appointment, preserving historical pricing and duration snapshots.
  - **`Doctor`:** Manages specialist profiles, active status, and working schedules.
  - **`Patient`:** Manages patient demographics and contact records.
  - **`MedicalService`:** Defines clinical procedures, pricing, and standard durations.
  - **`ExaminationRoom`:** Tracks room availability and capacity.
- **Value Objects:**
  - **`WorkingHours`:** Encapsulates daily doctor shift boundaries and validates appointment slot containment.
- **Custom Result Pattern (`Result` & `Result<T>`):**
  - Eliminates exception-driven control flow for expected domain violations using strongly typed `Error` categories (`Validation`, `NotFound`, `Conflict`).
- **Domain Events:**
  - `AppointmentBookedDomainEvent` and `AppointmentCancelledDomainEvent` raised directly from the `Appointment` aggregate root to decouple side effects (e.g., notifications).

---

## 🛠️ Tech Stack & Patterns

- **Framework:** .NET / ASP.NET Core Web API
- **Architecture:** Clean Architecture & Tactical DDD
- **Patterns:** Result Pattern, Repository Pattern, Unit of Work, CQRS (MediatR), Domain Events
- **Validation:** Domain Invariants + FluentValidation

---

## 🚀 Project Roadmap

- [x] **Domain Layer:** Core primitives (`Entity`, `AuditableEntity`, `ValueObject`), Result pattern, Aggregates, Value Objects, and Domain Events.
- [ ] **Application Layer:** CQRS Commands & Queries, MediatR handlers, FluentValidation pipelines, and Domain Event handlers.
- [ ] **Infrastructure Layer:** EF Core `DbContext`, Fluent API entity configurations, Domain Event dispatching interceptor, and database migrations.
- [ ] **Presentation (API) Layer:** RESTful controllers, global exception/result mapping, and OpenAPI documentation.

---

## ⚙️ Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (9.0 or 10.0)

### Build the Solution

```bash
git clone [https://github.com/YOUR_USERNAME/ClinicFlow.git](https://github.com/YOUR_USERNAME/ClinicFlow.git)
cd ClinicFlow
dotnet build
```

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
