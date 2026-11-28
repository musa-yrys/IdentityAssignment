# Student Portal — ASP.NET Core Identity

Оқу тапсырмасы: ASP.NET Core Identity арқылы тіркелу, кіру және `Admin` / `Student` рөлдерімен қолжетімділікті басқару.

Бұл — тапсырмаға арналған дербес MVC қосымшасы. Жұмыс ағашында алдын ала белгіленген Git өзгерістері сақталды.

## Технологиялар

- .NET 8, ASP.NET Core MVC
- ASP.NET Core Identity және Entity Framework Core 8
- SQLite (`identity-assignment.db`)

## Іске қосу

```powershell
cd IdentityAssignment
dotnet tool restore
dotnet restore
dotnet run --launch-profile http
```

Қолданба алғашқы іске қосылғанда EF Core миграциясын дерекқорға өзі қолданады. Браузерде `http://localhost:5087` ашыңыз.

Миграцияларды өзгерткеннен кейін:

```powershell
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Admin тіркелгісін қауіпсіз баптау

Admin құпиясөзі кодқа немесе `appsettings.json` файлына жазылмайды. Оны орта айнымалылары арқылы беріңіз. Кемінде 8 таңба, бас әріп және сан болуы тиіс:

```powershell
$env:AdminBootstrap__Email = "admin@example.com"
$env:AdminBootstrap__Password = "Use-A-Unique-Secret-123"
dotnet run --launch-profile http
```

Қолданба `Admin` және `Student` рөлдерін әр іске қосылғанда қауіпсіз тексереді/құрады. Admin бапталмаған болса, кәдімгі тіркелу арқылы Student тіркелгісін ашуға болады. Құпиясөздер репозиторийге сақталмайды; жұмысты аяқтаған соң құпияны ортадан алып тастаңыз.

## Қорғаныс және функциялар

- `RegisterViewModel` серверлік валидация, қайталанған email және құпиясөз сәйкестігін тексереді.
- Жаңа қолданушыға `Student` рөлі автоматты беріледі; рөл форма деректерінен алынбайды.
- `SignInManager` арқылы кіру/шығу; Logout тек antiforgery қорғанысы бар POST.
- Студенттер тізімі `[Authorize]` арқылы қорғалған, жою `[Authorize(Roles = "Admin")]` арқылы қорғалған.
- Қолданба cookie authentication үшін Login және AccessDenied беттерін баптайды.

## Тексеру скриншоттары

`screenshots/` ішіне тіркелу, кіру, Student шектеуі және Admin рұқсаты көрсетілген төрт дәлел сақталған.

## Қысқаша қорытынды

Кездескен мәселе: Student жою батырмасын көрмесе де, жою POST сұрауын өзі жіберуі мүмкін. Шешімі: интерфейстегі батырманы рөлге сай жасырып қана қоймай, сервердегі жою әрекетіне `[Authorize(Roles = "Admin")]` қойдым және Student-тен тікелей POST жіберіп, қолжетімділік бұғатталатынын тексердім. Тіркелу формасы рөл қабылдамайды; сервер жаңа қолданушыға тек `Student` рөлін тағайындайды.
