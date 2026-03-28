using Application.DTOs;
using Application.Interfaces;
using Domain.Contracts.Enums;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Implementation
{
    public class AuthorService(IAuthorRepository authorRepository, IUnitOfWork unitOfWork) : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository = authorRepository ?? throw new ArgumentNullException(nameof(authorRepository));
            private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));


        public async Task<bool> CreateAuthorAsync(CreateAuthorRequestModel request)
        {
            var authoreExists = await _authorRepository.Any<Author>(a => a.Email == request.Email);

            if (authoreExists) throw new Exception("Author already exists!");

            var author = new Author
            {
                FullName = request.FullName,
                Country = request.Country,
                Email = request.Email,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber,
                DateCreated = DateTime.UtcNow
            };

            await _authorRepository.Add<Author>(author);
            return await _unitOfWork.SaveChangesAsync() > 0;

        }
    }
}
