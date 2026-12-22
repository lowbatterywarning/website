using System.Globalization;
using Zamfara.Web.Models;

namespace Zamfara.Web.Data;

// Keep the order aligned with the original demo slots used by Seeder.Upgrade.
internal static class GusauContent
{
    public static NewsPost[] News(int id) =>
    [
        new()
        {
            SchoolId = id, SortOrder = 1, DateText = "18 November 2026",
            Title = "Commissioning of the New Science and Technology Block",
            Body = "During the First Term of the 2026/2027 session, students marked the commissioning of the new block with practical demonstrations in the Physics, Chemistry and Biology laboratories. Visitors also toured the ICT workshop and the school garden."
        },
        new()
        {
            SchoolId = id, SortOrder = 2, DateText = "9 November 2026",
            Title = "Debating Society Wins Zamfara State Inter-Schools Debate Competition",
            Body = "The Senior Secondary debating team took first place in Gusau. In the final round, the students argued that every secondary school should have a farm for practical lessons in Agricultural Science."
        },
        new()
        {
            SchoolId = id, SortOrder = 3, DateText = "26 October 2026",
            Title = "Open Day for Prospective Parents and Guardians",
            Body = "Parents and guardians visited the classrooms and met subject teachers on Open Day. The Principal answered questions about admission into JSS 1 and SS 1 and the choice of science subjects."
        }
    ];

    public static CalendarEvent[] Events(int id)
    {
        CalendarEvent Entry(int order, DateOnly date, string title, string category, string details) => new()
        {
            SchoolId = id, SortOrder = order, Title = title, Category = category, Details = details,
            DateText = date.ToString("d MMMM yyyy", CultureInfo.InvariantCulture),
            DayText = date.ToString("dd", CultureInfo.InvariantCulture),
            MonthText = date.ToString("MMM", CultureInfo.InvariantCulture),
            IsFeatured = true
        };

        return
        [
            Entry(1, new(2026, 9, 14), "First Term resumption", "Academic", "Students report to their form teachers at 8:00 a.m."),
            Entry(2, new(2026, 10, 24), "Open Day", "Event", "Parents and guardians meet teachers at 10:00 a.m."),
            Entry(3, new(2026, 10, 29), "Mid-term break", "Holiday", "Classes resume on 2 November 2026."),
            Entry(4, new(2026, 11, 18), "Science and Technology Block commissioning", "Event", "Laboratory demonstrations begin at 10:00 a.m."),
            Entry(5, new(2026, 12, 7), "First Term examinations", "Exams", "Written examinations begin at 9:00 a.m."),
            Entry(6, new(2027, 1, 11), "Second Term resumption", "Academic", "Classes begin at 8:00 a.m."),
            Entry(7, new(2027, 1, 30), "PTA meeting", "Event", "Parents and teachers meet in the school hall at 10:00 a.m."),
            Entry(8, new(2027, 2, 4), "Inter-house sports", "Event", "Track and field events begin at 8:30 a.m."),
            Entry(9, new(2027, 2, 18), "Mid-term break", "Holiday", "Classes resume on 22 February 2027."),
            Entry(10, new(2027, 3, 22), "Second Term examinations", "Exams", "Practical examinations begin at 9:00 a.m."),
            Entry(11, new(2027, 4, 19), "Third Term resumption", "Academic", "Students return for lessons at 8:00 a.m."),
            Entry(12, new(2027, 6, 3), "Mid-term break", "Holiday", "Classes resume on 7 June 2027."),
            Entry(13, new(2027, 7, 12), "Third Term examinations", "Exams", "End-of-session examinations begin at 9:00 a.m."),
            Entry(14, new(2027, 7, 23), "Speech and Prize-Giving Day", "Event", "Presentation of prizes in the school hall at 10:00 a.m.")
        ];
    }

    public static FaqItem[] Faqs(int id) =>
    [
        new() { SchoolId = id, SortOrder = 1, Question = "How do I enquire about admission into JSS 1 or SS 1?",
            Answer = "Contact the school office with your child’s current class and intended year of entry. Ask about available places, entry requirements and closing dates." },
        new() { SchoolId = id, SortOrder = 2, Question = "Which documents should I bring when applying?",
            Answer = "Ask the admissions office for the current checklist before your visit. Confirm whether you need original school reports, copies of certificates or passport photographs." },
        new() { SchoolId = id, SortOrder = 3, Question = "How do I choose my Senior Secondary subjects?",
            Answer = "Discuss your interests and further study plans with a subject teacher. Ask which combinations of Mathematics, Physics, Chemistry and Biology are available for your class." },
        new() { SchoolId = id, SortOrder = 4, Question = "How can I prepare for WAEC and NECO examinations?",
            Answer = "Check the current syllabus for each subject, practise past questions and ask your teachers for help with practical work. Confirm registration details and examination dates with the examinations officer." },
        new() { SchoolId = id, SortOrder = 5, Question = "Where can parents and guardians confirm term dates?",
            Answer = "Contact the school office for the latest circular before making travel arrangements for resumption, mid-term breaks or the end of term." }
    ];
}
