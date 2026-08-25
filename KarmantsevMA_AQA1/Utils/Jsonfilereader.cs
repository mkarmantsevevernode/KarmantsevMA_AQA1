using System.IO;
using System.Text.Json;
using NUnit.Framework;

namespace KarmantsevMA_AQA1.Utils
{
    // утилита для чтения json-файлов из папки Resources проекта и десериализации их в нужную модель
    public static class JsonFileReader
    {
        public static T ReadAndDeserialize<T>(string fileName)
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Resources", fileName);
            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<T>(json);
        }
    }
}