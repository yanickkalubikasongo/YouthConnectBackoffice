using Microsoft.AspNetCore.Mvc;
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
    private readonly EmailService _notificationService;

    public EntrepreneurController(AppDbContext context, EmailService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegistrationFormDto dto)
    {
        var entrepreneurStatusId = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777");

        var errors = new Dictionary<string, string[]>();

        if (!ModelState.IsValid)
        {
            var errors_ = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new
            {
                message = "Erreur de validation",
                errors_
            });
        }

        if (await _context.Companies.AnyAsync(c => c.CompanyName == dto.companyName))
        {
            return Ok(new
            {
                success = false,
                message = "L'entreprise existe déjà."
            });
        }

        var sectorExists = await _context.BusinessSectors
            .AnyAsync(b => b.SectorId == dto.sector);

        if (!sectorExists)
        {
            return Ok(new
            {
                success = false,
                message = "Identifiant de secteur invalide. Le secteur n'existe pas dans la base de données."
            });
        }

        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.cityOfEstablishment);

        if (!cityExists)
        {
            return Ok(new
            {
                success = false,
                message = "La ville sélectionnée n'existe pas."
            });
        }

        var companyTypeExists = await _context.CompanyTypes
            .AnyAsync(ct => ct.CompanyTypeId == dto.companyType);

        if (!companyTypeExists)
        {
            return Ok(new
            {
                success = false,
                message = "Le type d'entreprise sélectionné n'existe pas."
            });
        }

        // Vérification du nom du conjoint si l'état civil est 'marié'
        Spouse? spouse = null;
        var marriedStatusId = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"); // Identifiant du statut "Marié"

        if (dto.maritalStatus == marriedStatusId)
        {
            if (string.IsNullOrWhiteSpace(dto.spouseFullName)) // Vérification si le nom du conjoint est renseigné
            {
                return Ok(new
                {
                    success = false,
                    message = "Le nom du conjoint est obligatoire lorsque l'état civil est 'Marié'."
                });
            }

            spouse = new Spouse
            {
                SpouseFullName = dto.spouseFullName
            };
        }

        var entrepreneur = new Entrepreneur
        {
            FirstName = dto.firstName,
            LastName = dto.lastName,
            GenderEntrepreneur = dto.gender,
            EducationId = dto.education,
            Spouse = spouse,
            MaritalStatusId = dto.maritalStatus,
            ProvinceId = dto.provinceId,
            NationalityId = dto.nationality,
            AddressEntrepreneur = dto.addressEntrepreneur,
            PhoneNumber = dto.phoneNumber,
            EmploymentStatusId = dto.employmentStatus,
            EmailEntrepreneur = dto.emailEntrepreneur,
            EntrepreneurLocation = new EntrepreneurLocation
            {
                EntrepreneurLocationLatitude = dto.entrepreneurLocationLatitude,
                EntrepreneurLocationLongitude = dto.entrepreneurLocationLongitude,
                EntrepreneurLocationAddress = dto.addressEntrepreneur
            }
        };

        var company = new Company
        {
            CompanyName = dto.companyName,
            BusinessActivity = dto.businessActivity,
            SectorId = dto.sector,
            AddressReference = dto.addressReference,
            YearOfCreation = dto.yearOfCreation,
            CompanyTypeId = dto.companyType,
            CityOfEstablishmentId = dto.cityOfEstablishment,
            EmployeeCount = dto.employeeCount,
            Entrepreneur = entrepreneur,
            CompanyLocation = new CompanyLocation
            {
                CompanyLocationLatitude = dto.entrepreneurLocationLatitude,
                CompanyLocationLongitude = dto.entrepreneurLocationLongitude,
                CompanyLocationAddress = dto.addressEntrepreneur
            }
        };

         var entrepreneurStatus = new EntrepreneurEntrepreneurStatus
        {
            EntrepreneurId = entrepreneur.EntrepreneurId,
            EntrepreneurStatusId = entrepreneurStatusId,
            IsActive = true,
            AssignedAt = DateTime.UtcNow
        };

        // Ajouter le statut de l'entrepreneur
        _context.EntrepreneurEntrepreneurStatuses.Add(entrepreneurStatus);

        _context.Entrepreneurs.Add(entrepreneur);
        _context.Companies.Add(company);

        // Ajouter le conjoint à la base de données uniquement si l'entrepreneur est marié
        if (spouse != null)
        {
            _context.Spouses.Add(spouse);
        }

        await _context.SaveChangesAsync();

        // ==================================
        // Envoi de l'email de confirmation
        // ==================================
        if (!string.IsNullOrWhiteSpace(entrepreneur.EmailEntrepreneur))
        {
            try
            {
                var subject = "Confirmation d'enregistrement";
                var body = $@"
                    <p>Bonjour <b>{entrepreneur.FirstName}</b>,</p>
                    <p>Votre inscription a été effectuée avec succès.</p>
                    <p><b>Nom de l'entreprise :</b> {company.CompanyName}</p>
                    <p><b>Adresse :</b> {company.AddressReference}</p>
                    <p>Merci de faire partie de notre programme.</p>
                    <br/>
                    <p>Nous vous souhaitons bonne chance dans votre aventure entrepreneuriale !</p>
                ";

                await _notificationService.SendEmailAsync(
                    entrepreneur.EmailEntrepreneur,
                    subject,
                    body,
                    true
                );
            }
            catch (Exception ex)
            {
                Serilog.Log.Logger
                    .ForContext("notification", true)
                    .Error(ex, "L'email d'enregistrement a échoué pour {Email}", entrepreneur.EmailEntrepreneur);
            }
        }

        return Ok(new
        {
            success = true,
            message = "Enregistrement réussi.",
            data = new
            {
                entrepreneurId = entrepreneur.EntrepreneurId,
                companyId = company.CompanyId
            }
        });
    }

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