using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using EquityYouthApp.Data;
using EquityYouthApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

[Route("api/authentication")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Psi> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly NotificationService _notificationService;

    public AuthenticationController(AppDbContext context, NotificationService notificationService, IConfiguration configuration, IPasswordHasher<Psi> passwordHasher)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Psi>();
        _notificationService = notificationService;
        _configuration = configuration;
    }

    //[Authorize(Policy = "RegisterUser")]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto form)
    {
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

        // Vérifie si l'utilisateur existe déjà
        if (_context.Psis.Any(u => u.Email == form.Email))
        {
            return BadRequest(new { message = "Cet email est déjà utilisé." });
        }

        var user = new Psi
        {
            Email = form.Email,
            PsiName = form.PsiName
        };

        // Hash du mot de passe
        user.Password = _passwordHasher.HashPassword(user, form.Password);

        // Ajout à la base de données
        _context.Psis.Add(user);
        await _context.SaveChangesAsync();

        var passwordMail =  form.Password;
        var mailMail = form.Email;

        var body = $@"{passwordMail}";
        
        await _notificationService.SendAsync(mailMail, body, "fr", _configuration.GetSection("NotificationService:TemplateCodeCreateAccount").Value!, "PWD");

        return Ok(new { Message = "Création de compte réussie !" });
    }
/*
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto form)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { message = "Erreur de validation", errors });
        }

        var clientIp = _clientInfoService.GetClientIp();
        var userAgent = _clientInfoService.GetUserAgent();

        // Limitation par IP
        var limitTime = DateTime.UtcNow - IpLimitDuration;
        var recentAttempts = _context.Set<IpLoginAttempt>()
            .Where(a => a.IpAddress == clientIp && a.AttemptAt > limitTime)
            .Count();

        if (recentAttempts >= MaxAttemptsPerIp)
            return Unauthorized(new { message = "Trop de tentatives depuis cette IP. Réessayez plus tard." });

        var user = _context.Psis.SingleOrDefault(u => u.Email == form.Email);
        var ipAttempt = new IpLoginAttempt
        {
            IpAddress = clientIp,
            AttemptAt = DateTime.UtcNow
        };

        if (user == null)
        {
            _context.Set<IpLoginAttempt>().Add(ipAttempt);
            await _context.SaveChangesAsync();
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });
        }

        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            return Unauthorized(new { message = "Compte temporairement verrouillé. Réessayez plus tard." });

        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, form.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxFailedAttemptsPerUser)
            {
                user.LockoutEnd = DateTime.UtcNow.Add(UserLockoutDuration);
                user.FailedLoginAttempts = 0;
            }

            _context.Set<IpLoginAttempt>().Add(ipAttempt);
            await _context.SaveChangesAsync();
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });
        }

        // Réinitialiser les échecs après succès
        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;

        // Historisation connexion
        var loginHistory = new LoginHistory
        {
            PsiId = user.PsiId,
            LoginAt = DateTime.UtcNow,
            IpAddress = clientIp,
            UserAgent = userAgent
        };
        _context.Set<LoginHistory>().Add(loginHistory);

        await _context.SaveChangesAsync();

        // Génération du token JWT
        
        var key = Encoding.UTF8.GetBytes(_configuration.GetSection("JwtSettings:SecretKey").Value!);
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.PsiId.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddHours(1), // correspond à la durée que tu veux
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new
        {
            message = "Connexion réussie !",
            token = tokenString
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (string.IsNullOrEmpty(token))
            return BadRequest(new { message = "Token manquant" });

        // Ajouter dans blacklist
        var jwtHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var jwtToken = jwtHandler.ReadJwtToken(token);

        _context.BlacklistedTokens.Add(new BlacklistedToken
        {
            Token = token,
            ExpireAt = jwtToken.ValidTo,
            IsLogout = true
        });

        await _context.SaveChangesAsync();

        return Ok(new { message = "Déconnexion réussie !" });
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto form)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { message = "Erreur de validation", errors });
        }

        var user = _context.Psis.SingleOrDefault(u => u.Email == form.Email);
        if (user == null)
            return NotFound(new { message = "Utilisateur non trouvé." });

        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, form.OldPassword);
        if (result == PasswordVerificationResult.Failed)
            return BadRequest(new { message = "Ancien mot de passe incorrect." });

        if (form.NewPassword == form.OldPassword)
            return BadRequest(new { message = "Le nouveau mot de passe doit être différent de l'ancien." });

        // Hash du nouveau mot de passe
        user.Password = _passwordHasher.HashPassword(user, form.NewPassword);
        user.IsPasswordActive = true; // devient actif après la modification
        user.UpdatedAt = DateTime.UtcNow; 

        await _context.SaveChangesAsync();

        return Ok(new { message = "Mot de passe modifié avec succès !" });
    }

    // Étape 1 : demande de réinitialisation
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { message = "Erreur de validation", errors });
        }

        var user = await _context.Psis.SingleOrDefaultAsync(u => u.Email == dto.Email);
        if (user == null) 
            return Ok(new { message = "Si ce compte existe, un email a été envoyé." }); // pas de fuite d'info

        // Générer token aléatoire
        user.PasswordResetToken = Guid.NewGuid().ToString();
        user.PasswordResetTokenExpireAt = DateTime.UtcNow.AddHours(1); // valable 1h

        await _context.SaveChangesAsync();

        // Envoyer email
        var resetLink = $"{_configuration.GetSection("FrontEnd:ResetPasswordUrl")}?token={user.PasswordResetToken}";
        await _notificationService.SendAsync(user.Email, resetLink, "fr", _configuration["NotificationService:TemplateCodeResetPassword"]!, "RESET_PWD");

        return Ok(new { message = "Si ce compte existe, un email a été envoyé." });
    }

    // Étape 2 : reset du mot de passe
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new { message = "Erreur de validation", errors });
        }

        var user = await _context.Psis
            .SingleOrDefaultAsync(u => u.PasswordResetToken == dto.Token && u.PasswordResetTokenExpireAt > DateTime.UtcNow);

        if (user == null)
            return BadRequest(new { message = "Token invalide ou expiré" });

        // Mettre à jour le mot de passe
        user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
        user.PasswordResetToken = null!;
        user.PasswordResetTokenExpireAt = null;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Mot de passe réinitialisé avec succès !" });
    }
*/
    //[Authorize(Policy = "AuthenticationView")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber <= 0) pageNumber = 1;
        if (pageSize <= 0) pageSize = 10;

        var totalRecords = await _context.Psis.CountAsync();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        var psis = await _context.Psis
            .Include(p => p.LoginHistories)
            .Include(p => p.Entrepreneurs)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.PsiId,
                p.PsiName,
                p.Email,
                p.CreatedAt,
                p.LockoutEnd,
                p.IsPasswordActive,
                p.LoginHistories,
                p.UpdatedAt,
                p.FailedLoginAttempts,
                p.PasswordResetTokenExpireAt,
                p.PasswordResetToken
            })
            .ToListAsync();

        var response = new
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages,
            TotalRecords = totalRecords,
            Data = psis
        };

        return Ok(response);
    }
}