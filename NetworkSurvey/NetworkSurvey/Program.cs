using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders; // Required for PhysicalFileProvider
using NetworkSurvey.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure DbContext for PostgreSQL
builder.Services.AddDbContext<NetworkSurveyContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// --- PERFECT IMAGE ROUTING FOR WWWROOT/IMAGES WITH PREFIX ---

// 1. Grab the path to wwwroot/Images dynamically using the environment web root property
string physicalImagesPath = Path.Combine(app.Environment.WebRootPath, "Images");

// Guard check: Create the folder automatically if it doesn't exist yet on a fresh server publish
if (!Directory.Exists(physicalImagesPath))
{
    Directory.CreateDirectory(physicalImagesPath);
}

// 2. Route web requests containing '/NetworkSurvey/Images' straight to that directory
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(physicalImagesPath),
    RequestPath = "/NetworkSurvey/Images" // Matches your proxy address perfectly
});

// Also enable standard UseStaticFiles so default root files (like index.html) work if needed
app.UseStaticFiles();

// -------------------------------------------------------------

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();