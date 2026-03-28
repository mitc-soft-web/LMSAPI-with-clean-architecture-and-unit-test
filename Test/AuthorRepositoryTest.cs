using Application.DTOs;
using Application.Implementation;
using Domain.Contracts.Enums;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Test
{
    public class AuthorRepositoryTest
    {
        private readonly Mock<IUnitOfWork> _unitOfWork;
        public AuthorRepositoryTest()
        {
            _unitOfWork = new Mock<IUnitOfWork>();
        }

        [Fact]
        public async Task AuthorCreationMustAddSuccessfully()
        {
            var mockAuthorRepo = new Mock<IAuthorRepository>();

           mockAuthorRepo.Setup(repo => repo.Add<Author>(It.IsAny<Author>())).ReturnsAsync(new Author());

            _unitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var service = new AuthorService(mockAuthorRepo.Object, _unitOfWork.Object);

            var result = await service.CreateAuthorAsync( new CreateAuthorRequestModel(
                "Test Author", "08078654412", "email@gmail.com", Gender.Male, "Nigeria"

                ));

            Assert.True(result);
            mockAuthorRepo.Verify(repo => repo.Add<Author>(It.Is<Author>(a => a.FullName == "Test Author")), Times.Once);
        }

    }

}
