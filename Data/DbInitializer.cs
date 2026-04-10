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

        public DbSet<Bank> Banks { get; set; } = null!;
        public DbSet<BusinessSector> BusinessSectors { get; set; } = null!;
        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Company> Companies { get; set; } = null!;
        public DbSet<Province> Provinces { get; set; } = null!;
        public DbSet<OwnershipType> OwnershipTypes { get; set; } = null!;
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
        public DbSet<WorkshopStatus> WorkshopStatus { get; set; } = null!;
        public DbSet<WorkshopStatus> TrainingStatus { get; set; } = null!;
        public DbSet<TrainingSessionAttendance> TrainingSessionAttendance { get; set; } = null!;
        public DbSet<TrainingSession> TrainingSessions { get; set; } = null!;
        public DbSet<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = null!;
        public DbSet<WorkshopSession> WorkshopSessions { get; set; } = null!;
        public DbSet<WorkshopSessionAttendance> WorkshopSessionAttendances { get; set; } = null!;


        // =========================
        // Configuration des modèles
        // =========================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Relation Many-to-One : Entrepreneur ↔ Province
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Province)
                .WithMany(p => p.Entrepreneurs)
                .HasForeignKey(e => e.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation auto-référencée (Spouse)
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Spouse)
                .WithOne()
                .HasForeignKey<Entrepreneur>(e => e.SpouseId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Entrepreneur>()
                .HasIndex(e => e.SpouseId)
                .IsUnique();
            
            // 🔹 City unique par Province
            modelBuilder.Entity<City>()
                .HasIndex(c => new { c.CityName, c.ProvinceId })
                .IsUnique();

            // 🔹 Relation Many-to-One : Entrepreneur ↔ Nationality
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Nationality)
                .WithMany(n => n.Entrepreneurs)
                .HasForeignKey(e => e.NationalityId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // 🔹 Relation Many-to-One : Company ↔ OwnershipType
            modelBuilder.Entity<Company>()
                .HasOne(c => c.OwnershipType)
                .WithMany(ot => ot.Companies)
                .HasForeignKey(c => c.OwnershipTypeId)
                .OnDelete(DeleteBehavior.Restrict);

             // 🔹 Relation Many-to-One : Company ↔ Bank
            modelBuilder.Entity<Company>()
                .HasOne(c => c.Bank)
                .WithMany(b => b.Companies)
                .HasForeignKey(c => c.BankId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation Many-to-One : Company ↔ BusinessSector
            modelBuilder.Entity<Company>()
                .HasOne(c => c.BusinessSector)
                .WithMany(bs => bs.Companies)
                .HasForeignKey(c => c.SectorId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation Many-to-One : Company ↔ City
            modelBuilder.Entity<Company>()
                .HasOne(c => c.City)
                .WithMany() // pas de collection inverse, car entreprise seule
                .HasForeignKey(c => c.CityOfEstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);
        
            // 🔹 Company ↔ Entrepreneur : 1..1
            modelBuilder.Entity<Company>()
                .HasOne(c => c.Entrepreneur)
                .WithOne(e => e.Company)
                .HasForeignKey<Company>(c => c.EntrepreneurId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 Relation Many-to-One : Company ↔ CompanyType
            modelBuilder.Entity<Company>()
                .HasOne(c => c.CompanyType)
                .WithMany(ct => ct.Companies)
                .HasForeignKey(c => c.CompanyTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 EntrepreneurTrainingSession : clé composite Many-to-Many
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

            // 🔹 Entrepreneur ↔ FundingProposal : 1..1
            modelBuilder.Entity<FundingProposal>()
                .HasOne(fp => fp.Entrepreneur)
                .WithOne(e => e.FundingProposal)
                .HasForeignKey<FundingProposal>(fp => fp.EntrepreneurId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔹 FundingProposal ↔ ProjectStatus : Many-to-One
            modelBuilder.Entity<FundingProposal>()
                .HasOne(fp => fp.ProjectStatus)
                .WithMany(ps => ps.FundingProposals)
                .HasForeignKey(fp => fp.ProjectStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation Many-to-One : Entrepreneur ↔ MaritalStatus
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.MaritalStatus)
                .WithMany(ms => ms.Entrepreneurs)
                .HasForeignKey(e => e.MaritalStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation Many-to-One : Entrepreneur ↔ EmploymentStatus
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.EmploymentStatus)
                .WithMany(es => es.Entrepreneurs)
                .HasForeignKey(e => e.EmploymentStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Relation Many-to-One : Entrepreneur ↔ Education
            modelBuilder.Entity<Entrepreneur>()
                .HasOne(e => e.Education)
                .WithMany(ed => ed.Entrepreneurs)
                .HasForeignKey(e => e.EducationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EntrepreneurTrainingSession>()
                .HasIndex(etm => new { etm.EntrepreneurId, etm.TrainingSessionId })
                .IsUnique();
/*
            modelBuilder.Entity<EntrepreneurWorkshop>()
                .HasIndex(etm => new { etm.EntrepreneurId, etm.WorkshopId })
                .IsUnique();

                // 🔹 EntrepreneurWorkshop : clé composite Many-to-Many
            modelBuilder.Entity<EntrepreneurSessionWorkshop>()
                .HasKey(ew => new { ew.EntrepreneurId, ew.WorkshopId });

            modelBuilder.Entity<EntrepreneurWorkshop>()
                .HasOne(ew => ew.Entrepreneur)
                .WithMany(e => e.EntrepreneurWorkshops)
                .HasForeignKey(ew => ew.EntrepreneurId);
                
            modelBuilder.Entity<EntrepreneurWorkshop>()
                .HasOne(ew => ew.Workshop)
                .WithMany(w => w.EntrepreneurWorkshops)
                .HasForeignKey(ew => ew.WorkshopId);
*/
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
/*
            modelBuilder.Entity<WorkshopSessionAttendance>()
                .HasOne(wa => wa.EntrepreneurWorkshopSession)
                .WithMany(ews => ews.WorkshopSessionAttendance) // Assure-toi que cette collection existe
                .HasForeignKey(wa => wa.EntrepreneurWorkshopSessionId)
                .OnDelete(DeleteBehavior.Cascade); // ou Restrict selon ton besoin
*/
            modelBuilder.Entity<EntrepreneurWorkshopSession>()
                .HasKey(e => new { e.EntrepreneurId, e.WorkshopSessionId });

            modelBuilder.Entity<Education>().HasData(
                new Education { EducationId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Graduat" },
                new Education { EducationId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Licence" },
                new Education { EducationId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Primaires" },
                new Education { EducationId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Autres" },
                new Education { EducationId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Diplôme d’État" },
                new Education { EducationId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a6"), CreatedAt =  DateOnly.FromDateTime(DateTime.UtcNow), EducationName = "Sans" }
            );

            modelBuilder.Entity<BusinessSector>().HasData(
                new BusinessSector { SectorId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), SectorName = "Commerce" },
                new BusinessSector { SectorId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), SectorName = "Services" },
                new BusinessSector { SectorId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), SectorName = "Production" }
            );

            modelBuilder.Entity<EmploymentStatus>().HasData(
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EmploymentStatusName = "Auto-entrepreneur" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EmploymentStatusName = "Chômeur" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EmploymentStatusName = "Employé" },
                new EmploymentStatus { EmploymentStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EmploymentStatusName = "Etudiant" }
            );

            modelBuilder.Entity<MaritalStatus>().HasData(
                new MaritalStatus { MaritalStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), MaritalStatusName = "Célibataire" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), MaritalStatusName = "Divorcé·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), MaritalStatusName = "Marié·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), MaritalStatusName = "Séparé·e" },
                new MaritalStatus { MaritalStatusId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), MaritalStatusName = "Veuf·ve" }
            );

            modelBuilder.Entity<OwnershipType>().HasData(
                new OwnershipType { OwnershipTypeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), OwnershipTypeName = "Collective" },
                new OwnershipType { OwnershipTypeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), OwnershipTypeName = "Individuelle" }
            );

            modelBuilder.Entity<TrainingMode>().HasData(
                new TrainingMode { TrainingModeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), TrainingModeName = "In-person" },
                new TrainingMode { TrainingModeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), TrainingModeName = "Online" },
                new TrainingMode { TrainingModeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), TrainingModeName = "Hybrid" }
            );

            modelBuilder.Entity<WorkshopMode>().HasData(
                new WorkshopMode { WorkshopModeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), WorkshopModeName = "In-person" },
                new WorkshopMode { WorkshopModeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), WorkshopModeName = "Online" },
                new WorkshopMode { WorkshopModeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), WorkshopModeName = "Hybrid" }
            );

            modelBuilder.Entity<WorkshopStatus>().HasData(
                new WorkshopStatus { WorkshopStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), WorkshopStatusName = "Terminé" },
                new WorkshopStatus { WorkshopStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), WorkshopStatusName = "En cours" }
            );

            modelBuilder.Entity<TrainingStatus>().HasData(
                new TrainingStatus { TrainingStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), TrainingStatusName = "Terminé" },
                new TrainingStatus { TrainingStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), TrainingStatusName = "En cours" }
            );

            modelBuilder.Entity<ProjectStatus>().HasData(
                new ProjectStatus { ProjectStatusId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), ProjectStatusName = "Approuvé" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), ProjectStatusName = "En revision" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), ProjectStatusName = "Rejeté" },
                new ProjectStatus { ProjectStatusId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), ProjectStatusName = "Soumis" }
            );

            modelBuilder.Entity<CompanyType>().HasData(
                new CompanyType { CompanyTypeId = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Boutique" },
                new CompanyType { CompanyTypeId = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Commerce en ligne" },
                new CompanyType { CompanyTypeId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Food truck" },
                new CompanyType { CompanyTypeId = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Étalage" },
                new CompanyType { CompanyTypeId = Guid.Parse("b9d6f9c6-5957-41c6-81ad-98dfe1f75c55"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Garage" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a6"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Imprimerie" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a8"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Pharmacie" },
                new CompanyType { CompanyTypeId = Guid.Parse("ea504c3e-231d-4711-af21-d5a687bcb2a7"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), CompanyTypeName = "Autre" }
            );

            modelBuilder.Entity<EntrepreneurStatus>().HasData(
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Approuvé" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Certifié" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Compte ouvert" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0004-4f5e-8b2c-444444444444"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Dossier soumis" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Formation compléte" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0006-4f5e-8b2c-666666666666"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Formation en cours" },
                new EntrepreneurStatus { EntrepreneurStatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), EntrepreneurStatusName = "Inscrit" }
            );

            modelBuilder.Entity<Nationality>().HasData(
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0001-4f6e-8c3d-111111111111"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Algérien / Algérienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0002-4f6e-8c3d-222222222222"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Allemand / Allemande" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0003-4f6e-8c3d-333333333333"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Américain / Américaine (États-Unis)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0004-4f6e-8c3d-444444444444"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Anglais / Anglaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0005-4f6e-8c3d-555555555555"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Angolais / Angolaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0006-4f6e-8c3d-666666666666"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Argentin / Argentine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0007-4f6e-8c3d-777777777777"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Australien / Australienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0008-4f6e-8c3d-888888888888"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Autrichien / Autrichienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0009-4f6e-8c3d-999999999999"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Bangladais / Bangladaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0010-4f6e-8c3d-101010101010"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Belge / Belge" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0011-4f6e-8c3d-111111111112"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Béninois / Béninoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0012-4f6e-8c3d-121212121212"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Botswanais / Botswanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0013-4f6e-8c3d-131313131313"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Brésilien / Brésilienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0014-4f6e-8c3d-141414141414"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Burundais / Burundaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0015-4f6e-8c3d-151515151515"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Burkinabé / Burkinabée" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0016-4f6e-8c3d-161616161616"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Cambodgien / Cambodgienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0017-4f6e-8c3d-171717171717"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Camerounais / Camerounaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0018-4f6e-8c3d-181818181818"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Canadien / Canadienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0019-4f6e-8c3d-191919191919"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Centrafricain / Centrafricaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0020-4f6e-8c3d-202020202020"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Chilien / Chilienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0021-4f6e-8c3d-212121212121"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Chinois / Chinoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0022-4f6e-8c3d-222222222223"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Colombien / Colombienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0023-4f6e-8c3d-232323232323"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Comorien / Comorienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0024-4f6e-8c3d-242424242424"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Congolais / Congolaise (Congo-Brazzaville)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0025-4f6e-8c3d-252525252525"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Congolais / Congolaise (RDC)" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0026-4f6e-8c3d-262626262626"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Coréen / Coréenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0027-4f6e-8c3d-272727272727"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Cubain / Cubaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0028-4f6e-8c3d-282828282828"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Danois / Danoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0029-4f6e-8c3d-292929292929"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Djiboutien / Djiboutienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0030-4f6e-8c3d-303030303030"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Égyptien / Égyptienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0031-4f6e-8c3d-313131313131"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Émirati / Émiratie" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0032-4f6e-8c3d-323232323232"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Équatorien / Équatorienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0033-4f6e-8c3d-333333333334"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Espagnol / Espagnole" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0034-4f6e-8c3d-343434343434"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Éthiopien / Éthiopienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0035-4f6e-8c3d-353535353535"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Finlandais / Finlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0036-4f6e-8c3d-363636363636"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Fidjien / Fidjienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0037-4f6e-8c3d-373737373737"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Français / Française" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0038-4f6e-8c3d-383838383838"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Gabonais / Gabonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0039-4f6e-8c3d-393939393939"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Ghanéen / Ghanéenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0040-4f6e-8c3d-404040404040"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Grec / Grecque" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0041-4f6e-8c3d-414141414141"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Guinéen / Guinéenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0042-4f6e-8c3d-424242424242"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Haïtien / Haïtienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0043-4f6e-8c3d-434343434343"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Hongrois / Hongroise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0044-4f6e-8c3d-444444444445"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Indien / Indienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0045-4f6e-8c3d-454545454545"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Indonésien / Indonésienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0046-4f6e-8c3d-464646464646"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Irakien / Irakienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0047-4f6e-8c3d-474747474747"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Iranien / Iranienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0048-4f6e-8c3d-484848484848"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Irlandais / Irlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0049-4f6e-8c3d-494949494949"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Italien / Italienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0050-4f6e-8c3d-505050505050"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Ivoirien / Ivoirienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0051-4f6e-8c3d-515151515151"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Japonais / Japonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0052-4f6e-8c3d-525252525252"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Jordanien / Jordanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0053-4f6e-8c3d-535353535353"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Kenyan / Kényane" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0054-4f6e-8c3d-545454545454"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Koweïtien / Koweïtienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0055-4f6e-8c3d-555555555556"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Libanais / Libanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0056-4f6e-8c3d-565656565656"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Libyen / Libyenne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0057-4f6e-8c3d-575757575757"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Malien / Malienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0058-4f6e-8c3d-585858585858"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Marocain / Marocaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0059-4f6e-8c3d-595959595959"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Mauritanien / Mauritanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0060-4f6e-8c3d-606060606060"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Malagasy / Malgache" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0061-4f6e-8c3d-616161616161"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Mexicain / Mexicaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0062-4f6e-8c3d-626262626262"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Mozambicain / Mozambicaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0063-4f6e-8c3d-636363636363"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Namibien / Namibienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0064-4f6e-8c3d-646464646464"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Néerlandais / Néerlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0065-4f6e-8c3d-656565656565"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Néo-Zélandais / Néo-Zélandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0066-4f6e-8c3d-666666666667"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Nigérian / Nigériane" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0067-4f6e-8c3d-676767676767"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Nigérien / Nigérienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0068-4f6e-8c3d-686868686868"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Norvégien / Norvégienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0069-4f6e-8c3d-696969696969"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Ougandais / Ougandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0070-4f6e-8c3d-707070707070"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Pakistanais / Pakistanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0071-4f6e-8c3d-717171717171"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Péruvien / Péruvienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0072-4f6e-8c3d-727272727272"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Philippin / Philippine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0073-4f6e-8c3d-737373737373"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Polonais / Polonaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0074-4f6e-8c3d-747474747474"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Portugais / Portugaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0075-4f6e-8c3d-757575757575"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Qatarien / Qatarienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0076-4f6e-8c3d-767676767676"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Roumain / Roumaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0077-4f6e-8c3d-777777777778"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Russe / Russe" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0078-4f6e-8c3d-787878787878"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Rwandais / Rwandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0079-4f6e-8c3d-797979797979"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Saoudien / Saoudienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0080-4f6e-8c3d-808080808080"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Sénégalais / Sénégalaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0081-4f6e-8c3d-818181818181"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Serbe / Serbe" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0082-4f6e-8c3d-828282828282"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Somalien / Somalienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0083-4f6e-8c3d-838383838383"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Soudanais / Soudanaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0084-4f6e-8c3d-848484848484"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Sud-Africain / Sud-Africaine" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0085-4f6e-8c3d-858585858585"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Suédois / Suédoise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0086-4f6e-8c3d-868686868686"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Suisse / Suisse" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0087-4f6e-8c3d-878787878787"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Syrien / Syrienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0088-4f6e-8c3d-888888888889"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Tchadien / Tchadienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0089-4f6e-8c3d-898989898989"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Tanzanien / Tanzanienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0090-4f6e-8c3d-909090909090"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Thaïlandais / Thaïlandaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0091-4f6e-8c3d-919191919191"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Togolais / Togolaise" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0092-4f6e-8c3d-929292929292"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Tunisien / Tunisienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0093-4f6e-8c3d-939393939393"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Turc / Turque" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0094-4f6e-8c3d-949494949494"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Ukrainien / Ukrainienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0095-4f6e-8c3d-959595959595"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Vénézuélien / Vénézuélienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0096-4f6e-8c3d-969696969696"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Vietnamien / Vietnamienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0097-4f6e-8c3d-979797979797"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Zambien / Zambienne" },
                new Nationality { NationalityId = Guid.Parse("3a1b4c5d-0098-4f6e-8c3d-989898989898"), CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow), NationalityName = "Zimbabwéen / Zimbabwéenne" }
            );

            modelBuilder.Entity<Province>().HasData(
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0001-4f5e-8a1b-111111111111"), ProvinceName = "Bas-Uele", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0002-4f5e-8a1b-222222222222"), ProvinceName = "Équateur", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0003-4f5e-8a1b-333333333333"), ProvinceName = "Haut-Katanga", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0004-4f5e-8a1b-444444444444"), ProvinceName = "Haut-Lomami", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0005-4f5e-8a1b-555555555555"), ProvinceName = "Haut-Uele", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0006-4f5e-8a1b-666666666666"), ProvinceName = "Ituri", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0007-4f5e-8a1b-777777777777"), ProvinceName = "Kasaï", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0008-4f5e-8a1b-888888888888"), ProvinceName = "Kasaï-Central", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0009-4f5e-8a1b-999999999999"), ProvinceName = "Kasaï-Oriental", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0010-4f5e-8a1b-101010101010"), ProvinceName = "Kinshasa", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0011-4f5e-8a1b-111111111110"), ProvinceName = "Kongo-Central", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0012-4f5e-8a1b-121212121212"), ProvinceName = "Kwango", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0013-4f5e-8a1b-131313131313"), ProvinceName = "Kwilu", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0014-4f5e-8a1b-141414141414"), ProvinceName = "Lomami", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0015-4f5e-8a1b-151515151515"), ProvinceName = "Lualaba", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0016-4f5e-8a1b-161616161616"), ProvinceName = "Mai-Ndombe", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0017-4f5e-8a1b-171717171717"), ProvinceName = "Maniema", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0018-4f5e-8a1b-181818181818"), ProvinceName = "Mongala", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0019-4f5e-8a1b-191919191919"), ProvinceName = "Nord-Kivu", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0020-4f5e-8a1b-202020202020"), ProvinceName = "Nord-Ubangi", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0021-4f5e-8a1b-212121212121"), ProvinceName = "Sankuru", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0022-4f5e-8a1b-222222222222"), ProvinceName = "Sud-Kivu", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0023-4f5e-8a1b-232323232323"), ProvinceName = "Sud-Ubangi", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0024-4f5e-8a1b-242424242424"), ProvinceName = "Tanganyika", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0025-4f5e-8a1b-252525252525"), ProvinceName = "Tshopo", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) },
                new Province { ProvinceId = Guid.Parse("a1b2c3d4-0026-4f5e-8a1b-262626262626"), ProvinceName = "Tshuapa", CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow) }
            );

        }
    }
}