using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace project_2
{
    public class HtmlService
    {
        // פונקציה אסינכרונית שטוענת HTML מכתובת אינטרנט
        public async Task<string> Load(string url)
        {
            try
            {
                HttpClient client = new HttpClient();
                var response = await client.GetAsync(url);

                // בדיקה שהבקשה הצליחה
                response.EnsureSuccessStatusCode();

                var html = await response.Content.ReadAsStringAsync();
                return html;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading URL: {ex.Message}");
                return null;
            }
        }
    }
}
