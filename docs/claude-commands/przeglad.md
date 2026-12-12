---
description: Przegląd bieżących zmian pod kątem architektury i Definition of Done
---
Zrób przegląd zmian z `git diff` i `git status` (a jeśli nie ma zmian, ostatniego commita) według `CLAUDE.md`.
Odpowiadaj po polsku.

1. Reguła zależności: czy Domain/Application nie importują EF Core, MAUI, HttpClient, Infrastructure?
2. Czy nie edytowano plików ze scaffoldu (`Domain/Entities/*.cs` bez `.Behavior`)? Czy zmiana bazy ma nowy skrypt `db/1xx_*.sql`?
3. Nazewnictwo: angielskie identyfikatory zgodne z `docs/NAMING.md`, polskie teksty tylko w `AppResources.resx`.
   Długość metod, jedna odpowiedzialność klas.
4. Kwoty w `Money`, czas z `IClock`, błędy biznesowe jako `Result`/`Error`, async + CancellationToken.
5. Zapytania: projekcje do `XxxListItem`, AsNoTracking, brak N+1 (test liczby zapytań). Czy zarchiwizowany słownik
   nie ukrywa aktywnych wierszy (wymagana nawigacja + filtr = INNER JOIN, ADR-019)?
   Brak danych osobowych i sekretów w logach, `AuditLog` (`SensitiveColumns`, ADR-017) i repo.
6. Testy: czy reguły biznesowe mają testy, czy nic nie zostało wyłączone.
7. UI: tokeny zamiast kolorów na sztywno, x:DataType, brak logiki w code-behind.
Wypisz znalezione problemy od najpoważniejszych, z plikiem i linią. Niczego nie zmieniaj bez mojej prośby.
