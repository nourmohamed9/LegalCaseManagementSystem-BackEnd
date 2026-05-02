using LegalCaseManagementSystem_BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> dbContextOptions)
            : base(dbContextOptions)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Lawyer> Lawyers { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<CaseTask> CaseTasks { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Hearing> Hearings { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CaseTask>()
                .HasOne(t => t.AssignedToLawyer)
                .WithMany()
                .HasForeignKey(t => t.AssignedToLawyerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CaseTask>()
                .HasOne(t => t.Case)
                .WithMany(c => c.CaseTasks)
                .HasForeignKey(t => t.CaseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Case>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Cases)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Case>()
                .HasOne(c => c.Lawyer)
                .WithMany(l => l.AssignedCases)
                .HasForeignKey(c => c.LawyerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CaseTask>()
                .HasIndex(t => t.Status);

            modelBuilder.Entity<Case>()
                .HasIndex(c => c.Status);

            // ===================== SEED DATA =====================

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "ahmed_sayed", Email = "ahmed.sayed@law.com", PasswordHash = "hashed_pass_1", Role = "Lawyer" },
                new User { UserId = 2, Username = "sara_hassan", Email = "sara.hassan@law.com", PasswordHash = "hashed_pass_2", Role = "Lawyer" },
                new User { UserId = 3, Username = "khaled_omar", Email = "khaled.omar@law.com", PasswordHash = "hashed_pass_3", Role = "Lawyer" },
                new User { UserId = 4, Username = "mona_ali", Email = "mona.ali@law.com", PasswordHash = "hashed_pass_4", Role = "Lawyer" },
                new User { UserId = 5, Username = "tarek_nabil", Email = "tarek.nabil@law.com", PasswordHash = "hashed_pass_5", Role = "Lawyer" },
                new User { UserId = 6, Username = "hana_mahmoud", Email = "hana.mahmoud@law.com", PasswordHash = "hashed_pass_6", Role = "Lawyer" },
                new User { UserId = 7, Username = "youssef_kamal", Email = "youssef.kamal@law.com", PasswordHash = "hashed_pass_7", Role = "Lawyer" },
                new User { UserId = 8, Username = "dina_fouad", Email = "dina.fouad@law.com", PasswordHash = "hashed_pass_8", Role = "Lawyer" },
                new User { UserId = 9, Username = "omar_gamal", Email = "omar.gamal@law.com", PasswordHash = "hashed_pass_9", Role = "Lawyer" },
                new User { UserId = 10, Username = "nadia_adel", Email = "nadia.adel@law.com", PasswordHash = "hashed_pass_10", Role = "Lawyer" },
                new User { UserId = 11, Username = "mohamed_hassan", Email = "mohamed.h@gmail.com", PasswordHash = "hashed_pass_11", Role = "Client" },
                new User { UserId = 12, Username = "nour_ibrahim", Email = "nour.i@gmail.com", PasswordHash = "hashed_pass_12", Role = "Client" },
                new User { UserId = 13, Username = "omar_khalid", Email = "omar.k@gmail.com", PasswordHash = "hashed_pass_13", Role = "Client" },
                new User { UserId = 14, Username = "layla_ahmed", Email = "layla.a@gmail.com", PasswordHash = "hashed_pass_14", Role = "Client" },
                new User { UserId = 15, Username = "hassan_ali", Email = "hassan.ali@gmail.com", PasswordHash = "hashed_pass_15", Role = "Client" },
                new User { UserId = 16, Username = "rana_mahmoud", Email = "rana.m@gmail.com", PasswordHash = "hashed_pass_16", Role = "Client" }
            );

            modelBuilder.Entity<Lawyer>().HasData(
                new Lawyer { LawyerId = 1, UserId = 1, FullName = "Ahmed Sayed Ibrahim", Specialization = "Family Law" },
                new Lawyer { LawyerId = 2, UserId = 2, FullName = "Sara Hassan Mostafa", Specialization = "Criminal Law" },
                new Lawyer { LawyerId = 3, UserId = 3, FullName = "Khaled Omar Farouk", Specialization = "Labor Law" },
                new Lawyer { LawyerId = 4, UserId = 4, FullName = "Mona Ali Abdallah", Specialization = "Civil Law" },
                new Lawyer { LawyerId = 5, UserId = 5, FullName = "Tarek Nabil Samir", Specialization = "Family Law" },
                new Lawyer { LawyerId = 6, UserId = 6, FullName = "Hana Mahmoud Fathy", Specialization = "Civil Law" },
                new Lawyer { LawyerId = 7, UserId = 7, FullName = "Youssef Kamal Rezk", Specialization = "Criminal Law" },
                new Lawyer { LawyerId = 8, UserId = 8, FullName = "Dina Fouad Mansour", Specialization = "Labor Law" },
                new Lawyer { LawyerId = 9, UserId = 9, FullName = "Omar Gamal Tawfik", Specialization = "Family Law" },
                new Lawyer { LawyerId = 10, UserId = 10, FullName = "Nadia Adel Lotfy", Specialization = "Civil Law" }
            );

            modelBuilder.Entity<Client>().HasData(
                new Client { ClientId = 1, UserId = 11, FullName = "Mohamed Hassan Ali", ContactInfo = "01101234567" },
                new Client { ClientId = 2, UserId = 12, FullName = "Nour Ibrahim Saad", ContactInfo = "01212345678" },
                new Client { ClientId = 3, UserId = 13, FullName = "Omar Khalid Mansour", ContactInfo = "01323456789" },
                new Client { ClientId = 4, UserId = 14, FullName = "Layla Ahmed Karim", ContactInfo = "01434567890" },
                new Client { ClientId = 5, UserId = 15, FullName = "Hassan Ali Mostafa", ContactInfo = "01545678901" },
                new Client { ClientId = 6, UserId = 16, FullName = "Rana Mahmoud Nasser", ContactInfo = "01656789012" }
            );

            modelBuilder.Entity<Case>().HasData(
                new Case { CaseId = 1, Title = "Divorce Case - Nour Ibrahim", Description = "Official divorce request with alimony and asset division.", Status = CaseStatus.Open, StartDate = new DateTime(2024, 1, 10), EndDate = null, ClientId = 2, LawyerId = 1 },
                new Case { CaseId = 2, Title = "Child Custody - Mohamed Hassan", Description = "Custody battle for two children after divorce.", Status = CaseStatus.Pending, StartDate = new DateTime(2024, 2, 5), EndDate = null, ClientId = 1, LawyerId = 1 },
                new Case { CaseId = 3, Title = "Assault Case - Omar Khalid", Description = "Physical assault complaint filed against neighbor.", Status = CaseStatus.Open, StartDate = new DateTime(2024, 3, 1), EndDate = null, ClientId = 3, LawyerId = 2 },
                new Case { CaseId = 4, Title = "Wrongful Termination - Layla Ahmed", Description = "Employer terminated contract without legal justification.", Status = CaseStatus.Closed, StartDate = new DateTime(2023, 9, 15), EndDate = new DateTime(2024, 1, 20), ClientId = 4, LawyerId = 3 },
                new Case { CaseId = 5, Title = "Unpaid Salary - Hassan Ali", Description = "Employer delayed salary payment for 3 consecutive months.", Status = CaseStatus.Open, StartDate = new DateTime(2024, 4, 1), EndDate = null, ClientId = 5, LawyerId = 3 },
                new Case { CaseId = 6, Title = "Rental Dispute - Rana Mahmoud", Description = "Landlord attempting illegal eviction before contract end.", Status = CaseStatus.Pending, StartDate = new DateTime(2024, 4, 20), EndDate = null, ClientId = 6, LawyerId = 4 },
                new Case { CaseId = 7, Title = "Inheritance Dispute - Mohamed Hassan", Description = "Conflict over estate distribution among siblings.", Status = CaseStatus.Open, StartDate = new DateTime(2024, 5, 10), EndDate = null, ClientId = 1, LawyerId = 9 },
                new Case { CaseId = 8, Title = "Bounced Check - Nour Ibrahim", Description = "Check issued without sufficient funds causing financial damage.", Status = CaseStatus.Closed, StartDate = new DateTime(2023, 11, 1), EndDate = new DateTime(2024, 3, 15), ClientId = 2, LawyerId = 6 },
                new Case { CaseId = 9, Title = "Defamation Case - Omar Khalid", Description = "Public defamation on social media causing reputational harm.", Status = CaseStatus.Pending, StartDate = new DateTime(2024, 6, 1), EndDate = null, ClientId = 3, LawyerId = 7 },
                new Case { CaseId = 10, Title = "Work Injury - Hassan Ali", Description = "Workplace accident resulting in injury, compensation claim filed.", Status = CaseStatus.Open, StartDate = new DateTime(2024, 6, 15), EndDate = null, ClientId = 5, LawyerId = 8 }
            );

            modelBuilder.Entity<CaseTask>().HasData(
                new CaseTask { TaskId = 1, CaseId = 1, AssignedToLawyerId = 1, Title = "Collect Marriage Documents", Description = "Gather official marriage certificate and related documents.", Status = "Completed", CreatedAt = new DateTime(2024, 1, 12), CompletedAt = new DateTime(2024, 1, 25) },
                new CaseTask { TaskId = 2, CaseId = 1, AssignedToLawyerId = 1, Title = "File Divorce Petition", Description = "Prepare and submit official divorce petition to family court.", Status = "Pending", CreatedAt = new DateTime(2024, 1, 26), CompletedAt = null },
                new CaseTask { TaskId = 3, CaseId = 2, AssignedToLawyerId = 1, Title = "Gather Custody Evidence", Description = "Collect school records, medical reports, and witness statements.", Status = "Pending", CreatedAt = new DateTime(2024, 2, 10), CompletedAt = null },
                new CaseTask { TaskId = 4, CaseId = 3, AssignedToLawyerId = 2, Title = "Obtain Police Report", Description = "Retrieve official police report for the assault incident.", Status = "Completed", CreatedAt = new DateTime(2024, 3, 3), CompletedAt = new DateTime(2024, 3, 10) },
                new CaseTask { TaskId = 5, CaseId = 3, AssignedToLawyerId = 2, Title = "Collect Medical Report", Description = "Get forensic medical report documenting the injuries.", Status = "Completed", CreatedAt = new DateTime(2024, 3, 5), CompletedAt = new DateTime(2024, 3, 12) },
                new CaseTask { TaskId = 6, CaseId = 4, AssignedToLawyerId = 3, Title = "Review Employment Contract", Description = "Analyze contract terms and identify violations by employer.", Status = "Completed", CreatedAt = new DateTime(2023, 9, 18), CompletedAt = new DateTime(2023, 9, 25) },
                new CaseTask { TaskId = 7, CaseId = 4, AssignedToLawyerId = 3, Title = "Submit Labor Court Claim", Description = "File official wrongful termination claim to labor court.", Status = "Completed", CreatedAt = new DateTime(2023, 10, 1), CompletedAt = new DateTime(2023, 10, 15) },
                new CaseTask { TaskId = 8, CaseId = 5, AssignedToLawyerId = 3, Title = "Document Salary Delays", Description = "Collect bank statements and payslips proving unpaid salary.", Status = "Completed", CreatedAt = new DateTime(2024, 4, 3), CompletedAt = new DateTime(2024, 4, 10) },
                new CaseTask { TaskId = 9, CaseId = 5, AssignedToLawyerId = 3, Title = "Send Official Warning", Description = "Send formal legal warning letter to employer.", Status = "Pending", CreatedAt = new DateTime(2024, 4, 12), CompletedAt = null },
                new CaseTask { TaskId = 10, CaseId = 6, AssignedToLawyerId = 4, Title = "Review Rental Contract", Description = "Analyze rental agreement terms and eviction legality.", Status = "Completed", CreatedAt = new DateTime(2024, 4, 22), CompletedAt = new DateTime(2024, 4, 28) },
                new CaseTask { TaskId = 11, CaseId = 6, AssignedToLawyerId = 4, Title = "File Eviction Objection", Description = "Submit legal objection to prevent illegal eviction.", Status = "Pending", CreatedAt = new DateTime(2024, 4, 29), CompletedAt = null },
                new CaseTask { TaskId = 12, CaseId = 7, AssignedToLawyerId = 9, Title = "Collect Inheritance Documents", Description = "Gather death certificate, property deeds, and will if available.", Status = "Completed", CreatedAt = new DateTime(2024, 5, 12), CompletedAt = new DateTime(2024, 5, 20) },
                new CaseTask { TaskId = 13, CaseId = 8, AssignedToLawyerId = 6, Title = "Verify Check Details", Description = "Confirm check details and bank account information.", Status = "Completed", CreatedAt = new DateTime(2023, 11, 5), CompletedAt = new DateTime(2023, 11, 12) },
                new CaseTask { TaskId = 14, CaseId = 9, AssignedToLawyerId = 7, Title = "Document Defamation Evidence", Description = "Screenshot and archive all defamatory social media posts.", Status = "Completed", CreatedAt = new DateTime(2024, 6, 3), CompletedAt = new DateTime(2024, 6, 8) },
                new CaseTask { TaskId = 15, CaseId = 10, AssignedToLawyerId = 8, Title = "Obtain Workplace Injury Report", Description = "Get official injury report from workplace safety officer.", Status = "Pending", CreatedAt = new DateTime(2024, 6, 18), CompletedAt = null },
                new CaseTask { TaskId = 16, CaseId = 10, AssignedToLawyerId = 8, Title = "File Compensation Claim", Description = "Submit compensation claim to labor insurance authority.", Status = "Pending", CreatedAt = new DateTime(2024, 6, 20), CompletedAt = null }
            );

            modelBuilder.Entity<Document>().HasData(
                new Document { DocumentId = 1, CaseId = 1, Title = "Marriage Certificate", FilePath = "/docs/case1/marriage_certificate.pdf", UploadedAt = new DateTime(2024, 1, 13) },
                new Document { DocumentId = 2, CaseId = 2, Title = "Children Birth Certificates", FilePath = "/docs/case2/birth_certificates.pdf", UploadedAt = new DateTime(2024, 2, 8) },
                new Document { DocumentId = 3, CaseId = 3, Title = "Police Report", FilePath = "/docs/case3/police_report.pdf", UploadedAt = new DateTime(2024, 3, 4) },
                new Document { DocumentId = 4, CaseId = 3, Title = "Forensic Medical Report", FilePath = "/docs/case3/medical_report.pdf", UploadedAt = new DateTime(2024, 3, 6) },
                new Document { DocumentId = 5, CaseId = 4, Title = "Employment Contract", FilePath = "/docs/case4/employment_contract.pdf", UploadedAt = new DateTime(2023, 9, 19) },
                new Document { DocumentId = 6, CaseId = 5, Title = "Bank Statements", FilePath = "/docs/case5/bank_statements.pdf", UploadedAt = new DateTime(2024, 4, 5) },
                new Document { DocumentId = 7, CaseId = 6, Title = "Rental Agreement", FilePath = "/docs/case6/rental_agreement.pdf", UploadedAt = new DateTime(2024, 4, 23) },
                new Document { DocumentId = 8, CaseId = 7, Title = "Death Certificate", FilePath = "/docs/case7/death_certificate.pdf", UploadedAt = new DateTime(2024, 5, 13) },
                new Document { DocumentId = 9, CaseId = 8, Title = "Bounced Check Copy", FilePath = "/docs/case8/bounced_check.pdf", UploadedAt = new DateTime(2023, 11, 3) },
                new Document { DocumentId = 10, CaseId = 9, Title = "Defamation Screenshots", FilePath = "/docs/case9/defamation_screenshots.pdf", UploadedAt = new DateTime(2024, 6, 4) }
            );

            modelBuilder.Entity<Hearing>().HasData(
                new Hearing { HearingId = 1, CaseId = 1, HearingDate = new DateTime(2024, 3, 5), Venue = "Cairo Family Court", Outcome = "Adjourned pending document submission" },
                new Hearing { HearingId = 2, CaseId = 1, HearingDate = new DateTime(2024, 4, 10), Venue = "Cairo Family Court", Outcome = "Under review" },
                new Hearing { HearingId = 3, CaseId = 2, HearingDate = new DateTime(2024, 4, 20), Venue = "Cairo Family Court", Outcome = "Adjourned for witness testimony" },
                new Hearing { HearingId = 4, CaseId = 3, HearingDate = new DateTime(2024, 4, 15), Venue = "Alexandria Criminal Court", Outcome = "Under review" },
                new Hearing { HearingId = 5, CaseId = 4, HearingDate = new DateTime(2023, 11, 10), Venue = "Cairo Labor Court", Outcome = "Ruling in favor of plaintiff" },
                new Hearing { HearingId = 6, CaseId = 4, HearingDate = new DateTime(2023, 12, 20), Venue = "Cairo Labor Court", Outcome = "Judgment enforced" },
                new Hearing { HearingId = 7, CaseId = 5, HearingDate = new DateTime(2024, 5, 15), Venue = "Cairo Labor Court", Outcome = "Adjourned pending employer response" },
                new Hearing { HearingId = 8, CaseId = 6, HearingDate = new DateTime(2024, 5, 25), Venue = "Giza Rental Court", Outcome = "Temporary eviction halt granted" },
                new Hearing { HearingId = 9, CaseId = 7, HearingDate = new DateTime(2024, 6, 10), Venue = "Cairo Civil Court", Outcome = "Adjourned for expert valuation" },
                new Hearing { HearingId = 10, CaseId = 8, HearingDate = new DateTime(2024, 1, 20), Venue = "Alexandria Commercial Court", Outcome = "Ruling issued for debt recovery" },
                new Hearing { HearingId = 11, CaseId = 9, HearingDate = new DateTime(2024, 7, 5), Venue = "Giza Misdemeanor Court", Outcome = "Under review" },
                new Hearing { HearingId = 12, CaseId = 10, HearingDate = new DateTime(2024, 7, 20), Venue = "Alexandria Labor Court", Outcome = "First session - adjourned" }
            );

            modelBuilder.Entity<Invoice>().HasData(
                new Invoice { InvoiceId = 1, CaseId = 1, Amount = 4000.00m, IssuedDate = new DateTime(2024, 1, 10), Status = "Paid" },
                new Invoice { InvoiceId = 2, CaseId = 1, Amount = 2500.00m, IssuedDate = new DateTime(2024, 3, 1), Status = "Unpaid" },
                new Invoice { InvoiceId = 3, CaseId = 2, Amount = 3500.00m, IssuedDate = new DateTime(2024, 2, 5), Status = "Unpaid" },
                new Invoice { InvoiceId = 4, CaseId = 3, Amount = 3000.00m, IssuedDate = new DateTime(2024, 3, 1), Status = "Paid" },
                new Invoice { InvoiceId = 5, CaseId = 4, Amount = 7000.00m, IssuedDate = new DateTime(2023, 9, 15), Status = "Paid" },
                new Invoice { InvoiceId = 6, CaseId = 5, Amount = 5000.00m, IssuedDate = new DateTime(2024, 4, 1), Status = "Unpaid" },
                new Invoice { InvoiceId = 7, CaseId = 6, Amount = 3500.00m, IssuedDate = new DateTime(2024, 4, 20), Status = "Unpaid" },
                new Invoice { InvoiceId = 8, CaseId = 7, Amount = 4500.00m, IssuedDate = new DateTime(2024, 5, 10), Status = "Paid" },
                new Invoice { InvoiceId = 9, CaseId = 8, Amount = 6000.00m, IssuedDate = new DateTime(2023, 11, 1), Status = "Paid" },
                new Invoice { InvoiceId = 10, CaseId = 10, Amount = 5500.00m, IssuedDate = new DateTime(2024, 6, 15), Status = "Unpaid" }
            );
        }
    }
}