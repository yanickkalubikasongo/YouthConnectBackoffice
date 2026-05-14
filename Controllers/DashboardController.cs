using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/dashboards")]
//[Authorize(Policy = "Dashboard")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;
    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("overview")]
    public async Task<IActionResult> Overview()
    {
        Guid targetStatusApprove = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111"), // Entrepreneur approuvé
             targetStatusCertified = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222"), // Entrepreneur certifié
             targetStatusOpenAccount = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333"), // Entrepreneur compte ouvert
             targetStatusCompletedTraining = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555"), // Entrepreneur dont la formation est complète
             targetStatusRegistered = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777"); // Entrepreneur dont la formation est inscrite

        //  Récupérer les statuts des entrepreneurs
        var entrepreneurStatuses = await _context.Entrepreneurs
            .Select(e => new
            {
                EntrepreneurStatuses = e.EntrepreneurEntrepreneurStatuses
                    .OrderBy(etm => etm.EntrepreneurStatus.CreatedAt)
                    .Select(etm => new
                    {
                        etm.EntrepreneurStatusId,
                        etm.EntrepreneurStatus.EntrepreneurStatusName,
                        etm.IsActive
                    })
            })
            .ToListAsync();

        // Comptage des entrepreneurs par statut
        int certifiedCount = entrepreneurStatuses.Count(e => e.EntrepreneurStatuses.Any(es => es.EntrepreneurStatusId == targetStatusCertified && es.IsActive)),
            approveCount = entrepreneurStatuses.Count(e => e.EntrepreneurStatuses.Any(es => es.EntrepreneurStatusId == targetStatusApprove && es.IsActive)),
            openAccountCount = entrepreneurStatuses.Count(e => e.EntrepreneurStatuses.Any(es => es.EntrepreneurStatusId == targetStatusOpenAccount && es.IsActive)),
            completedTrainingAndWorkshop = entrepreneurStatuses.Count(e => e.EntrepreneurStatuses.Any(es => es.EntrepreneurStatusId == targetStatusCompletedTraining && es.IsActive)),
            registeredCount = entrepreneurStatuses.Count(e => e.EntrepreneurStatuses.Any(es => es.EntrepreneurStatusId == targetStatusRegistered && es.IsActive));

        Guid approvedFundingProposalsid = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"),
             submittedFundingProposalsid = Guid.Parse("86bf26ac-428a-4c37-8266-1b65c59ab151"),
             underReviewFundingProposalsid = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"),
             rejectedFundingProposalsid = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0");

         var countApprovedFundingProposals = await _context.FundingProposals
                .Where(fp => fp.FundingProposalProjectStatuses
                    .Any(fps => fps.ProjectStatusId == approvedFundingProposalsid && fps.IsActive))
                    .CountAsync();

        var countSubmittedFundingProposals = await _context.FundingProposals
                .Where(fp => fp.FundingProposalProjectStatuses
                    .Any(fps => fps.ProjectStatusId == submittedFundingProposalsid && fps.IsActive))
                    .CountAsync();

        var underReviewFundingProposals = await _context.FundingProposals
                .Where(fp => fp.FundingProposalProjectStatuses
                    .Any(fps => fps.ProjectStatusId == underReviewFundingProposalsid && fps.IsActive))
                    .CountAsync();

        var rejectedFundingProposals = await _context.FundingProposals
                .Where(fp => fp.FundingProposalProjectStatuses
                    .Any(fps => fps.ProjectStatusId == rejectedFundingProposalsid && fps.IsActive))
                    .CountAsync();

        var trainedParticipants = await _context.Entrepreneurs
            .CountAsync(e =>
                e.EntrepreneurTrainingSessions.Any() || 
                e.EntrepreneurWorkshopSessions.Any());
        
        int totalFundingProposals = await _context.FundingProposals.CountAsync();

        return Ok(new 
        {
            registeredCount, // Entrepreneurs inscrits
            certifiedCount, // Entrepreneurs certifiés
            approveCount, // Entrepreneurs approuvés
            openAccountCount, // Entrepreneurs avec compte ouvert
            completedTrainingAndWorkshop, // Entrepreneurs avec formation complète
            countApprovedFundingProposals, // Projets de financement approuvés
            countSubmittedFundingProposals, // Projets de financement soumit
            trainedParticipants, // Participants formés (on compte même les participants ayant assistés à au-moin une formation)
            totalFundingProposals, // Total dossier de financement
            underReviewFundingProposals, // Projet de financement en revision
            rejectedFundingProposals // Projet de financement rejeter
        });
    }

    [HttpGet("training-management")]
    public async Task<IActionResult> TrainingManagement()
    {
        var trainingModulesCount = await _context.TrainingModules.CountAsync();

        Guid initiated = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
             inProgress = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"),
             completed = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d");

        var totalInitiatedTrainings = await _context.TrainingModules
            .Where(m => m.TrainingStatusId == initiated)
            .CountAsync();

        var totalOngoingTrainings = await _context.TrainingModules
            .Where(m => m.TrainingStatusId == inProgress)
            .CountAsync();

         var totalCompletedTrainings = await _context.TrainingModules
            .Where(e => e.TrainingStatusId == completed)
            .CountAsync();

        var totalMinutes = await _context.TrainingModules
            .SumAsync(t => t.Duration);

        return Ok(new 
        { 
            trainingModulesCount, // Total modules de formations
            totalInitiatedTrainings, // Total formation en cours
            totalOngoingTrainings, // Total formation en cours
            totalCompletedTrainings, // total formations terminées
            totalMinutes // Totale des minutes de formation

        });
    }

    [HttpGet("workshop-management")]
    public async Task<IActionResult> WorkshopManagement()
    {
        var workshopCount = await _context.Workshops.CountAsync();

        Guid initiated = Guid.Parse("7f8f81d7-6530-48be-a6ab-6151d23f54e0"),
             inProgress = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"),
             completed = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d");

        var totalInitiatedWorkshops = await _context.Workshops
            .Where(m => m.WorkshopStatusId == initiated)
            .CountAsync();

        var totalOngoingWorkshops = await _context.Workshops
            .Where(m => m.WorkshopStatusId == inProgress)
            .CountAsync();

         var totalCompletedWorkshops = await _context.Workshops
            .Where(e => e.WorkshopStatusId == completed)
            .CountAsync();

        var totalMinutes = await _context.Workshops
            .SumAsync(t => t.Duration);

        return Ok(new 
        { 
            workshopCount, // Total modules de formations
            totalInitiatedWorkshops, // Total formation en cours
            totalOngoingWorkshops, // Total formation en cours
            totalCompletedWorkshops, // total formations terminées
            totalMinutes // Totale des minutes de formation

        });
    }

    [HttpGet("gender")]
    public async Task<IActionResult> totalByGender()
    {
        var totalByGender = _context.Entrepreneurs
            .GroupBy(e => e.GenderEntrepreneur)
            .Select(g => new 
            {
                Gender = g.Key,
                Count = g.Count()
            })
            .ToList();

        var topProvinces = await _context.Entrepreneurs
            .GroupBy(e => new { e.ProvinceId, e.Province!.ProvinceName })
            .Select(g => new
            {
                ProvinceId = g.Key.ProvinceId,
                ProvinceName = g.Key.ProvinceName,
                EntrepreneurCount = g.Count()
            })
            .OrderByDescending(x => x.EntrepreneurCount)
            .Take(8)
            .ToListAsync();

        return Ok(new 
        { 
            totalByGender, // Total des aspirants entrepreneurs par genre
            topProvinces // Top 8 des provinces
        });
    }
/*
    [HttpGet("youth-development")]
    public async Task<IActionResult> YouthDevelopment()
    {
        var workshopsWithCounts = await _context.Workshops
            .Select(w => new
            {
                w.WorkshopTitle,
                NumberOfParticipants = w.EntrepreneurWorkshops.Count(),
                OccupancyRate = w.MaximumParticipantWorkshop > 0
                    ? ((double)w.EntrepreneurWorkshops.Count() / w.MaximumParticipantWorkshop) * 100
                    : 0
            })
            .OrderByDescending(w => w.NumberOfParticipants)
            .ToListAsync();

        var modulesWithCounts = await _context.TrainingModules
            .Select(tm => new
            {
                tm.TrainingTitle,
                NumberOfParticipants = tm.EntrepreneurTrainingSessions.Count(),
                OccupancyRate = tm.MaximumParticipantTrainingModule > 0
                    ? ((double)tm.EntrepreneurTrainingSessions.Count() / tm.MaximumParticipantTrainingModule) * 100
                    : 0
            })
            .OrderByDescending(tm => tm.NumberOfParticipants)
            .ToListAsync();

        return Ok(new
        {
            Workshops = workshopsWithCounts,
            TrainingModules = modulesWithCounts
        });
    }*/
}