using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Zamfara.Web.Data;
using Zamfara.Web.Infrastructure;

namespace Zamfara.RegressionTests;

internal static class Program
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static async Task Main()
    {
        try { await Run(); }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            Environment.ExitCode = 1;
        }
    }

    private static async Task Run()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "zamfara-path-tests"));
        var bare = DatabasePath.Resolve("school.db", root);
        Check(bare == Path.Combine(root, "school.db"), "Bare database filename did not resolve under content root.");
        Check(!string.IsNullOrEmpty(Path.GetDirectoryName(bare)), "Database directory is empty.");
        Check(DatabasePath.Resolve(null, root) == Path.Combine(root, "App_Data", "zamfara.db"), "Default database path changed.");
        Check(DatabasePath.Resolve(bare, root) == bare, "Absolute database filename changed.");
        var special = DatabasePath.Resolve("school;test.db", root);
        var connectionString = new SqliteConnectionStringBuilder { DataSource = special }.ToString();
        Check(new SqliteConnectionStringBuilder(connectionString).DataSource == special, "Database filename broke connection-string parsing.");

        // Force failure after the schools have been saved but before content
        // is saved. The database must be empty afterward and safe to retry.
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var interceptor = new FailSecondSave();
        var options = new DbContextOptionsBuilder<ZamfaraDbContext>()
            .UseSqlite(connection).AddInterceptors(interceptor).Options;
        using var db = new ZamfaraDbContext(options);
        db.Database.EnsureCreated();
        var failed = false;
        try { Seeder.Seed(db); }
        catch (InvalidOperationException ex) when (ex.Message == "Injected content save failure") { failed = true; }
        Check(failed, "Seed failure was not injected.");
        db.ChangeTracker.Clear();
        Check(!db.Schools.Any() && !db.NewsPosts.Any(), "Failed seed left partial data behind.");
        Seeder.Seed(db);
        Check(db.Schools.Count() == 3 && db.NewsPosts.Count() == 9 &&
            db.CalendarEvents.Count() == 42 && db.GalleryItems.Count() == 6 && db.FaqItems.Count() == 15,
            "Retry did not seed complete content.");
        var gsss = db.Schools.Single(s => s.Slug == "gsss");
        Check(gsss.Name == "Government Science Secondary School, Gusau" && gsss.ShortName == "GSSS Gusau" &&
            gsss.Established == "May 1967", "Fresh GSSS identity missing.");
        gsss.Name = "Government Science Academy, Gusau";
        gsss.ShortName = "GSA Gusau";
        gsss.Established = "1969";
        var demoId = db.Schools.Single(s => s.Slug == "demo-one").Id;
        var first = db.NewsPosts.Single(n => n.SchoolId == gsss.Id && n.SortOrder == 1);
        Check(first.Title.StartsWith("Commissioning") &&
            db.CalendarEvents.Where(e => e.SchoolId == gsss.Id).AsEnumerable().All(e => e.StartDate().HasValue) &&
            db.FaqItems.Any(f => f.SchoolId == gsss.Id && f.Question.Contains("JSS 1")),
            "Fresh GSSS content was not localised.");

        // Recreate two old template rows and edit just the body of the second.
        var old = db.NewsPosts.AsNoTracking().Where(n => n.SchoolId == demoId).OrderBy(n => n.SortOrder).ToList();
        var second = db.NewsPosts.Single(n => n.SchoolId == gsss.Id && n.SortOrder == 2);
        for (var i = 0; i < 2; i++)
        {
            var row = i == 0 ? first : second;
            old[i].Id = row.Id;
            old[i].SchoolId = gsss.Id;
            db.Entry(row).CurrentValues.SetValues(old[i]);
        }
        second.Body = "Edited by the school";
        gsss.Phone = "(555) 123-4567";
        gsss.Email = "info@school.edu";
        db.SaveChanges();
        db.ChangeTracker.Clear();
        Seeder.Seed(db);
        db.ChangeTracker.Clear();
        gsss = db.Schools.Single(s => s.Slug == "gsss");
        Check(gsss.Name == "Government Science Secondary School, Gusau" && gsss.ShortName == "GSSS Gusau" &&
            gsss.Established == "May 1967", "Existing school was not renamed.");
        Check(gsss.Phone == "+234 905 421 7903" && gsss.Email == "zamfara.org@gmail.com",
            "Existing GSSS contacts were not updated.");
        Seeder.Seed(db);
        db.ChangeTracker.Clear();
        Check(db.NewsPosts.Single(n => n.Id == first.Id).Title.StartsWith("Commissioning") &&
            db.NewsPosts.Single(n => n.Id == second.Id).Body == "Edited by the school" &&
            db.NewsPosts.Any(n => n.SchoolId == demoId && n.Title == "New STEM Wing Grand Opening"),
            "Upgrade failed to distinguish original content, school edits and demo data.");
        Check(db.Schools.Count() == 3 && db.NewsPosts.Count() == 9, "Repeated seed duplicated data.");

        foreach (var (address, trusted) in new[]
        {
            ("127.0.0.1", true), ("::1", true), ("172.18.0.2", true),
            ("203.0.113.9", false), ("10.0.0.2", false)
        })
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse(address);
            context.Request.Scheme = "http";
            context.Request.Headers["X-Forwarded-Proto"] = "https";
            context.Request.Headers["X-Forwarded-For"] = "192.0.2.1";
            var middleware = new ForwardedHeadersMiddleware(_ => Task.CompletedTask,
                NullLoggerFactory.Instance, Options.Create(ProxyHeaders.CreateOptions()));
            await middleware.Invoke(context);
            Check(context.Request.Scheme == (trusted ? "https" : "http"), $"Incorrect proxy trust for {address}.");
            Check(context.Connection.RemoteIpAddress.Equals(IPAddress.Parse(address)), "Client IP header was incorrectly trusted.");
        }
        Console.WriteLine("Database-path, seed rollback/retry, and trusted/untrusted proxy checks passed.");
    }

    private sealed class FailSecondSave : SaveChangesInterceptor
    {
        private int _saves;
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (++_saves == 2) throw new InvalidOperationException("Injected content save failure");
            return result;
        }
    }
}
