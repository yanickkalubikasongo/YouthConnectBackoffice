namespace EquityYouthApp.Services
{
    public interface IStringSanitizerService
    {
        /// <summary>
        /// Trim the string and validate it contains at least one letter.
        /// Throws an exception if invalid.
        /// </summary>
        string Sanitize(string? input);
    }

    public class StringSanitizerService : IStringSanitizerService
    {
        public string Sanitize(string? input)
        {
            if (input is null)
                return string.Empty;

            var trimmed = input.Trim();

            if (string.IsNullOrEmpty(trimmed))
                throw new ArgumentException("La chaîne ne peut pas être vide ou contenir uniquement des espaces.");

            if (!trimmed.Any(char.IsLetter))
                throw new ArgumentException("La chaîne doit contenir au moins une lettre.");

            return trimmed;
        }
    }
}