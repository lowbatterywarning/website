namespace Zamfara.Web.Models;

// Government Science Academy, Gusau school profile, page 3.
// Returning principals have separate tenures.
public static class AcademyProfile
{
    public const string Name = "Government Science Secondary School, Gusau";
    public const string ShortName = "GSSS Gusau";
    public const string Established = "May 1967";
    public const int TeachingStaff = 74;
    public const int OtherStaff = 21;

    public record ClassSize(string Class, int A, int B, int C, int D)
    {
        public int Total => A + B + C + D;
    }

    public static IReadOnlyList<ClassSize> Classes { get; } =
    [
        new("SS3", 61, 53, 66, 71),
        new("SS2", 76, 78, 82, 86),
        new("SS1", 60, 60, 60, 67),
        new("JSS3", 74, 82, 76, 98),
        new("JSS2", 76, 78, 82, 80),
        new("JSS1", 63, 65, 62, 52),
    ];
    public static int Students => Classes.Sum(c => c.Total);

    public record Tenure(string Name, string From, string To);
    public static IReadOnlyList<Tenure> Principals { get; } =
    [
        new("Mr. M.D.A. Olu", "15 May 1967", "3 January 1968"),
        new("Mr. U.A. Angulu", "3 January 1968", "10 January 1970"),
        new("Mal. Sharif A. Kwaja", "10 January 1970", "6 October 1972"),
        new("Mal. Musa Habib Jega", "6 October 1972", "6 February 1973"),
        new("Mr. M.A. Malik", "6 February 1973", "7 January 1976"),
        new("Mr. J.A. Montgomery", "7 January 1976", "11 December 1979"),
        new("Alh. Garba M. Sifawa", "11 December 1979", "5 August 1982"),
        new("Alh. Shehu Mani Jibrila", "5 August 1982", "14 September 1987"),
        new("Alh. Abdullahi M. Anka", "14 September 1987", "29 December 1988"),
        new("Mal. Ibrahim Mai Gandi Gado", "29 December 1988", "29 October 1991"),
        new("Mal. Altine Bala Maru", "29 October 1991", "27 January 1996"),
        new("Mal. Muhammad Bello Khalid", "27 January 1996", "14 November 1996"),
        new("Mal. Muhammad Sani Anka", "14 November 1996", "4 September 1998"),
        new("Alh. Sani Aliyu Moriki", "4 September 1998", "16 August 1999"),
        new("Mal. Muhammad Sani Anka", "16 August 1999", "15 December 2008"),
        new("Alh. Sani Aliyu Moriki", "15 December 2008", "18 November 2014"),
        new("Alh. Abdullahi Abdulmuminu", "18 November 2014", "30 October 2021"),
        new("Alh. Naziru A. Nagoggo", "30 October 2021", "22 July 2026"),
        new("Mal. Lawal Mukhtar", "22 July 2026", "Present"),
    ];
}
