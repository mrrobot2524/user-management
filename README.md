# User Management

Веб-приложение для управления пользователями: регистрация, вход, подтверждение почты и таблица, в которой пользователей можно блокировать, разблокировать и удалять.

## Возможности

- Регистрация с любым непустым паролем. Письмо со ссылкой отправляется в фоне.
- Вход доступен и до подтверждения почты. Заблокированный пользователь войти не может.
- Таблица отсортирована по последнему входу, строки выбираются чекбоксами.
- Действия над выбранными: заблокировать, разблокировать, удалить. Отдельная кнопка удаляет всех неподтверждённых.
- Действовать можно и на самого себя.
- Если пользователя заблокировали или удалили, следующий же запрос возвращает его на страницу входа.

## Технологии

| Часть          | Стек                                                                                                               |
| -------------- | ------------------------------------------------------------------------------------------------------------------ |
| Backend        | .NET 10, ASP.NET Core, EF Core, PostgreSQL, FluentValidation, ErrorOr, MailKit                                     |
| Frontend       | React, TypeScript, Vite, TanStack Query, TanStack Table, React Router, React Hook Form, Zod, Zustand, Tailwind CSS |
| Тесты          | xUnit, Testcontainers                                                                                              |
| Инфраструктура | Docker, GitHub Actions                                                                                             |

## Структура

```
backend/
  src/
    UserManagement.Domain           пользователь и его правила
    UserManagement.Application      сценарии: регистрация, вход, управление
    UserManagement.Infrastructure   PostgreSQL, письма, хеширование паролей
    UserManagement.Api              HTTP, cookie, проверка доступа
  tests/
    UserManagement.IntegrationTests
frontend/
  src/
    app        маршруты и общий каркас страниц
    features   вход и таблица пользователей
    shared     запросы к API, сообщения, общие компоненты
```

Зависимости backend идут в одну сторону: `Api → Infrastructure → Application → Domain`.

## Запуск

Понадобятся .NET 10 SDK, Node.js 22.12 или новее и Docker.

1. Запустите PostgreSQL и почтовый ящик для разработки:

   ```bash
   docker compose up -d
   ```

2. Запустите backend. Таблицы в базе создадутся сами:

   ```bash
   cd backend
   dotnet run --project src/UserManagement.Api
   ```

3. В другом терминале запустите frontend:

   ```bash
   cd frontend
   npm install
   npm run dev
   ```

| Адрес                        | Что там             |
| ---------------------------- | ------------------- |
| http://localhost:5173        | Сайт                |
| http://localhost:5190/scalar | Описание API        |
| http://localhost:8025        | Отправленные письма |

## Тесты

```bash
cd backend
dotnet test
```

Тесты запускают настоящий PostgreSQL в Docker, поэтому Docker должен работать.

## Запуск в одном контейнере

Образ содержит и сайт, и API. PostgreSQL и почта берутся из `docker compose`. Команда для Linux:

```bash
docker compose up -d
docker build -t user-management .
docker run --rm --network host \
  -e "ConnectionStrings__Database=Host=localhost;Port=5435;Database=user_management;Username=app;Password=app" \
  -e "Email__FromAddress=noreply@localhost.dev" \
  -e "Email__AppUrl=http://localhost:8080" \
  -e "Email__SmtpHost=localhost" \
  -e "Email__SmtpPort=1025" \
  user-management
```

Сайт откроется на http://localhost:8080.

## Настройки

На сервере настройки задаются переменными окружения.

| Переменная                           | Назначение                        |
| ------------------------------------ | --------------------------------- |
| `ConnectionStrings__Database`        | Строка подключения к PostgreSQL   |
| `Email__Provider`                    | `Smtp` (по умолчанию) или `Brevo` |
| `Email__FromAddress`                 | Адрес отправителя                 |
| `Email__FromName`                    | Имя отправителя                   |
| `Email__AppUrl`                      | Адрес сайта для ссылок в письмах  |
| `Email__SmtpHost`, `Email__SmtpPort` | SMTP-сервер, если выбран `Smtp`   |
| `Email__BrevoApiKey`                 | Ключ API, если выбран `Brevo`     |

Отправка через `Smtp` рассчитана на локальную разработку: без шифрования и пароля. На сервере используйте `Brevo`.

## Как устроены важные места

**Уникальность почты гарантирует база.** На колонке `email` стоит уникальный индекс `ux_users_email`. Код не проверяет адрес заранее, а сохраняет запись и обрабатывает отказ базы, поэтому одновременные регистрации не создают дублей. Тип `citext` делает сравнение нечувствительным к регистру.

**Доступ проверяется на каждом запросе.** `ActiveUserMiddleware` спрашивает у базы, существует ли пользователь и не заблокирован ли он. Открыты без входа только регистрация, вход, выход и подтверждение почты.

**Статус вычисляется, а не хранится.** В базе лежат два факта: заблокирован ли пользователь и когда подтверждена почта. Поэтому после разблокировки возвращается прежний статус, а ссылка из письма не снимает блокировку.

## Ограничение

Очередь писем хранится в памяти. Если сервер перезапустится до отправки, письмо не уйдёт.
