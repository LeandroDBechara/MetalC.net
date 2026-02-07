using Aplication.DTOs.Persons;
using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.UseCases.Persons
{
    public class CreatePersonUseCase
    {
        private readonly IRepository<PersonEntity, Guid> _repository;
        private readonly ICodeRepository<PersonEntity> _codeRepository;
        public CreatePersonUseCase(IRepository<PersonEntity, Guid> repository, ICodeRepository<PersonEntity> codeRepository)
        {
            _repository = repository;
            _codeRepository = codeRepository;
        }
        public async Task<PersonEntity> ExecuteAsync(CreatePersonDto dto)
        {
            if (await _codeRepository.ExistsWithCodeAsync(dto.Code))
            {
                throw new InvalidOperationException($"A person with code {dto.Code} already exists.");
            }
            var person = new PersonEntity(dto.Code, dto.FirstName, dto.LastName, dto.Email, dto.PhoneNumber);
            await _repository.AddAsync(person);
            await _repository.SaveChangesAsync();
            return person;
        }
    }
}
