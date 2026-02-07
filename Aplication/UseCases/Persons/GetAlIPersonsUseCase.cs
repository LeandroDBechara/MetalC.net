using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.UseCases.Persons
{
    public class GetAlIPersonsUseCase
    {
        private readonly IRepository<PersonEntity, Guid> _repository;
        public GetAlIPersonsUseCase(IRepository<PersonEntity, Guid> repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<PersonEntity>> ExecuteAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
