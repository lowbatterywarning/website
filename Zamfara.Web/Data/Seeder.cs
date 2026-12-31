using Zamfara.Web.Models;

namespace Zamfara.Web.Data;

/// <summary>
/// Idempotent seed: runs at startup and only inserts when the Schools table
/// is empty. GSSS Gusau carries the site's real content; demo-one/demo-two
/// are placeholder tenants so the multi-tenant plumbing can be exercised end
/// to end (their content will be replaced by the onboarding import later).
/// Existing installations also receive GSSS contact and template content updates.
/// </summary>
public static class Seeder
{
    private const string MainPhone = "+234 905 421 7903";
    private const string MainAddress = "P.M.B 1017,\nGada Biyu (along Sokoto Road),\nGusau, Zamfara State";
    private const string MainEmail = "zamfara.org@gmail.com";

    public static void Seed(ZamfaraDbContext db)
    {
        if (db.Schools.Any())
        {
            var existing = db.Schools.SingleOrDefault(s => s.Slug == School.MainSlug);
            if (existing != null)
            {
                existing.Name = AcademyProfile.Name;
                existing.ShortName = AcademyProfile.ShortName;
                existing.Established = AcademyProfile.Established;
                if (existing.CampusPhoto == "images/campus.jpg")
                    existing.CampusPhoto = "images/renovated-campus.jpg";
                existing.Phone = MainPhone;
                existing.Email = MainEmail;
                existing.Address = MainAddress;
                var id = existing.Id;
                Upgrade(db, db.NewsPosts.Where(n => n.SchoolId == id), DemoNews(id), GusauContent.News(id));
                Upgrade(db, db.CalendarEvents.Where(e => e.SchoolId == id), DemoEvents(id), GusauContent.Events(id));
                Upgrade(db, db.FaqItems.Where(f => f.SchoolId == id), DemoFaqs(id), GusauContent.Faqs(id));
                db.SaveChanges();
            }
            return;
        }

        // Both SaveChanges calls form one unit. A failed content insert must
        // not leave schools behind and cause the next startup to skip seeding.
        using var transaction = db.Database.BeginTransaction();

        var gsss = new School
        {
            Slug = School.MainSlug,
            Name = AcademyProfile.Name,
            ShortName = AcademyProfile.ShortName,
            Tagline = "Where curious minds grow, character takes root, and every student is known, challenged, and supported.",
            Established = AcademyProfile.Established,
            Location = "Gusau, Zamfara State, Nigeria",
            Lga = "Gusau",
            Address = MainAddress,
            Phone = MainPhone,
            Email = MainEmail,
            PrimaryColor = "#1B2A4A",
            AccentColor = "#C9A84C",
            LogoEmoji = "🎓",
            CampusPhoto = "images/renovated-campus.jpg",
            SortOrder = 1
        };

        var demoOne = new School
        {
            Slug = "demo-one",
            Name = "Demo Science Secondary School",
            ShortName = "Demo One",
            Tagline = "A placeholder school site showing how every zamfara.org subdomain gets its own content and theme.",
            Established = "1975",
            Location = "Bungudu, Zamfara State, Nigeria",
            Lga = "Bungudu",
            Address = "Bungudu, Zamfara State, Nigeria",
            Phone = "(555) 123-4567",
            Email = "info@school.edu",
            PrimaryColor = "#1F4A3A",
            AccentColor = "#7FB069",
            LogoEmoji = "🏫",
            CampusPhoto = "images/campus.jpg",
            SortOrder = 2
        };

        var demoTwo = new School
        {
            Slug = "demo-two",
            Name = "Demo Comprehensive Secondary School",
            ShortName = "Demo Two",
            Tagline = "A second placeholder school site — same template, different theme colors.",
            Established = "1984",
            Location = "Talata Mafara, Zamfara State, Nigeria",
            Lga = "Talata Mafara",
            Address = "Talata Mafara, Zamfara State, Nigeria",
            Phone = "(555) 123-4567",
            Email = "info@school.edu",
            PrimaryColor = "#3B2634",
            AccentColor = "#D8A455",
            LogoEmoji = "📘",
            CampusPhoto = "images/campus.jpg",
            SortOrder = 3
        };

        db.Schools.AddRange(gsss, demoOne, demoTwo);
        db.SaveChanges();

        foreach (var school in new[] { gsss, demoOne, demoTwo })
        {
            var main = school.Slug == School.MainSlug;
            db.NewsPosts.AddRange(main ? GusauContent.News(school.Id) : DemoNews(school.Id));
            db.CalendarEvents.AddRange(main ? GusauContent.Events(school.Id) : DemoEvents(school.Id));
            db.FaqItems.AddRange(main ? GusauContent.Faqs(school.Id) : DemoFaqs(school.Id));

            db.GalleryItems.AddRange(
                new GalleryItem { SchoolId = school.Id, Title = "School entrance sign", Caption = "The main entrance welcomes students and visitors.", ImagePath = "images/campus.jpg", SortOrder = 1 },
                new GalleryItem { SchoolId = school.Id, Title = "Renovated school campus", Caption = "Classrooms and grounds after the rehabilitation project.", ImagePath = "images/renovated-campus.jpg", SortOrder = 2 });
        }

        db.SaveChanges();
        transaction.Commit();
    }

    // Only replace unchanged template rows. Keep keys, edits and any additional records.
    private static void Upgrade<T>(ZamfaraDbContext db, IEnumerable<T> rows, T[] originals, T[] replacements)
        where T : class
    {
        foreach (var row in rows)
        {
            var values = db.Entry(row).CurrentValues;
            var fields = values.Properties.Where(p => p.Name != "Id").ToArray();
            for (int i = 0; i < originals.Length; i++)
            {
                var original = db.Entry(originals[i]).CurrentValues;
                if (!fields.All(p => Equals(values[p], original[p]))) continue;

                var replacement = db.Entry(replacements[i]).CurrentValues;
                foreach (var field in fields) values[field] = replacement[field];
                break;
            }
        }
    }

    // These demo fixtures also identify the original GSSS placeholders on existing volumes.
    private static NewsPost[] DemoNews(int schoolId) =>
    [
        new NewsPost { SchoolId = schoolId, Title = "New STEM Wing Grand Opening", Body = "Our state-of-the-art science and technology wing opens this fall, featuring wet labs, a makerspace, and a rooftop greenhouse.", DateText = "July 28, 2026", ImageLabel = "Science lab", SortOrder = 1 },
        new NewsPost { SchoolId = schoolId, Title = "Debate Team Wins State Championship", Body = "Congratulations to our varsity debate squad for bringing home the state title for the third consecutive year.", DateText = "July 15, 2026", ImageLabel = "Championship trophy", SortOrder = 2 },
        new NewsPost { SchoolId = schoolId, Title = "Fall Open House — November 15", Body = "Prospective families are invited to tour campus, meet teachers, and experience the school firsthand. Registration is now open.", DateText = "June 30, 2026", ImageLabel = "Open house event", SortOrder = 3 }
    ];

    private static CalendarEvent[] DemoEvents(int schoolId) =>
    [
        new CalendarEvent { SchoolId = schoolId, DateText = "Aug 15, 2026", Title = "First Day of School", Category = "Academic", Details = "All grades; early dismissal K-5 at 12:00 PM", DayText = "15", MonthText = "Aug", IsFeatured = true, FeaturedText = "All grades return. Early dismissal at 12:00 PM for K-5. Welcome coffee for new families at 8:15 AM in the Commons.", SortOrder = 1 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Sep 4, 2026", Title = "Labor Day", Category = "Holiday", Details = "Campus closed", DayText = "04", MonthText = "Sep", SortOrder = 2 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Sep 22, 2026", Title = "Back to School Night", Category = "Event", Details = "6:00 PM – 8:00 PM, all divisions", DayText = "22", MonthText = "Sep", IsFeatured = true, FeaturedText = "Parents and guardians meet teachers and learn about this year's curriculum. 6:00 PM – 8:00 PM. Childcare provided.", SortOrder = 3 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Oct 9, 2026", Title = "Fall Festival", Category = "Event", Details = "11:00 AM – 3:00 PM, main field", DayText = "09", MonthText = "Oct", IsFeatured = true, FeaturedText = "Family-friendly activities, food trucks, games, and alumni soccer match. 11:00 AM – 4:00 PM on the main field.", SortOrder = 4 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Oct 20, 2026", Title = "Parent-Teacher Conferences", Category = "Academic", Details = "No classes; scheduled appointments", DayText = "20", MonthText = "Oct", SortOrder = 5 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Nov 15, 2026", Title = "Fall Open House", Category = "Event", Details = "10:00 AM – 1:00 PM, prospective families", DayText = "15", MonthText = "Nov", IsFeatured = true, FeaturedText = "Prospective families tour campus, visit classes, and meet faculty and students. 10:00 AM – 1:00 PM. Registration required.", SortOrder = 6 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Nov 22–26, 2026", Title = "Thanksgiving Break", Category = "Holiday", Details = "No school; classes resume Nov 29", DayText = "22", MonthText = "Nov", SortOrder = 7 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Dec 15–17, 2026", Title = "Upper School Fall Exams", Category = "Exams", Details = "Half-day schedule, Grades 9-12", DayText = "15", MonthText = "Dec", SortOrder = 8 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Dec 20, 2026 – Jan 2, 2027", Title = "Winter Break", Category = "Holiday", Details = "No school; classes resume Jan 3", DayText = "20", MonthText = "Dec", SortOrder = 9 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Jan 16, 2027", Title = "Martin Luther King Jr. Day", Category = "Holiday", Details = "Campus closed", DayText = "16", MonthText = "Jan", SortOrder = 10 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Mar 13–17, 2027", Title = "Spring Break", Category = "Holiday", Details = "No school", DayText = "13", MonthText = "Mar", SortOrder = 11 },
        new CalendarEvent { SchoolId = schoolId, DateText = "May 22–24, 2027", Title = "Upper School Spring Exams", Category = "Exams", Details = "Grades 9-12", DayText = "22", MonthText = "May", SortOrder = 12 },
        new CalendarEvent { SchoolId = schoolId, DateText = "May 26, 2027", Title = "Senior Graduation", Category = "Event", Details = "4:00 PM ceremony, main auditorium", DayText = "26", MonthText = "May", SortOrder = 13 },
        new CalendarEvent { SchoolId = schoolId, DateText = "Jun 1, 2027", Title = "Last Day of School", Category = "Academic", Details = "Half-day; K-8 closing ceremony 10:00 AM", DayText = "01", MonthText = "Jun", SortOrder = 14 }
    ];

    private static FaqItem[] DemoFaqs(int schoolId) =>
    [
        new FaqItem { SchoolId = schoolId, Question = "What are the age cutoffs for each grade?", Answer = "For Kindergarten, children must turn 5 by September 1 of the entry year. For all other grades, age-appropriate placement is determined during the admissions assessment.", SortOrder = 1 },
        new FaqItem { SchoolId = schoolId, Question = "Does the school offer transportation?", Answer = "We offer bus service from several surrounding communities. Routes and fees vary by location. Carpool matching is also available for interested families.", SortOrder = 2 },
        new FaqItem { SchoolId = schoolId, Question = "Is before- and after-school care available?", Answer = "Yes. Our Extended Day Program runs from 7:00 AM to 6:00 PM for Lower School students, with supervised homework time, activities, and outdoor play. Middle School students have a supervised study hall until 5:30 PM.", SortOrder = 3 },
        new FaqItem { SchoolId = schoolId, Question = "What is the student-teacher ratio?", Answer = "Our average student-teacher ratio is 12:1, with maximum class sizes of 18 in Lower School and 20 in Middle and Upper School.", SortOrder = 4 },
        new FaqItem { SchoolId = schoolId, Question = "Does the school accept mid-year transfers?", Answer = "We consider mid-year transfers on a case-by-case basis, depending on space availability and the student's academic readiness. Please contact admissions directly to discuss your situation.", SortOrder = 5 }
    ];
}
