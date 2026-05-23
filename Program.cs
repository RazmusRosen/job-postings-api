using Microsoft.EntityFrameworkCore;
using MyFirstApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapGet("/jobs", async (AppDbContext db) =>
    Results.Ok(await db.Jobs.ToListAsync()));

app.MapPost("/jobs", async (JobDto jobDto, AppDbContext db) =>
{
    var newJob = new Job
    {
        Title = jobDto.Title ?? string.Empty,
        Company = jobDto.Company ?? string.Empty,
        Salary = jobDto.Salary ?? string.Empty
    };
    db.Jobs.Add(newJob);
    await db.SaveChangesAsync();
    return Results.Created($"/jobs/{newJob.Id}", newJob);
});

app.MapDelete("/jobs/{id}", async (int id, AppDbContext db) =>
{
    var job = await db.Jobs.FindAsync(id);
    if (job is null)
    {
        return Results.NotFound();
    }

    db.Jobs.Remove(job);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapPut("/jobs/{id}", async (int id, JobDto updatedJobDto, AppDbContext db) =>
{
    var job = await db.Jobs.FindAsync(id);
    if (job is null)
    {
        return Results.NotFound();
    }
    if(!string.IsNullOrEmpty(updatedJobDto.Title)) {
        job.Title = updatedJobDto.Title;
    }
    if(!string.IsNullOrEmpty(updatedJobDto.Company)) {
        job.Company = updatedJobDto.Company;
    }
    if(!string.IsNullOrEmpty(updatedJobDto.Salary)) {
        job.Salary = updatedJobDto.Salary;
    }

    await db.SaveChangesAsync();
    return Results.Ok(job);
});

app.Run();

namespace MyFirstApi
{

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Job> Jobs => Set<Job>();
}

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Salary { get; set; } = string.Empty;
}

public record JobDto(string? Title, string? Company, string? Salary);
}