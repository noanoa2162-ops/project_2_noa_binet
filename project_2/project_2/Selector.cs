using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_2
{
    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public Selector()
        {
            Classes = new List<string>();
        }

        // פונקציה סטטית שממירה מחרוזת שאילתה לאוביקט Selector
        public static Selector Parse(string query)
        {
            // פיצול לפי רווחים (כל חלק = רמה בהיררכיה)
            var parts = query.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                var newSelector = new Selector();

                // פיצול החלק הנוכחי לפי # ו-.
                ParseSelectorPart(part, newSelector);

                // בניית ההיררכיה
                if (root == null)
                {
                    root = newSelector;
                    current = newSelector;
                }
                else
                {
                    current.Child = newSelector;
                    newSelector.Parent = current;
                    current = newSelector;
                }
            }

            return root;
        }

        // פירוק חלק בודד של selector (למשל: "div#myid.class1.class2")
        private static void ParseSelectorPart(string part, Selector selector)
        {
            var htmlHelper = HtmlHelper.Instance;

            // פיצול לפי # ו-.
            var tokens = new List<string>();
            var currentToken = "";
            var currentType = ' '; // 't' = tag, '#' = id, '.' = class

            for (int i = 0; i < part.Length; i++)
            {
                char c = part[i];

                if (c == '#' || c == '.')
                {
                    // שמירת הטוקן הקודם
                    if (!string.IsNullOrEmpty(currentToken))
                    {
                        tokens.Add(currentType + currentToken);
                    }

                    currentType = c;
                    currentToken = "";
                }
                else
                {
                    if (currentType == ' ')
                    {
                        currentType = 't'; // tag
                    }
                    currentToken += c;
                }
            }

            // שמירת הטוקן האחרון
            if (!string.IsNullOrEmpty(currentToken))
            {
                tokens.Add(currentType + currentToken);
            }

            // עיבוד הטוקנים
            foreach (var token in tokens)
            {
                if (token.StartsWith("#"))
                {
                    // זה id
                    selector.Id = token.Substring(1);
                }
                else if (token.StartsWith("."))
                {
                    // זה class
                    selector.Classes.Add(token.Substring(1));
                }
                else if (token.StartsWith("t"))
                {
                    // זה tag name
                    var tagName = token.Substring(1).ToLower();

                    // בדיקה שזה tag תקין
                    if (htmlHelper.AllTags.Contains(tagName))
                    {
                        selector.TagName = tagName;
                    }
                }
            }
        }
    }
}
