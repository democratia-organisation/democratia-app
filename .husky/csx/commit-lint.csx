using System.Text.RegularExpressions;

var lines = File.ReadAllLines(Args[0]);
if (lines.Length == 0)
    return 1;

var header = lines[0];

if (header.StartsWith("Merge ") || header.StartsWith("Revert \"") || header.StartsWith("fixup! ") || header.StartsWith("squash! "))
    return 0;

// Règles :
// - type-enum + type-case (minuscules)
// - scope optionnel, ! optionnel pour breaking change
// - header-max-length <= 100
// - subject-empty (never), subject-full-stop (pas de '.' final), subject-case (ne commence pas par une majuscule)
var pattern = @"^(?=.{1,100}$)(?:build|chore|ci|docs|feat|fix|perf|refactor|revert|style|test)(?:\([a-z0-9\-_/]+\))?!?: (?![A-Z]).+(?<!\.)$";

if (Regex.IsMatch(header, pattern))
    return 0;

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("✖ Message de commit invalide (@commitlint/config-conventional).");
Console.ResetColor();
Console.WriteLine($"  Reçu : {header}");
Console.WriteLine("  Règles : type(scope?): sujet en minuscules, max 100 caractères, sans point final.");
Console.WriteLine("  Types  : build, chore, ci, docs, feat, fix, perf, refactor, revert, style, test");
Console.WriteLine("  Exemple: feat(maui): ajout de la page de connexion");

return 1;