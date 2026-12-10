namespace Kanri.Exception.Exception;

// Erro de um campo da requisição: o front marca o campo pelo nome e decide a mensagem pelo código
public record FieldError(string Field, string Code, string Message);
