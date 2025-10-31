//using System.Text.Json;
//using System.Text.RegularExpressions;

//namespace PractiCode_2_HtmlSerializer
//{
//    internal class Program
//    {
//        static async Task Main(string[] args)
//        {
//            /* 
//             * 
//             * string allTagsPath = "allTags.json";
//            string selfClosingTagsPath = "selfClosingTags.json";

//            HtmlHelper htmlHelper = new HtmlHelper(allTagsPath, selfClosingTagsPath);

//             */
//            string allTagsPath = "allTags.json";
//            string selfClosingTagsPath = "selfClosingTags.json";

//            // יצירת Singleton של HtmlHelper
//            var htmlHelper = HtmlHelper.GetInstance(allTagsPath, selfClosingTagsPath);

//            // יצירת ה־Parser
//            var parser = new HtmlParser(htmlHelper);

//            var html = await Load("https://hebrewbooks.org/beis");
//            var cleanHtml = new Regex("\\s").Replace(html, "");
//           // var htmlLines = new Regex("<(.*?)>").Split(cleanHtml).Where(s=>s.Length > 0);
//            //var htmlElement = "<div id=\"my-id\" class=\"my-class-1 my-class-2\" width=\"100%\">text</div>";
//            //var attributes = new Regex("([^\\s]*?)=\"(.*?)\"").Matches(htmlElement);
//            Console.WriteLine(); 
//            // בניית עץ HTML מהקוד שנקרא מה-URL
//            HtmlElement root = parser.Parse(cleanHtml);
//            async Task<string> Load(string url)
//            {
//                HttpClient client = new HttpClient();
//                var response =await client.GetAsync(url);
//                var html = await response.Content.ReadAsStringAsync();
//                return html;
//            }
//            //var content = File.ReadAllText("seed/content.txt");
//            //string[] tags = JsonSerializer.Deserialize<string[]>(content);
//            var query = new HtmlQuery(root);
//            var results = query.Query("div#my-id.my-class-1");
//            foreach (var el in results)
//            {
//                Console.WriteLine(el.InnerHtml);
//            }

//        }
//    }
//}
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PractiCode_2_HtmlSerializer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // קבצי JSON
            string allTagsPath = "allTags.json";
            string selfClosingTagsPath = "selfClosingTags.json";

            // יצירת Singleton של HtmlHelper
            var htmlHelper = HtmlHelper.GetInstance(allTagsPath, selfClosingTagsPath);

            // יצירת Parser
            var parser = new HtmlParser(htmlHelper);

            // טען HTML מאתר
            var html = await Load("https://hebrewbooks.org/beis");
            //Console.WriteLine(html);

            // ניקוי רווחים מיותרים
            var cleanHtml = new Regex(@"\s+").Replace(html, " ");

            // בניית עץ HTML
            HtmlElement root = parser.Parse(cleanHtml);

            // יצירת HtmlQuery להפעלת שאילתות
            var queryService = new HtmlQuery(root);

            // דוגמת שאילתה: כל האלמנטים מסוג div עם class מסוים
            string selector = "#mshead";

            List<HtmlElement> results = queryService.Query(selector);

            // הדפסת התוצאות ב־Console
            Console.WriteLine($"תוצאות עבור Selector: '{selector}'");
            foreach (var elem in results)
            {
                Console.WriteLine($"Tag: {elem.Name}, Id: {elem.Id}, Classes: {string.Join(", ", elem.Classes)}, InnerHtml: {elem.InnerHtml}");
            }
        }

        // פונקציה לטעינת HTML מ-URL
        static async Task<string> Load(string url)
        {
            using var client = new HttpClient();
            var response = await client.GetAsync(url);
            var html = await response.Content.ReadAsStringAsync();
            return html;
        }
    }
}
