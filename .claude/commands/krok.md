---
description: Wykonaj jeden krok z docs/PLAN-BUDOWY.md (np. /krok 0.3)
argument-hint: numer kroku, np. 1.2
---
Wykonaj krok $ARGUMENTS z `docs/PLAN-BUDOWY.md`. Rozmawiaj ze mną po polsku, kod i komentarze po angielsku.

1. Przeczytaj opis kroku, jego kryteria „Gotowe, gdy” i wskazane rozdziały `docs/AutoHandel-dokumentacja.pdf`.
   PDF używa polskich nazw, w kodzie stosuj angielskie z `docs/NAMING.md`.
2. Sprawdź, czy poprzednie kroki są zrobione (build, testy). Jeśli nie, powiedz, czego brakuje, i zatrzymaj się.
   Sprawdź też, czy jesteś na gałęzi roboczej (`feat/`, `fix/`, `docs/`, `test/`, `chore/`), a nie na `main`.
   **Krok oznaczony [R] = tryb nauczyciela:** nie piszesz kodu produkcyjnego. Wskazujesz przykład z wykładu
   (MAUI_1–4, Firma1), rozpisujesz, jakie pliki mam napisać i w jakiej kolejności, odpowiadasz na pytania,
   a po mojej implementacji robisz recenzję (jak `/przeglad`) i zadajesz 3 pytania kontrolne. Kroki 4–7 pomijasz.
3. Przedstaw krótki plan: jakie pliki w jakich warstwach powstaną i jakie testy. Przy kroku większym niż kilka plików poczekaj na moją akceptację.
4. Implementuj zgodnie z `CLAUDE.md` (reguła zależności, konwencje, własne RelayCommand, `Result` zamiast wyjątków, `Money`, `IClock`).
5. Uruchom `dotnet build` i odpowiednie `dotnet test`. Napraw błędy bez wyłączania testów i ostrzeżeń.
6. Sprawdź Definition of Done z `CLAUDE.md`, uzupełnij `CHANGELOG.md`.
7. Zaproponuj komunikat commita i tytuł PR (Conventional Commits po angielsku), ale nie commituj i nie pushuj
   bez mojej zgody. `main` jest chroniony: zmiana trafia tam tylko przez PR ze squash merge (ADR-023).
8. Na koniec: co powstało, dlaczego tak, i 3 pytania, które może zadać prowadzący, z krótkimi odpowiedziami.
   Nowe pytania dopisz do `docs/PYTANIA-KONTROLNE.md` w sekcji właściwego labu.
