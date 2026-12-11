# EmailSenderService

Приложение обрабатывает поле `Copy` по правилам для доменов. Письма не отправляются.

Стек: ASP.NET Core 8, JavaScript, xUnit.

## Запуск

Нужен .NET 8 SDK. Из папки `EmailSenderService`:

```shell
dotnet run
```

Откройте [http://localhost:5187](http://localhost:5187), заполните форму и нажмите **Filter email**. Адреса можно разделять точкой с запятой, запятой или пробелами.

## Правила

Проверяются адреса из `To` и `Copy`. Для доменов `tbank.ru`, `alfa.com` и `vtb.ru` в `Copy` добавляются настроенные адреса. Если адрес уже есть в `To` или `Copy`, повторно он не добавляется. Регистр не учитывается.

Исключение отключает подстановку только для своего домена и удаляет из `Copy` его адреса для подстановки. Например, `i.ivanov@tbank.ru` отключает правило для `tbank.ru`, но не для `alfa.com`. Списки доменов, исключений и адресов находятся в `Domains.cs`.

## Пример запроса

В API адреса передаются массивами. В форме они отображаются через `;`.

```http
POST http://localhost:5187/Email
Content-Type: application/json

{
  "from": "sender@example.com",
  "to": ["user@alfa.com"],
  "copy": [],
  "blindCopy": [],
  "title": "Встреча",
  "body": "Добрый день!"
}
```

В ответе в `copy` появится `v.vladislavovich@alfa.com`. При неверных данных API возвращает `400 Bad Request` с описанием ошибок.

## Тесты

Из папки `EmailSenderService`:

```shell
dotnet test ../TestProject/TestProject.csproj
```

Проверяются подстановка, исключения, дубли, регистр адресов и валидация API. Отдельно запускать приложение перед тестами не нужно.
