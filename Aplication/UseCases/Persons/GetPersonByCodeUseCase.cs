using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Domain.Abstractions;

namespace Aplication.UseCases.Persons
{
    public class GetPersonByCodeUseCase
    {
        private readonly ICodeRepository<PersonEntity> _codRepository;
        public GetPersonByCodeUseCase(ICodeRepository<PersonEntity> codRepository)
        {
            _codRepository = codRepository;
        }
        public async Task<PersonEntity?> ExecuteAsync(string code)
        {
            var person = await _codRepository.GetByCodeAsync(code);
            if (person == null)
            {
                throw new InvalidOperationException($"Person with code {code} not found.");
            }
            return person;
        }
    }
}
