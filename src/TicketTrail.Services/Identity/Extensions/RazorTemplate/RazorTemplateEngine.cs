using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using RazorLight;

namespace TicketTrail.Services.Identity.Extensions.RazorTemplate;

public class RazorTemplateEngine
{
    private readonly RazorLightEngine engine;
    private readonly ConcurrentDictionary<string, Task<ITemplatePage>> templateCache;

    public RazorTemplateEngine()
    {
        this.engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "Templates"))
            .UseMemoryCachingProvider()
            .Build();

        this.templateCache = new ConcurrentDictionary<string, Task<ITemplatePage>>();
    }

    public async Task<string> RenderTemplateAsync<T>(string templateName, T model)
    {
        var templatePage = await this.templateCache.GetOrAdd(templateName, async name =>
            await this.engine.CompileTemplateAsync(name));

        return await this.engine.RenderTemplateAsync(templatePage, model);
    }
}