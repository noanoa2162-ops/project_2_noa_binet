using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace project_2
{
    public class HtmlHelper
    {
        // Singleton instance
        private static HtmlHelper _instance;
        private static readonly object _lock = new object();

        public string[] AllTags { get; private set; }
        public string[] VoidTags { get; private set; }

        // Constructor פרטי - מונע יצירת מופעים נוספים
        private HtmlHelper()
        {
            // טעינת קבצי JSON
            try
            {
                string allTagsJson = File.ReadAllText("HtmlTags.json");
                AllTags = JsonSerializer.Deserialize<string[]>(allTagsJson);

                string voidTagsJson = File.ReadAllText("HtmlVoidTags.json");
                VoidTags = JsonSerializer.Deserialize<string[]>(voidTagsJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON files: {ex.Message}");
                AllTags = new string[0];
                VoidTags = new string[0];
            }
        }

        // Property לגישה למופע היחיד (Thread-Safe)
        public static HtmlHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new HtmlHelper();
                        }
                    }
                }
                return _instance;
            }
        }

    }
}
