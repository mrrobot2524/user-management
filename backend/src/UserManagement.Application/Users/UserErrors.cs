
using ErrorOr;

namespace UserManagement.Application.Users;

public static class UserErrors
{
    public static readonly Error EmailTaken = Error.Conflict(
        "email_taken",
        "Этот адрес электронной почты уже зарегистрирован. Войдите в систему или используйте другой адрес."
    );

    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "invalid_credentials",
        "Неверный адрес электронной почты или пароль."
    );

    public static readonly Error Blocked = Error.Forbidden(
        "user_blocked",
        "Ваш аккаунт заблокирован."
    );

    public static readonly Error InvalidConfiramationToken = Error.NotFound(
        "invalid_confirmation_token",
        "Ссылка для подтверждения недействительна."
    );

    public static readonly Error NotFound = Error.NotFound(
        "user_not_found",
        "Пользователь не найден."
    );

    public static readonly Error NothingSelected = Error.Validation(
        "ids",
        "Выберите хотя бы одного пользователя."
    );
}