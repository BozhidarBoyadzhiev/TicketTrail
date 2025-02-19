using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using TicketTrail.Presentation.Middleware.Models;

namespace TicketTrail.Presentation.Middleware
{
    public class BreadcrumbMiddleware
    {
        private readonly RequestDelegate next;
        private readonly string[] excludedPaths = { "/css/", "/js/", "/images/" };
        private readonly Dictionary<string, string> pathDisplayNames = new()
        {
            { "tickets", "Tickets" },
            { "projects", "Projects" },
            { "views", "Views" },
        };

        public BreadcrumbMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.Value;
            var queryString = context.Request.QueryString.Value;

            var fullUrl = $"{path}{queryString}";

            if (!string.IsNullOrEmpty(path) && !this.excludedPaths.Any(x => path.StartsWith(x)))
            {
                var breadcrumbsJson = context.Session.GetString("Breadcrumbs");
                var breadcrumbList = string.IsNullOrEmpty(breadcrumbsJson)
                    ? new List<BreadcrumbItem>()
                    : JsonConvert.DeserializeObject<List<BreadcrumbItem>>(breadcrumbsJson);

                this.UpdateBreadcrumbs(breadcrumbList!, fullUrl, queryString!);

                context.Session.SetString("Breadcrumbs", JsonConvert.SerializeObject(breadcrumbList));
            }

            await this.next(context);
        }

        private void UpdateBreadcrumbs(List<BreadcrumbItem> breadcrumbs, string currentUrl, string queryString)
        {
            var basePath = this.GetPathWithoutParams(currentUrl);
            var segments = basePath.Split('/', System.StringSplitOptions.RemoveEmptyEntries);

            var newBreadcrumbs = new List<BreadcrumbItem>();

            newBreadcrumbs.Add(new BreadcrumbItem { Url = "/", DisplayText = "Home" });

            var currentPath = string.Empty;
            for (int i = 0; i < segments.Length; i++)
            {
                currentPath += "/" + segments[i];

                string displayText;
                string url;

                if (i + 1 < segments.Length && segments[i + 1].ToLower() == "tickets")
                {
                    url = "/projects";
                    displayText = segments[i];
                }
                else
                {
                    displayText = this.pathDisplayNames.TryGetValue(segments[i].ToLower(), out var name)
                        ? name
                        : this.FormatDisplayText(segments[i]);

                    var oldBreadcrumb = breadcrumbs
                        .FirstOrDefault(b => b.Url.StartsWith(currentPath) &&
                                             (b.Url == currentPath || b.Url.StartsWith(currentPath + "?")));

                    url = (i == segments.Length - 1 && !string.IsNullOrEmpty(queryString))
                        ? currentPath + queryString
                        : (oldBreadcrumb != null && oldBreadcrumb.Url.Contains("?"))
                            ? oldBreadcrumb.Url
                            : currentPath;
                }

                newBreadcrumbs.Add(new BreadcrumbItem
                {
                    Url = url,
                    DisplayText = displayText,
                });
            }

            breadcrumbs.Clear();
            breadcrumbs.AddRange(newBreadcrumbs);
        }

        private string GetPathWithoutParams(string url)
        {
            return url.Split('?')[0].TrimEnd('/');
        }

        private string FormatDisplayText(string segment)
        {
            return segment
                .Replace("-", " ")
                .Replace(".html", string.Empty)
                .Replace(".aspx", string.Empty)
                .Replace("_", " ")
                .Split(' ')
                .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower())
                .Aggregate((a, b) => $"{a} {b}");
        }
    }
}