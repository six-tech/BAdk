---
title: Payments, drivers, and enterprise
description: Exact-decimal Money/WalletLedger spend policies and mandates, capability-partitioned site drivers, and multi-tenant enterprise control-plane seams.
group: Protocols & Perception
order: 440
---

`badk_payments`, `badk_drivers`, and `badk_enterprise` all declare `caps: []`, isolating financial rails, external SaaS APIs, and multi-tenant HTTP transports behind `shareable service` seams.

## Exact-decimal wallets and mandates (`badk_payments`)

Built on `pkg/decimal` so currency arithmetic never loses precision to IEEE-754 floating point:

- **`Money`:** `Money.parse(currency, raw_amount)`, `Money.zero(currency)`, `is_negative`, `gt`, `add`, and `sub` (currency mismatches fail explicitly).
- **`CommerceRail`:** Enumerates supported payment rails with canonical string views.
- **`SpendPolicy` & `PaymentMandate`:** `PaymentMandate.authorizes(amount, now_ms)` enforces amount caps and expiration windows.
- **`WalletLedger`:** Tracks account balances (`balance`, `deposit`, `charge`) with atomic debit checks preventing double-spend and emitting `PaymentReceipt` records (`ChargeStatus`).

## Partitioned operational drivers (`badk_drivers`)

Separates public-facing and back-office automation via `Side` (`.Public` -> `PUBLIC_PARTITION = "public"`, `.BackOffice` -> `BACK_OFFICE_PARTITION = "back-office"`):

- **`DriverClass`:** `.Dns`, `.Registrar`, `.Email`, `.Analytics`, `.SearchConsole`, `.Social`, `.Ads`, each declaring explicit `DriverToolSpec` inventories checked by `check_listing`.
- **`check_driver_policy`:** Enforces `DriverBudget` (`max_single_spend_cents`, `remaining_daily_cents`) and disclosure rules, returning `.Allow`, `.HoldForOwner { reason }`, or `.Deny { reason }`.
- **Service seams & conformance:** `DnsDriver`, `EmailDriver`, `AnalyticsDriver`, and `SocialDriver` (with `Fake*DriverLayer` doubles) verified by `run_driver_conformance()`.

## Multi-tenant enterprise client (`badk_enterprise`)

- `EnterpriseConfig.new(base_url, tenant_id)` and `EnterpriseTransport` service seam isolate HTTP transport.
- `ManagedAgentSpec`, `ManagedSession`, `Page<T>`, `create_managed_agent`, and `create_managed_session`.
- `validate_vault_ref(entry)` validates `VaultEntryRef` references before resolving secrets.
- `parse_enterprise_sse(raw)` decodes `EnterpriseEvent` streams, and `is_retryable_status(status)` classifies transient HTTP status codes.
