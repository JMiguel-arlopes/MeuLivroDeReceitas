using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserUseCase
{
    public ResponseRegisteredUserJson Execute(RequestRegisterUserJson request)
    {
        // validar os dados
        var validator = new RegisterUserValidator();
        var result = validator.Validate(request);

        if (result.IsValid == false)
        {
            var errorsMessages = result.Errors.Select(e => e.ErrorMessage);
            throw new Exception();
        }
        // mapear a request em uma entidade apropriada para o Banco de dados (como inserir data de criação, activate e igual ao Schema do banco)
        // criptografar a senha
        // jogar no banco de dados

        return new ResponseRegisteredUserJson { 
            Name = request.Name,
        };
    }
}
