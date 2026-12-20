using CSharpFunctionalExtensions;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Repositories;

namespace PropertyService.Application.Services
{
    public class PropertyService
    {
       private readonly IPropertyRepository _repository;
        
        public PropertyService(IPropertyRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<Property>> GetPropertyAsync(Guid id)
        {
            var property = await _repository.GetById(id);

            if (property is null)
                return Result.Failure<Property>("Объявление не найдено");
            return Result.Success<Property>(property);
        }
    }
}
