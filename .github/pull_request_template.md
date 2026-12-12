## Co i dlaczego

<!-- Krok planu (np. P0.3), co się zmienia i po co. -->

## Jak sprawdzić

<!-- Polecenia albo kroki w aplikacji, które pokazują, że działa. -->

## Pytania na lab

<!-- Jakie pytanie może zadać prowadzący i krótka odpowiedź (dopisane też w docs/PYTANIA-KONTROLNE.md). -->

## Checklista DoD

- [ ] działa, także ścieżki błędów i pusty stan; komunikaty po polsku (zasoby)
- [ ] build bez ostrzeżeń, wszystkie testy (w tym architektury) zielone, `dotnet format` czysty
- [ ] reguły biznesowe przetestowane; jasny i ciemny motyw; nawigacja klawiaturą
- [ ] `CHANGELOG.md` zaktualizowany; ADR w `docs/adr/`, jeśli zapadła decyzja architektoniczna
- [ ] brak danych osobowych w logach i `AuditLog`; nowe kolumny osobowe w `SensitiveColumns`
- [ ] tytuł PR w formacie Conventional Commit po angielsku
