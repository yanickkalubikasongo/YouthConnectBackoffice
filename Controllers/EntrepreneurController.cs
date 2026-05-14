using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.DTOs;
using EquityYouthApp.Models;
using EquityYouthApp.Data;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/entrepreneurs")]
public class EntrepreneurController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly NotificationService _notificationService;
    private readonly IConfiguration _configuration;

    public EntrepreneurController(AppDbContext context,IConfiguration configuration, NotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
        _configuration = configuration;
    }

    //[Authorize(Policy = "EntrepreneurCreate")]
    [HttpPost]
    public async Task<IActionResult> RegisterMultiple([FromBody] MultiRegistrationFormDto dto)
    {
        var entrepreneurStatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777");
        var marriedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"); // Marié

        var results = new List<object>();
        var emailsToSend = new List<(string Email, string Name)>(); // Liste pour les emails après insertion

        foreach (var item in dto.Entrepreneurs)
        {
            var errors = new Dictionary<string, string[]>();

            // Validation du DTO
            var context = new ValidationContext(item);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(item, context, validationResults, true))
            {
                errors = validationResults
                    .GroupBy(e => e.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage!).ToArray());

                results.Add(new { success = false, message = "Erreur de validation", errors });
                continue;
            }

            // Vérification de l'existence de l'entreprise
            if (await _context.Companies.AnyAsync(c => c.CompanyName == item.companyName))
            {
                results.Add(new { success = false, message = $"L'entreprise '{item.companyName}' existe déjà." });
                continue;
            }

            // Vérification du secteur
            if (!await _context.BusinessSectors.AnyAsync(b => b.SectorId == item.sector))
            {
                results.Add(new { success = false, message = $"Secteur invalide pour l'entreprise '{item.companyName}'." });
                continue;
            }

            // Vérification de la ville
            if (!await _context.Cities.AnyAsync(c => c.CityId == item.cityOfEstablishment))
            {
                results.Add(new { success = false, message = $"Ville invalide pour l'entreprise '{item.companyName}'." });
                continue;
            }

            // Vérification du type d'entreprise
            if (!await _context.CompanyTypes.AnyAsync(ct => ct.CompanyTypeId == item.companyType))
            {
                results.Add(new { success = false, message = $"Type d'entreprise invalide pour '{item.companyName}'." });
                continue;
            }

            // Vérification du nom du conjoint
            Spouse? spouse = null;
            if (item.maritalStatus == marriedStatusId)
            {
                if (string.IsNullOrWhiteSpace(item.spouseFullName))
                {
                    results.Add(new { success = false, message = $"Le nom du conjoint est obligatoire pour '{item.firstName} {item.lastName}'." });
                    continue;
                }

                spouse = new Spouse { SpouseFullName = item.spouseFullName };
            }

            var entrepreneur = new Entrepreneur
            {
                PsiId = item.responsible,
                FirstName = item.firstName,
                LastName = item.lastName,
                GenderEntrepreneur = item.gender,
                EducationId = item.education,
                Spouse = spouse,
                MaritalStatusId = item.maritalStatus,
                ProvinceId = item.provinceId,
                NationalityId = item.nationality,
                AddressEntrepreneur = item.addressEntrepreneur,
                PhoneNumber = item.phoneNumber,
                EmploymentStatusId = item.employmentStatus,
                EmailEntrepreneur = item.emailEntrepreneur,
                EntrepreneurLocation = new EntrepreneurLocation
                {
                    EntrepreneurLocationLatitude = item.entrepreneurLocationLatitude,
                    EntrepreneurLocationLongitude = item.entrepreneurLocationLongitude,
                    EntrepreneurLocationAddress = item.addressEntrepreneur
                }
            };

            var company = new Company
            {
                CompanyName = item.companyName,
                BusinessActivity = item.businessActivity,
                SectorId = item.sector,
                AddressReference = item.addressReference,
                YearOfCreation = item.yearOfCreation,
                CompanyTypeId = item.companyType,
                CityOfEstablishmentId = item.cityOfEstablishment,
                EmployeeCount = item.employeeCount,
                Entrepreneur = entrepreneur,
                CompanyLocation = new CompanyLocation
                {
                    CompanyLocationLatitude = item.companyLocationLatitude,
                    CompanyLocationLongitude = item.companyLocationLongitude,
                    CompanyLocationAddress = item.companyAddress
                }
            };

            var entrepreneurStatus = new EntrepreneurEntrepreneurStatus
            {
                EntrepreneurId = entrepreneur.EntrepreneurId,
                EntrepreneurStatusId = entrepreneurStatusId,
                IsActive = true,
                AssignedAt = DateTime.UtcNow
            };

            _context.EntrepreneurEntrepreneurStatuses.Add(entrepreneurStatus);
            _context.Entrepreneurs.Add(entrepreneur);
            _context.Companies.Add(company);
            if (spouse != null) _context.Spouses.Add(spouse);

            results.Add(new
            {
                success = true,
                message = $"Enregistrement réussi pour '{entrepreneur.FirstName} {entrepreneur.LastName}'",
                data = new { entrepreneurId = entrepreneur.EntrepreneurId, companyId = company.CompanyId }
            });

            // On stocke les emails à envoyer après la boucle
            if (!string.IsNullOrWhiteSpace(entrepreneur.EmailEntrepreneur))
            {
                emailsToSend.Add((entrepreneur.EmailEntrepreneur, $"{entrepreneur.FirstName} {entrepreneur.LastName}"));
            }
        }

        // On sauvegarde toutes les entités d'un coup
        await _context.SaveChangesAsync();

        // Envoi des emails après la sauvegarde
        foreach (var (email, name) in emailsToSend)
        {
            try
            {
                var body = $@" {name} ";
                await _notificationService.SendAsync(email, body, "fr", _configuration["NotificationService:OtpTemplateCode"]!, "OTP");
            }
            catch (Exception ex)
            {
                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Error(ex, "L'email d'enregistrement a échoué pour {Email}", email);
            }
        }

        return Ok(results);
    }

    //[Authorize(Policy = "EntrepreneurView")]
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        // Recherche de l'entrepreneur par ID avec toutes les relations incluses
        var entrepreneur = _context.Entrepreneurs
            .Include(e => e.EntrepreneurLocation) 
            .Include(e => e.Spouse)
            .Include(e => e.Province)
            .Include(e => e.Nationality)
            .Include(e => e.Education)
            .Include(e => e.MaritalStatus)
            .Include(e => e.EmploymentStatus)
            .Include(e => e.Company)
            .Where(e => e.EntrepreneurId == id)
            .Select(e => new
            {
                // ENTREPRENEUR
                e.EntrepreneurId,
                e.FirstName,
                e.LastName,
                e.GenderEntrepreneur,
                e.PhoneNumber,
                e.EmailEntrepreneur,
                e.AddressEntrepreneur,

                // TRAINING
                trainings = e.EntrepreneurTrainingSessions
                    .OrderBy(etm => etm.TrainingSession.CreatedAt)
                    .Select(etm => new
                    {
                        etm.TrainingSessionId,
                        etm.TrainingSession.CreatedAt,
                        etm.TrainingSession.NumberOfDays,
                        moduleTitle = etm.TrainingSession.TrainingModule.TrainingTitle,
                        moduleDuration = etm.TrainingSession.TrainingModule.Duration
                    }),

                // ENTREPRENEUR STATUTS
                EntrepreneurStatuses = e.EntrepreneurEntrepreneurStatuses
                    .OrderBy(etm => etm.EntrepreneurStatus.CreatedAt)
                    .Select(etm => new
                    {
                        etm.EntrepreneurStatusId,
                        etm.EntrepreneurStatus.EntrepreneurStatusName,
                        etm.IsActive
                    }),

                // WORKSHOP
                workshops = e.EntrepreneurWorkshopSessions
                    .OrderBy(ew => ew.WorkshopSession.CreatedAt)
                    .Select(ew => new
                    {
                        ew.WorkshopSessionId,
                        ew.WorkshopSession.CreatedAt,
                        ew.WorkshopSession.NumberOfDays,
                        moduleTitle = ew.WorkshopSession.Workshop.WorkshopTitle,
                        moduleDuration = ew.WorkshopSession.Workshop.Duration
                    }),

                // LOCATION
                EntrepreneurLocation = e.EntrepreneurLocation == null ? null : new
                {
                    e.EntrepreneurLocation.EntrepreneurLocationId,
                    e.EntrepreneurLocation.EntrepreneurLocationLatitude,
                    e.EntrepreneurLocation.EntrepreneurLocationLongitude,
                    e.EntrepreneurLocation.EntrepreneurLocationAddress,
                    e.EntrepreneurLocation.CreatedAt,
                    e.EntrepreneurLocation.UpdatedAt
                },

                // SPOUSE
                Spouse = e.Spouse == null ? null : new
                {
                    e.Spouse.SpouseId,
                    e.Spouse.SpouseFullName,
                    e.Spouse.CreatedAt,
                    e.Spouse.UpdatedAt
                },

                // PROVINCE
                Province = e.Province == null ? null : new
                {
                    e.Province.ProvinceId,
                    e.Province.ProvinceName
                },

                // NATIONALITY
                Nationality = e.Nationality == null ? null : new
                {
                    e.Nationality.NationalityId,
                    e.Nationality.NationalityName
                },

                // EDUCATION
                Education = e.Education == null ? null : new
                {
                    e.Education.EducationId,
                    e.Education.EducationName
                },

                // MARITAL STATUS
                MaritalStatus = e.MaritalStatus == null ? null : new
                {
                    e.MaritalStatus.MaritalStatusId,
                    e.MaritalStatus.MaritalStatusName
                },

                // EMPLOYMENT STATUS
                EmploymentStatus = e.EmploymentStatus == null ? null : new
                {
                    e.EmploymentStatus.EmploymentStatusId,
                    e.EmploymentStatus.EmploymentStatusName
                },

                // COMPANY
                Company = e.Company == null ? null : new
                {
                    e.Company.CompanyId,
                    e.Company.CompanyName,
                    e.Company.BusinessActivity,
                    e.Company.AddressReference,
                    e.Company.YearOfCreation,
                    e.Company.EmployeeCount,

                    businessSector = e.Company.BusinessSector == null ? null : new
                    {
                        e.Company.BusinessSector.SectorId,
                        e.Company.BusinessSector.SectorName
                    },

                    city = e.Company.City == null ? null : new
                    {
                        e.Company.City.CityId,
                        e.Company.City.CityName
                    },

                    companyLocation = e.Company.CompanyLocation == null ? null : new
                    {
                        e.Company.CompanyLocation.CompanyLocationId,
                        e.Company.CompanyLocation.CompanyLocationLatitude,
                        e.Company.CompanyLocation.CompanyLocationLongitude,
                        e.Company.CompanyLocation.CompanyLocationAddress,
                        e.Company.CompanyLocation.CreatedAt,
                        e.Company.CompanyLocation.UpdatedAt
                    }
                },

                // FUNDING PROPOSAL (nullable check)
                FundingProposal = e.FundingProposal == null ? null : new
                {
                    e.FundingProposal.EstimatedRevenue,
                    e.FundingProposal.FundingProposalDescription,
                    e.FundingProposal.FundingProposalId,
                    e.FundingProposal.FundingProposalName,
                    e.FundingProposal.ProjectedJobs,
                    e.FundingProposal.RequestedAmount
                }

            })
            .FirstOrDefault();

        if (entrepreneur == null)
        {
            return NotFound(new { message = "Entrepreneur not found." });
        }

        return Ok(entrepreneur);
    }

    //[Authorize(Policy = "EntrepreneurView")]
    [HttpGet]
    public IActionResult GetAll(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        // Récupération simple des entrepreneurs et de leurs relations, avec inclusion de Spouse et EntrepreneurLocation
        var query = _context.Entrepreneurs
            .Include(e => e.EntrepreneurLocation) 
            .Include(e => e.Spouse)
            .Include(e => e.Province)
            .Include(e => e.Nationality)
            .Include(e => e.Education)
            .Include(e => e.MaritalStatus)
            .Include(e => e.EmploymentStatus)
            .Include(e => e.Company)
            .Select(e => new
            {
                // ENTREPRENEUR
                e.EntrepreneurId,
                e.FirstName,
                e.LastName,
                e.GenderEntrepreneur,
                e.PhoneNumber,
                e.EmailEntrepreneur,
                e.AddressEntrepreneur,

                // TRAINING
                trainings = e.EntrepreneurTrainingSessions
                    .OrderBy(etm => etm.TrainingSession.CreatedAt)
                    .Select(etm => new
                    {
                        etm.TrainingSessionId,
                        etm.TrainingSession.CreatedAt,
                        etm.TrainingSession.NumberOfDays,
                        moduleTitle = etm.TrainingSession.TrainingModule.TrainingTitle,
                        moduleDuration = etm.TrainingSession.TrainingModule.Duration
                    }),
                
                 // ENTREPRENEUR STATUTS
                EntrepreneurStatuses = e.EntrepreneurEntrepreneurStatuses
                    .OrderBy(etm => etm.EntrepreneurStatus.CreatedAt)
                    .Select(etm => new
                    {
                        etm.EntrepreneurStatusId,
                        etm.EntrepreneurStatus.EntrepreneurStatusName,
                        etm.IsActive
                    }),

                // WORKSHOP
                workshops = e.EntrepreneurWorkshopSessions
                    .OrderBy(ew => ew.WorkshopSession.CreatedAt)
                    .Select(ew => new
                    {
                        ew.WorkshopSessionId,
                        ew.WorkshopSession.CreatedAt,
                        ew.WorkshopSession.NumberOfDays,
                        moduleTitle = ew.WorkshopSession.Workshop.WorkshopTitle,
                        moduleDuration = ew.WorkshopSession.Workshop.Duration
                    }),

                // LOCATION
                EntrepreneurLocation = e.EntrepreneurLocation != null ? new 
                {
                    e.EntrepreneurLocation.EntrepreneurLocationId,
                    e.EntrepreneurLocation.EntrepreneurLocationLatitude,
                    e.EntrepreneurLocation.EntrepreneurLocationLongitude,
                    e.EntrepreneurLocation.EntrepreneurLocationAddress,
                    e.EntrepreneurLocation.CreatedAt,
                    e.EntrepreneurLocation.UpdatedAt
                } : null,

                // SPOUSE
                Spouse = e.Spouse != null ? new 
                {
                    e.Spouse.SpouseId,
                    e.Spouse.SpouseFullName,
                    e.Spouse.CreatedAt,
                    e.Spouse.UpdatedAt
                } : null,

                // PROVINCE
                
                Province = e.Province == null ? null : new
                {
                    e.Province!.ProvinceId,
                    e.Province.ProvinceName
                },

                // NATIONALITY
                Nationality = new
                {
                    e.Nationality.NationalityId,
                    e.Nationality.NationalityName
                },

                // NATIONALITY
                Education = new
                {
                    e.Education.EducationId,
                    e.Education.EducationName
                },

                // MARITALSTATUS
                MaritalStatus = new
                {
                    e.MaritalStatus.MaritalStatusId,
                    e.MaritalStatus.MaritalStatusName
                },

                // MARITALSTATUS
                EmploymentStatus = new
                {
                    e.EmploymentStatus.EmploymentStatusId,
                    e.EmploymentStatus.EmploymentStatusName
                },

                // COMPANY
                Company = e.Company == null ? null : new
                {
                    AddressReference = e.Company.AddressReference ?? "N/A",
                    e.Company.BusinessSector,
                    e.Company.City,
                    e.Company.CityOfEstablishmentId,
                    e.Company.CompanyId,
                    e.Company.CompanyLocation,
                    e.Company.CompanyName,
                    e.Company.CompanyType,
                    e.Company.CompanyTypeId,
                    e.Company.EmployeeCount
                }
            });

        // Total count avant pagination
        var totalItems = query.Count();

        // Récupérer les entrepreneurs avec pagination, sans effectuer de calculs côté client
        var entrepreneurs = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            data = entrepreneurs,
            pagination = new
            {
                page,
                pageSize,
                totalItems,
                totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            }
        });
    }
}