# Day14 — Домашка: разложить Library на методы (возвращаемые значения)

## Цель

Взять программу `Day13.Library` и переписать её так, чтобы `Main` только координировал работу,
а вся логика была в методах, которые **возвращают значение**, а не печатают сами.

## Откуда брать

| Что | Где |
|---|---|
| Исходный код | `03-homework\Day13.Library\Program.cs` |
| Тексты меню и сообщений | оттуда же, из Day13 |
| Работа с массивом | `module17-array-operations` (Array.Resize / IndexOf / Sort / Reverse) |
| Split, RemoveEmptyEntries | `module18-alphanumeric-data`, `module19-strings`, Day13 |
| Методы, параметры, return, bool, optional, named args | `module22-first-methods`, `module23-methods-with-parametrs`, `module24-return-methods` |

## Куда класть

Новый проект Console App: `03-homework\Day14.Methods\` (как Day13.Library: `.csproj`, `.sln`, `Program.cs` в одной папке).
Можно скопировать `Program.cs` из `Day13.Library` и переписывать его.

## Что должно получиться

Массив книг и namespace — как в Day13 (`books`, `namespace Library`, `class Program`, `static`-методы).

### Обязательные методы

| Метод | Возвращает | Что делает | Печатает ли сам |
|---|---|---|---|
| `ShowMenu()` | `void` | выводит меню | да (это его работа) |
| `ChooseOperation()` | `int` | читает ввод, проверяет через `TryParse` и через `IsValidOperation` | нет (только приглашение `Console.Write`) |
| `IsValidOperation(int operation, int min = 0, int max = 6)` | `bool` | лежит ли операция в допустимом диапазоне | нет |
| `GetBook()` | `string` | просит ввести книгу, пока ввод пустой/null | нет |
| `GetBookIndex(string book)` | `int` | `Array.IndexOf`, -1 если книги нет | нет |
| `AddBooks(string input)` | `int` | режет по запятой, `Array.Resize`, добавляет; возвращает, сколько добавил | нет |
| `RemoveBook(string book)` | `bool` | ищет через `GetBookIndex`, сдвигает, уменьшает массив; `true` если удалил | нет |
| `FindBook(string book)` | `int` | через `GetBookIndex`; возвращает номер книги (1-based) или -1 | нет |
| `ShowBooks()` | `void` | печатает список или «No books in library!» | да (это его работа) |
| `SortBooks(bool descending = false)` | `void` | `Array.Sort`; если `descending` — ещё и `Array.Reverse` | нет |

### Что делает `Main`

Только: цикл меню → `ShowMenu()` → `ChooseOperation()` → `switch`, в котором вызывает метод и печатает результат.

```
case 1: ShowBooks();
case 2: GetBook → AddBooks → напечатать, сколько добавлено
case 3: GetBook → RemoveBook → "The book ... is deleted!" или "Book not found!"
case 4: GetBook → FindBook → номер или "Book not found!"
case 5: SortBooks();            → напечатать "Your library is sorted!"
case 6: SortBooks(descending: true); → напечатать "Your library is reversed!"
case 0: прощание, выход из цикла
default: "You choose incorrect number of operation, try again!"
```

## Требования (критерии приёмки)

1. `Main` не содержит расчётов и поиска — только вызовы и печать результатов.
2. Методы из таблицы возвращают значения, а не печатают (`Console.WriteLine` есть только в `ShowMenu` и `ShowBooks`).
3. `IsValidOperation` — `bool`-метод с параметрами по умолчанию `min = 0`, `max = 6`.
4. Минимум один вызов с именованными аргументами (например `SortBooks(descending: true)` или `IsValidOperation(operation: op, max: 6)`).
5. `Array.IndexOf` встречается в коде **один раз** — внутри `GetBookIndex`; `RemoveBook` и `FindBook` используют его.
6. Сообщение `"Book not found!"` встречается **один раз** (в `Main`), а не в двух методах.
7. Опечаток и висячих переменных нет, имена методов `PascalCase`.
8. `dotnet build` → 0 ошибок, `Ctrl+F5` — сценарий из проверки проходит.

## Порядок работы

1. Скопировать `Day13.Library\Program.cs` в новый проект `Day14.Methods`.
2. Добавить `IsValidOperation` и встроить её в `ChooseOperation` (условие `while`).
3. Вынести `GetBookIndex` на `Array.IndexOf`.
4. Переписать `FindBook`: пусть возвращает `int` (номер или -1), печать убрать в `Main`.
5. Переписать `RemoveBook`: пусть возвращает `bool`, печать убрать в `Main`.
6. Переписать `AddBooks`: пусть возвращает количество добавленных, печать убрать в `Main`.
7. Объединить `SortMass` и `ReverseMass` в один `SortBooks(bool descending = false)`.
8. Проверить `Main`: остались только вызовы и `Console.WriteLine`.
9. Собрать, прогнать сценарий, запушить.

## Проверка (сценарий прогона)

```
1 → Narnia, Game of Thrones, Hobbit
2 → Dune, Hobbit        → добавлено 2
1 → 5 книг по порядку
4 → Dune                → Found: Dune, index: 4
3 → Narnia              → The book Narnia is deleted!
3 → Narnia              → Book not found!
4 → Narnia              → Book not found!
5 → отсортировано по A-Z
6 → обратный порядок
2 →                    → пустой ввод: переспрашивает
9 → некорректная операция: "try again" и снова меню (не вылетает)
0 → GoodBye
```

## Сдача

```
cd C:\Users\dimam\source\repos\csharp-learning
git add .
git status
git commit -m "Add Day14 homework (methods refactoring)"
git push
```

Ожидаю `4 files changed` (Program.cs + csproj + sln + copilot-instructions), `bin/obj` не в счёте.
