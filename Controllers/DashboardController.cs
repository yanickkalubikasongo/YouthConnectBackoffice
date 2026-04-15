/*using Microsoft.AspNetCore.Mvc;
using EquityYouthApp.Models;
using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;

[ApiController]
[Route("api/dashboards")]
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
        // Comptage total des entrepreneurs
        int totalEntrepreneurs = await _context.Entrepreneurs.CountAsync();

        Guid    targetStatusCertified = Guid.Parse("2b3c4d5e-0001-4f5e-8b2c-111111111111"), // Entrepreneur approuvé
                targetStatusApprove = Guid.Parse("2b3c4d5e-0002-4f5e-8b2c-222222222222"), // Entrepreneur certifié
                targetStatusOpenAccount = Guid.Parse("2b3c4d5e-0003-4f5e-8b2c-333333333333"), // Entrepreneur compte ouvert
                targetStatusCompletedTraining = Guid.Parse("2b3c4d5e-0005-4f5e-8b2c-555555555555"), // Entrepreneur dont la formation est complete
                targetStatusTrainingInProgress = Guid.Parse("2b3c4d5e-0006-4f5e-8b2c-666666666666"), // Entrepreneur dont la formation est en cours
                targetStatusRegistered = Guid.Parse("2b3c4d5e-0007-4f5e-8b2c-777777777777"); // Entrepreneur dont la formation est inscript

        int certifiedCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusCertified);

        int approveCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusApprove);

        int openAccountCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusOpenAccount);

        int completedTrainingCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusCompletedTraining);

        int trainingInProgressCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusTrainingInProgress);

        int registeredCount = await  _context.Entrepreneurs
                    .CountAsync(e => e.EntrepreneurStatusId == targetStatusRegistered);

        // Total Ateliers 

        int workshopsCount = await _context.Workshops.CountAsync();

        var statusId = Guid.Parse("e202ab0f-9a38-45f0-a4fc-5e3cf0c2e7d3");

        var countFundingProposals = _context.FundingProposals
            .Count(fp => fp.ProjectStatusId == statusId);
        
        var TrainedParticipants = await _context.Entrepreneurs
            .CountAsync(e => 
                e.EntrepreneurTrainingSessions.Any() 
                || 
                e.EntrepreneurWorkshops.Any()
            );

        return Ok(new 
        {
            TotalEntrepreneurs = totalEntrepreneurs, // Entrepreneurs inscripts
            TotalCertified = certifiedCount, // Entrepreneurs certifiés

            TotalApproveCount = approveCount, // Total entrepreneurs approuvés
            TotalOpenAccountCount = openAccountCount, // Total entrepreneurs dont les comptes sont ouverts
            TotalCompletedTrainingCount = completedTrainingCount, // Total entrepreneurs dont les formations sont achevées
            TotalTrainingInProgressCount = trainingInProgressCount, // Total entrepreneurs dont les formations sont en cours
            TotalRegisteredCount = registeredCount, // Total entrepreneurs inscripts

            TotalWorkshops = workshopsCount, // Total ateliers
            TotalFundingProposalsApproved = countFundingProposals//, // Total projets approuvés
 //           TotalTrainedParticipants = TrainedParticipants // le nombre des participants dans la formation (participation d'au-moins un atelier ou formation)
        });
    }*/
/*
    [HttpGet("training-management")]
    public async Task<IActionResult> TrainingManagement()
    {
        var trainingModulesCount = await _context.TrainingModules.CountAsync();

        Guid statusId1 = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"),
             statusId2 = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04");

         var totalCompletedTrainings = await _context.TrainingModules
            .Where(e => e.TrainingModuleId == statusId1)
            .CountAsync();

        var totalOngoingTrainings = await _context.TrainingModules
            .Where(m => m.TrainingStatusId == statusId2)
            .CountAsync();

        int totalFundingProposals = await _context.FundingProposals.CountAsync();

        var totalMinutes = await _context.TrainingModules
            .SumAsync(t => t.Duration);

        return Ok(new 
        { 
            TotalTrainingModules = trainingModulesCount, // Total modules de formations
            TotalCompletedTrainings = totalCompletedTrainings, // total formations terminées
            TotalInTraining = totalOngoingTrainings, // Total formation en cours
            TotalFundingProposals = totalFundingProposals, // Total dossier 
            TotalMinutes = totalMinutes // Totale des minutes de formation

        });
    }*/
/*
    [HttpGet("funding-proposal")]
    public async Task<IActionResult> FundingProposal()
    {
        int totalFundingProposals = await _context.FundingProposals.CountAsync();

        Guid statusId1 = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"), // Dossiers approuvés
             statusId2 = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"); // Dossiers en revision

        var totalApproved = await _context.FundingProposals
            .Where(e => e.ProjectStatusId == statusId1)
            .CountAsync();

        var totalUnderReview = await _context.FundingProposals
            .Where(e => e.ProjectStatusId == statusId2)
            .CountAsync();

        decimal totalRequestedAmount = await _context.FundingProposals
            .Where(fp => fp.ProjectStatusId == statusId1)
            .SumAsync(fp => fp.RequestedAmount);

        return Ok(new 
        { 
            TotalFundingProposals = totalFundingProposals, // Total dossier 
            TotalApproved = totalApproved, // Total approuvé
            TotalUnderReview = totalUnderReview, // Total en revision
            TotalRequestedAmount = totalRequestedAmount // Somme des montants approuvé
        });
    }*/
/*
    [HttpGet("career-workshop")]
    public async Task<IActionResult> Careerworkshops()
    {
        int totalWorkshops = await _context.Workshops.CountAsync(),
            
            totalDistinctEntrepreneurs = await _context.EntrepreneurWorkshopSessions
            .Select(ew => ew.EntrepreneurId)   // On prend juste les IDs
            .Distinct()                        // On garde seulement les distincts
            .CountAsync();                     // On compte

        Guid statusId1 = Guid.Parse("6fc93195-aa23-4e12-9dde-6a532008332d"), // Atelier terminé
             statusId2 = Guid.Parse("7f8c1de3-396d-4774-a408-342ac008bb04"); // Atelier en cours

        var totalCompletedWorkshops = await _context.Workshops
            .Where(e => e.WorkshopStatusId == statusId1)
            .CountAsync();

        var totalOngoingWorkshops = await _context.Workshops
            .Where(e => e.WorkshopStatusId == statusId2)
            .CountAsync();

        return Ok(new 
        { 
            TotalWorkshops = totalWorkshops, // Total Aletiers
            TotalDistinctEntrepreneurs = totalDistinctEntrepreneurs, // Total des entrepreneurs
            TotalCompletedWorkshops = totalCompletedWorkshops, // Total terminé
            TotalOngoingWorkshops = totalOngoingWorkshops // Total en cours
        });
    }*/
/*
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
            .GroupBy(e => new { e.ProvinceId, e.Province.ProvinceName })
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
            TotalByGender = totalByGender, // Total des aspirants entrepreneurs par genre
            TopProvinces = topProvinces // Top 8 des provinces
        });
    }*/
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
//}