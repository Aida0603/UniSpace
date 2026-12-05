# Тестілеу есебі

**Күні:** 2026-12-05  
**Команда:** `dotnet test Tests/UniSpace.Tests.csproj --no-restore`  
**Нәтиже:** 29 орындалды, 29 PASS, 0 FAIL, 0 SKIPPED. T10/T11 бір `[Theory]` әдісінің екі case-і болғандықтан, 28 міндетті сценарий 29 test case ретінде орындалды. Тесттер нақты пайдаланушы дерекқорынан оқшауланған SQLite in-memory дерекқорын және `%TEMP%/unispace-tests/{guid}` бумасын қолданды.

| ID | Тест және күтілетін нәтиже | Нақты нәтиже / әдіс | Статус |
|---|---|---|---|
| T01 | Аты бойынша бір жазба табылады | `StudentsControllerTests.T01`, SQLite query | PASS |
| T02 | Тегі бойынша бір жазба табылады | `T02`, SQLite query | PASS |
| T03 | Мамандық бойынша 6 жазба, 5-і 1-бетте | `T03` | PASS |
| T04 | Бос іздеу барлық 13 жазбаны санайды | `T04` | PASS |
| T05 | Артық бос орындар Trim арқылы кетеді | `T05` | PASS |
| T06 | Нәтижесіз сұрау бос тізім, қатесіз | `T06` | PASS |
| T07 | Бір бетте ең көбі 5 жазба | `T07` | PASS |
| T08 | 2 және 3-беттер дұрыс | `T08` | PASS |
| T09 | SearchString 2-бетте сақталады | `T09` | PASS |
| T10 | Теріс pageNumber → 1 | theory case `-4` | PASS |
| T11 | Нөлдік pageNumber → 1 | theory case `0` | PASS |
| T12 | Өте үлкен pageNumber → соңғы бет | `T12` | PASS |
| T13 | Нақты JPEG қабылданады | SkiaSharp жасаған JPEG, service test | PASS |
| T14 | Нақты PNG қабылданады | SkiaSharp жасаған PNG | PASS |
| T15 | Дәл 2 097 152 байт сурет қабылданады | valid PNG + trailing bytes | PASS |
| T16 | 2 МБ-тан 1 байт үлкен файл қабылданбайды | service test | PASS |
| T17 | `.svg` extension қабылданбайды | service test | PASS |
| T18 | PNG деп аталған мәтін қабылданбайды | magic bytes test | PASS |
| T19 | PNG + `image/jpeg` қабылданбайды | MIME/content сәйкестігі | PASS |
| T20 | 0 байт файл қабылданбайды | service test | PASS |
| T21 | Аватарсыз ViewModel жарамды | nullable property test | PASS |
| T22 | Жаңа аватар path-ты ауыстырып, ескісін жояды | controller + recording service | PASS |
| T23 | Қате файл студентті қоспайды | ModelState invalid, DB count өзгермейді | PASS |
| T24 | Серверлік атау 32 hex Guid | regex және traversal-like client name | PASS |
| T25 | Student жойылса аватар cleanup шақырылады | DB row жоқ, delete path жазылған | PASS |
| T26 | Mutation әдістері Admin рөлін талап етеді | attribute reflection | PASS |
| T27 | CRUD/Identity қауіпсіздік регрессиясы | POST, CSRF және role атрибуттары | PASS |
| T28 | Миграция таза SQLite дерекқорына қолданылады | `MigrateAsync`, applied migrations | PASS |

Қосымша service test upload root-тан тыс файлды жою әрекетінің қабылданбайтынын растады. Консоль дәлелі: `Passed: 29, Failed: 0, Skipped: 0`.

## Қолмен/браузерде тексеру

Нақты UI дәлелдері `docs/screenshots` бумасында сақталған: 13 PNG, оның 12-сі 1920×1080 және mobile дәлелі 390×844. Dashboard, pagination, search query, бос нәтиже, avatar preview/profile, үш invalid-file қатесі, responsive кесте және Student access denied жеке скриншоттармен расталды. Автоматтандырылмаған әрекет PASS деп белгіленбейді; негізгі қауіпсіздік пен дерекқор сценарийлері жоғарыдағы xUnit тесттерінде автоматтандырылған.
