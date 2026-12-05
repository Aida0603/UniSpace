# Қорытынды аудит

**Жоба:** UniSpace · **Автор:** Aida · **Күні:** 2026-12-05

| Талап | Тексеру әдісі және дәлел | Нәтиже |
|---|---|---|
| MVC жоба іске қосылады, .NET 10 | `dotnet --version` → 10.0.401; build | ✅ |
| Student және nullable ProfileImagePath | model + migration inspection | ✅ |
| EF Core migration таза DB-ға қолданылады | T28, `dotnet ef database update` | ✅ |
| Аты/тегі/мамандығы іздеуі, Trim, бос іздеу | T01–T06 | ✅ |
| AsNoTracking/Where серверде | `StudentsController.Index` inspection | ✅ |
| OrderBy/Skip/Take(5), шекаралар | T07–T12 | ✅ |
| SearchString беттерде сақталады | T09 + Razor route inspection | ✅ |
| IFormFile, multipart, accept | ViewModel және Create/Edit views | ✅ |
| 2 МБ, extension, MIME, signature, decode | T13–T20 + service inspection | ✅ |
| Guid, upload root, relative path | T24 + service inspection | ✅ |
| Қате файлда Student сақталмайды | T23 | ✅ |
| Аватар көрсетіледі/fallback бар | list/details view inspection | ✅ |
| Аватар жаңарту және cleanup | T22/T25 | ✅ |
| Скрипт/unknown file қорғанысы | re-encode, static options, nosniff | ✅ |
| Identity, Admin/Student, lockout | Program/AccountController + T26/T27 | ✅ |
| Құпия сөз бастапқы кодта жоқ | source search; User Secrets config | ✅ |
| 20 seed студент, 7+ бір мамандықта | DbInitializer inspection | ✅ |
| Автоматтандырылған тесттер | 29 PASS / 0 FAIL / 0 SKIPPED | ✅ |
| NuGet осалдық аудиті | негізгі, тест және screenshot жобаларында 0 vulnerable package | ✅ |
| Қазақша responsive UI | Razor/CSS + browser check | ✅ |
| README және 5 docs құжаты | link/file inspection | ✅ |
| `.gitignore` | DB, uploads, secrets, build outputs excluded | ✅ |
| Нақты скриншоттар | Chrome + Playwright: 13 PNG; 12×1920×1080, 1×390×844 | ✅ |

## Бағалау критерийлері бойынша дәлел

- Іздеу — T01–T06 және `StudentsController.Index`.
- Пагинация — T07–T12, SQL деңгейіндегі `OrderBy/Skip/Take`.
- Файл жүктеу/профиль — T13–T25, list/details UI.
- Түр/өлшем қауіпсіздігі — signature + MIME + SkiaSharp decode/re-encode.
- Қате жағдайлар — ModelState, logging, файл/DB cleanup.
- Тестілеу — 29 нақты test case, барлығы өтті.
- Код/README/репозиторий — қабатталған құрылым, қазақша құжаттар, `.gitignore`.

## Нақты техникалық мәселе

Алғашқы restore/build ImageSharp 3.1.12 және transitive пакеттер бойынша NU1902/NU1903 ескертулерін берді. ImageSharp 4.1.4-ке жаңарту Release build үшін лицензия кілтін талап етті. `UniSpace.csproj` және `ProfileImageService.cs` өзгертіліп, MIT лицензиялы SkiaSharp 4.159.0 қолданылды. Сервис codec арқылы өлшем/форматты decode алдында тексереді және bitmap-ты қауіпсіз форматқа қайта кодтайды. Тексеру: Release build — 0 warning, 0 error; vulnerability audit — 0; T13–T20/T24 — PASS.

Браузер аудитінде тағы бір нақты ақау анықталды: HTTP-only Development режимінде `UseHttpsRedirection` warning шығарғанда Windows Event Log провайдері access denied exception туғызды. `Program.cs` ішінде Event Log орнына Console/Debug провайдерлері нақты тіркелді және redirect Production pipeline-ға көшірілді. Бұл локал HTTP тестін тұрақтандырды, ал Production-та HSTS + HTTPS redirect сақталды.

## Қалған шектеулер

- Upload файлдары әдейі public; құпия файл сақтауға арналмаған.
- Электрондық поштаны растау оқу тапсырмасының scope-ына кірмейді.
- Admin тек User Secrets/Environment Variables берілсе seed жасалады; репозиторийде дайын құпия сөз жоқ.
