using System.Collections.Generic;
using DarkTalesWebServer.Services;
using Xunit;

namespace DarkTalesWebServer.Tests
{
    public class TemplateEngineTests
    {
        [Fact]
        public void Render_ShouldReplaceVariables()
        {
            var engine = new TemplateEngine();
            var commonData = new Dictionary<string, string> { { "Title", "Сказка" } };

            string filePath = "test_template.html";
            System.IO.File.WriteAllText(filePath, "<h1>{{ Title }}</h1>");

            string result = engine.Render(filePath, commonData, null);

            Assert.Contains("<h1>Сказка</h1>", result);

            System.IO.File.Delete(filePath); 
        }

        [Fact]
        public void Render_ShouldProcessLoops()
        {
            var engine = new TemplateEngine();
            var listData = new Dictionary<string, List<Dictionary<string, string>>>
            {
                { "cards", new List<Dictionary<string, string>>
                    {
                        new Dictionary<string, string> { { "Name", "Ведьма" } },
                        new Dictionary<string, string> { { "Name", "Дракон" } }
                    }
                }
            };

            string filePath = "test_loop.html";
            System.IO.File.WriteAllText(filePath, "{{#each cards}}<li>{{ Name }}</li>{{/each}}");

            string result = engine.Render(filePath, null, listData);

            Assert.Contains("<li>Ведьма</li>", result);
            Assert.Contains("<li>Дракон</li>", result);

            System.IO.File.Delete(filePath);
        }
    }
}