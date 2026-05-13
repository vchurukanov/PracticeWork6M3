# PracticeWork6 — Windows Forms + Entity Framework Core

Навчальний міні-проєкт для практичного заняття №6 з ООП.

Тема роботи: **використання Entity Framework Core у Windows Forms додатку**.

Проєкт реалізує систему керування об’єктами нерухомості, власниками, цінами та статусами оренди. Додаток демонструє базові CRUD-операції з використанням Entity Framework Core та SQL Server LocalDB.

---

## Мета роботи

Метою практичного заняття є створення Windows Forms додатку, який використовує Entity Framework Core для взаємодії з базою даних та демонструє основні CRUD-операції:

- створення записів;
- читання даних;
- редагування записів;
- видалення записів.

---

## Тема проєкту

**Система керування об’єктами нерухомості**

Додаток дозволяє працювати з інформацією про:

- об’єкти нерухомості;
- власників;
- площу об’єкта;
- вартість оренди за місяць;
- статус оренди;
- ознаку, чи зданий об’єкт в оренду.

---

## Використані технології

- C#
- Windows Forms
- .NET
- Entity Framework Core
- Microsoft SQL Server LocalDB
- Visual Studio

---

## Структура проєкту

```text
PracticeWork6
│
├── Models
│   ├── Owner.cs
│   ├── RentalStatus.cs
│   └── RealEstateObject.cs
│
├── AppDbContext.cs
├── RealEstateForm.cs
├── Program.cs
├── PracticeWork6.csproj
└── README.md
