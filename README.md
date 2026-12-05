# UniSpace

**Автор:** Aida  
**Тақырып:** ASP.NET Core MVC, 6-апта — серверлік іздеу, пагинация және қауіпсіз файл жүктеу.

UniSpace — студенттерді басқаруға арналған қазақ тіліндегі оқу жобасы. Жүйе ASP.NET Core Identity арқылы кіруді, Admin/Student рөлдерін, студенттер CRUD-ын, нақты дерекқор статистикасын, іздеу мен пагинацияны және қауіпсіз аватар жүктеуді қолдайды.

## Технологиялар

- .NET SDK 10.0, ASP.NET Core MVC және Razor Views;
- Entity Framework Core 10.0.15, SQLite және LINQ;
- ASP.NET Core Identity;
- SkiaSharp 4.159.0 — суретті нақты декодтау және қайта кодтау;
- Bootstrap 5, жеке responsive CSS және JavaScript;
- xUnit, SQLite in-memory тест дерекқоры.

## Негізгі мүмкіндіктер

- тіркелу, кіру, POST арқылы шығу және login lockout;
- Admin және Student рөлдері, серверлік `[Authorize]` тексеруі;
- Dashboard: студенттер, мамандықтар және аватар статистикасы;
- аты, тегі және мамандығы бойынша серверлік іздеу;
- `OrderBy → Skip → Take` арқылы бір бетте 5 жазбалық пагинация;
- іздеу параметрін беттер арасында сақтау;
- студентті қосу, көру, өңдеу және жою;
- JPEG/PNG аватарын қауіпсіз жүктеу, жаңарту және тазарту;
- аватар жоқ/табылмаған кезде инициалдардан fallback көрсету;
- Development ортасында қайталанбайтын 20 тестілік студент.

## Архитектура

Жоба MVC қағидасын қолданады. `Models` — домен және Identity модельдері, `ViewModels` — форма/тізім келісімшарттары, `Controllers` — HTTP ағыны, `Data` — DbContext, миграция және seed, `Services` — файл қауіпсіздігі, `Views` — Razor интерфейсі. Толық түсіндірме: [docs/architecture.md](docs/architecture.md).

## Жүйелік талаптар және конфигурация

- .NET SDK 10.0.401 немесе үйлесімді жаңа 10.x SDK;
- Windows, Linux немесе macOS;
- SQLite үшін бөлек сервер қажет емес.

Дерекқор жолы `appsettings.json` ішіндегі `ConnectionStrings:DefaultConnection` арқылы беріледі. Әдепкі файл — `unispace.db`; ол Git-ке қосылмайды.

Admin құпия деректерін бастапқы кодқа жазбаңыз. User Secrets пайдаланыңыз:

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@example.test" --project UniSpace.csproj
dotnet user-secrets set "SeedAdmin:Password" "Өзіңіздің-күрделі-құпия-сөзіңіз" --project UniSpace.csproj
```

Environment Variables баламасы: `SeedAdmin__Email` және `SeedAdmin__Password`. Қосымша іске қосылғанда көрсетілген аккаунтқа Admin рөлі тағайындалады. Ашық тіркелу арқылы құрылған аккаунт Student рөлін алады.

## Орнату және іске қосу

```bash
dotnet restore UniSpace.slnx
dotnet restore Tests/UniSpace.Tests.csproj
dotnet build UniSpace.slnx
dotnet ef database update --project UniSpace.csproj
dotnet run --project UniSpace.csproj
```

Браузерде консоль көрсеткен `http://localhost:...` немесе `https://localhost:...` мекенжайын ашыңыз. Development ортасында бос дерекқорға 20 ойдан шығарылған студент автоматты түрде қосылады; Production ортасында seed орындалмайды.

## Іздеу және пагинация

`StudentsController.Index` алдымен `AsNoTracking()` сұрауын құрады. Бос емес мәтін `Trim()` арқылы тазартылады және `Where` ішінде үш өріске қолданылады. Содан кейін `CountAsync()` жалпы санды алады, pageNumber шекарасы түзетіледі, ал дерекқорға `OrderBy(Id).Skip(...).Take(5).ToListAsync()` жіберіледі. Барлық жазба жадқа алдын ала жүктелмейді. Razor Tag Helpers `searchString` мәнін әр pagination сілтемесінде сақтайды.

## Қауіпсіз аватар жүктеу

`IProfileImageService`/`ProfileImageService` келесі тексерулерді орындайды:

- файл бос емес және 2 097 152 байттан аспайды;
- кеңейтім `.jpg`, `.jpeg` немесе `.png`;
- MIME — `image/jpeg` немесе `image/png`;
- JPEG/PNG бинарлық сигнатурасы, MIME және кеңейтім бір-біріне сәйкес;
- SkiaSharp файлды нақты декодтайды, формат пен өлшемді тексереді;
- 4096×4096 және 20 млн пиксель шектері decode bomb қаупін азайтады;
- сурет қайта кодталып, `Guid` атауымен `wwwroot/uploads/students` ішіне сақталады;
- дерекқорда тек `/uploads/students/{guid}.png|jpg` салыстырмалы жолы сақталады;
- path traversal және upload бумасынан тыс файлды жою қабылданбайды;
- `X-Content-Type-Options: nosniff`, белгісіз static файлдарды таратпау және сұрау өлшемінің шегі қосылған.

Жүктелген аватарлар ашық веб-URL арқылы қолжетімді. Сондықтан бұл бумаға құпия құжаттар мен жеке файлдарды салуға болмайды. Толық талдау: [docs/security.md](docs/security.md).

## Тесттер

```bash
dotnet test Tests/UniSpace.Tests.csproj
dotnet list package --vulnerable --include-transitive --source https://api.nuget.org/v3/index.json
```

2026-12-05 күні орындалған нәтиже: **29/29 PASS**, 0 FAIL, 0 SKIPPED. Негізгі 28 сценарийдің барлығы автоматтандырылған, ал T10/T11 theory екі test case ретінде саналды. Толық кесте: [docs/testing.md](docs/testing.md).

## Скриншоттар

Chrome + Playwright арқылы түсірілген **13 нақты скриншот** [docs/screenshots](docs/screenshots) бумасында. Скриншоттарда құпия сөздер көрсетілмейді:

- [Dashboard](docs/screenshots/01-dashboard.png)
- [Студенттер — 1-бет](docs/screenshots/02-students-page-1.png)
- [Студенттер — 2-бет](docs/screenshots/03-students-page-2.png)
- [Іздеу нәтижесі](docs/screenshots/04-search-results.png)
- [Нәтижесіз іздеу](docs/screenshots/05-empty-search-results.png)
- [Іздеу пагинациясы](docs/screenshots/06-search-pagination.png)
- [Аватарды алдын ала көру](docs/screenshots/07-successful-avatar-upload.png)
- [Аватары бар профиль](docs/screenshots/08-student-profile.png)
- [Қате кеңейтім](docs/screenshots/09-invalid-file-extension.png)
- [2 МБ шектеуі](docs/screenshots/10-file-size-limit.png)
- [Жалған сурет мазмұны](docs/screenshots/11-invalid-image-content.png)
- [Mobile responsive](docs/screenshots/13-mobile-responsive.png)
- [Student рөліне Access Denied](docs/screenshots/14-access-denied.png)

## Нақты техникалық мәселелер

Алғашқы нұсқада ImageSharp 3.1.12 үшін NuGet бірнеше осалдық ескертуін берді, ал қауіпсіз 4.x нұсқасы Release build кезінде лицензия кілтін талап етті. Сервис SkiaSharp 4.159.0-ге көшірілді; API қайта жазылып, сурет signature → codec info → decode → re-encode тізбегімен тексерілді. Нәтижесінде Release build 0 warning/0 error, NuGet vulnerability audit 0 осал пакет және файл тесттері PASS болды.

Нақты браузер аудитінде HTTP-only Development іске қосуында HTTPS redirect warning Windows Event Log-қа жазылғанда access denied қатесі HTTP жауабын үзді. `Program.cs` logging провайдерлерін Console/Debug-пен шектейді және HTTPS redirect-ті HSTS сияқты Production pipeline ішінде қолданады. Түзетуден кейін Playwright HTTP endpoint-ті қалыпты ашты.

## Құжаттар

- [Архитектура](docs/architecture.md)
- [Қауіпсіздік](docs/security.md)
- [Тестілеу](docs/testing.md)
- [Бақылау сұрақтары және рефлексия](docs/questions.md)
- [Қорытынды аудит](docs/audit-report.md)
- [Қорытынды есеп](docs/final-report.md)

## GitHub-қа жүктеу

Жұмыс бумасында бастапқы `.git` репозиторийі болмағандықтан, агент commit немесе push жасаған жоқ. Жаңа `Aida-UniSpace-Week6` репозиторийін GitHub-та өзіңіз құрғаннан кейін `<USERNAME>` орнын аккаунтыңызбен ауыстырып орындаңыз:

```bash
git init
git add .
git commit -m "Complete UniSpace Week 6 assignment"
git branch -M main
git remote add origin https://github.com/<USERNAME>/Aida-UniSpace-Week6.git
git push -u origin main
```

Егер remote бұрыннан бар болса, оны рұқсатсыз ауыстырмаңыз; `git remote -v` арқылы тексеріңіз.

## Қорытынды

Жоба .NET 10 талаптарына сай жиналады, миграция таза дерекқорға қолданылады, рөлдік қауіпсіздік пен CSRF қорғанысы сақталған, 29 автоматтандырылған тест өтеді және GitHub-қа жүктеуге дайын. Құпия мәндер, SQLite дерекқоры, build нәтижелері және нақты upload файлдары `.gitignore` арқылы шығарылған.
