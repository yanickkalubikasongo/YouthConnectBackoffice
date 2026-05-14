using Microsoft.EntityFrameworkCore;
using EquityYouthApp.Data;

namespace EquityYouthApp.Services
{
    public class BusinessSectorService
    {
        private readonly AppDbContext _context;

        public BusinessSectorService(AppDbContext context)
        {
            _context = context;
        }

        // Cette méthode exécute le script d'insertion
        public async Task ExecuteBusinessSectorsInsertionAsync()
        {
            if (await _context.BusinessSectors.AnyAsync())
                return; // Déjà inséré, on sort
            var sql = @"
                INSERT INTO BusinessSectors (SectorId, SectorName, CreatedAt)
                VALUES
                (NEWID(), 'Agriculture, sylviculture et pêche', GETUTCDATE()),
                (NEWID(), 'Activités extractives', GETUTCDATE()),
                (NEWID(), 'Activités de fabrication', GETUTCDATE()),
                (NEWID(), 'Activités des organisations et organismes extra-territoriaux', GETUTCDATE()),
                (NEWID(), 'Production et distribution d’électricité, de gaz, de vapeur et climatisation', GETUTCDATE()),
                (NEWID(), 'Distribution d’eau; réseau d’assainissement; gestion des déchets et activités de remise en état', GETUTCDATE()),
                (NEWID(), 'Construction', GETUTCDATE()),
                (NEWID(), 'Commerce de gros et de détail, réparations de véhicules automobiles et de motocycles', GETUTCDATE()),
                (NEWID(), 'Transport et entreposage', GETUTCDATE()),
                (NEWID(), 'Activités d’hébergement et de restauration', GETUTCDATE()),
                (NEWID(), 'Information et communication', GETUTCDATE()),
                (NEWID(), 'Activités financières et d’assurances', GETUTCDATE()),
                (NEWID(), 'Activités immobilières', GETUTCDATE()),
                (NEWID(), 'Activités professionnelles, scientifiques et techniques', GETUTCDATE()),
                (NEWID(), 'Activités de services administratifs et d’appui', GETUTCDATE()),
                (NEWID(), 'Administration publique et défense; sécurité sociale obligatoire', GETUTCDATE()),
                (NEWID(), 'Éducation', GETUTCDATE()),
                (NEWID(), 'Santé et activités d’action sociale', GETUTCDATE()),
                (NEWID(), 'Arts, spectacles et loisirs', GETUTCDATE()),
                (NEWID(), 'Autres activités de services', GETUTCDATE()),
                (NEWID(), 'Activités des ménages privés employant du personnel domestique; activités non différenciées de production de biens et de services des ménages privés pour usage propre', GETUTCDATE()),
                (NEWID(), 'Activités des organisations et organismes extra-territoriaux', GETUTCDATE());
            ";

            await _context.Database.ExecuteSqlRawAsync(sql);
        }
    }
}