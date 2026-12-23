using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Data;

// Sample data, inserted once when EnsureCreated builds the database.
// Dates are counted from the day of the first run, so upcoming
// sessions are in the future. Delete skillswap.db to start again.
public static class SeedData
{
    private static readonly DateTime Today = DateTime.Today;

    // A day relative to today, at a given hour and minute
    private static DateTime Day(int days, int hour, int minute = 0) =>
        Today.AddDays(days).AddHours(hour).AddMinutes(minute);

    public static void Apply(ModelBuilder modelBuilder)
    {
        SeedUsers(modelBuilder);
        SeedSkills(modelBuilder);
        SeedUserSkills(modelBuilder);
        SeedRequests(modelBuilder);
        SeedSessions(modelBuilder);
        SeedRatings(modelBuilder);
        SeedMessages(modelBuilder);
        SeedReports(modelBuilder);
    }

    // The hashes were made with PasswordHasher.Hash.
    // The administrator uses Admin@123, every member uses Member@123.
    private static void SeedUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1, FullName = "SkillSwap Admin", Email = "admin@example.com",
                PasswordHash = "600000.OCPAj2eInyMA/b++Ex//SA==.MKYLAyq6B5NVrJ3H4VE67BlbOIF//dqPLJs1qDuknRg=",
                City = "Alexandria", AvatarColor = "red", Headline = "Site administrator", Languages = "Arabic, English",
                Bio = "I look after the community and answer reports.",
                Role = UserRole.Admin, Status = UserStatus.Active, CreatedAt = new DateTime(2025, 1, 10)
            },
            new User
            {
                Id = 2, FullName = "Omar Khaled", Email = "omar.k@example.com",
                PasswordHash = "600000.cwlapQNS6dI6p8KtZQ+uZA==.KkdAW6nB5evyZKAtFWTaIMyBF+SjhBGmaKhwRnVsZ5A=",
                City = "Cairo", AvatarColor = "blue", Headline = "Computer science student", Languages = "Arabic, English, Spanish",
                Bio = "I edit short videos for student clubs and I speak Spanish. I want to design better thumbnails and finally play the guitar.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 9, 2)
            },
            new User
            {
                Id = 3, FullName = "Sara Ali", Email = "sara.ali@example.com",
                PasswordHash = "600000.lawtJQtIp5TZpoUNQ3f2hg==.yXICcxWFTupXSCcj1vUsnxCbjD5JGW9iZJxA2SYFBkE=",
                City = "Cairo", AvatarColor = "purple", Headline = "Graphic designer", Languages = "Arabic, English",
                Bio = "I design social media content for small businesses. I love teaching and I am learning Spanish so I can travel through South America.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2025, 3, 14)
            },
            new User
            {
                Id = 4, FullName = "John Miller", Email = "john.m@example.com",
                PasswordHash = "600000.qUoPZuwlbr07eXv6yGX4Ug==.P4HLXWul9fetDQhO8mwC61eioUntnOZ+M/3navngviM=",
                City = "Alexandria", AvatarColor = "orange", Headline = "English teacher", Languages = "English",
                Bio = "I have lived in Alexandria for three years. I help people speak English with confidence and I am working on my Arabic.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2025, 6, 3)
            },
            new User
            {
                Id = 5, FullName = "Karim Hassan", Email = "karim.h@example.com",
                PasswordHash = "600000.3+RGCKFZ6pE0KK2YvtZydA==.26XheQshWb5dKKR910WswJdMqQioF1o7C0sSs8wP3bg=",
                City = "Giza", AvatarColor = "green", Headline = "Guitarist", Languages = "Arabic, English",
                Bio = "I play in a small band and teach beginners. I want to edit videos of our concerts.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 1, 20)
            },
            new User
            {
                Id = 6, FullName = "Nour Mostafa", Email = "nour.m@example.com",
                PasswordHash = "600000.iPwTmCGBkauy0FCuQ48f4w==.B8lojrQaRQb9VVGRmXQ0bvt+THYsml700Fm9bgddhfk=",
                City = "Cairo", AvatarColor = "blue", Headline = "Junior developer", Languages = "Arabic, English",
                Bio = "I write Python at work every day and I like explaining it with small, useful scripts.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2025, 10, 8)
            },
            new User
            {
                Id = 7, FullName = "Laila Youssef", Email = "laila.y@example.com",
                PasswordHash = "600000.v05vYWYNJTR87xXgOsK49w==.7a5cZHD/SwxLlSZYPepqh6msQYT9P+c0etywYeIAbGQ=",
                City = "Cairo", AvatarColor = "red", Headline = "Marketing specialist", Languages = "Arabic, English, French",
                Bio = "I coached the debate club at my university. I am happy to help you prepare a talk or an interview.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 2, 11)
            },
            new User
            {
                Id = 8, FullName = "Aya Tanaka", Email = "aya.t@example.com",
                PasswordHash = "600000.zNBLQaLLfHJBYpm1wfy/AQ==.MSyCfM+ZtWZoaiqyo+vgnxTmQDRtpKfGIpbRINDEWLc=",
                City = "Alexandria", AvatarColor = "purple", Headline = "Exchange student", Languages = "Japanese, English",
                Bio = "I am from Osaka and I study in Egypt. I teach Japanese slowly, with a lot of examples.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 4, 5)
            },
            new User
            {
                Id = 9, FullName = "Omar Farouk", Email = "omar.f@example.com",
                PasswordHash = "600000.8jJBU2TKp7EjeCXQS6s1cA==.TvuY41V4/H0WMvLmFU4b2CD0FydAMNATqW20xUegBB0=",
                City = "Mansoura", AvatarColor = "green", Headline = "Accountant", Languages = "Arabic, English",
                Bio = "I build Excel reports for a living. Bring your own file and we will improve it together.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2025, 8, 27)
            },
            new User
            {
                Id = 10, FullName = "Mona Samir", Email = "mona.s@example.com",
                PasswordHash = "600000.5eFAxU8gexNtE+5bavPcCA==.V/ljADho7N+L4IVHtv03H2lu+/T7tfyc5v6oQNcrVQk=",
                City = "Giza", AvatarColor = "orange", Headline = "Content creator", Languages = "Arabic, English",
                Bio = "I make travel videos with free tools and I can show you the whole process.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 5, 16)
            },
            new User
            {
                Id = 11, FullName = "Hana Emad", Email = "hana.e@example.com",
                PasswordHash = "600000.erhkzZve7ZnJt8fzF05qSw==.Zj7bc1vWS09NO/eZ+IFMGwVt965z/blWy4zEF7Ay1d8=",
                City = "Cairo", AvatarColor = "red", Headline = "Pharmacy student", Languages = "Arabic, English",
                Bio = "I cook for four flatmates on a small budget. I would like to take better food photos.",
                Role = UserRole.Member, Status = UserStatus.Active, CreatedAt = new DateTime(2026, 8, 9)
            },
            new User
            {
                Id = 12, FullName = "Spam Account", Email = "free.money@example.com",
                PasswordHash = "600000.9RZApDzKZvOXpuzk5bbD9A==.RgWCRgDFUmACZmR4ui2y1MZ9wM98TdkdGFjz85g/YWo=",
                City = "Cairo", AvatarColor = "blue",
                Role = UserRole.Member, Status = UserStatus.Suspended, CreatedAt = new DateTime(2026, 11, 1)
            }
        );
    }

    private static void SeedSkills(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "Adobe Photoshop", Category = SkillCategory.Design },
            new Skill { Id = 2, Name = "English Conversation", Category = SkillCategory.Languages },
            new Skill { Id = 3, Name = "Guitar for Beginners", Category = SkillCategory.Music },
            new Skill { Id = 4, Name = "Python Programming", Category = SkillCategory.Programming },
            new Skill { Id = 5, Name = "Public Speaking", Category = SkillCategory.Business },
            new Skill { Id = 6, Name = "Japanese for Beginners", Category = SkillCategory.Languages },
            new Skill { Id = 7, Name = "Microsoft Excel", Category = SkillCategory.Business },
            new Skill { Id = 8, Name = "Video Editing", Category = SkillCategory.Design },
            new Skill { Id = 9, Name = "Home Cooking", Category = SkillCategory.Lifestyle },
            new Skill { Id = 10, Name = "Spanish", Category = SkillCategory.Languages },
            new Skill { Id = 11, Name = "Arabic Conversation", Category = SkillCategory.Languages },
            new Skill { Id = 12, Name = "Photography", Category = SkillCategory.Lifestyle },
            new Skill { Id = 13, Name = "Illustrator", Category = SkillCategory.Design },
            new Skill { Id = 14, Name = "Canva", Category = SkillCategory.Design }
        );
    }

    private static void SeedUserSkills(ModelBuilder modelBuilder)
    {
        // Skills offered: these are the cards of the Browse page
        modelBuilder.Entity<UserSkill>().HasData(
            new UserSkill
            {
                Id = 1, UserId = 3, SkillId = 1, Type = UserSkillType.Offer,
                Level = SkillLevel.Advanced, Mode = SessionMode.Online,
                Summary = "Photo retouching, layers and social media designs from scratch.",
                Description = "I have used Photoshop for six years in my work as a graphic designer. In our sessions you will learn the tools step by step and finish each lesson with a real design you can share.",
                Lessons = "Layers, masks and selections\nPhoto retouching and colour correction\nText, shapes and social media posts\nExporting files for web and print",
                AvailableTimes = "Sun 6–8 pm\nTue 6–8 pm\nFri 10 am–1 pm"
            },
            new UserSkill
            {
                Id = 2, UserId = 3, SkillId = 13, Type = UserSkillType.Offer,
                Level = SkillLevel.Intermediate, Mode = SessionMode.Online,
                Summary = "Draw logos and icons with the pen tool.",
                Description = "We start with simple shapes and end with a small logo of your own.",
                Lessons = "Shapes and the pen tool\nColours and gradients\nDesigning a simple logo",
                AvailableTimes = "Tue 6–8 pm"
            },
            new UserSkill
            {
                Id = 3, UserId = 3, SkillId = 14, Type = UserSkillType.Offer,
                Level = SkillLevel.Expert, Mode = SessionMode.Both,
                Summary = "Quick posters and stories for clubs and small shops.",
                Description = "A short course for people who need good-looking posts without a design background.",
                Lessons = "Templates and brand colours\nPosters and stories",
                AvailableTimes = "Sun 6–8 pm\nFri 10 am–1 pm"
            },
            new UserSkill
            {
                Id = 4, UserId = 4, SkillId = 2, Type = UserSkillType.Offer,
                Level = SkillLevel.Expert, Mode = SessionMode.Both,
                Summary = "Speaking practice for interviews, travel and everyday life.",
                Description = "We only speak English in the session. I correct you gently and send you a short list of useful phrases at the end.",
                Lessons = "Introducing yourself\nEveryday situations\nJob interview practice\nTelling a story",
                AvailableTimes = "Mon 7–9 pm\nThu 7–9 pm"
            },
            new UserSkill
            {
                Id = 5, UserId = 5, SkillId = 3, Type = UserSkillType.Offer,
                Level = SkillLevel.Intermediate, Mode = SessionMode.InPerson,
                Summary = "Chords, strumming patterns and your first five songs.",
                Description = "You need your own guitar. After four sessions you will play complete songs with simple chords.",
                Lessons = "Holding the guitar and tuning\nFirst four chords\nStrumming patterns\nPlaying a full song",
                AvailableTimes = "Fri 5–8 pm\nSat 4–7 pm"
            },
            new UserSkill
            {
                Id = 6, UserId = 6, SkillId = 4, Type = UserSkillType.Offer,
                Level = SkillLevel.Advanced, Mode = SessionMode.Online,
                Summary = "Python basics, problem solving and small automation scripts.",
                Description = "We write code together from the first minute. By the end you will have a script that saves you time every week.",
                Lessons = "Variables, conditions and loops\nFunctions and lists\nReading and writing files\nA small automation project",
                AvailableTimes = "Sun 8–10 pm\nWed 8–10 pm"
            },
            new UserSkill
            {
                Id = 7, UserId = 7, SkillId = 5, Type = UserSkillType.Offer,
                Level = SkillLevel.Advanced, Mode = SessionMode.Both,
                Summary = "Plan, practise and deliver a confident five-minute talk.",
                Description = "Bring a topic you care about. You will practise out loud in every session and get clear feedback.",
                Lessons = "Planning a short talk\nVoice and body language\nDelivering the talk",
                AvailableTimes = "Tue 5–7 pm\nSat 11 am–1 pm"
            },
            new UserSkill
            {
                Id = 8, UserId = 8, SkillId = 6, Type = UserSkillType.Offer,
                Level = SkillLevel.Intermediate, Mode = SessionMode.Online,
                Summary = "Hiragana, katakana and simple daily conversation.",
                Description = "We learn ten characters per session and use them in real sentences straight away.",
                Lessons = "Greetings and hiragana\nKatakana and numbers\nOrdering food",
                AvailableTimes = "Mon 5–7 pm\nThu 5–7 pm"
            },
            new UserSkill
            {
                Id = 9, UserId = 9, SkillId = 7, Type = UserSkillType.Offer,
                Level = SkillLevel.Expert, Mode = SessionMode.Online,
                Summary = "Formulas, pivot tables and dashboards for work or study.",
                Description = "Send me your file before the session and we will work on your real data.",
                Lessons = "Formulas you will use every day\nPivot tables\nA one-page dashboard",
                AvailableTimes = "Sun 7–9 pm\nWed 7–9 pm"
            },
            new UserSkill
            {
                Id = 10, UserId = 10, SkillId = 8, Type = UserSkillType.Offer,
                Level = SkillLevel.Intermediate, Mode = SessionMode.Online,
                Summary = "Cut, colour and add music to videos with free tools.",
                Description = "We edit one short video from start to finish, so you leave with something ready to publish.",
                Lessons = "Importing and cutting\nColour and sound\nTitles and export",
                AvailableTimes = "Fri 2–5 pm\nSat 10 am–1 pm"
            },
            new UserSkill
            {
                Id = 11, UserId = 11, SkillId = 9, Type = UserSkillType.Offer,
                Level = SkillLevel.Beginner, Mode = SessionMode.InPerson,
                Summary = "Simple, healthy Egyptian dishes for students on a budget.",
                Description = "We cook one dish together and I share the shopping list a day before.",
                Lessons = "Koshari from scratch\nLentil soup and salad\nBaked chicken and rice",
                AvailableTimes = "Fri 1–4 pm"
            },
            new UserSkill
            {
                Id = 12, UserId = 2, SkillId = 10, Type = UserSkillType.Offer,
                Level = SkillLevel.Intermediate, Mode = SessionMode.Online,
                Summary = "Basic Spanish for travel and daily conversation.",
                Description = "I learned Spanish at school and still practise every week. We focus on speaking, not on grammar tables.",
                Lessons = "Greetings and pronunciation\nTravel situations\nTalking about yourself",
                AvailableTimes = "Thu 6–9 pm\nSat 6–9 pm"
            },
            new UserSkill
            {
                Id = 13, UserId = 2, SkillId = 8, Type = UserSkillType.Offer,
                Level = SkillLevel.Advanced, Mode = SessionMode.Both,
                Summary = "Fast, clean edits for reels and event videos.",
                Description = "I show you my full workflow: choosing clips, cutting to music and exporting for social media.",
                Lessons = "Choosing and cutting clips\nCutting to music\nExport settings",
                AvailableTimes = "Sun 5–8 pm\nFri 4–7 pm"
            },
            new UserSkill
            {
                Id = 14, UserId = 2, SkillId = 4, Type = UserSkillType.Offer,
                Level = SkillLevel.Beginner, Mode = SessionMode.Both,
                Summary = "First steps in Python for complete beginners.",
                Description = "I am still learning myself, so I explain things the way I wish someone had explained them to me.",
                Lessons = "Your first program\nConditions and loops",
                AvailableTimes = "Sat 11 am–2 pm"
            }
        );

        // Skills wanted
        modelBuilder.Entity<UserSkill>().HasData(
            new UserSkill { Id = 15, UserId = 2, SkillId = 1, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 16, UserId = 2, SkillId = 3, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 17, UserId = 2, SkillId = 2, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 18, UserId = 3, SkillId = 10, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 19, UserId = 3, SkillId = 8, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 20, UserId = 4, SkillId = 11, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 21, UserId = 4, SkillId = 10, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 22, UserId = 5, SkillId = 8, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 23, UserId = 6, SkillId = 1, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 24, UserId = 6, SkillId = 8, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 25, UserId = 7, SkillId = 7, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 26, UserId = 8, SkillId = 2, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 27, UserId = 9, SkillId = 5, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 28, UserId = 9, SkillId = 10, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 29, UserId = 10, SkillId = 3, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 30, UserId = 10, SkillId = 4, Type = UserSkillType.Want, Level = SkillLevel.Beginner },
            new UserSkill { Id = 31, UserId = 11, SkillId = 12, Type = UserSkillType.Want, Level = SkillLevel.Beginner }
        );
    }

    private static void SeedRequests(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SwapRequest>().HasData(
            new SwapRequest
            {
                Id = 1, SenderId = 4, ReceiverId = 2, SkillWantedId = 10, SkillOfferedId = 2,
                Mode = SessionMode.Online, ProposedAt = Day(16, 19), Status = RequestStatus.Pending,
                CreatedAt = Day(-2, 10), Note = "Hi Omar! I can help with your English while you help with my Spanish."
            },
            new SwapRequest
            {
                Id = 2, SenderId = 10, ReceiverId = 2, SkillWantedId = 4, SkillOfferedId = 8,
                Mode = SessionMode.InPerson, ProposedAt = Day(18, 11), Status = RequestStatus.Pending,
                CreatedAt = Day(-2, 10), Note = "I want to rename hundreds of video files automatically. Can you help?"
            },
            new SwapRequest
            {
                Id = 3, SenderId = 2, ReceiverId = 3, SkillWantedId = 1, SkillOfferedId = 8,
                Mode = SessionMode.Online, ProposedAt = Day(14, 18), Status = RequestStatus.Accepted,
                CreatedAt = Day(-2, 10), Note = "Hi Sara, I would like to design better thumbnails."
            },
            new SwapRequest
            {
                Id = 4, SenderId = 2, ReceiverId = 5, SkillWantedId = 3, SkillOfferedId = 8,
                Mode = SessionMode.InPerson, ProposedAt = Day(20, 17), Status = RequestStatus.Pending,
                CreatedAt = Day(-2, 10), Note = "I own a guitar but I have never had a lesson."
            },
            new SwapRequest
            {
                Id = 5, SenderId = 7, ReceiverId = 2, SkillWantedId = 8, SkillOfferedId = 5,
                Mode = SessionMode.Online, ProposedAt = Day(-1, 17), Status = RequestStatus.Accepted,
                CreatedAt = Day(-5, 10), Note = "I need short clips for a campaign."
            },
            new SwapRequest
            {
                Id = 6, SenderId = 2, ReceiverId = 6, SkillWantedId = 4, SkillOfferedId = 8,
                Mode = SessionMode.Online, ProposedAt = Day(-15, 20), Status = RequestStatus.Accepted,
                CreatedAt = Day(-19, 10), Note = "I want to go beyond the basics."
            },
            new SwapRequest
            {
                Id = 7, SenderId = 2, ReceiverId = 9, SkillWantedId = 7, SkillOfferedId = 10,
                Mode = SessionMode.Online, ProposedAt = Day(-20, 19), Status = RequestStatus.Accepted,
                CreatedAt = Day(-24, 10), Note = "I need pivot tables for a student club budget."
            },
            new SwapRequest
            {
                Id = 8, SenderId = 2, ReceiverId = 11, SkillWantedId = 9, SkillOfferedId = 8,
                Mode = SessionMode.InPerson, ProposedAt = Day(-24, 14), Status = RequestStatus.Accepted,
                CreatedAt = Day(-28, 10), Note = "I would love to learn koshari."
            },
            new SwapRequest
            {
                Id = 9, SenderId = 5, ReceiverId = 3, SkillWantedId = 1, SkillOfferedId = 3,
                Mode = SessionMode.Online, ProposedAt = Day(-60, 18), Status = RequestStatus.Accepted,
                CreatedAt = Day(-64, 10)
            },
            new SwapRequest
            {
                Id = 10, SenderId = 4, ReceiverId = 3, SkillWantedId = 1, SkillOfferedId = 2,
                Mode = SessionMode.Online, ProposedAt = Day(-85, 18), Status = RequestStatus.Accepted,
                CreatedAt = Day(-89, 10)
            },
            new SwapRequest
            {
                Id = 11, SenderId = 7, ReceiverId = 9, SkillWantedId = 7, SkillOfferedId = 5,
                Mode = SessionMode.Online, ProposedAt = Day(-40, 19), Status = RequestStatus.Accepted,
                CreatedAt = Day(-44, 10)
            },
            new SwapRequest
            {
                Id = 12, SenderId = 8, ReceiverId = 4, SkillWantedId = 2, SkillOfferedId = 6,
                Mode = SessionMode.Online, ProposedAt = Day(-35, 19), Status = RequestStatus.Accepted,
                CreatedAt = Day(-39, 10)
            },
            new SwapRequest
            {
                Id = 13, SenderId = 10, ReceiverId = 5, SkillWantedId = 3, SkillOfferedId = 8,
                Mode = SessionMode.InPerson, ProposedAt = Day(-50, 17), Status = RequestStatus.Accepted,
                CreatedAt = Day(-54, 10)
            },
            new SwapRequest
            {
                Id = 14, SenderId = 6, ReceiverId = 3, SkillWantedId = 1, SkillOfferedId = 4,
                Mode = SessionMode.Online, ProposedAt = Day(-30, 18), Status = RequestStatus.Accepted,
                CreatedAt = Day(-34, 10)
            },
            new SwapRequest
            {
                Id = 15, SenderId = 6, ReceiverId = 10, SkillWantedId = 8, SkillOfferedId = 4,
                Mode = SessionMode.Online, ProposedAt = Day(-28, 14), Status = RequestStatus.Accepted,
                CreatedAt = Day(-32, 10)
            },
            new SwapRequest
            {
                Id = 16, SenderId = 9, ReceiverId = 7, SkillWantedId = 5, SkillOfferedId = 7,
                Mode = SessionMode.Online, ProposedAt = Day(-26, 17), Status = RequestStatus.Accepted,
                CreatedAt = Day(-30, 10)
            },
            new SwapRequest
            {
                Id = 17, SenderId = 3, ReceiverId = 11, SkillWantedId = 9, SkillOfferedId = 14,
                Mode = SessionMode.InPerson, ProposedAt = Day(-45, 13), Status = RequestStatus.Accepted,
                CreatedAt = Day(-49, 10)
            },
            new SwapRequest
            {
                Id = 18, SenderId = 8, ReceiverId = 11, SkillWantedId = 9, SkillOfferedId = 6,
                Mode = SessionMode.InPerson, ProposedAt = Day(-33, 13), Status = RequestStatus.Accepted,
                CreatedAt = Day(-37, 10)
            },
            new SwapRequest
            {
                Id = 19, SenderId = 5, ReceiverId = 6, SkillWantedId = 4, SkillOfferedId = 3,
                Mode = SessionMode.Online, ProposedAt = Day(-70, 20), Status = RequestStatus.Accepted,
                CreatedAt = Day(-74, 10)
            },
            new SwapRequest
            {
                Id = 20, SenderId = 8, ReceiverId = 2, SkillWantedId = 8, SkillOfferedId = 6,
                Mode = SessionMode.Online, ProposedAt = Day(-10, 18), Status = RequestStatus.Declined,
                CreatedAt = Day(-14, 10), Note = "Could you teach me to edit my travel videos?"
            }
        );
    }

    // Every accepted request has one session
    private static void SeedSessions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Session>().HasData(
            new Session { Id = 1, SwapRequestId = 3, ScheduledAt = Day(14, 18), Mode = SessionMode.Online, Status = SessionStatus.Scheduled },
            new Session { Id = 2, SwapRequestId = 5, ScheduledAt = Day(-1, 17), Mode = SessionMode.Online, Status = SessionStatus.Scheduled },
            new Session { Id = 3, SwapRequestId = 6, ScheduledAt = Day(-15, 20), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 4, SwapRequestId = 7, ScheduledAt = Day(-20, 19), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 5, SwapRequestId = 8, ScheduledAt = Day(-24, 14), Mode = SessionMode.InPerson, Status = SessionStatus.NoShow },
            new Session { Id = 6, SwapRequestId = 9, ScheduledAt = Day(-60, 18), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 7, SwapRequestId = 10, ScheduledAt = Day(-85, 18), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 8, SwapRequestId = 11, ScheduledAt = Day(-40, 19), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 9, SwapRequestId = 12, ScheduledAt = Day(-35, 19), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 10, SwapRequestId = 13, ScheduledAt = Day(-50, 17), Mode = SessionMode.InPerson, Status = SessionStatus.Completed },
            new Session { Id = 11, SwapRequestId = 14, ScheduledAt = Day(-30, 18), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 12, SwapRequestId = 15, ScheduledAt = Day(-28, 14), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 13, SwapRequestId = 16, ScheduledAt = Day(-26, 17), Mode = SessionMode.Online, Status = SessionStatus.Completed },
            new Session { Id = 14, SwapRequestId = 17, ScheduledAt = Day(-45, 13), Mode = SessionMode.InPerson, Status = SessionStatus.Completed },
            new Session { Id = 15, SwapRequestId = 18, ScheduledAt = Day(-33, 13), Mode = SessionMode.InPerson, Status = SessionStatus.Completed },
            new Session { Id = 16, SwapRequestId = 19, ScheduledAt = Day(-70, 20), Mode = SessionMode.Online, Status = SessionStatus.Completed }
        );
    }

    // Session 3 (Omar Khaled and Nour) has no rating from Omar yet
    private static void SeedRatings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rating>().HasData(
            new Rating
            {
                Id = 1, SessionId = 3, RaterId = 6, RatedUserId = 2, Stars = 5,
                CreatedAt = Day(-15, 22), Review = "Omar was well prepared and showed me a very fast way to cut clips."
            },
            new Rating
            {
                Id = 2, SessionId = 4, RaterId = 2, RatedUserId = 9, Stars = 5,
                CreatedAt = Day(-20, 21), Review = "Omar fixed my club budget in one hour and explained every formula."
            },
            new Rating
            {
                Id = 3, SessionId = 4, RaterId = 9, RatedUserId = 2, Stars = 5,
                CreatedAt = Day(-20, 21), Review = "Friendly and patient. I can already introduce myself in Spanish."
            },
            new Rating
            {
                Id = 4, SessionId = 6, RaterId = 5, RatedUserId = 3, Stars = 5,
                CreatedAt = Day(-60, 20), Review = "Sara explains every tool clearly and gave me practice files after each session. Highly recommended!"
            },
            new Rating
            {
                Id = 5, SessionId = 6, RaterId = 3, RatedUserId = 5, Stars = 5,
                CreatedAt = Day(-60, 20), Review = "Karim is a calm teacher. I played my first song in the second hour."
            },
            new Rating
            {
                Id = 6, SessionId = 7, RaterId = 4, RatedUserId = 3, Stars = 4,
                CreatedAt = Day(-85, 20), Review = "Very patient teacher. One session started a bit late, but she made up the time."
            },
            new Rating
            {
                Id = 7, SessionId = 7, RaterId = 3, RatedUserId = 4, Stars = 5,
                CreatedAt = Day(-85, 20), Review = "John corrects you without making you feel bad about it."
            },
            new Rating
            {
                Id = 8, SessionId = 8, RaterId = 7, RatedUserId = 9, Stars = 5,
                CreatedAt = Day(-40, 21), Review = "My monthly report now takes ten minutes instead of two hours."
            },
            new Rating
            {
                Id = 9, SessionId = 8, RaterId = 9, RatedUserId = 7, Stars = 4,
                CreatedAt = Day(-40, 21), Review = "Good exercises and honest feedback."
            },
            new Rating
            {
                Id = 10, SessionId = 9, RaterId = 8, RatedUserId = 4, Stars = 5,
                CreatedAt = Day(-35, 21), Review = "I feel much more relaxed when I speak English now."
            },
            new Rating
            {
                Id = 11, SessionId = 9, RaterId = 4, RatedUserId = 8, Stars = 4,
                CreatedAt = Day(-35, 21), Review = "Clear and well organised. A little fast with katakana."
            },
            new Rating
            {
                Id = 12, SessionId = 10, RaterId = 10, RatedUserId = 5, Stars = 4,
                CreatedAt = Day(-50, 19), Review = "Fun lesson. I would have liked more time for strumming."
            },
            new Rating
            {
                Id = 13, SessionId = 10, RaterId = 5, RatedUserId = 10, Stars = 4,
                CreatedAt = Day(-50, 19), Review = "Mona knows every free tool there is."
            },
            new Rating
            {
                Id = 14, SessionId = 11, RaterId = 6, RatedUserId = 3, Stars = 5,
                CreatedAt = Day(-30, 20), Review = "I finally understand masks."
            },
            new Rating
            {
                Id = 15, SessionId = 11, RaterId = 3, RatedUserId = 6, Stars = 5,
                CreatedAt = Day(-30, 20), Review = "Nour wrote a script with me that resizes all my images."
            },
            new Rating
            {
                Id = 16, SessionId = 12, RaterId = 6, RatedUserId = 10, Stars = 5,
                CreatedAt = Day(-28, 16), Review = "We finished a full video together."
            },
            new Rating
            {
                Id = 17, SessionId = 12, RaterId = 10, RatedUserId = 6, Stars = 4,
                CreatedAt = Day(-28, 16), Review = "Great explanations. We needed a second session for files."
            },
            new Rating
            {
                Id = 18, SessionId = 13, RaterId = 9, RatedUserId = 7, Stars = 5,
                CreatedAt = Day(-26, 19), Review = "I gave a talk at work and it went very well."
            },
            new Rating
            {
                Id = 19, SessionId = 13, RaterId = 7, RatedUserId = 9, Stars = 5,
                CreatedAt = Day(-26, 19), Review = "Omar is an excellent teacher, very structured."
            },
            new Rating
            {
                Id = 20, SessionId = 14, RaterId = 3, RatedUserId = 11, Stars = 4,
                CreatedAt = Day(-45, 15), Review = "The koshari was delicious. The kitchen was a bit small for two."
            },
            new Rating
            {
                Id = 21, SessionId = 14, RaterId = 11, RatedUserId = 3, Stars = 5,
                CreatedAt = Day(-45, 15), Review = "I made a menu poster in one evening."
            },
            new Rating
            {
                Id = 22, SessionId = 15, RaterId = 8, RatedUserId = 11, Stars = 3,
                CreatedAt = Day(-33, 15), Review = "Nice recipes, but we started late and had to rush the last one."
            },
            new Rating
            {
                Id = 23, SessionId = 15, RaterId = 11, RatedUserId = 8, Stars = 5,
                CreatedAt = Day(-33, 15), Review = "Aya brought little cards with hiragana. Very helpful."
            },
            new Rating
            {
                Id = 24, SessionId = 16, RaterId = 5, RatedUserId = 6, Stars = 4,
                CreatedAt = Day(-70, 22), Review = "Good pace and useful homework."
            },
            new Rating
            {
                Id = 25, SessionId = 16, RaterId = 6, RatedUserId = 5, Stars = 5,
                CreatedAt = Day(-70, 22), Review = "Karim chose songs that I really like."
            }
        );
    }

    private static void SeedMessages(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Message>().HasData(
            new Message { Id = 1, SenderId = 5, ReceiverId = 3, SentAt = Day(-58, 11, 40), Body = "Can you send me the practice files again?" },
            new Message { Id = 2, SenderId = 3, ReceiverId = 5, SentAt = Day(-58, 12, 0), Body = "Of course, I will send them tonight." },
            new Message { Id = 3, SenderId = 6, ReceiverId = 2, SentAt = Day(-14, 9, 30), Body = "Thank you for yesterday! My clips look much better." },
            new Message { Id = 4, SenderId = 2, ReceiverId = 6, SentAt = Day(-14, 9, 45), Body = "Thank you too, the file script works perfectly." },
            new Message { Id = 5, SenderId = 5, ReceiverId = 2, SentAt = Day(-3, 10, 0), Body = "Thanks for the request, I will check my time." },
            new Message { Id = 6, SenderId = 4, ReceiverId = 2, SentAt = Day(-2, 19, 30), Body = "Hello Omar, I just sent you a swap request." },
            new Message { Id = 7, SenderId = 2, ReceiverId = 4, SentAt = Day(-2, 19, 45), Body = "Thanks John, I will look at it today." },
            new Message { Id = 8, SenderId = 4, ReceiverId = 2, SentAt = Day(-2, 19, 50), Body = "Is 7 pm a good time for you?" },
            new Message { Id = 9, SenderId = 3, ReceiverId = 2, SentAt = Day(-1, 18, 2), Body = "Hi Omar! I accepted your request. Is 6 pm still good for you?" },
            new Message { Id = 10, SenderId = 2, ReceiverId = 3, SentAt = Day(-1, 18, 5), Body = "Hi Sara, yes, 6 pm works for me. Online?" },
            new Message { Id = 11, SenderId = 3, ReceiverId = 2, SentAt = Day(-1, 18, 6), Body = "Yes, I will send a video link one hour before." },
            new Message { Id = 12, SenderId = 2, ReceiverId = 3, SentAt = Day(-1, 18, 7), Body = "Great. Should I install Photoshop first?" },
            new Message { Id = 13, SenderId = 3, ReceiverId = 2, SentAt = Day(-1, 18, 9), Body = "The free trial is enough. See you at 6!" }
        );
    }

    private static void SeedReports(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Report>().HasData(
            new Report
            {
                Id = 1, ReporterId = 2, ReportedUserId = 11, Reason = "No-show",
                Details = "My partner did not join the cooking session we agreed on.",
                Status = ReportStatus.Open, CreatedAt = Day(-23, 12)
            },
            new Report
            {
                Id = 2, ReporterId = 3, ReportedUserId = 12, Reason = "Spam messages",
                Details = "This account sends links asking for money.",
                Status = ReportStatus.Open, CreatedAt = Day(-9, 12)
            },
            new Report
            {
                Id = 3, ReporterId = 9, ReportedUserId = 12, Reason = "Fake profile",
                Details = "The profile has no skills and copies the same text to everyone.",
                Status = ReportStatus.Resolved, CreatedAt = Day(-30, 12)
            }
        );
    }
}
