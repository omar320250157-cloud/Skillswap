namespace SkillSwap.Models;

// Fixed lists of values. They are stored as text in the database.

public enum UserRole { Member, Admin }

public enum UserStatus { Active, Suspended }

public enum SkillCategory { Languages, Design, Programming, Music, Business, Lifestyle }

public enum UserSkillType { Offer, Want }

public enum SkillLevel { Beginner, Intermediate, Advanced, Expert }

// "Both" is only used by an offered skill; a request or session picks one
public enum SessionMode { Online, InPerson, Both }

public enum RequestStatus { Pending, Accepted, Declined, Cancelled }

public enum SessionStatus { Scheduled, Completed, NoShow }

public enum ReportStatus { Open, Resolved }
