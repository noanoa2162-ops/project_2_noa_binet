using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    public class QueryService
    {
        // פונקציה ראשית - מחפשת אלמנטים לפי Selector
        public HashSet<HtmlElement> FindElements(HtmlElement root, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindElementsRecursive(root, selector, results);
            return results;
        }

        // פונקציה ריקורסיבית שרצה על העץ ומוצאת התאמות
        private void FindElementsRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            // תנאי עצירה - אם אין selector
            if (selector == null)
            {
                return;
            }

            // קבלת כל הצאצאים של האלמנט הנוכחי
            var descendants = element.Descendants().ToList();

            // סינון לפי הסלקטור הנוכחי
            var matchingElements = descendants.Where(e => IsMatch(e, selector)).ToList();

            // אם זה הסלקטור האחרון (אין בן) - הוספה לתוצאות
            if (selector.Child == null)
            {
                foreach (var match in matchingElements)
                {
                    results.Add(match);
                }
            }
            else
            {
                // אם יש עוד סלקטורים (בן) - המשך ריקורסיה
                foreach (var match in matchingElements)
                {
                    FindElementsRecursive(match, selector.Child, results);
                }
            }
        }

        // בדיקה אם אלמנט עונה לקריטריונים של הסלקטור
        private bool IsMatch(HtmlElement element, Selector selector)
        {
            // בדיקת TagName
            if (!string.IsNullOrEmpty(selector.TagName))
            {
                if (element.Name != selector.TagName)
                {
                    return false;
                }
            }

            // בדיקת Id
            if (!string.IsNullOrEmpty(selector.Id))
            {
                if (element.Id != selector.Id)
                {
                    return false;
                }
            }

            // בדיקת Classes - כל ה-classes של הסלקטור חייבים להיות באלמנט
            if (selector.Classes != null && selector.Classes.Count > 0)
            {
                foreach (var className in selector.Classes)
                {
                    if (!element.Classes.Contains(className))
                    {
                        return false;
                    }
                }
            }

            // אם עבר את כל הבדיקות - יש התאמה!
            return true;
        }
    }
}
