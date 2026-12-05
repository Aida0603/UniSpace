# UniSpace архитектурасы

## Компоненттер

- **Model** (`Models/Student.cs`, `ApplicationUser.cs`) — студент пен Identity пайдаланушысының домендік күйі.
- **View** (`Views`) — қазақ тіліндегі Razor HTML интерфейсі; дерекқорға тікелей қатынамайды.
- **Controller** — HTTP сұрауын қабылдап, авторизация, ViewModel және сервис/DbContext ағынын үйлестіреді.
- **ViewModel** — экранға керек нақты деректерді тасымалдайды және overposting-ті шектейді. Entity формаға тікелей bind етілмейді.
- **DbContext** (`Data/ApplicationDbContext.cs`) — Identity кестелері мен `Students` жиынының EF Core бірлігі.
- **Entity Framework Core** — LINQ өрнегін SQLite SQL сұрауына аударады, миграция мен async CRUD орындайды.
- **LINQ** — `Where`, `OrderBy`, `Skip`, `Take`, `CountAsync`, `ToListAsync` арқылы серверлік сұрау құрады.
- **Identity** — пайдаланушы, cookie, құпия сөз, lockout және Admin/Student рөлдерін басқарады.
- **Dependency Injection** — DbContext, Identity және `IProfileImageService` тәуелділіктерін контроллерлерге береді.
- **IProfileImageService** — файл операциясының контроллерден тәуелсіз келісімшарты.
- **ProfileImageService** — файлды тексеру, SkiaSharp арқылы декодтау/қайта кодтау, сақтау және қауіпсіз жою іске асырылымы.
- **Razor Views** — strongly typed ViewModel/Model, Tag Helpers және anti-forgery token арқылы UI шығарады.

## Іздеу мен пагинация ағыны

1. Браузер `GET /Students?searchString=...&pageNumber=...` жібереді.
2. Routing сұрауды `StudentsController.Index` әдісіне береді; `[Authorize]` cookie мен рөлді тексереді.
3. Контроллер `AsNoTracking` query құрып, `Trim` және `Where` қосады.
4. `CountAsync` жалпы санды есептейді; шекаралық pageNumber түзетіледі.
5. `OrderBy(Id) → Skip → Take(5) → ToListAsync` SQLite-де орындалады.
6. `StudentListViewModel` View-ға жіберіледі.
7. Razor кесте мен pagination сілтемелерін жасайды; әр сілтеме `searchString` параметрін сақтайды.

## Аватар жүктеу ағыны

`Браузер → StudentsController → Create/EditStudentViewModel → ProfileImageService → өлшем/extension/MIME/signature тексеруі → SkiaSharp codec/decode → Guid атауымен қайта кодтап сақтау → EF Core арқылы Student.ProfileImagePath жаңарту → профильде көрсету`.

Create кезінде дерекқор қатесі болса жаңа файл тазаланады. Edit кезінде жаңа файл толық сақталып, дерекқор жаңарғаннан кейін ғана ескі файл жойылады. Delete кезінде де алдымен дерекқор өзгерісі аяқталады.
