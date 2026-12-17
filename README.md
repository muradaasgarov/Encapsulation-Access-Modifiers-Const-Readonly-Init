# Encapsulation, Access Modifiers, Const, Readonly, Init

C# dərs tapşırıqları.

## Task 1: Həkimlər

Həkimlərin siyahısı ilə işləyən konsol proqramı.

| Fayl | Məzmun |
| --- | --- |
| [`Doctor.cs`](Task%201/Doctor.cs) | `Doctor` və `DoctorService` sinifləri |
| [`Program.cs`](Task%201/Program.cs) | Proqramın giriş nöqtəsi |

`DoctorService` metodları:

- `GetAll()`: bütün həkimləri qaytarır
- `SearchByFullName(search)`: ada görə axtarır (böyük-kiçik hərf fərqi yoxdur)
- `SortByAge()`: həkimləri yaşa görə sıralayır
- `GetAverageByAge()`: orta yaşı hesablayır

## Task 2: Kalkulyator

İki ədəd və əməliyyat (`+`, `-`, `*`, `/`) qəbul edib nəticəni hesablayan konsol proqramı. Səhv giriş olduqda yenidən soruşur.

| Fayl | Məzmun |
| --- | --- |
| [`Calculation.cs`](Task%202/Calculation.cs) | `Calculation` sinfi və `Calculator` metodu |
| [`Program.cs`](Task%202/Program.cs) | Girişin yoxlanması və nəticənin çapı |

## İşə salmaq

[.NET 10 SDK](https://dotnet.microsoft.com/download) və ya daha yeni versiya lazımdır.

```bash
dotnet run --project "Task 1/Task 1.csproj"
dotnet run --project "Task 2/Task 2.csproj"
```
