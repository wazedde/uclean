using System.Text.RegularExpressions;

namespace uclean;

public sealed record ReplacementRule(Regex Pattern, string Replacement);

public class RuleRegistry
{
    private readonly List<(string Replacement, string RawChars)> _allRules;
    public List<ReplacementRule> Replacements { get; }

    public RuleRegistry(bool allowLatin1)
    {
        _allRules =
        [
            // Quotation marks
            ("\"", "«»„"),
            ("'", "´"),
            ("'", "‹›"),

            // Dashes / hyphens
            ("-", "–‑‒−"),
            ("--", "—―"),

            // Punctuation
            ("...", "…⋯"),
            (".", "·"),
            ("*", "•∙‣"),

            // Whitespace / invisible characters
            (" ", "\u00A0\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A\u202F\u205F\u3000"),
            ("", "\u200B\u200C\u200D\uFEFF"),
            ("", "\u00AD"),

            // Currency
            ("EUR", "€"),
            ("GBP", "£"),
            ("JPY", "¥"),
            ("cent", "¢"),

            // Legal / symbols
            ("(c)", "©"),
            ("(tm)", "™"),
            ("(r)", "®"),
            ("Section ", "§"),
            ("Paragraph ", "¶"),
            ("+", "†‡"),

            // Arrows
            ("->", "➔→⟶⇒⇾⟾"),
            ("<-", "←⟵⇐⇽⟽"),
            ("<->", "↔⇔"),

            // Math operators / comparison
            ("*", "×⋅"),
            ("/", "÷"),
            ("<=", "≤≦"),
            (">=", "≥≧"),
            ("!=", "≠"),
            ("~=", "≈≃≅"),
            ("+/-", "±"),
            ("sqrt", "√"),
            ("infinity", "∞"),
            ("pi", "π"),
            ("==", "≡"),
            ("!=", "≢"),
            ("<<", "≪"),
            (">>", "≫"),
            ("^", "⊕"),

            // Angle brackets / norms
            ("<", "⟨"),
            (">", "⟩"),
            ("||", "‖"),

            // Fractions
            ("1/2", "½"),
            ("1/4", "¼"),
            ("3/4", "¾"),
            ("1/3", "⅓"),
            ("2/3", "⅔"),
            ("1/8", "⅛"),
            ("3/8", "⅜"),
            ("5/8", "⅝"),
            ("7/8", "⅞"),

            // Logic / set theory
            ("!", "¬"),
            ("&&", "∧"),
            ("||", "∨"),
            ("forall", "∀"),
            ("exists", "∃"),
            ("in", "∈"),
            ("not in", "∉"),
            ("{}", "∅"),
            ("subset", "⊂⊆"),
            ("union", "∪"),
            ("intersect", "∩"),

            // Calculus / analysis
            ("sum", "∑"),
            ("product", "∏"),
            ("integral", "∫"),
            ("grad", "∇"),
            ("'", "′"),
            ("''", "″"),

            // Greek letters
            ("alpha", "α"),
            ("beta", "β"),
            ("gamma", "γ"),
            ("delta", "δ"),
            ("epsilon", "εϵ"),
            ("zeta", "ζ"),
            ("eta", "η"),
            ("theta", "θϑ"),
            ("iota", "ι"),
            ("kappa", "κ"),
            ("lambda", "λ"),
            ("mu", "μµ"),
            ("nu", "ν"),
            ("xi", "ξ"),
            ("rho", "ρ"),
            ("sigma", "σ"),
            ("tau", "τ"),
            ("upsilon", "υ"),
            ("phi", "φϕ"),
            ("chi", "χ"),
            ("psi", "ψ"),
            ("omega", "ω"),
            ("Gamma", "Γ"),
            ("Delta", "Δ"),
            ("Theta", "Θ"),
            ("Lambda", "Λ"),
            ("Xi", "Ξ"),
            ("Pi", "Π"),
            ("Sigma", "Σ"),
            ("Phi", "Φ"),
            ("Psi", "Ψ"),
            ("Omega", "Ω"),

            // Superscript / subscript digits
            ("0", "⁰₀"),
            ("1", "¹₁"),
            ("2", "²₂"),
            ("3", "³₃"),
            ("4", "⁴₄"),
            ("5", "⁵₅"),
            ("6", "⁶₆"),
            ("7", "⁷₇"),
            ("8", "⁸₈"),
            ("9", "⁹₉"),
        ];

        Replacements = _allRules
            .Select(r =>
            {
                var chars = r.RawChars.AsEnumerable();
                if (allowLatin1)
                {
                    chars = chars.Where(c => !IsLatin1Char(c));
                }

                char[] filteredChars = chars.ToArray();
                if (filteredChars.Length == 0)
                    return (Pattern: (Regex?)null, Replacement: (string?)null, Valid: false);

                string escaped = string.Concat(filteredChars.Select(c => Regex.Escape(c.ToString())));
                var regex = new Regex($"[{escaped}]", RegexOptions.Compiled);
                string replacement = r.Replacement;
                return (Pattern: regex, Replacement: replacement, Valid: true);
            })
            .Where(r => r.Valid)
            .Select(r => new ReplacementRule(Pattern: r.Pattern!, Replacement: r.Replacement!))
            .ToList();
    }

    public Regex BuildRegex()
    {
        string pattern = string.Join("|", Replacements.Select(r => r.Pattern.ToString()));
        return new Regex(pattern, RegexOptions.Compiled);
    }

    public void PrintRules()
    {
        var latin1Rules = new List<(string Chars, string Replacement)>();
        var unicodeRules = new List<(string Chars, string Replacement)>();

        foreach (var rule in _allRules)
        {
            char[] latin1Chars = rule.RawChars.Where(IsLatin1Char).ToArray();
            char[] unicodeChars = rule.RawChars.Where(c => !IsLatin1Char(c)).ToArray();

            if (latin1Chars.Length > 0)
            {
                latin1Rules.Add((FormatChars(latin1Chars), rule.Replacement));
            }
            if (unicodeChars.Length > 0)
            {
                unicodeRules.Add((FormatChars(unicodeChars), rule.Replacement));
            }
        }

        Console.WriteLine("Unicode Replacement Rules:");

        if (latin1Rules.Count > 0)
        {
            Console.WriteLine("\nLatin-1 Supplement (128-255):");
            Console.WriteLine("-----------------------------");
            foreach (var rule in latin1Rules)
            {
                Console.WriteLine($"{rule.Chars,-20} -> '{rule.Replacement}'");
            }
        }

        if (unicodeRules.Count > 0)
        {
            Console.WriteLine("\nOther Unicode Characters:");
            Console.WriteLine("-------------------------");
            foreach (var rule in unicodeRules)
            {
                Console.WriteLine($"{rule.Chars,-20} -> '{rule.Replacement}'");
            }
        }
    }

    private static bool IsLatin1Char(char c) => c >= 128 && c <= 255;

    private static string FormatChars(IEnumerable<char> chars)
    {
        return string.Join(", ", chars.Select(c =>
            char.IsWhiteSpace(c) || char.IsControl(c) || char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.Format ? $"U+{(int)c:X4}" : c.ToString()));
    }
}
