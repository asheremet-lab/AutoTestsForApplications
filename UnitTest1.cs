using System;
using System.Net.Http;
using System.Net.Http.Json; // Необходимо для PostAsJsonAsync и PutAsJsonAsync
using System.Text.Json;
using System.Threading.Tasks;
using NUnit.Framework;

namespace TestAQA1
{
    // Модель для отправки данных (запрос)
    public class CreateUserRequestDTO
    {
        public string Name { get; set; }
        public string Job { get; set; }
    }

    // Модель для получения данных (ответ)
    public class CreateUserResponseDTO
    {
        public string Name { get; set; }
        public string Job { get; set; }
        public string Id { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Tests
    {
        private static HttpClient client;

        [OneTimeSetUp]
        public void Setup()
        {
            client = new HttpClient
            {
                BaseAddress = new Uri("https://reqres.in/api/")
            };
            // Подставлен твой личный API-ключ:
            client.DefaultRequestHeaders.Add("x-api-key", "free_user_3I568BoNPyNuDw7TgpMYLJNyeT7");
        }

        // Занятие: GET запрос
        [Test]
        public async Task Test1()
        {
            using HttpResponseMessage response = await client.GetAsync("users/2");
            response.EnsureSuccessStatusCode();
        }

        // Тест 3: POST запрос и десериализация
        [Test]
        public async Task Test3()
        {
            // 1. Создаем объект с данными пользователя
            var requestData = new CreateUserRequestDTO
            {
                Name = "John",
                Job = "QA Engineer"
            };

            // 2. Отправляем POST запрос с телом в формате JSON
            using HttpResponseMessage response = await client.PostAsJsonAsync("users", requestData);

            // 3. Проверяем успешность статуса (201 Created)
            response.EnsureSuccessStatusCode();

            // 4. Считываем ответ сервера как строку JSON
            string jsonGet = await response.Content.ReadAsStringAsync();

            // 5. Десериализуем JSON-строку обратно в C# объект
            var responseData = JsonSerializer.Deserialize<CreateUserResponseDTO>(jsonGet, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Игнорировать регистр букв
            });
        }

        // Тест 4: PUT запрос (обновление данных)
        [Test]
        public async Task Test4()
        {
            // 1. Создаем объект с обновленными данными
            var requestData = new CreateUserRequestDTO
            {
                Name = "John",
                Job = "Senior QA Engineer"
            };

            // 2. Отправляем PUT запрос на эндпоинт "users/2"
            using HttpResponseMessage response = await client.PutAsJsonAsync("users/2", requestData);

            // 3. Проверяем статус-код (200 OK)
            response.EnsureSuccessStatusCode();
        }

        // Тест 5: DELETE запрос (удаление)
        [Test]
        public async Task Test5()
        {
            // 1. Отправляем DELETE запрос на эндпоинт "users/2"
            using HttpResponseMessage response = await client.DeleteAsync("users/2");

            // 2. Проверяем статус-код (204 No Content)
            response.EnsureSuccessStatusCode();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            client.Dispose();
        }
    }
}
// HW 13 Completed.
// HW13
