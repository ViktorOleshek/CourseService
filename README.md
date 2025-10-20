# Course Service

Мікросервіс для управління курсами в системі обліку успішності студентів/школярів.

## Архітектура

Сервіс побудований за принципами Clean Architecture:

- **API Layer**: Controllers, gRPC endpoints, DTOs
- **Application Layer**: Commands, Queries, Mapping (CQRS pattern з MediatR)
- **Domain Layer**: Entities, Repository interfaces
- **Infrastructure Layer**: External services
- **Persistence Layer**: EF Core repositories, DbContext

## Функціональність

### REST API Endpoints

#### Courses
- `POST /api/courses` - Створити новий курс
- `PUT /api/courses/{id}` - Оновити курс
- `DELETE /api/courses/{id}` - Видалити курс
- `GET /api/courses/{id}` - Отримати курс за ID
- `GET /api/courses/{id}/students` - Отримати список ID студентів курсу
- `GET /api/courses/{courseId}/is-teacher-assigned?teacherUserId={id}` - Перевірити чи призначений викладач до курсу

### Commands

#### AddCourseCommand
Створює новий курс з використанням транзакції.

**Handler**: `AddCourseCommandHandler`
- Використовує AutoMapper для маппінгу
- Використовує UnitOfWork з транзакціями

#### UpdateCourseCommand
Оновлює назву курсу.

**Handler**: `UpdateCourseCommandHandler`
- Перевіряє існування курсу
- Використовує транзакції

#### DeleteCourseCommand
Видаляє курс.

**Handler**: `DeleteCourseCommandHandler`
- Перевіряє існування курсу
- Використовує транзакції

### Queries

#### GetCourseByIdQuery
Повертає DTO курсу за ID.

**Handler**: `GetCourseByIdQueryHandler`
- Використовує AutoMapper для маппінгу в DTO

#### GetStudentIdsByCourseQuery
Повертає список ID студентів, які записані на курс.

**Handler**: `GetStudentIdsByCourseQueryHandler`

#### IsTeacherAssignedToCourseQuery
Перевіряє чи призначений викладач до курсу.

**Handler**: `IsTeacherAssignedToCourseQueryHandler`
- Використовується GradeService для перевірки прав доступу

## Entities

### Course
```csharp
public class Course : BaseEntity<int>
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public int TeacherUserId { get; set; }
    public List<int> StudentIds { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
```

## DTOs

### CourseDto
```csharp
public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int TeacherUserId { get; set; }
    public List<int> StudentIds { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

## AutoMapper

### CourseMappingProfile
- `AddCourseCommand` → `Course`
- `Course` → `CourseDto`

## База даних

**Connection String**: `CourseDb`
```
Host=localhost;Port=5432;Database=StudentPerformanceSystem.CourseDb;Username=postgres;Password=Qwe123123*
```

## Порти

- HTTPS: `https://localhost:7253`
- HTTP: `http://localhost:5145`

## Залежності

- MediatR - для CQRS pattern
- FluentResults - для обробки результатів
- AutoMapper - для маппінгу об'єктів
- EF Core - для роботи з базою даних
- PostgreSQL - база даних

## Використання

### Приклад створення курсу
```bash
POST /api/courses
{
  "name": "Математика 101"
}
```

### Приклад оновлення курсу
```bash
PUT /api/courses/1
{
  "newName": "Вища математика 101"
}
```

### Приклад отримання курсу
```bash
GET /api/courses/1
```

## gRPC

Сервіс також надає gRPC endpoints для міжсервісної комунікації (використовується GradeService для перевірки прав доступу).
