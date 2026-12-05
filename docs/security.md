# Қауіпсіздік

| Шара | Іске асырылған жері | Механизм |
|---|---|---|
| Серверлік валидация | `ViewModels/*`, `StudentsController` | DataAnnotations, `ModelState.IsValid`, қазақша қателер |
| 2 МБ шегі | `ProfileImageService` | нақты 2 097 152 байт |
| Request шегі | `Program.cs`, create/edit actions | multipart және request үшін 3 145 728 байт |
| Extension/MIME | `ProfileImageService` | allow-list және өзара сәйкестік |
| Бинарлық сигнатура | `ProfileImageService.DetectSignature` | JPEG magic bytes және толық PNG signature |
| Нақты decode | `ProfileImageService.SaveAsync` | SkiaSharp `SKCodec` және `SKBitmap.Decode` |
| Decode bomb қорғанысы | сол сервис | 4096×4096 және 20 млн pixel шегі decode алдында |
| Қауіпсіз атау | сол сервис | `Guid.NewGuid():N`, клиент атауы қолданылмайды |
| Path traversal | `GetSafeFullPath`, `DeleteAsync` | `Path.GetFileName`, `GetFullPath`, upload root prefix |
| Қауіпсіз тарату | `Program.cs` | unknown static file өшірулі, directory browsing жоқ, `nosniff` |
| CSRF | POST actions | `[ValidateAntiForgeryToken]`, Razor form token |
| Рөлдік authorization | `StudentsController` | оқу — authenticated; create/edit/delete — Admin |
| Overposting | `ViewModels` | Entity орнына create/edit келісімшарты bind етіледі |
| Login lockout | `Program.cs`, `AccountController` | 5 сәтсіз әрекет, 10 минут, `lockoutOnFailure: true` |
| Logout | `AccountController` | тек POST + anti-forgery |
| Тіркелудің тұтастығы | `AccountController.Register` | AddToRole нәтижесі тексеріледі; сәтсіз болса DeleteAsync тексеріледі |
| Құпия мәндер | `DbInitializer`, README | тек User Secrets немесе Environment Variables |
| DB/файл тұтастығы | `StudentsController` | DB қатесінде жаңа файл rollback; ескі файл тек DB success-тен кейін жойылады |

## wwwroot тәуекелі

`wwwroot/uploads/students` ішіндегі аватар ашық URL арқылы оқылады. Сол себепті тек қайта кодталған JPEG/PNG қабылданады. SVG, HTML, JS, ASPX, PHP, EXE, ZIP, TXT және PDF extension/MIME/signature кезеңінде қабылданбайды. Құпия құжаттарды бұл бумада сақтауға болмайды.

## Тәуелділік аудиті

2026-12-05 күні орындалды:

```bash
dotnet list package --vulnerable --include-transitive --source https://api.nuget.org/v3/index.json
```

Нәтиже: `UniSpace`, `UniSpace.Tests` және `ScreenshotCapture` жобаларында белгілі осал package табылмады. Алғаш анықталған ImageSharp/SQLite transitive ескертулері пакеттерді жаңарту және SkiaSharp-қа көшу арқылы жойылды.
