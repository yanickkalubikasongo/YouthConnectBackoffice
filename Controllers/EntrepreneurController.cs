using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/entrepreneurs")]
public class EntrepreneurController : ControllerBase
{
    private readonly AppDbContext _context;

    public EntrepreneurController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("training-module-attendance")]
    public async Task<IActionResult> TrainingSessionAttendance([FromBody] TrainingModuleAttendanceFromDto dto)
    {
        // Validation automatique grâce à [ApiController] + [Required]
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier que l'entrepreneur existe
        var entrepreneur = await _context.Entrepreneurs
            .FirstOrDefaultAsync(e => e.EntrepreneurId == dto.entrepreneurId);
        if (entrepreneur == null)
            return NotFound($"Entrepreneur with Id {dto.entrepreneurId} not found.");

        // Vérifier que le module de formation existe
        var module = await _context.TrainingModules
            .FirstOrDefaultAsync(tm => tm.TrainingModuleId == dto.trainingModuleId);
        if (module == null)
            return NotFound($"Training module with Id {dto.trainingModuleId} not found.");

        // Vérifier que l'entrepreneur est inscrit à ce module
        var enrollment = await _context.EntrepreneurTrainingSessions
            .FirstOrDefaultAsync(etm => etm.EntrepreneurId == dto.entrepreneurId 
                                        && etm.TrainingSessionId == dto.trainingModuleId);
        if (enrollment == null)
            return BadRequest("Entrepreneur is not enrolled in this training module.");

        // Créer la présence
        var attendance = new TrainingSessionAttendance
        {
            EntrepreneurId = dto.entrepreneurId,
            TrainingSessionId = dto.trainingModuleId,
            IsPresent = dto.isPresent,
            Date = dto.date,
            Minutes = dto.minutes,
            EntrepreneurTrainingSession = enrollment // Relation obligatoire, non-nullable
        };

        // Ajouter et sauvegarder
        _context.Set<TrainingSessionAttendance>().Add(attendance);
        await _context.SaveChangesAsync();

        return Ok(new 
        { 
            Message = "Attendance recorded successfully.", 
            attendanceId = attendance.AttendanceId 
        });
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegistrationFormDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var StatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777");

        // Vérifier si l'entreprise existe déjà
        if (await _context.Companies.AnyAsync(c => c.CompanyName == dto.companyName))
            return Conflict(new { message = "Company already exists." });

        // Récupérer le premier statut d'entrepreneur si aucun n'est passé
        var firstStatusEntrepreneur = await _context.EntrepreneurStatuses
                                        .OrderBy(s => s.EntrepreneurStatusName)
                                        .FirstOrDefaultAsync();

        var firstStatusProject = await _context.ProjectStatuses
                                        .OrderBy(s => s.ProjectStatusName)
                                        .FirstOrDefaultAsync();

         var firstStatusCompany = await _context.CompanyTypes
                                        .OrderBy(s => s.CompanyTypeName)
                                        .FirstOrDefaultAsync();

        if (firstStatusEntrepreneur == null)
            return BadRequest("Aucun statut d'entrepreneur n'est défini en base.");

        if (firstStatusProject == null)
            return BadRequest("Aucun statut du projet n'est défini en base.");

        if (firstStatusCompany == null)
            return BadRequest("Aucun statut du projet n'est défini en base.");

        // Créer l'entité Entrepreneur
        var entrepreneur = new Entrepreneur
        {
            FirstName = dto.firstName,
            LastName = dto.lastName,
            MiddleName = dto.middleName,
            Nickname = dto.nickname,
            GenderEntrepreneur = dto.gender,
            EducationId = dto.education,
            MaritalStatusId = dto.maritalStatus,
            ProvinceId = dto.provinceId,
            EntrepreneurStatusId = StatusId,
            NationalityId = dto.nationality,
            AddressEntrepreneur = dto.addressEntrepreneur,
            DependentsCount = dto.DependentsCount,
            PhoneNumber = dto.phoneNumber,
            EmploymentStatusId = dto.employmentStatus,
            FaxNumber = dto.faxNumber,
            EntrepreneurItinerary = dto.itineraryEntrepreneur,
            EmailEntrepreneur = dto.emailEntrepreneur,
            CreatedAt = DateTime.UtcNow
        };

        // Créer l'entité Company liée
        var company = new Company
        {
            CompanyName = dto.companyName,
            BusinessActivity = dto.businessActivity,
            SectorId = dto.sector,
            OtherName = dto.otherName,
            Acronym = dto.acronym,
            CompanyAddress = dto.companyAddress,
            AddressReference = dto.addressReference,
            CompanyItinerary = dto.companyItinerary,
            AddressUpdatedAt = dto.addressUpdatedAt,
            YearOfCreation = dto.yearOfCreation,
            CompanyTypeId = firstStatusCompany.CompanyTypeId,
            CityOfEstablishmentId = dto.cityOfEstablishment,
            EmployeeCount = dto.employeeCount,
            OwnershipTypeId = dto.ownershipType,
            BankId = dto.bank,
            TaxNumber = dto.taxNumber,
            RegistrationNumber = dto.registrationNumber,
            Entrepreneur = entrepreneur, // Lier au Entrepreneur
            CreatedAt = DateTime.UtcNow
        };

        // Ajouter les entités à la base
        _context.Entrepreneurs.Add(entrepreneur);
        _context.Companies.Add(company);

        // Créer le FundingProposal après que Entrepreneur ait un ID
        var fundingProposal = new FundingProposal
        {
            FundingProposalName = dto.fundingProposalName,
            FundingProposalDescription = dto.fundingProposalDescription,
            EntrepreneurId = entrepreneur.EntrepreneurId, // EF Core gère les IDs automatiquement
            ProjectStatusId = firstStatusProject.ProjectStatusId,
            RequestedAmount = dto.requestedAmount,
            ProjectedJobs = dto.projectedJob,
            EstimatedRevenue = dto.estimatedRevenue,
            CreatedAt = DateTime.UtcNow
        };

        _context.FundingProposals.Add(fundingProposal);

        // 🔹 Sauvegarder les changements en async
        await _context.SaveChangesAsync();

        return Ok(new { message = "Registration successful" });
    }

    [HttpPatch("certification")]
    public async Task<IActionResult> UpdateEntrepreneurCertification([FromBody] EntrepreneurUpdateFromDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entrepreneur = await _context.Entrepreneurs
            .FirstOrDefaultAsync(e => e.EntrepreneurId == dto.entrepreneurId);

        if (entrepreneur == null)
            return NotFound(new { message = "Entrepreneur not found." });

        // GUID du statut Certified
        var certifiedStatusId = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222");

        // Vérifier si déjà certifié
        if (entrepreneur.EntrepreneurStatusId == certifiedStatusId && dto.certified)
        {
            return BadRequest(new
            {
                message = "Entrepreneur is already certified."
            });
        }

        // Mise à jour du statut
        if (dto.certified)
        {
            entrepreneur.EntrepreneurStatusId = certifiedStatusId;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return StatusCode(500, new
            {
                message = "Failed to update entrepreneur.",
                details = ex.Message
            });
        }

        return Ok(new
        {
            message = "Entrepreneur certification updated successfully.",
            entrepreneurId = entrepreneur.EntrepreneurId,
            statusId = entrepreneur.EntrepreneurStatusId
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var entrepreneur = _context.Entrepreneurs
            .Where(e => e.EntrepreneurId == id)
            .Select(e => new
            {
                // ENTREPRENEUR
                e.EntrepreneurId,
                e.FirstName,
                e.LastName,
                e.MiddleName,
                e.Nickname,
                e.GenderEntrepreneur,
                e.PhoneNumber,
                e.EmailEntrepreneur,
                e.DependentsCount,
                e.FaxNumber,
                e.EntrepreneurItinerary,

                // RELATIONS
                Education = new
                {
                    e.Education!.EducationId,
                    e.Education!.EducationName
                },
                MaritalStatus = new
                {
                    e.MaritalStatus!.MaritalStatusId,
                    e.MaritalStatus!.MaritalStatusName
                },
                Province = new
                {
                    e.Province!.ProvinceId,
                    e.Province!.ProvinceName
                },
                Nationality = new
                {
                    e.Nationality!.NationalityId,
                    e.Nationality!.NationalityName
                },
                EmploymentStatus = new
                {
                    e.EmploymentStatus!.EmploymentStatusId,
                    e.EmploymentStatus!.EmploymentStatusName
                },

                // COMPANY
                Company = new
                {
                    e.Company!.CompanyId,
                    e.Company!.CompanyName,
                    e.Company!.BusinessActivity,
                    e.Company!.OtherName,
                    e.Company!.CompanyAddress,
                    e.Company!.AddressReference,
                    e.Company!.CompanyItinerary,
                    e.Company!.AddressUpdatedAt,
                    e.Company!.YearOfCreation,
                    e.Company!.EmployeeCount,
                    e.Company!.TaxNumber,
                    e.Company!.RegistrationNumber,

                    BusinessSector = new
                    {
                        e.Company!.BusinessSector!.SectorId,
                        e.Company!.BusinessSector!.SectorName
                    },
                    Bank = new
                    {
                        e.Company!.Bank!.BankId,
                        e.Company!.Bank!.BankName
                    },
                    OwnershipType = new
                    {
                        e.Company!.OwnershipType!.OwnershipTypeId,
                        e.Company!.OwnershipType!.OwnershipTypeName
                    },
                    City = new
                    {
                        e.Company!.City!.CityId,
                        e.Company!.City!.CityName
                    }
                },
                FundingProposal = new 
                {
                    e.FundingProposal!.EstimatedRevenue,
                    e.FundingProposal!.FundingProposalDescription,
                    e.FundingProposal!.FundingProposalId,
                    e.FundingProposal!.FundingProposalName,
                    e.FundingProposal!.ProjectedJobs,
                    e.FundingProposal!.RequestedAmount
                }
            })
            .FirstOrDefault();

        if (entrepreneur == null)
            return NotFound(new { message = "Entrepreneur not found." });

        return Ok(entrepreneur);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var entrepreneurs = _context.Entrepreneurs
            .Select(e => new
            {
                // ENTREPRENEUR
                e.EntrepreneurId,
                e.FirstName,
                e.LastName,
                e.MiddleName,
                e.Nickname,
                e.GenderEntrepreneur,
                e.PhoneNumber,
                e.EmailEntrepreneur,
                e.DependentsCount,
                e.FaxNumber,
                e.EntrepreneurItinerary,

                // RELATIONS
                Education = new
                {
                    e.Education!.EducationId,
                    e.Education!.EducationName
                },
                MaritalStatus = new
                {
                    e.MaritalStatus!.MaritalStatusId,
                    e.MaritalStatus!.MaritalStatusName
                },
                Province = new
                {
                    e.Province!.ProvinceId,
                    e.Province!.ProvinceName
                },
                Nationality = new
                {
                    e.Nationality!.NationalityId,
                    e.Nationality!.NationalityName
                },
                EmploymentStatus = new
                {
                    e.EmploymentStatus!.EmploymentStatusId,
                    e.EmploymentStatus!.EmploymentStatusName
                },

                // COMPANY
                Company = new
                {
                    e.Company!.CompanyId,
                    e.Company!.CompanyName,
                    e.Company!.BusinessActivity,
                    e.Company!.OtherName,
                    e.Company!.CompanyAddress,
                    e.Company!.AddressReference,
                    e.Company!.CompanyItinerary,
                    e.Company!.AddressUpdatedAt,
                    e.Company!.YearOfCreation,
                    e.Company!.EmployeeCount,
                    e.Company!.TaxNumber,
                    e.Company!.RegistrationNumber,

                    BusinessSector = new
                    {
                        e.Company!.BusinessSector!.SectorId,
                        e.Company!.BusinessSector!.SectorName
                    },
                    Bank = new
                    {
                        e.Company!.Bank!.BankId,
                        e.Company!.Bank!.BankName
                    },
                    OwnershipType = new
                    {
                        e.Company!.OwnershipType!.OwnershipTypeId,
                        e.Company!.OwnershipType!.OwnershipTypeName
                    },
                    City = new
                    {
                        e.Company!.City!.CityId,
                        e.Company!.City!.CityName
                    }
                },
                FundingProposal = new 
                {
                    e.FundingProposal!.EstimatedRevenue,
                    e.FundingProposal!.FundingProposalDescription,
                    e.FundingProposal!.FundingProposalId,
                    e.FundingProposal!.FundingProposalName,
                    e.FundingProposal!.ProjectedJobs,
                    e.FundingProposal!.RequestedAmount
                }
            })
            .ToList();

        return Ok(entrepreneurs);
    }

    [HttpGet("{id}/training")]
    public async Task<IActionResult> GetEntrepreneurWithTrainings(Guid id)
    {
        var entrepreneur = await _context.Entrepreneurs
            .Where(e => e.EntrepreneurId == id)
            .Select(e => new
            {
                e.EntrepreneurId,
                e.FirstName,
                e.LastName,
                e.MiddleName,
                e.Nickname,
                e.PhoneNumber,
                e.EmailEntrepreneur,

                FundingProposal = new 
                {
                    e.FundingProposal!.EstimatedRevenue,
                    e.FundingProposal!.FundingProposalDescription,
                    e.FundingProposal!.FundingProposalId,
                    e.FundingProposal!.FundingProposalName,
                    e.FundingProposal!.ProjectedJobs,
                    e.FundingProposal!.RequestedAmount
                },
                
                Trainings = e.EntrepreneurTrainingSessions
                    .Select(etm => new
                    {
                        etm.TrainingSessionId,
                        ModuleTitle = etm.TrainingSession.TrainingModule.TrainingTitle
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (entrepreneur == null)
            return NotFound("Entrepreneur not found.");

        return Ok(entrepreneur);
    }
}