using CSharpFunctionalExtensions;
using PropertyService.Domain.Models;

namespace PropertyService.Infrastructure.Repositories
{
    public interface IPropertyRepository
    {
        Task<Property> Add(Property property);
        Task<Result> Delete(Property property);
        Task<Property> GetById(Guid id);
        Task<Result> UpdateAsync(Property property);
        Task<bool> UpdateFieldsAsync(Guid id, string title, string description);
    }
}