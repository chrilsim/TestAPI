using Microsoft.AspNetCore.Mvc;
using Moq;
using TestAPI.Controllers;
using TestAPI.Models;
using TestAPI.Services;

namespace TestAPI.Tests
{
    public class CategoryTests
    {
        private readonly Mock<ICategoryService> mock;
        private readonly CategoriesController controller;

        public CategoryTests()
        {
            mock = new Mock<ICategoryService>();
            controller = new CategoriesController(mock.Object);
        }

        [Fact]
        public async Task GetCategory_Success()
        {
            // Arrange
            var categories = GetAll();
            mock.Setup(x => x.GetAll()).ReturnsAsync(categories);

            // Act
            var result = await controller.GetAll();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var data = Assert.IsType<List<Category>>(okResult.Value);

            // Assert

            Assert.NotNull(data);
            Assert.Single(data);
            Assert.Equal("Food", data[0].CategoryName);

            mock.Verify(x => x.GetAll(), Times.Once);
        }
        [Fact]
        public async Task GetCategoryById_Ok()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.GetById(1))
                .ReturnsAsync(category);

            // Act
            var result = await controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var data = Assert.IsType<Category>(okResult.Value);

            Assert.Equal(1, data.CategoryId);
            Assert.Equal("Food", data.CategoryName);

            mock.Verify(x => x.GetById(1), Times.Once);
        }

        [Fact]
        public async Task GetCategoryById_NotFound()
        {
            // Arrange
            mock.Setup(x => x.GetById(1)).ReturnsAsync((Category?)null);

            // Act
            var result = await controller.GetById(1);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);

            mock.Verify(x => x.GetById(1), Times.Once);
        }
        [Fact]
        public async Task CreateCategory_Ok()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Create(category))
                .ReturnsAsync(category);

            // Act
            var result = await controller.Create(category);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var data = Assert.IsType<Category>(okResult.Value);

            Assert.Equal(1, data.CategoryId);
            Assert.Equal("Food", data.CategoryName);

            mock.Verify(x => x.Create(category), Times.Once);
        }

        [Fact]
        public async Task CreateCategory_EmptyName()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "",
                Description = "Food menu"
            };

            mock.Setup(x => x.Create(category))
                .ReturnsAsync(category);

            // Act
            var result = await controller.Create(category);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task CreateCategory_Duplicate()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Create(category))
                .ThrowsAsync(new Exception("Category already exists"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(
                () => controller.Create(category)
            );

            // Assert
            Assert.Equal("Category already exists", exception.Message);

            mock.Verify(
                x => x.Create(category),
                Times.Once
            );
        }

        [Fact]
        public async Task CreateCategory_ServiceError()
        {
            // Arrange
            var category = new Category
            {
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Create(category))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(
                () => controller.Create(category)
            );

            // Assert
            Assert.Equal("Database error", exception.Message);

            mock.Verify(
                x => x.Create(category),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateCategory_Ok()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Fast Food",
                Description = "Fast food menu"
            };

            mock.Setup(x => x.Update(1, category))
                .ReturnsAsync(true);

            // Act
            var result = await controller.Update(1, category);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            mock.Verify(
                x => x.Update(1, category),
                Times.Once
            );
        }
        [Fact]
        public async Task UpdateCategory_NotFound()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 99,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Update(99, category))
                .ReturnsAsync(false);

            // Act
            var result = await controller.Update(99, category);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);

            mock.Verify(
                x => x.Update(99, category),
                Times.Once
            );
        }

        [Fact]
        public async Task UpdateCategory_Duplicate()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Update(1, category))
                .ThrowsAsync(
                    new Exception("Category already exists")
                );

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(
                () => controller.Update(1, category)
            );

            // Assert
            Assert.Equal(
                "Category already exists",
                exception.Message
            );

            mock.Verify(
                x => x.Update(1, category),
                Times.Once
            );
        }
        [Fact]
        public async Task UpdateCategory_ServiceError()
        {
            // Arrange
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Food",
                Description = "Food menu"
            };

            mock.Setup(x => x.Update(1, category))
                .ThrowsAsync(
                    new Exception("Database error")
                );

            // Act
            var exception = await Assert.ThrowsAsync<Exception>(
                () => controller.Update(1, category)
            );

            // Assert
            Assert.Equal(
                "Database error",
                exception.Message
            );

            mock.Verify(
                x => x.Update(1, category),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteCategory_Ok()
        {
            // Arrange
            int id = 1;

            mock.Setup(x => x.Delete(id))
                .ReturnsAsync(true);

            // Act
            var result = await controller.Delete(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.NotNull(okResult.Value);

            mock.Verify(
                x => x.Delete(id),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteCategory_NotFound()
        {
            // Arrange
            int id = 99;

            mock.Setup(x => x.Delete(id))
                .ReturnsAsync(false);

            // Act
            var result = await controller.Delete(id);

            // Assert
            var notFoundResult =
                Assert.IsType<NotFoundObjectResult>(result);

            Assert.NotNull(notFoundResult.Value);

            mock.Verify(
                x => x.Delete(id),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteCategory_ServiceError()
        {
            // Arrange
            int id = 1;

            mock.Setup(x => x.Delete(id))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(
                () => controller.Delete(id)
            );

            Assert.Equal("Database error", exception.Message);

            mock.Verify(
                x => x.Delete(id),
                Times.Once
            );
        }

        [Fact]
        public async Task DeleteCategory_InvalidId()
        {
            // Arrange
            int id = 0;

            // Act
            var result = await controller.Delete(id);

            // Assert
            var badRequestResult =
                Assert.IsType<BadRequestObjectResult>(result);

            Assert.NotNull(badRequestResult.Value);

            mock.Verify(
                x => x.Delete(It.IsAny<int>()),
                Times.Never
            );
        }
        private List<Category> GetAll()
        {
            var categories = new List<Category>
            {
                new Category
                {
                    CategoryId = 1,CategoryName = "Food",Description = "Food menu"
                }
            };

            return categories;
        }
    }
}
