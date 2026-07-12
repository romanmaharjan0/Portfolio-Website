using RomanPortfolio.Models;

namespace RomanPortfolio.Data;

public static class SeedData
{
    public static void Initialize(PortfolioContext db)
    {
        // Only seed once.
        if (db.Profiles.Any()) return;

        db.Profiles.Add(new Profile
        {
            FullName = "Roman Maharjan",
            Headline = ".NET & Python Developer",
            Phone = "+977-9861337549",
            Email = "roman.maharjan999@gmail.com",
            Location = "Bramhatole, Teku, Kathmandu",
            GithubUrl = "https://github.com/romanmaharjan0",
            HeroImage = "/images/hobbies/20250809_064017-ANIMATION.gif",
            Summary =
                "Motivated and results-driven developer seeking a challenging role as a programmer " +
                "specializing in .NET and Python. Possessing a strong foundation in C#, ASP.NET, and " +
                "Python programming, along with experience in database management and software " +
                "development. Demonstrated success in driving efficiency and delivering impactful " +
                "results through creative problem-solving and innovative thinking. Eager to contribute " +
                "to dynamic projects and support the growth and success of the organization."
        });

        db.Education.AddRange(
            new Education
            {
                Degree = "BSc (Hons) Computing",
                Institution = "Islington College",
                Board = "London Metropolitan University",
                Location = "Kamalmarg, Kamalpokhari, Kathmandu",
                Period = "Feb 2023 - Dec 2025",
                SortOrder = 1
            },
            new Education
            {
                Degree = "SLC",
                Institution = "Little Angels' College",
                Board = "National Examination Board (NEB)",
                Location = "Hattiban, Lalitpur",
                Period = "2020 - 2022",
                SortOrder = 2
            }
        );

        db.Experiences.AddRange(
            new Experience
            {
                Company = "Global Tech",
                Role = "Dotnet Developer",
                Period = "April 2026 - Present",
                SortOrder = 1,
                Responsibilities = new List<string>
                {
                    "Developing and maintaining full-stack web applications using C# ASP.NET Core.",
                    "Contributing to UI/UX decisions, component design, and front-end implementation.",
                    "Writing and executing test cases to ensure quality assurance across application features.",
                    "Building and debugging robust programs for the company."
                }
            },
            new Experience
            {
                Company = "Innovate Tech.",
                Role = "AI Prompt Engineer",
                Period = "June 2025 - July 2025",
                SortOrder = 2,
                Responsibilities = new List<string>
                {
                    "Creating pool of exam practice papers on mySecondTeacher and ING impact.",
                    "Using AI-assisted text classification techniques to organize large sets of questions.",
                    "Identifying linguistic issues or inconsistencies across multiple question types, ensuring quality and correctness.",
                    "Applied AI writing assistants and comparison tools to evaluate peer submissions and suggest improvements, ensuring quality content remained high before publications."
                }
            },
            new Experience
            {
                Company = "Innovate Tech.",
                Role = "User Experience / Designer",
                Period = "April 2024 - September 2024",
                SortOrder = 3,
                Responsibilities = new List<string>
                {
                    "Creating and designing cover pages for target audiences.",
                    "Conceptualizing and executing interior designs that align with the content.",
                    "Using Photoshop, InDesign, and Illustrator to make pictures that align with content, making the book more attractive and readable."
                }
            }
        );

        db.Projects.AddRange(
            new Project
            {
                Name = "Fito — Trainer Booking Web App",
                Category = "Academic",
                Description =
                    "Full-stack trainer booking web application developed as a Final Year Project (FYP) that " +
                    "enables clients to find, schedule, and manage appointments with fitness trainers. Includes " +
                    "role-based access for clients, trainers, and administrators, with features supporting " +
                    "real-world booking workflows, authentication, real-time booking logic, and persistent " +
                    "data storage.",
                Technologies = new List<string>
                {
                    "C# (.NET) — REST API, business logic, authentication",
                    "JavaScript / React — interactive booking UI",
                    "Relational database (users, trainers, bookings)",
                    "HTTP APIs for frontend-backend communication"
                },
                Skills = new List<string>
                {
                    "Full-stack web development",
                    "Backend engineering with C# and .NET",
                    "REST API design",
                    "JavaScript UI development",
                    "Database design",
                    "Authentication & security"
                },
                GithubUrl = "https://github.com/romanmaharjan0/Fito",
                SortOrder = 1
            },
            new Project
            {
                Name = "BudgetBound — Expense Tracker Desktop App",
                Category = "Academic",
                Description =
                    "Desktop application built to help users efficiently track personal finances by recording " +
                    "daily expenses, managing monthly budgets, and monitoring debts. Demonstrates practical " +
                    "skills in software design, user interface development, and data management using C# and " +
                    "the .NET framework.",
                Technologies = new List<string>
                {
                    "C#",
                    ".NET (Windows desktop application)",
                    "Local storage (files / SQLite)",
                    "Windows Forms / WPF"
                },
                Skills = new List<string>
                {
                    "Object-oriented programming",
                    ".NET desktop development",
                    "Data handling & persistence",
                    "Business logic (budget calculations, expense categorization, debt tracking)",
                    "UX with clear workflows and validations"
                },
                GithubUrl = "https://github.com/romanmaharjan0/BudgetBound",
                SortOrder = 2
            },
            new Project
            {
                Name = "IT Salary Data Analysis",
                Category = "Non-Academic",
                Description =
                    "Comprehensive data analysis project focused on exploring and visualizing how various " +
                    "factors influence salaries within the IT industry using real-world salary data. " +
                    "Demonstrates strong analytical skills, data handling expertise, and the ability to " +
                    "derive insights that inform decision-making.",
                Technologies = new List<string>
                {
                    "Python — core data handling and analysis",
                    "Pandas — data manipulation, cleaning, summaries",
                    "Matplotlib — visualizations of salary distributions and trends"
                },
                Skills = new List<string>
                {
                    "Data cleaning and preprocessing",
                    "Statistical analysis (means, medians, correlations)",
                    "Data visualization",
                    "Exploratory data analysis",
                    "Critical interpretation of data trends"
                },
                GithubUrl = "https://github.com/romanmaharjan0/IT-salary-data-analysis",
                SortOrder = 3
            }
        );

        db.SkillCategories.AddRange(
            new SkillCategory
            {
                Name = "Programming Languages",
                IsSoftSkill = false,
                SortOrder = 1,
                Items = new List<string> { "Python", ".NET", "C#" }
            },
            new SkillCategory
            {
                Name = "Frameworks & Libraries",
                IsSoftSkill = false,
                SortOrder = 2,
                Items = new List<string>
                {
                    "ASP.NET Core", "Pandas", "NumPy", "Matplotlib",
                    "React", "Node.js", "Servlet & JSP"
                }
            },
            new SkillCategory
            {
                Name = "Tools & Software",
                IsSoftSkill = false,
                SortOrder = 3,
                Items = new List<string>
                {
                    "Visual Studio", "VS Code", "Jupyter Notebook", "Eclipse",
                    "Adobe Illustrator", "Adobe Photoshop", "Adobe InDesign"
                }
            },
            new SkillCategory
            {
                Name = "Operating Systems",
                IsSoftSkill = false,
                SortOrder = 4,
                Items = new List<string> { "Windows", "macOS", "Linux" }
            },
            new SkillCategory
            {
                Name = "Soft Skills",
                IsSoftSkill = true,
                SortOrder = 5,
                Items = new List<string>
                {
                    "Problem Solving", "Communication", "Teamwork", "Time Management",
                    "Critical Thinking", "Presentation", "Leadership",
                    "Public Speaking", "Attention to Detail"
                }
            }
        );

        db.Certifications.AddRange(
            new Certification { Name = "Machine Learning for Natural Language Processing", Issuer = "AWS Academy", SortOrder = 1 },
            new Certification { Name = "Cloud Foundations", Issuer = "AWS Academy", SortOrder = 2 },
            new Certification { Name = "MERN Stack", Issuer = "Leapfrog", SortOrder = 3 },
            new Certification { Name = "QA Certification", Issuer = "Leapfrog", SortOrder = 4 }
        );

        db.References.Add(new Reference
        {
            Name = "Amrita Shrestha",
            Position = "Supervisor",
            Company = "Innovate Tech",
            Email = "amritashrestha1999@gmail.com"
        });

        db.Hobbies.AddRange(
            new Hobby
            {
                Name = "Football",
                Icon = "⚽",
                Accent = "#16a34a",
                SortOrder = 1,
                Description =
                    "Football keeps me sharp on and off the pitch. Whether it's an 11-a-side match or " +
                    "futsal with friends, the game has taught me teamwork, quick decision-making, and " +
                    "staying calm under pressure — the same mindset I bring to shipping software.",
                Images = new List<string>
                {
                    "/images/hobbies/FB_IMG_1766667737377.jpg",
                    "/images/hobbies/FB_IMG_1720430888215.jpg"
                }
            },
            new Hobby
            {
                Name = "Basketball",
                Icon = "🏀",
                Accent = "#ea580c",
                SortOrder = 2,
                Description =
                    "Basketball is my go-to for fast-paced fun. Driving to the hoop and reading the play " +
                    "on the fly keeps me competitive, agile, and always working better as part of a team.",
                Images = new List<string>
                {
                    "/images/hobbies/FB_IMG_1688827108221.jpg"
                }
            },
            new Hobby
            {
                Name = "Traveling",
                Icon = "🏔️",
                Accent = "#0ea5e9",
                SortOrder = 3,
                Description =
                    "From Himalayan trekking trails to hilltop viewpoints, exploring Nepal's mountains " +
                    "fuels my curiosity and creativity. Every trip is a chance to unplug, meet new people, " +
                    "and come back with fresh perspective.",
                Images = new List<string>
                {
                    "/images/hobbies/20250809_064017-ANIMATION.gif",
                    "/images/hobbies/Screenshot_20231112-163005_Instagram.jpg",
                    "/images/hobbies/20250619_090346.jpg"
                }
            }
        );

        db.SaveChanges();
    }
}
