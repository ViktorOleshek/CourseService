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

#### Student Enrollment
- `POST /api/courses/{courseId}/enroll/{studentId}` - Записати студента на курс
- `DELETE /api/courses/{courseId}/unenroll/{studentId}` - Відписати студента від курсу
- `GET /api/courses/{id}/students` - Отримати список ID студентів курсу

#### Teacher Assignment
- `GET /api/courses/{courseId}/is-teacher-assigned?teacherUserId={id}` - Перевірити чи призначений викладач до курсу

### Commands

#### AddCourseCommand
Створює новий курс з використанням транзакції.

**Handler**: `AddCourseCommandHandler`
- Використовує AutoMapper для маппінгу
- Використовує UnitOfWork з транзакціями

#### UpdateCourseCommand
Оновлює курс (тільки надані поля).

**Handler**: `UpdateCourseCommandHandler`
- Перевіряє існування курсу
- Використовує транзакції

#### DeleteCourseCommand
Видаляє курс.

**Handler**: `DeleteCourseCommandHandler`
- Перевіряє існування курсу
- Використовує транзакції

#### EnrollStudentCommand
Записує студента на курс.

**Handler**: `EnrollStudentCommandHandler`
- Перевіряє існування курсу
- Перевіряє чи вже записаний студент
- Використовує транзакції

#### UnenrollStudentCommand
Відписує студента від курсу.

**Handler**: `UnenrollStudentCommandHandler`
- Перевіряє чи студент записаний на курс
- Використовує транзакції

### Queries

#### GetCourseByIdQuery
Повертає DTO курсу за ID з інформацією про записаних студентів.

**Handler**: `GetCourseByIdQueryHandler`
- Використовує AutoMapper для маппінгу в DTO
- Завантажує StudentIds через CourseEnrollment

#### GetStudentIdsByCourseQuery
Повертає список ID студентів, які записані на курс.

**Handler**: `GetStudentIdsByCourseQueryHandler`
- Використовує CourseEnrollmentRepository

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
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
```

### CourseEnrollment (проміжна сутність для Many-to-Many)
```csharp
public class CourseEnrollment : BaseEntity<int>
{
    public int CourseId { get; set; }
    public Course Course { get; set; }
    public int StudentId { get; set; }
    public User Student { get; set; }
    public DateTime EnrolledAt { get; set; }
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
- `Course` → `CourseDto` (з ігноруванням StudentIds для ручного заповнення)

## База даних

**Connection String**: `CourseDb`
```
Host=localhost;Port=5432;Database=StudentPerformanceSystem.CourseDb;Username=postgres;Password=Qwe123123*
```

### Таблиці
- **Courses** - основна інформація про курси
- **CourseEnrollments** - зв'язок Many-to-Many між курсами та студентами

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
  "name": "Математика 101",
  "description": "Основи математики",
  "teacherUserId": 1,
  "startDate": "2024-01-15T00:00:00Z",
  "endDate": "2024-06-15T00:00:00Z"
}
```

### Приклад запису студента на курс
```bash
POST /api/courses/1/enroll/2
```

### Приклад отримання курсу
```bash
GET /api/courses/1
```

## gRPC

Сервіс також надає gRPC endpoints для міжсервісної комунікації (використовується GradeService для перевірки прав доступу).
