# Задача 1: Управление студентами — класс `StudentManager`

Создайте класс под названием `StudentManager`, который представляет систему управления студентами.

## Характеристики:
- `Name` (строка) — название группы или факультета.
- `Students` — коллекция (например, список) объектов `Student`.

## Методы:
- `AddStudent(Student student)` — добавляет студента в систему.
- `RemoveStudent(Student student)` — удаляет студента.
- `FindStudent(string name)` — ищет студента по имени и возвращает объект.

## Класс `Student`

### Характеристики:
- `Name` (строка) — имя студента.
- `Age` (int) — возраст студента.
- `Grade` (double) — средний балл студента.
```mermaid
classDiagram
    class StudentManager {
        +Name : string
        +Students : List<Student>
        +StudentManager()
        +StudentManager(string name)
        +AddStudent(Student student) void
        +RemoveStudent(Student student) void
        +FindStudent(string name) Student
    }
    class Student {
        +Name : string
        +Age : int
        +Grade : double
        +Student()
        +Student(string name, int age, double grade)
    }

```


# Задача 2: Система управления заказами — класс `OrderSystem`

Создайте класс под названием `OrderSystem`, который управляет заказами в интернет-магазине.

## Характеристики:
- `ShopName` (строка) — название магазина.
- `Orders` — коллекция объектов `Order`.

## Методы:
- `AddOrder(Order order)` — добавляет заказ.
- `CancelOrder(Order order)` — отменяет заказ.
- `GetOrderByID(int id)` — ищет заказ по ID и возвращает его.

## Класс `Order`

### Характеристики:
- `OrderID` (int) — уникальный номер заказа.
- `CustomerName` (строка) — имя клиента.
- `TotalAmount` (double) — сумма заказа.
- `Date` (DateTime) — дата оформления.

```mermaid
classDiagram
    class OrderSystem {
        +ShopName : string
        +Orders : List<Order>
        +OrderSystem()
        +OrderSystem(string shopName)
        +AddOrder(Order order) void
        +CancelOrder(Order order) void
        +GetOrderByID(int id) Order
    }
    class Order {
        +OrderID : int
        +CustomerName : string
        +TotalAmount : double
        +Date : DateTime
        +Order()
        +Order(int id, string customer, double amount)
    }




```
# Задача 3: Управление задачами — класс `TaskManager`

Создайте класс `TaskManager`, который управляет списком задач (to-do list).

## Характеристики:
- `UserName` (строка) — имя пользователя.
- `Tasks` — коллекция объектов `Task`.

## Методы:
- `AddTask(Task task)` — добавляет задачу.
- `RemoveTask(Task task)` — удаляет задачу.
- `FindTask(string title)` — ищет задачу по названию.

## Класс `Task`

### Характеристики:
- `Title` (строка) — название задачи.
- `Description` (строка) — описание.
- `IsCompleted` (bool) — выполнена ли задача.
- `DueDate` (DateTime) — срок выполнения.

```mermaid
classDiagram
    class TaskManager {
        +UserName : string
        +Tasks : List<Task>
        +TaskManager()
        +TaskManager(string userName)
        +AddTask(Task task) void
        +RemoveTask(Task task) void
        +FindTask(string title) Task
    }
    class Task {
        +Title : string
        +Description : string
        +IsCompleted : bool
        +DueDate : DateTime
        +Task()
        +Task(string title, string description, DateTime dueDate)
    }




```
# Задача 4: Система управления фильмами — класс `MovieCatalog`

Создайте класс `MovieCatalog`, который управляет каталогом фильмов.

## Характеристики:
- `CatalogName` (строка) — название каталога (например, "Фильмы 2024").
- `Movies` — коллекция объектов `Movie`.

## Методы:
- `AddMovie(Movie movie)` — добавляет фильм.
- `RemoveMovie(Movie movie)` — удаляет фильм.
- `SearchMovie(string title)` — ищет фильм по названию.

## Класс `Movie`

### Характеристики:
- `Title` (строка) — название фильма.
- `Director` (строка) — режиссёр.
- `ReleaseYear` (int) — год выпуска.
- `Genre` (строка) — жанр (например, "драма", "комедия").

```mermaid
classDiagram
    class MovieCatalog {
        +CatalogName : string
        +Movies : List<Movie>
        +MovieCatalog()
        +MovieCatalog(string name)
        +AddMovie(Movie movie) void
        +RemoveMovie(Movie movie) void
        +SearchMovie(string title) Movie
    }
    class Movie {
        +Title : string
        +Director : string
        +ReleaseYear : int
        +Genre : string
        +Movie()
        +Movie(string title, string director, int year, string genre)
    }

