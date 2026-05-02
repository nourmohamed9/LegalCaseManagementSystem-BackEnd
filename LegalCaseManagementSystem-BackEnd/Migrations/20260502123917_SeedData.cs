using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LegalCaseManagementSystem_BackEnd.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "ahmed.sayed@law.com", "hashed_pass_1", "Lawyer", "ahmed_sayed" },
                    { 2, "sara.hassan@law.com", "hashed_pass_2", "Lawyer", "sara_hassan" },
                    { 3, "khaled.omar@law.com", "hashed_pass_3", "Lawyer", "khaled_omar" },
                    { 4, "mona.ali@law.com", "hashed_pass_4", "Lawyer", "mona_ali" },
                    { 5, "tarek.nabil@law.com", "hashed_pass_5", "Lawyer", "tarek_nabil" },
                    { 6, "hana.mahmoud@law.com", "hashed_pass_6", "Lawyer", "hana_mahmoud" },
                    { 7, "youssef.kamal@law.com", "hashed_pass_7", "Lawyer", "youssef_kamal" },
                    { 8, "dina.fouad@law.com", "hashed_pass_8", "Lawyer", "dina_fouad" },
                    { 9, "omar.gamal@law.com", "hashed_pass_9", "Lawyer", "omar_gamal" },
                    { 10, "nadia.adel@law.com", "hashed_pass_10", "Lawyer", "nadia_adel" },
                    { 11, "mohamed.h@gmail.com", "hashed_pass_11", "Client", "mohamed_hassan" },
                    { 12, "nour.i@gmail.com", "hashed_pass_12", "Client", "nour_ibrahim" },
                    { 13, "omar.k@gmail.com", "hashed_pass_13", "Client", "omar_khalid" },
                    { 14, "layla.a@gmail.com", "hashed_pass_14", "Client", "layla_ahmed" },
                    { 15, "hassan.ali@gmail.com", "hashed_pass_15", "Client", "hassan_ali" },
                    { 16, "rana.m@gmail.com", "hashed_pass_16", "Client", "rana_mahmoud" }
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "ClientId", "ContactInfo", "FullName", "UserId" },
                values: new object[,]
                {
                    { 1, "01101234567", "Mohamed Hassan Ali", 11 },
                    { 2, "01212345678", "Nour Ibrahim Saad", 12 },
                    { 3, "01323456789", "Omar Khalid Mansour", 13 },
                    { 4, "01434567890", "Layla Ahmed Karim", 14 },
                    { 5, "01545678901", "Hassan Ali Mostafa", 15 },
                    { 6, "01656789012", "Rana Mahmoud Nasser", 16 }
                });

            migrationBuilder.InsertData(
                table: "Lawyers",
                columns: new[] { "LawyerId", "FullName", "Specialization", "UserId" },
                values: new object[,]
                {
                    { 1, "Ahmed Sayed Ibrahim", "Family Law", 1 },
                    { 2, "Sara Hassan Mostafa", "Criminal Law", 2 },
                    { 3, "Khaled Omar Farouk", "Labor Law", 3 },
                    { 4, "Mona Ali Abdallah", "Civil Law", 4 },
                    { 5, "Tarek Nabil Samir", "Family Law", 5 },
                    { 6, "Hana Mahmoud Fathy", "Civil Law", 6 },
                    { 7, "Youssef Kamal Rezk", "Criminal Law", 7 },
                    { 8, "Dina Fouad Mansour", "Labor Law", 8 },
                    { 9, "Omar Gamal Tawfik", "Family Law", 9 },
                    { 10, "Nadia Adel Lotfy", "Civil Law", 10 }
                });

            migrationBuilder.InsertData(
                table: "Cases",
                columns: new[] { "CaseId", "ClientId", "Description", "EndDate", "LawyerId", "StartDate", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 2, "Official divorce request with alimony and asset division.", null, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Divorce Case - Nour Ibrahim" },
                    { 2, 1, "Custody battle for two children after divorce.", null, 1, new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Child Custody - Mohamed Hassan" },
                    { 3, 3, "Physical assault complaint filed against neighbor.", null, 2, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Assault Case - Omar Khalid" },
                    { 4, 4, "Employer terminated contract without legal justification.", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2023, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Wrongful Termination - Layla Ahmed" },
                    { 5, 5, "Employer delayed salary payment for 3 consecutive months.", null, 3, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Unpaid Salary - Hassan Ali" },
                    { 6, 6, "Landlord attempting illegal eviction before contract end.", null, 4, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Rental Dispute - Rana Mahmoud" },
                    { 7, 1, "Conflict over estate distribution among siblings.", null, 9, new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Inheritance Dispute - Mohamed Hassan" },
                    { 8, 2, "Check issued without sufficient funds causing financial damage.", new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Bounced Check - Nour Ibrahim" },
                    { 9, 3, "Public defamation on social media causing reputational harm.", null, 7, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Defamation Case - Omar Khalid" },
                    { 10, 5, "Workplace accident resulting in injury, compensation claim filed.", null, 8, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "Work Injury - Hassan Ali" }
                });

            migrationBuilder.InsertData(
                table: "CaseTasks",
                columns: new[] { "TaskId", "AssignedToLawyerId", "CaseId", "CompletedAt", "CreatedAt", "Description", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gather official marriage certificate and related documents.", "Completed", "Collect Marriage Documents" },
                    { 2, 1, 1, null, new DateTime(2024, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Prepare and submit official divorce petition to family court.", "Pending", "File Divorce Petition" },
                    { 3, 1, 2, null, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Collect school records, medical reports, and witness statements.", "Pending", "Gather Custody Evidence" },
                    { 4, 2, 3, new DateTime(2024, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Retrieve official police report for the assault incident.", "Completed", "Obtain Police Report" },
                    { 5, 2, 3, new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Get forensic medical report documenting the injuries.", "Completed", "Collect Medical Report" },
                    { 6, 3, 4, new DateTime(2023, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Analyze contract terms and identify violations by employer.", "Completed", "Review Employment Contract" },
                    { 7, 3, 4, new DateTime(2023, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "File official wrongful termination claim to labor court.", "Completed", "Submit Labor Court Claim" },
                    { 8, 3, 5, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Collect bank statements and payslips proving unpaid salary.", "Completed", "Document Salary Delays" },
                    { 9, 3, 5, null, new DateTime(2024, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Send formal legal warning letter to employer.", "Pending", "Send Official Warning" },
                    { 10, 4, 6, new DateTime(2024, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Analyze rental agreement terms and eviction legality.", "Completed", "Review Rental Contract" },
                    { 11, 4, 6, null, new DateTime(2024, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Submit legal objection to prevent illegal eviction.", "Pending", "File Eviction Objection" },
                    { 12, 9, 7, new DateTime(2024, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gather death certificate, property deeds, and will if available.", "Completed", "Collect Inheritance Documents" },
                    { 13, 6, 8, new DateTime(2023, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2023, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirm check details and bank account information.", "Completed", "Verify Check Details" },
                    { 14, 7, 9, new DateTime(2024, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Screenshot and archive all defamatory social media posts.", "Completed", "Document Defamation Evidence" },
                    { 15, 8, 10, null, new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Get official injury report from workplace safety officer.", "Pending", "Obtain Workplace Injury Report" },
                    { 16, 8, 10, null, new DateTime(2024, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Submit compensation claim to labor insurance authority.", "Pending", "File Compensation Claim" }
                });

            migrationBuilder.InsertData(
                table: "Documents",
                columns: new[] { "DocumentId", "CaseId", "FilePath", "Title", "UploadedAt" },
                values: new object[,]
                {
                    { 1, 1, "/docs/case1/marriage_certificate.pdf", "Marriage Certificate", new DateTime(2024, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, "/docs/case2/birth_certificates.pdf", "Children Birth Certificates", new DateTime(2024, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, "/docs/case3/police_report.pdf", "Police Report", new DateTime(2024, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 3, "/docs/case3/medical_report.pdf", "Forensic Medical Report", new DateTime(2024, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 4, "/docs/case4/employment_contract.pdf", "Employment Contract", new DateTime(2023, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 5, "/docs/case5/bank_statements.pdf", "Bank Statements", new DateTime(2024, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 6, "/docs/case6/rental_agreement.pdf", "Rental Agreement", new DateTime(2024, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 7, "/docs/case7/death_certificate.pdf", "Death Certificate", new DateTime(2024, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 8, "/docs/case8/bounced_check.pdf", "Bounced Check Copy", new DateTime(2023, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 9, "/docs/case9/defamation_screenshots.pdf", "Defamation Screenshots", new DateTime(2024, 6, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Hearings",
                columns: new[] { "HearingId", "CaseId", "HearingDate", "Outcome", "Venue" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adjourned pending document submission", "Cairo Family Court" },
                    { 2, 1, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Under review", "Cairo Family Court" },
                    { 3, 2, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adjourned for witness testimony", "Cairo Family Court" },
                    { 4, 3, new DateTime(2024, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Under review", "Alexandria Criminal Court" },
                    { 5, 4, new DateTime(2023, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ruling in favor of plaintiff", "Cairo Labor Court" },
                    { 6, 4, new DateTime(2023, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Judgment enforced", "Cairo Labor Court" },
                    { 7, 5, new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adjourned pending employer response", "Cairo Labor Court" },
                    { 8, 6, new DateTime(2024, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Temporary eviction halt granted", "Giza Rental Court" },
                    { 9, 7, new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adjourned for expert valuation", "Cairo Civil Court" },
                    { 10, 8, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ruling issued for debt recovery", "Alexandria Commercial Court" },
                    { 11, 9, new DateTime(2024, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Under review", "Giza Misdemeanor Court" },
                    { 12, 10, new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "First session - adjourned", "Alexandria Labor Court" }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "Amount", "CaseId", "IssuedDate", "Status" },
                values: new object[,]
                {
                    { 1, 4000.00m, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paid" },
                    { 2, 2500.00m, 1, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unpaid" },
                    { 3, 3500.00m, 2, new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unpaid" },
                    { 4, 3000.00m, 3, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paid" },
                    { 5, 7000.00m, 4, new DateTime(2023, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paid" },
                    { 6, 5000.00m, 5, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unpaid" },
                    { 7, 3500.00m, 6, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unpaid" },
                    { 8, 4500.00m, 7, new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paid" },
                    { 9, 6000.00m, 8, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paid" },
                    { 10, 5500.00m, 10, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unpaid" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "CaseTasks",
                keyColumn: "TaskId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "DocumentId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Hearings",
                keyColumn: "HearingId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cases",
                keyColumn: "CaseId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Lawyers",
                keyColumn: "LawyerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 16);
        }
    }
}
