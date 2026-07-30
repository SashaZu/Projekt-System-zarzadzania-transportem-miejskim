System Zarządzania Transportem Miejskim
Projekt to interaktywna aplikacja konsolowa stworzona w języku C# (.NET 8.0), służąca do prostego i efektywnego zarządzania flotą pojazdów w zajezdni autobusowej. Aplikacja opiera się na paradygmacie programowania obiektowego (OOP) i wykorzystuje dziedziczenie do modelowania typów pojazdów.

Główne funkcjonalności:
Dzięki czytelnemu menu użytkownik może wykonywać operacje CRUD na bazie pojazdów:

Dodawanie autobusów: Rejestracja nowego pojazdu z uwzględnieniem ID, marki, numeru rejestracyjnego, liczby miejsc oraz informacji, czy autobus jest przegubowy.

Wyświetlanie floty: Przegląd wszystkich zarejestrowanych autobusów w zajezdni.

Aktualizacja danych: Edycja numerów rejestracyjnych dla istniejących pojazdów.

Usuwanie: Trwałe usuwanie autobusów z bazy.

Kluczowe rozwiązania techniczne:

Trwałość danych: Wszystkie informacje o pojazdach są automatycznie zapisywane i odczytywane z pliku tekstowego w formacie JSON (baza_danych.json).

Walidacja: Program posiada wbudowaną weryfikację wprowadzanych przez użytkownika danych wejściowych oraz obsługę wyjątków, co zapobiega awariom aplikacji (np. przy podaniu błędnego formatu ID).

Interfejs: Komunikaty dla użytkownika są czytelnie sformatowane z wykorzystaniem kolorowania składni w konsoli.
