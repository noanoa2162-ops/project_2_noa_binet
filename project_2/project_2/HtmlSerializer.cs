using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace project_2
{
    public class HtmlSerializer
    {
        private readonly HtmlHelper _htmlHelper;

        public HtmlSerializer()
        {
            _htmlHelper = HtmlHelper.Instance;
        }

        // פונקציה ראשית - ממירה HTML לעץ של אוביקטים
        public HtmlElement Serialize(string html)
        {
            // שלב 1: פירוק ל-tags
            var tags = SplitToTags(html);

            // שלב 2: בניית העץ
            var root = BuildTree(tags);

            return root;
        }

        // פירוק המחרוזת לתגיות באמצעות Regex
        private List<string> SplitToTags(string html)
        {
            // Regex שמוצא תגיות (מתחיל ב-< ומסתיים ב->)
            var pattern = @"<[^>]+>|[^<]+";
            var matches = Regex.Matches(html, pattern);

            var tags = new List<string>();
            foreach (Match match in matches)
            {
                var tag = match.Value.Trim();

                // ניקוי רווחים וירידות שורה מיותרים
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    tags.Add(tag);
                }
            }

            return tags;
        }

        // בניית עץ האלמנטים
        private HtmlElement BuildTree(List<string> tags)
        {
            var root = new HtmlElement { Name = "root" };
            var current = root;

            foreach (var tag in tags)
            {
                // אם זו תגית (מתחילה ב-<)
                if (tag.StartsWith("<") && tag.EndsWith(">"))
                {
                    // הסרת < ו->
                    var tagContent = tag.Substring(1, tag.Length - 2).Trim();

                    // חיתוך המילה הראשונה
                    var firstWord = tagContent.Split(' ', '/')[0];

                    // בדיקה אם זו תגית סוגרת
                    if (firstWord.StartsWith("/"))
                    {
                        // עליה לרמה הקודמת (לאבא)
                        if (current.Parent != null)
                        {
                            current = current.Parent;
                        }
                    }
                    // בדיקה אם זו תגית HTML תקינה
                    else if (_htmlHelper.AllTags.Contains(firstWord.ToLower()))
                    {
                        // יצירת אלמנט חדש
                        var newElement = new HtmlElement
                        {
                            Name = firstWord.ToLower(),
                            Parent = current
                        };

                        // פירוק attributes
                        ParseAttributes(tagContent, newElement);

                        // הוספה לילדים של האלמנט הנוכחי
                        current.Children.Add(newElement);

                        // בדיקה אם התגית self-closing
                        bool isSelfClosing = tagContent.EndsWith("/") ||
                                            _htmlHelper.VoidTags.Contains(firstWord.ToLower());

                        // אם לא self-closing, ירידה לרמה הבאה
                        if (!isSelfClosing)
                        {
                            current = newElement;
                        }
                    }
                }
                else
                {
                    // זה טקסט פנימי (InnerHtml)
                    if (current != root && !string.IsNullOrWhiteSpace(tag))
                    {
                        current.InnerHtml = tag.Trim();
                    }
                }
            }

            return root;
        }

        // פירוק attributes מתוך תוכן התגית
        private void ParseAttributes(string tagContent, HtmlElement element)
        {
            // Regex למציאת attributes בפורמט: name="value" או name='value' או name=value
            var attributePattern = @"(\w+)=[""']([^""']*)[""']|(\w+)=(\S+)";
            var matches = Regex.Matches(tagContent, attributePattern);

            foreach (Match match in matches)
            {
                string attributeName = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[3].Value;
                string attributeValue = match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value;

                // טיפול ב-id
                if (attributeName.ToLower() == "id")
                {
                    element.Id = attributeValue;
                }
                // טיפול ב-class
                else if (attributeName.ToLower() == "class")
                {
                    // פיצול לפי רווחים
                    var classes = attributeValue.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    element.Classes.AddRange(classes);
                }
                else
                {
                    // שאר ה-attributes
                    element.Attributes.Add($"{attributeName}={attributeValue}");
                }
            }
        }
    }
}
