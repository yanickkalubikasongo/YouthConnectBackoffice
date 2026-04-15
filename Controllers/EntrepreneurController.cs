/*using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Services;

[ApiController]
[Route("api/entrepreneurs")]
public class EntrepreneurController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly NotificationService _notificationService;

    public EntrepreneurController(AppDbContext context, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegistrationFormDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var StatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777");

        if (await _context.Companies.AnyAsync(c => c.CompanyName == dto.companyName))
            return Conflict(new { message = "Company already exists." });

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
            Entrepreneur = entrepreneur,
            CreatedAt = DateTime.UtcNow
        };

        _context.Entrepreneurs.Add(entrepreneur);
        _context.Companies.Add(company);

        var fundingProposal = new FundingProposal
        {
            FundingProposalName = dto.fundingProposalName,
            FundingProposalDescription = dto.fundingProposalDescription,
            EntrepreneurId = entrepreneur.EntrepreneurId,
            ProjectStatusId = firstStatusProject.ProjectStatusId,
            RequestedAmount = dto.requestedAmount,
            ProjectedJobs = dto.projectedJob,
            EstimatedRevenue = dto.estimatedRevenue,
            CreatedAt = DateTime.UtcNow
        };

        _context.FundingProposals.Add(fundingProposal);

        await _context.SaveChangesAsync();

        // APPEL NOTIFICATION SERVICE
        
        var (success, message) = await _notificationService.SendAsync(
        dto.emailEntrepreneur,
        "Votre inscription a été enregistrée avec succès.",
        "fr"
        );

        return Ok(new
        {
            message = success
                ? "Registration successful"
                : $"Registration successful but notification failed: {message}",
            emailSent = success,
            error = success ? null : message
        });
    }

    [HttpPatch("status")]
    public async Task<IActionResult> UpdateEntrepreneurStatus([FromBody] EntrepreneurUpdateFromDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var entrepreneur = await _context.Entrepreneurs
            .FirstOrDefaultAsync(e => e.EntrepreneurId == dto.entrepreneurId);

        if (entrepreneur == null)
            return NotFound(new { message = "Entrepreneur not found." });

        var statusExists = await _context.EntrepreneurStatuses
            .AnyAsync(s => s.EntrepreneurStatusId == dto.entrepreneurStatusId);

        if (!statusExists)
            return BadRequest(new { message = "Invalid status." });

        entrepreneur.EntrepreneurStatusId = dto.entrepreneurStatusId;
        entrepreneur.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Recharger avec navigation
        var result = await _context.Entrepreneurs
            .Where(e => e.EntrepreneurId == entrepreneur.EntrepreneurId)
            .Select(e => new
            {
                entrepreneurId = e.EntrepreneurId,
                firstName = e.FirstName,
                email = e.EmailEntrepreneur,
                statusId = e.EntrepreneurStatusId,
                statusName = e.EntrepreneurStatus.EntrepreneurStatusName
            })
            .FirstOrDefaultAsync();

        // =========================
        // ✅ ENVOI EMAIL (SAFE)
        // =========================
        if (result != null && !string.IsNullOrWhiteSpace(result.email))
        {
            try
            {
                var subject = "Mise à jour de votre statut";

                var body = $@"
                    <p>Bonjour <b>{result.firstName}</b>,</p>
                    <p>Votre statut a été mis à jour avec succès.</p>
                    <p><b>Nouveau statut :</b> {result.statusName}</p>
                    <br/>
                    <p>Merci.</p>
                ";

                await _notificationService.SendEmailAsync(
                    result.email,
                    subject,
                    body,
                    true
                );
            }
            catch (Exception ex)
            {
                // On ne casse pas l'API si email échoue
                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Error(ex, "Email statut failed for {Email}", result.email);
            }
        }

        return Ok(result);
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
                EntrepreneurStatus = new
                {
                    e.EntrepreneurStatus!.EntrepreneurStatusId,
                    e.EntrepreneurStatus!.EntrepreneurStatusName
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
                EntrepreneurStatus = new
                {
                    e.EntrepreneurStatus!.EntrepreneurStatusId,
                    e.EntrepreneurStatus!.EntrepreneurStatusName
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
                e.PhoneNumber,
                e.EmailEntrepreneur,

                EntrepreneurStatus = new
                {
                    e.EntrepreneurStatus!.EntrepreneurStatusId,
                    e.EntrepreneurStatus!.EntrepreneurStatusName
                },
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
}*/