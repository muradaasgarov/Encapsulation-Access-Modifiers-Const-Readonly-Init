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

## İşə salmaq

[.NET 10 SDK](https://dotnet.microsoft.com/download) və ya daha yeni versiya lazımdır.

```bash
dotnet run --project "Task 1/Task 1.csproj"
```
