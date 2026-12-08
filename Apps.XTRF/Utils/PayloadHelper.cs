using Blackbird.Applications.Sdk.Utils.Parsers;

namespace Apps.XTRF.Utils;

public static class PayloadHelper
{
    public static List<Dictionary<string, int>> GenerateLanguageCombination(string? sourceLangId, string? targetLangId)
    {
        if (string.IsNullOrWhiteSpace(sourceLangId) || string.IsNullOrWhiteSpace(targetLangId))
            return [];

        return
        [
            new()
            {
                { "sourceLanguageId", (int)IntParser.Parse(sourceLangId, nameof(sourceLangId))! },
                { "targetLanguageId", (int)IntParser.Parse(targetLangId, nameof(targetLangId))! }
            }
        ];
    }
}