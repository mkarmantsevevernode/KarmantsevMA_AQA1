using System;
using System.Net;
using System.Threading.Tasks;
using KarmantsevMA_AQA1.FirstTestDTO;
using KarmantsevMA_AQA1.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Refit;


namespace KarmantsevMA_AQA1.Tests
{
    // Те же 5 тестов, что и в UnitTest1, но через Refit.
    public class RefitTests
    {
        private IUserApi api;

        [OneTimeSetUp]
        public void Setup()
        {
            var services = new ServiceCollection();
            services.AddRefitClient<IUserApi>()
                .ConfigureHttpClient(c =>
                {
                    c.BaseAddress = new Uri("https://reqres.in/api");
                });

            var provider = services.BuildServiceProvider();
            api = provider.GetRequiredService<IUserApi>();
        }

        [Test]
        public async Task Test1_StatusCodeCheck()
        {
            var response = await api.GetUserAsync(2);
            Assert.That(response.IsSuccessStatusCode, Is.True);
        }

        [Test]
        public async Task Test2_FirstDTOCheck()
        {
            var response = await api.GetUserAsync(2);
            var user = response.Content.Data;

            Assert.That(user.ID, Is.EqualTo(2));
        }

        [Test]
        public async Task Test3_CreateRequestTest() // тест на возможность создания и на то, что возвращается
        {
            var newUser = new CreateUserRequestDTO { Name = "Max", Job = "Pocket" };

            var response = await api.CreateUserAsync(newUser);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created)); // 201

            var createdUser = response.Content;

            Assert.Multiple(() =>
            {
                Assert.That(createdUser.Name, Is.EqualTo("Max"));
                Assert.That(createdUser.Job, Is.EqualTo("Pocket"));
                Assert.That(createdUser.Id, Is.Not.Null);
                Assert.That(createdUser.CreatedAt, Is.Not.Null);
            });
        }

        [Test]
        public async Task Test4_PutRequestTest() // put-запрос
        {
            var updatedUser = new CreateUserRequestDTO { Name = "Max", Job = "Pocket1" }; // job отличается от теста 3

            var response = await api.UpdateUserAsync(2, updatedUser);

            Assert.That(response.IsSuccessStatusCode, Is.True);
        }

        [Test]
        public async Task Test5_DeleteRequestTest() // delete-запрос
        {
            var response = await api.DeleteUserAsync(2);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }
    }
}