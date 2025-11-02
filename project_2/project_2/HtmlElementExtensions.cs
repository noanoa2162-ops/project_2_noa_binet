using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    public static class HtmlElementExtensions
    {
        // פונקציית הרחבה - מאפשרת לקרוא ישירות מהאלמנט
        // דוגמא לשימוש: element.QuerySelector("div#myid.class-name")
        public static IEnumerable<HtmlElement> QuerySelector(this HtmlElement element, string selectorString)
        {
            // המרת המחרוזת לאוביקט Selector
            var selector = Selector.Parse(selectorString);

            // שימוש ב-QueryService לביצוע החיפוש
            var queryService = new QueryService();
            var results = queryService.FindElements(element, selector);

            return results;
        }
    }
}
