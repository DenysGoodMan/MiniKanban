# MiniKanban — трекер завдань

Вебзастосунок для командної роботи над завданнями у форматі mini-Kanban: дошки, колонки **To Do / In Progress / Done**, виконавці, пріоритети, дедлайни, коментарі, фільтри, статистика та drag&drop.

## Використаний стек

- **ASP.NET Core 8 MVC** — серверна частина і Razor Views.
- **Entity Framework Core 8** — робота з базою даних через Code First.
- **SQLite** — локальна база даних `mini-kanban.db`.
- **HTML5 Drag and Drop API + JavaScript** — перетягування завдань між колонками.
- **CSS без UI-фреймворків** — адаптивний інтерфейс, світла/темна тема, зелений акцент.
- **LINQ** — підрахунок статистики дошки.

## Що реалізовано за ТЗ

| Вимога | Статус |
|---|---|
| CRUD дошок проєктів | ✅ створення, перегляд, редагування, видалення |
| Завдання на дошці у трьох колонках | ✅ To Do / In Progress / Done |
| CRUD завдань | ✅ назва, опис, пріоритет, дедлайн, виконавець |
| Зміна статусу кнопками | ✅ кнопки переходу між колонками |
| Дата переходу в Done | ✅ `DoneAt` виставляється при переході в Done |
| Користувачі / виконавці | ✅ простий довідник з CRUD |
| Коментарі до завдань | ✅ автор, текст, дата |
| Фільтри | ✅ за виконавцем і пріоритетом |
| Підсвітка протермінованих задач | ✅ картка отримує окремий стиль |
| Статистика дошки | ✅ кількість задач у колонках + виконано за останній тиждень |
| EF Core + SQLite + міграції | ✅ `Migrations/20260611000000_InitialCreate.cs` |
| Seed | ✅ 1 дошка, 3 користувачі, 6 завдань, коментарі, історія |
| Drag&drop | ✅ бонус реалізовано через `wwwroot/js/kanban.js` |
| Історія зміни статусу | ✅ бонусна таблиця `TaskStatusHistories` + сторінка журналу |
| Світла/темна тема | ✅ перемикач у хедері, збереження вибору в `localStorage` |
| Системні сповіщення | ✅ toast-повідомлення всередині сайту + optional browser notifications після дозволу користувача |
| Мобільний адаптив | ✅ хедер, картки, фільтри, форми та дошка адаптуються під малий екран |

## Модель даних

```text
Board: Id, Name, Description
AppUser: Id, Name, Email
TaskItem: Id, BoardId, Title, Description, Status, Priority,
          Deadline, AssigneeId, CreatedAt, DoneAt
Comment: Id, TaskItemId, AuthorName, Text, CreatedAt
TaskStatusHistory: Id, TaskItemId, OldStatus, NewStatus, ChangedAt
```

## Як запустити

Потрібен встановлений **.NET 8 SDK**. Якщо у вас стоїть **.NET 9 SDK**, проєкт також може запускатися, бо цільова платформа в `.csproj` залишена `net8.0`.

```bash
cd MiniKanban
dotnet restore
dotnet run
```

Після запуску відкрийте одну з адрес:

```text
http://localhost:5050
https://localhost:7050
```

Під час першого запуску застосунок автоматично:

1. застосує міграцію;
2. створить SQLite-базу `mini-kanban.db`;
3. додасть seed-дані.

## Локальна база даних

База **локальна**. Підключення задано у `appsettings.json`:

```json
"DefaultConnection": "Data Source=mini-kanban.db"
```

Файл `mini-kanban.db` створюється у корені проєкту під час першого запуску. Окремий сервер БД не потрібен.

## Корисні команди

Створити нову міграцію після зміни моделей:

```bash
dotnet ef migrations add НазваМіграції
```

Оновити базу вручну:

```bash
dotnet ef database update
```

Видалити локальну базу для повторного seed:

```bash
rm mini-kanban.db
```

Для Windows PowerShell:

```powershell
Remove-Item .\mini-kanban.db -Force
```

## Структура проєкту

```text
MiniKanban/
├── Controllers/
│   ├── BoardsController.cs
│   ├── TasksController.cs
│   ├── UsersController.cs
│   └── HistoryController.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DbInitializer.cs
├── Models/
│   ├── Board.cs
│   ├── AppUser.cs
│   ├── TaskItem.cs
│   ├── Comment.cs
│   └── TaskStatusHistory.cs
├── ViewModels/
├── Views/
├── wwwroot/
│   ├── css/site.css
│   └── js/kanban.js
├── Migrations/
└── Program.cs
```

## Скріншот-превʼю

<<<<<<< HEAD
У папці `docs/screenshots` є превʼю інтерфейсу.

![Превʼю дошки](docs/screenshots/board-preview.png)
![Превʼю дошки](docs/screenshots/board-preview_2.png)
![Превʼю дошки](docs/screenshots/board-preview_3.png)
![Превʼю дошки](docs/screenshots/board-preview_4.png)
![Превʼю дошки](docs/screenshots/board-preview_5.png)
![Превʼю дошки](docs/screenshots/board-preview_6.png)
![Превʼю дошки](docs/screenshots/board-preview_7.png)
![Превʼю дошки](docs/screenshots/board-preview_8.png)
![Превʼю дошки](docs/screenshots/board-preview_9.png)
![Превʼю дошки](docs/screenshots/board-preview_10.png)


Installation

Clone the repository: git clone https://github.com/DenysGoodMan/MiniKanban
Open the solution in Visual Studio.
Restore NuGet packages.
Apply migrations: dotnet ef database update
Run the project.

Author Denys Hromskyi, 2026 The project was created during educational and technological practice
