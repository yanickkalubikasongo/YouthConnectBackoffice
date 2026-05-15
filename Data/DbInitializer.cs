using EquityYouthApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // =======================
        // DbSets
        // =======================

        public DbSet<BusinessSector> BusinessSectors { get; set; } = null!;
        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Province> Provinces { get; set; } = null!;
        public DbSet<Entrepreneur> Entrepreneurs { get; set; } = null!;
        public DbSet<Education> Educations { get; set; } = null!;
        public DbSet<WorkshopMode> WorkshopModes { get; set; } = null!;
        public DbSet<CompanyType> CompanyTypes { get; set; } = null!;
        public DbSet<Workshop> Workshops { get; set; } = null!;
        public DbSet<EmploymentStatus> EmploymentStatuses { get; set; } = null!;
        public DbSet<EntrepreneurStatus> EntrepreneurStatuses { get; set; } = null!;
        public DbSet<MaritalStatus> MaritalStatuses { get; set; } = null!;
        public DbSet<Nationality> Nationalities { get; set; } = null!;
        public DbSet<FundingProposal> FundingProposals { get; set; } = null!;
        public DbSet<ProjectStatus> ProjectStatuses { get; set; } = null!;       
        public DbSet<EntrepreneurTrainingSession> EntrepreneurTrainingSessions { get; set; } = null!;
        public DbSet<TrainingModule> TrainingModules { get; set; } = null!;
        public DbSet<TrainingMode> TrainingModes { get; set; } = null!;
        public DbSet<WorkshopStatus> WorkshopStatuses { get; set; } = null!;
        public DbSet<TrainingStatus> TrainingStatuses { get; set; } = null!;
        public DbSet<TrainingSessionAttendance> TrainingSessionAttendances { get; set; } = null!;
        public DbSet<TrainingSession> TrainingSessions { get; set; } = null!;
        public DbSet<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = null!;
        public DbSet<WorkshopSession> WorkshopSessions { get; set; } = null!;
        public DbSet<WorkshopSessionAttendance> WorkshopSessionAttendances { get; set; } = null!;
        public DbSet<EntrepreneurLocation> EntrepreneurLocations { get; set; } = null!;
        public DbSet<CompanyLocation> CompanyLocation { get; set; } = null!;
        public DbSet<Spouse> Spouses { get; set; } = null!;
        public DbSet<EntrepreneurEntrepreneurStatus> EntrepreneurEntrepreneurStatuses { get; set; } = null!;
        public DbSet<FundingProposalProjectStatus> FundingProposalProjectStatuses { get; set; } = null!;
        public DbSet<Trainer> Trainers { get; set; } = null!;
        public DbSet<TrainerTrainingSession> TrainerTrainingSessions { get; set; } = null!;
        public DbSet<TrainerWorkshopSession> TrainerWorkshopSessions { get; set; } = null!;
        public DbSet<Psi> Psis { get; set; } = null!;
        public DbSet<LoginHistory> LoginHistories { get; set; } = null!;
        public DbSet<IpLoginAttempt> IpLoginAttempts { get; set; } = null!;
        public DbSet<BlacklistedToken> BlacklistedTokens { get; set; }


        // =========================
        // Configuration des modèles
        // =========================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation Many-to-One : Entrepreneur ↔ Province
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Province)
                .WithMany(p => p.Entrepreneurs)
                .HasForeignKey(e => e.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Many-to-One : Entrepreneur ↔ PSI
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Psi)
                .WithMany(p => p.Entrepreneurs)
                .HasForeignKey(e => e.PsiId)
                .IsRequired(false); // <-- indique que la relation est optionnelle
            
            // City unique par Province
            modelBuilder.Entity<City>()
                .HasIndex(c => new { c.CityName, c.ProvinceId })
                .IsUnique();

            // Relation Many-to-One : Entrepreneur ↔ Nationality
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Nationality)
                .WithMany(n => n.Entrepreneurs)
                .HasForeignKey(e => e.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Many-to-One : Company ↔ BusinessSector
            modelBuilder.Entity<Company>()
                .HasOne(c => c.BusinessSector)
                .WithMany(bs => bs.Companies)
                .HasForeignKey(c => c.SectorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Many-to-One : Company ↔ City
            modelBuilder.Entity<Company>()
                .HasOne(c => c.City)
                .WithMany() // pas de collection inverse, car entreprise seule
                .HasForeignKey(c => c.CityOfEstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);
        
            // Company ↔ Entrepreneur : 1..1
            modelBuilder.Entity<Company>()
                .HasOne(c => c.Entrepreneur)
                .WithOne(e => e.Company)
                .HasForeignKey<Company>(c => c.EntrepreneurId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<EntrepreneurLocation>(entity =>
            {
                entity.Property(e => e.EntrepreneurLocationLatitude).HasPrecision(9, 6);
                entity.Property(e => e.EntrepreneurLocationLongitude).HasPrecision(9, 6);
            });

            modelBuilder.Entity<CompanyLocation>(entity =>
            {
                entity.Property(e => e.CompanyLocationLatitude).HasPrecision(9, 6);
                entity.Property(e => e.CompanyLocationLongitude).HasPrecision(9, 6);
            });

            // Relation Many-to-One : Company ↔ CompanyType
            modelBuilder.Entity<Company>()
                .HasOne(c => c.CompanyType)
                .WithMany(ct => ct.Companies)
                .HasForeignKey(c => c.CompanyTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // EntrepreneurTrainingSession : clé composite Many-to-Many
            modelBuilder.Entity<EntrepreneurTrainingSession>()
                .HasKey(et => new { et.EntrepreneurId, et.TrainingSessionId });

            modelBuilder.Entity<EntrepreneurTrainingSession>()
                .HasOne(et => et.Entrepreneur)
                .WithMany(e => e.EntrepreneurTrainingSessions)
                .HasForeignKey(et => et.EntrepreneurId);

            modelBuilder.Entity<EntrepreneurTrainingSession>()
                .HasOne(et => et.TrainingSession)
                .WithMany(t => t.EntrepreneurTrainingSessions)
                .HasForeignKey(et => et.TrainingSessionId);

            // Entrepreneur ↔ FundingProposal : 1..1
            modelBuilder.Entity<FundingProposal>()
                .HasOne(fp => fp.Entrepreneur)
                .WithOne(e => e.FundingProposal)
                .HasForeignKey<FundingProposal>(fp => fp.EntrepreneurId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Many-to-One : Entrepreneur ↔ MaritalStatus
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.MaritalStatus)
                .WithMany(ms => ms.Entrepreneurs)
                .HasForeignKey(e => e.MaritalStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Many-to-One : Entrepreneur ↔ EmploymentStatus
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.EmploymentStatus)
                .WithMany(es => es.Entrepreneurs)
                .HasForeignKey(e => e.EmploymentStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Many-to-One : Entrepreneur ↔ Education
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Education)
                .WithMany(ed => ed.Entrepreneurs)
                .HasForeignKey(e => e.EducationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EntrepreneurTrainingSession>()
                .HasIndex(etm => new { etm.EntrepreneurId, etm.TrainingSessionId })
                .IsUnique();

            modelBuilder.Entity<TrainingSessionAttendance>()
                .HasOne(a => a.EntrepreneurTrainingSession)
                .WithMany(etm => etm.TrainingSessionAttendance)
                .HasForeignKey(a => new { a.EntrepreneurId, a.TrainingSessionId })
                .IsRequired();

            modelBuilder.Entity<WorkshopSessionAttendance>()
                .HasOne(a => a.EntrepreneurWorkshopSession)
                .WithMany(etm => etm.WorkshopSessionAttendance)
                .HasForeignKey(a => new { a.EntrepreneurId, a.WorkshopSessionId })
                .IsRequired();

            modelBuilder.Entity<EntrepreneurWorkshopSession>()
                .HasKey(e => new { e.EntrepreneurId, e.WorkshopSessionId });

            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.EntrepreneurLocation)
                .WithOne(l => l.Entrepreneur)
                .HasForeignKey<EntrepreneurLocation>(l => l.EntrepreneurId);

            modelBuilder.Entity<Company>()
                .HasOne(c => c.CompanyLocation)
                .WithOne(l => l.Company)
                .HasForeignKey<CompanyLocation>(l => l.CompanyId);

            modelBuilder.Entity<Entrepreneur>()
                .HasOne(c => c.Spouse)
                .WithOne()
                .HasForeignKey<Entrepreneur>(c => c.SpouseId);

            modelBuilder.Entity<EntrepreneurEntrepreneurStatus>()
                .HasKey(x => new { x.EntrepreneurId, x.EntrepreneurStatusId });

            modelBuilder.Entity<EntrepreneurEntrepreneurStatus>()
                .HasOne(x => x.Entrepreneur)
                .WithMany(x => x.EntrepreneurEntrepreneurStatuses)
                .HasForeignKey(x => x.EntrepreneurId);

            modelBuilder.Entity<EntrepreneurEntrepreneurStatus>()
                .HasOne(x => x.EntrepreneurStatus)
                .WithMany(x => x.EntrepreneurEntrepreneurStatus)
                .HasForeignKey(x => x.EntrepreneurStatusId);

            modelBuilder.Entity<EntrepreneurEntrepreneurStatus>()
                .HasIndex(x => new { x.EntrepreneurId, x.EntrepreneurStatusId })
                .IsUnique();

            modelBuilder.Entity<FundingProposalProjectStatus>()
                .HasKey(f => new { f.FundingProposalId, f.ProjectStatusId });

            modelBuilder.Entity<FundingProposalProjectStatus>()
                .HasOne(f => f.FundingProposal)
                .WithMany(fp => fp.FundingProposalProjectStatuses)
                .HasForeignKey(f => f.FundingProposalId);

            modelBuilder.Entity<FundingProposalProjectStatus>()
                .HasOne(f => f.ProjectStatus)
                .WithMany(ps => ps.FundingProposalProjectStatuses)
                .HasForeignKey(f => f.ProjectStatusId);

            modelBuilder.Entity<FundingProposalProjectStatus>()
                .HasIndex(x => new { x.ProjectStatusId, x.FundingProposalId })
                .IsUnique();

            // PK composite
            modelBuilder.Entity<TrainerTrainingSession>()
                .HasKey(x => new { x.TrainerId, x.TrainingSessionId });

            // Trainer relation
            modelBuilder.Entity<TrainerTrainingSession>()
                .HasOne(x => x.Trainer)
                .WithMany(t => t.TrainerTrainingSessions)
                .HasForeignKey(x => x.TrainerId);

            // TrainingSession relation
            modelBuilder.Entity<TrainerTrainingSession>()
                .HasOne(x => x.TrainingSession)
                .WithMany(ts => ts.TrainerTrainingSessions)
                .HasForeignKey(x => x.TrainingSessionId);

            // Optionnel : éviter doublons
            modelBuilder.Entity<TrainerTrainingSession>()
                .HasIndex(x => new { x.TrainerId, x.TrainingSessionId })
                .IsUnique();

            // PK composite
            modelBuilder.Entity<TrainerWorkshopSession>()
                .HasKey(x => new { x.TrainerId, x.WorkshopSessionId });

            // Trainer relation
            modelBuilder.Entity<TrainerWorkshopSession>()
                .HasOne(x => x.Trainer)
                .WithMany(t => t.TrainerWorkshopSessions)
                .HasForeignKey(x => x.TrainerId);

            // WorkshopSession relation
            modelBuilder.Entity<TrainerWorkshopSession>()
                .HasOne(x => x.WorkshopSession)
                .WithMany(ws => ws.TrainerWorkshopSessions)
                .HasForeignKey(x => x.WorkshopSessionId);

            // éviter doublons
            modelBuilder.Entity<TrainerWorkshopSession>()
                .HasIndex(x => new { x.TrainerId, x.WorkshopSessionId })
                .IsUnique();

            modelBuilder.Entity<Education>().HasData(
                new Education { EducationId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Graduat" },
                new Education { EducationId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Licence" },
                new Education { EducationId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Primaires" },
                new Education { EducationId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Autres" },
                new Education { EducationId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Diplôme d’État" },
                new Education { EducationId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a6"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EducationName = "Sans" }
            );

            modelBuilder.Entity<EmploymentStatus>().HasData(
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EmploymentStatusName = "Auto-entrepreneur" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EmploymentStatusName = "Chômeur" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EmploymentStatusName = "Employé" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EmploymentStatusName = "Etudiant" }
            );

            modelBuilder.Entity<MaritalStatus>().HasData(
                new MaritalStatus { MaritalStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), MaritalStatusName = "Célibataire" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), MaritalStatusName = "Divorcé·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), MaritalStatusName = "Marié·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), MaritalStatusName = "Séparé·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), MaritalStatusName = "Veuf·ve" }
            );

            modelBuilder.Entity<TrainingMode>().HasData(
                new TrainingMode { TrainingModeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingModeName = "In-person" },
                new TrainingMode { TrainingModeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingModeName = "Online" },
                new TrainingMode { TrainingModeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingModeName = "Hybrid" }
            );

            modelBuilder.Entity<WorkshopMode>().HasData(
                new WorkshopMode { WorkshopModeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopModeName = "In-person" },
                new WorkshopMode { WorkshopModeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopModeName = "Online" },
                new WorkshopMode { WorkshopModeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopModeName = "Hybrid" }
            );

            modelBuilder.Entity<WorkshopStatus>().HasData(
                new WorkshopStatus { WorkshopStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopStatusName = "Initiated" },
                new WorkshopStatus { WorkshopStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopStatusName = "In Progress" },
                new WorkshopStatus { WorkshopStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), WorkshopStatusName = "Completed" }
            );

            modelBuilder.Entity<TrainingStatus>().HasData(
                new TrainingStatus { TrainingStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingStatusName = "Initiated" },
                new TrainingStatus { TrainingStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingStatusName = "In Progress" },
                new TrainingStatus { TrainingStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), TrainingStatusName = "Completed" }
            );

            modelBuilder.Entity<CompanyType>().HasData(
                new CompanyType { CompanyTypeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Boutique" },
                new CompanyType { CompanyTypeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Commerce en ligne" },
                new CompanyType { CompanyTypeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Food truck" },
                new CompanyType { CompanyTypeId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Étalage" },
                new CompanyType { CompanyTypeId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Garage" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a6"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Imprimerie" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a8"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Pharmacie" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a7"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), CompanyTypeName = "Autre" }
            );

            modelBuilder.Entity<EntrepreneurStatus>().HasData(
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EntrepreneurStatusName = "Bank account opened" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EntrepreneurStatusName = "Certified" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EntrepreneurStatusName = "Trained" }, 
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EntrepreneurStatusName = "Approved" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), EntrepreneurStatusName = "Enrolled" }
            );

            modelBuilder.Entity<ProjectStatus>().HasData(
                new ProjectStatus { ProjectStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), ProjectStatusName = "Approved" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), ProjectStatusName = "Under review" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), ProjectStatusName = "Rejected" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), ProjectStatusName = "Submitted" }
            );

            modelBuilder.Entity<Nationality>().HasData(
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0001-4f6e-8c3d-111111111111"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Algérien / Algérienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0002-4f6e-8c3d-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Allemand / Allemande" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0003-4f6e-8c3d-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Américain / Américaine (États-Unis)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0004-4f6e-8c3d-444444444444"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Anglais / Anglaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0005-4f6e-8c3d-555555555555"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Angolais / Angolaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0006-4f6e-8c3d-666666666666"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Argentin / Argentine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0007-4f6e-8c3d-777777777777"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Australien / Australienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0008-4f6e-8c3d-888888888888"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Autrichien / Autrichienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0009-4f6e-8c3d-999999999999"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Bangladais / Bangladaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0010-4f6e-8c3d-101010101010"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Belge / Belge" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0011-4f6e-8c3d-111111111112"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Béninois / Béninoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0012-4f6e-8c3d-121212121212"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Botswanais / Botswanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0013-4f6e-8c3d-131313131313"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Brésilien / Brésilienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0014-4f6e-8c3d-141414141414"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Burundais / Burundaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0015-4f6e-8c3d-151515151515"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Burkinabé / Burkinabée" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0016-4f6e-8c3d-161616161616"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Cambodgien / Cambodgienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0017-4f6e-8c3d-171717171717"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Camerounais / Camerounaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0018-4f6e-8c3d-181818181818"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Canadien / Canadienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0019-4f6e-8c3d-191919191919"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Centrafricain / Centrafricaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0020-4f6e-8c3d-202020202020"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Chilien / Chilienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0021-4f6e-8c3d-212121212121"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Chinois / Chinoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0022-4f6e-8c3d-222222222223"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Colombien / Colombienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0023-4f6e-8c3d-232323232323"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Comorien / Comorienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0024-4f6e-8c3d-242424242424"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Congolais / Congolaise (Congo-Brazzaville)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0025-4f6e-8c3d-252525252525"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Congolais / Congolaise (RDC)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0026-4f6e-8c3d-262626262626"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Coréen / Coréenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0027-4f6e-8c3d-272727272727"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Cubain / Cubaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0028-4f6e-8c3d-282828282828"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Danois / Danoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0029-4f6e-8c3d-292929292929"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Djiboutien / Djiboutienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0030-4f6e-8c3d-303030303030"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Égyptien / Égyptienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0031-4f6e-8c3d-313131313131"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Émirati / Émiratie" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0032-4f6e-8c3d-323232323232"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Équatorien / Équatorienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0033-4f6e-8c3d-333333333334"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Espagnol / Espagnole" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0034-4f6e-8c3d-343434343434"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Éthiopien / Éthiopienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0035-4f6e-8c3d-353535353535"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Finlandais / Finlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0036-4f6e-8c3d-363636363636"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Fidjien / Fidjienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0037-4f6e-8c3d-373737373737"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Français / Française" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0038-4f6e-8c3d-383838383838"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Gabonais / Gabonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0039-4f6e-8c3d-393939393939"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Ghanéen / Ghanéenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0040-4f6e-8c3d-404040404040"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Grec / Grecque" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0041-4f6e-8c3d-414141414141"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Guinéen / Guinéenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0042-4f6e-8c3d-424242424242"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Haïtien / Haïtienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0043-4f6e-8c3d-434343434343"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Hongrois / Hongroise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0044-4f6e-8c3d-444444444445"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Indien / Indienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0045-4f6e-8c3d-454545454545"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Indonésien / Indonésienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0046-4f6e-8c3d-464646464646"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Irakien / Irakienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0047-4f6e-8c3d-474747474747"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Iranien / Iranienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0048-4f6e-8c3d-484848484848"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Irlandais / Irlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0049-4f6e-8c3d-494949494949"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Italien / Italienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0050-4f6e-8c3d-505050505050"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Ivoirien / Ivoirienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0051-4f6e-8c3d-515151515151"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Japonais / Japonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0052-4f6e-8c3d-525252525252"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Jordanien / Jordanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0053-4f6e-8c3d-535353535353"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Kenyan / Kényane" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0054-4f6e-8c3d-545454545454"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Koweïtien / Koweïtienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0055-4f6e-8c3d-555555555556"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Libanais / Libanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0056-4f6e-8c3d-565656565656"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Libyen / Libyenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0057-4f6e-8c3d-575757575757"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Malien / Malienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0058-4f6e-8c3d-585858585858"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Marocain / Marocaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0059-4f6e-8c3d-595959595959"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Mauritanien / Mauritanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0060-4f6e-8c3d-606060606060"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Malagasy / Malgache" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0061-4f6e-8c3d-616161616161"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Mexicain / Mexicaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0062-4f6e-8c3d-626262626262"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Mozambicain / Mozambicaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0063-4f6e-8c3d-636363636363"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Namibien / Namibienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0064-4f6e-8c3d-646464646464"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Néerlandais / Néerlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0065-4f6e-8c3d-656565656565"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Néo-Zélandais / Néo-Zélandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0066-4f6e-8c3d-666666666667"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Nigérian / Nigériane" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0067-4f6e-8c3d-676767676767"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Nigérien / Nigérienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0068-4f6e-8c3d-686868686868"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Norvégien / Norvégienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0069-4f6e-8c3d-696969696969"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Ougandais / Ougandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0070-4f6e-8c3d-707070707070"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Pakistanais / Pakistanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0071-4f6e-8c3d-717171717171"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Péruvien / Péruvienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0072-4f6e-8c3d-727272727272"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Philippin / Philippine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0073-4f6e-8c3d-737373737373"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Polonais / Polonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0074-4f6e-8c3d-747474747474"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Portugais / Portugaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0075-4f6e-8c3d-757575757575"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Qatarien / Qatarienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0076-4f6e-8c3d-767676767676"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Roumain / Roumaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0077-4f6e-8c3d-777777777778"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Russe / Russe" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0078-4f6e-8c3d-787878787878"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Rwandais / Rwandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0079-4f6e-8c3d-797979797979"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Saoudien / Saoudienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0080-4f6e-8c3d-808080808080"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Sénégalais / Sénégalaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0081-4f6e-8c3d-818181818181"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Serbe / Serbe" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0082-4f6e-8c3d-828282828282"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Somalien / Somalienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0083-4f6e-8c3d-838383838383"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Soudanais / Soudanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0084-4f6e-8c3d-848484848484"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Sud-Africain / Sud-Africaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0085-4f6e-8c3d-858585858585"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Suédois / Suédoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0086-4f6e-8c3d-868686868686"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Suisse / Suisse" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0087-4f6e-8c3d-878787878787"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Syrien / Syrienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0088-4f6e-8c3d-888888888889"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Tchadien / Tchadienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0089-4f6e-8c3d-898989898989"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Tanzanien / Tanzanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0090-4f6e-8c3d-909090909090"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Thaïlandais / Thaïlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0091-4f6e-8c3d-919191919191"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Togolais / Togolaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0092-4f6e-8c3d-929292929292"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Tunisien / Tunisienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0093-4f6e-8c3d-939393939393"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Turc / Turque" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0094-4f6e-8c3d-949494949494"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Ukrainien / Ukrainienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0095-4f6e-8c3d-959595959595"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Vénézuélien / Vénézuélienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0096-4f6e-8c3d-969696969696"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Vietnamien / Vietnamienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0097-4f6e-8c3d-979797979797"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Zambien / Zambienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0098-4f6e-8c3d-989898989898"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc), NationalityName = "Zimbabwéen / Zimbabwéenne" }
            );

            modelBuilder.Entity<Province>().HasData(
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0001-4f5e-8a1b-111111111111"), ProvinceName = "Bas-Uele", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0002-4f5e-8a1b-222222222222"), ProvinceName = "Équateur", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), ProvinceName = "Haut-Katanga", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0004-4f5e-8a1b-444444444444"), ProvinceName = "Haut-Lomami", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0005-4f5e-8a1b-555555555555"), ProvinceName = "Haut-Uele", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0006-4f5e-8a1b-666666666666"), ProvinceName = "Ituri", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0007-4f5e-8a1b-777777777777"), ProvinceName = "Kasaï", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0008-4f5e-8a1b-888888888888"), ProvinceName = "Kasaï-Central", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0009-4f5e-8a1b-999999999999"), ProvinceName = "Kasaï-Oriental", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0010-4f5e-8a1b-101010101010"), ProvinceName = "Kinshasa", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0011-4f5e-8a1b-111111111110"), ProvinceName = "Kongo-Central", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0012-4f5e-8a1b-121212121212"), ProvinceName = "Kwango", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0013-4f5e-8a1b-131313131313"), ProvinceName = "Kwilu", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0014-4f5e-8a1b-141414141414"), ProvinceName = "Lomami", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0015-4f5e-8a1b-151515151515"), ProvinceName = "Lualaba", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0016-4f5e-8a1b-161616161616"), ProvinceName = "Mai-Ndombe", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0017-4f5e-8a1b-171717171717"), ProvinceName = "Maniema", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0018-4f5e-8a1b-181818181818"), ProvinceName = "Mongala", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), ProvinceName = "Nord-Kivu", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0020-4f5e-8a1b-202020202020"), ProvinceName = "Nord-Ubangi", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0021-4f5e-8a1b-212121212121"), ProvinceName = "Sankuru", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), ProvinceName = "Sud-Kivu", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0023-4f5e-8a1b-232323232323"), ProvinceName = "Sud-Ubangi", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), ProvinceName = "Tanganyika", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), ProvinceName = "Tshopo", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), ProvinceName = "Tshuapa", CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) }
            );
           
        

            modelBuilder.Entity<City>().HasData(
                // Bas-Uele
                new City { CityId = Guid.Parse("b1b2c3d4-0001-4f5e-8a1b-111111111111"), CityName = "Buta", ProvinceId = Guid.Parse("a1b2c3d4-0001-4f5e-8a1b-111111111111"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0002-4f5e-8a1b-111111111112"), CityName = "Aketi", ProvinceId = Guid.Parse("a1b2c3d4-0001-4f5e-8a1b-111111111111"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Équateur
                new City { CityId = Guid.Parse("b1b2c3d4-0003-4f5e-8a1b-222222222223"), CityName = "Mbandaka", ProvinceId = Guid.Parse("a1b2c3d4-0002-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0004-4f5e-8a1b-222222222224"), CityName = "Gemena", ProvinceId = Guid.Parse("a1b2c3d4-0002-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0005-4f5e-8a1b-222222222225"), CityName = "Bosobolo", ProvinceId = Guid.Parse("a1b2c3d4-0002-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Haut-Katanga
                new City { CityId = Guid.Parse("b1b2c3d4-0006-4f5e-8a1b-333333333335"), CityName = "Lubumbashi", ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0007-4f5e-8a1b-333333333336"), CityName = "Likasi", ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0008-4f5e-8a1b-333333333337"), CityName = "Kolwezi", ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0009-4f5e-8a1b-333333333338"), CityName = "Kasumbalesa", ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Haut-Lomami
                new City { CityId = Guid.Parse("b1b2c3d4-0010-4f5e-8a1b-444444444447"), CityName = "Kamina", ProvinceId = Guid.Parse("a1b2c3d4-0004-4f5e-8a1b-444444444444"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0011-4f5e-8a1b-444444444448"), CityName = "Malemba-Nkulu", ProvinceId = Guid.Parse("a1b2c3d4-0004-4f5e-8a1b-444444444444"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Haut-Uele
                new City { CityId = Guid.Parse("b1b2c3d4-0012-4f5e-8a1b-555555555559"), CityName = "Isiro", ProvinceId = Guid.Parse("a1b2c3d4-0005-4f5e-8a1b-555555555555"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0013-4f5e-8a1b-555555555560"), CityName = "Wamba", ProvinceId = Guid.Parse("a1b2c3d4-0005-4f5e-8a1b-555555555555"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Ituri
                new City { CityId = Guid.Parse("b1b2c3d4-0014-4f5e-8a1b-666666666667"), CityName = "Bunia", ProvinceId = Guid.Parse("a1b2c3d4-0006-4f5e-8a1b-666666666666"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0015-4f5e-8a1b-666666666668"), CityName = "Aru", ProvinceId = Guid.Parse("a1b2c3d4-0006-4f5e-8a1b-666666666666"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0016-4f5e-8a1b-666666666669"), CityName = "Mahagi", ProvinceId = Guid.Parse("a1b2c3d4-0006-4f5e-8a1b-666666666666"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kasaï
                new City { CityId = Guid.Parse("b1b2c3d4-0017-4f5e-8a1b-777777777718"), CityName = "Tshikapa", ProvinceId = Guid.Parse("a1b2c3d4-0007-4f5e-8a1b-777777777777"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0018-4f5e-8a1b-777777777719"), CityName = "Ilebo", ProvinceId = Guid.Parse("a1b2c3d4-0007-4f5e-8a1b-777777777777"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kasaï-Central
                new City { CityId = Guid.Parse("b1b2c3d4-0019-4f5e-8a1b-888888888819"), CityName = "Kananga", ProvinceId = Guid.Parse("a1b2c3d4-0008-4f5e-8a1b-888888888888"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0020-4f5e-8a1b-888888888820"), CityName = "Luebo", ProvinceId = Guid.Parse("a1b2c3d4-0008-4f5e-8a1b-888888888888"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kasaï-Oriental
                new City { CityId = Guid.Parse("b1b2c3d4-0021-4f5e-8a1b-999999999920"), CityName = "Mbuji-Mayi", ProvinceId = Guid.Parse("a1b2c3d4-0009-4f5e-8a1b-999999999999"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0022-4f5e-8a1b-999999999921"), CityName = "Mwene-Ditu", ProvinceId = Guid.Parse("a1b2c3d4-0009-4f5e-8a1b-999999999999"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kinshasa
                new City { CityId = Guid.Parse("b1b2c3d4-0023-4f5e-8a1b-101010101011"), CityName = "Kinshasa", ProvinceId = Guid.Parse("a1b2c3d4-0010-4f5e-8a1b-101010101010"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kongo-Central
                new City { CityId = Guid.Parse("b1b2c3d4-0024-4f5e-8a1b-111111111112"), CityName = "Matadi", ProvinceId = Guid.Parse("a1b2c3d4-0011-4f5e-8a1b-111111111110"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0025-4f5e-8a1b-111111111113"), CityName = "Boma", ProvinceId = Guid.Parse("a1b2c3d4-0011-4f5e-8a1b-111111111110"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0026-4f5e-8a1b-111111111114"), CityName = "Moanda", ProvinceId = Guid.Parse("a1b2c3d4-0011-4f5e-8a1b-111111111110"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kwango
                new City { CityId = Guid.Parse("b1b2c3d4-0027-4f5e-8a1b-121212121213"), CityName = "Kenge", ProvinceId = Guid.Parse("a1b2c3d4-0012-4f5e-8a1b-121212121212"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0028-4f5e-8a1b-121212121214"), CityName = "Popokabaka", ProvinceId = Guid.Parse("a1b2c3d4-0012-4f5e-8a1b-121212121212"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Kwilu
                new City { CityId = Guid.Parse("b1b2c3d4-0029-4f5e-8a1b-131313131314"), CityName = "Bandundu", ProvinceId = Guid.Parse("a1b2c3d4-0013-4f5e-8a1b-131313131313"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0030-4f5e-8a1b-131313131315"), CityName = "Kikwit", ProvinceId = Guid.Parse("a1b2c3d4-0013-4f5e-8a1b-131313131313"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0031-4f5e-8a1b-131313131316"), CityName = "Idiofa", ProvinceId = Guid.Parse("a1b2c3d4-0013-4f5e-8a1b-131313131313"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                
                 // Lomami
                new City { CityId = Guid.Parse("b1b2c3d4-0032-4f5e-8a1b-141414141415"), CityName = "Kabinda", ProvinceId = Guid.Parse("a1b2c3d4-0014-4f5e-8a1b-141414141414"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0033-4f5e-8a1b-141414141416"), CityName = "Kamiji", ProvinceId = Guid.Parse("a1b2c3d4-0014-4f5e-8a1b-141414141414"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Lualaba
                new City { CityId = Guid.Parse("b1b2c3d4-0034-4f5e-8a1b-151515151517"), CityName = "Kolwezi", ProvinceId = Guid.Parse("a1b2c3d4-0015-4f5e-8a1b-151515151515"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0035-4f5e-8a1b-151515151518"), CityName = "Likasi", ProvinceId = Guid.Parse("a1b2c3d4-0015-4f5e-8a1b-151515151515"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Mai-Ndombe
                new City { CityId = Guid.Parse("b1b2c3d4-0036-4f5e-8a1b-161616161617"), CityName = "Inongo", ProvinceId = Guid.Parse("a1b2c3d4-0016-4f5e-8a1b-161616161616"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0037-4f5e-8a1b-161616161618"), CityName = "Kutu", ProvinceId = Guid.Parse("a1b2c3d4-0016-4f5e-8a1b-161616161616"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Maniema
                new City { CityId = Guid.Parse("b1b2c3d4-0038-4f5e-8a1b-171717171719"), CityName = "Kindu", ProvinceId = Guid.Parse("a1b2c3d4-0017-4f5e-8a1b-171717171717"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0039-4f5e-8a1b-171717171720"), CityName = "Pangi", ProvinceId = Guid.Parse("a1b2c3d4-0017-4f5e-8a1b-171717171717"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Mongala
                new City { CityId = Guid.Parse("b1b2c3d4-0040-4f5e-8a1b-181818181821"), CityName = "Lisala", ProvinceId = Guid.Parse("a1b2c3d4-0018-4f5e-8a1b-181818181818"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0041-4f5e-8a1b-181818181822"), CityName = "Bumba", ProvinceId = Guid.Parse("a1b2c3d4-0018-4f5e-8a1b-181818181818"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Nord-Kivu
                new City { CityId = Guid.Parse("b1b2c3d4-0042-4f5e-8a1b-191919191923"), CityName = "Goma", ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0043-4f5e-8a1b-191919191924"), CityName = "Beni", ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0044-4f5e-8a1b-191919191925"), CityName = "Butembo", ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0045-4f5e-8a1b-191919191926"), CityName = "Masisi", ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Nord-Ubangi
                new City { CityId = Guid.Parse("b1b2c3d4-0046-4f5e-8a1b-202020202021"), CityName = "Gbadolite", ProvinceId = Guid.Parse("a1b2c3d4-0020-4f5e-8a1b-202020202020"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0047-4f5e-8a1b-202020202022"), CityName = "Bosobolo", ProvinceId = Guid.Parse("a1b2c3d4-0020-4f5e-8a1b-202020202020"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Sankuru
                new City { CityId = Guid.Parse("b1b2c3d4-0048-4f5e-8a1b-212121212123"), CityName = "Lusambo", ProvinceId = Guid.Parse("a1b2c3d4-0021-4f5e-8a1b-212121212121"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0049-4f5e-8a1b-212121212124"), CityName = "Kole", ProvinceId = Guid.Parse("a1b2c3d4-0021-4f5e-8a1b-212121212121"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Sud-Kivu
                new City { CityId = Guid.Parse("b1b2c3d4-0050-4f5e-8a1b-222222222225"), CityName = "Bukavu", ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0051-4f5e-8a1b-222222222226"), CityName = "Uvira", ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0052-4f5e-8a1b-222222222227"), CityName = "Baraka", ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0053-4f5e-8a1b-222222222228"), CityName = "Fizi", ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Sud-Ubangi
                new City { CityId = Guid.Parse("b1b2c3d4-0054-4f5e-8a1b-232323232324"), CityName = "Gemena", ProvinceId = Guid.Parse("a1b2c3d4-0023-4f5e-8a1b-232323232323"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0055-4f5e-8a1b-232323232325"), CityName = "Libenge", ProvinceId = Guid.Parse("a1b2c3d4-0023-4f5e-8a1b-232323232323"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0056-4f5e-8a1b-232323232326"), CityName = "Zongo", ProvinceId = Guid.Parse("a1b2c3d4-0023-4f5e-8a1b-232323232323"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Tanganyika
                new City { CityId = Guid.Parse("b1b2c3d4-0047-4f5e-8a1b-202020202027"), CityName = "Kalemie", ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0048-4f5e-8a1b-202020202028"), CityName = "Kongolo", ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0049-4f5e-8a1b-202020202029"), CityName = "Manono", ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0050-4f5e-8a1b-202020202030"), CityName = "Nyunzu", ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Tshopo
                new City { CityId = Guid.Parse("b1b2c3d4-0057-4f5e-8a1b-262626262627"), CityName = "Kisangani", ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0058-4f5e-8a1b-262626262628"), CityName = "Ubundu", ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0059-4f5e-8a1b-262626262629"), CityName = "Isangi", ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0060-4f5e-8a1b-262626262630"), CityName = "Banalia", ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },

                // Tshuapa
                new City { CityId = Guid.Parse("b1b2c3d4-0061-4f5e-8a1b-262626262631"), CityName = "Boende", ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0062-4f5e-8a1b-262626262632"), CityName = "Bokungu", ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0063-4f5e-8a1b-262626262633"), CityName = "Djolu", ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) },
                new City { CityId = Guid.Parse("b1b2c3d4-0064-4f5e-8a1b-262626262634"), CityName = "Ikela", ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), CreatedAt = new DateTime(2026, 4, 16, 09, 30, 0, DateTimeKind.Utc) }
            );
        
        
        }
    }
}