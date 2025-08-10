using MyRecipeBook.Application.Services.AutoMapper;
using MyRecipeBook.Application.Services.Cryptography;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;
using MyRecipeBook.Domain.Repositories.User;
using MyRecipeBook.Exceptions.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.User.Register;

public class RegisterUserUseCase
{
    private readonly IUserReadOnlyRepository _readOnlyRepository;
    private readonly IUserWriteOnlyRepository _writeOnlyRepository;
    public ResponseRegisteredUserJson Execute(RequestRegisterUserJson request)
    {

        // validar os dados
        Validate(request);

        // Mapear os dados do request para o banco
        var autoMapper = new AutoMapper.MapperConfiguration(options => 
        {
            options.AddProfile(new AutoMapping());
        }).CreateMapper();

        var user = autoMapper.Map<Domain.Entities.User>(request);

        // Criptografar senha
        var passwordCryptografy = new PasswordEncripter();
        user.Password = passwordCryptografy.Encrypt(request.Password);

        // Persistir dados no banco com DBContext (Entity Framework)
        _writeOnlyRepository.Add(user);

        return new ResponseRegisteredUserJson { 
            Name = request.Name,
        };

    }

    private void Validate(RequestRegisterUserJson request)
    {
        var validator = new RegisterUserValidator();
        var result = validator.Validate(request);

        if (result.IsValid == false)
        {
            var errorsMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorsMessages);
        }
    }
}
