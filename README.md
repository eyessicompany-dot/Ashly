# Ashly

Ashly — проєкт системи керування проєктами.

## Структура

- `ProjectManagement.API` — ASP.NET Core Web API (.NET 10), HTTP-запити та налаштування авторизації.
- `ProjectManagement.Application` — майбутня логіка сценаріїв застосунку.
- `ProjectManagement.Domain` — майбутні бізнес-сутності та правила.
- `ProjectManagement.Infrastructure` — доступ до PostgreSQL через EF Core, Identity та міграції.
- `ProjectManagement.Web` — React + TypeScript + Vite.

## Локальний запуск

Потрібні .NET 10 SDK, Node.js 24, npm та PostgreSQL (для роботи з базою даних).

З кореня репозиторію:

```sh
dotnet restore ProjectManagement.slnx
dotnet build ProjectManagement.slnx
```

Налаштуйте локальні секрети API. Не записуйте JWT-ключ або пароль PostgreSQL у Git.

```sh
dotnet user-secrets set "Jwt:Key" "<BASE64_KEY>" --project ProjectManagement.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ashly;Username=<USER>;Password=<PASSWORD>" --project ProjectManagement.API
```

Замініть значення у кутових дужках власними. JWT-ключ має бути випадковим і містити щонайменше 32 байти до кодування Base64. Згенерувати його можна в PowerShell:

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
```

Для Bash з OpenSSL: `openssl rand -base64 32`. Використовуйте окремі ключі для різних середовищ. У розгорнутому застосунку налаштуйте секрети через захищене сховище або змінні середовища `Jwt__Key` та `ConnectionStrings__DefaultConnection`.

Після налаштування:

```sh
dotnet run --project ProjectManagement.API --launch-profile http
```

Перевірка API: `http://localhost:5049/weatherforecast` (демонстраційний ендпоїнт). OpenAPI у Development: `http://localhost:5049/openapi/v1.json`.

В іншому терміналі:

```sh
cd ProjectManagement.Web
npm ci
npm run dev
```

Vite покаже адресу в терміналі. Перевірка frontend: `npm run lint` та `npm run build`.

Згенеровані `bin/` і `obj/` не потрібно комітити: вони створюються під час збірки.
