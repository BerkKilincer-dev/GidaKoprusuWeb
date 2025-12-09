namespace WEBSERVİSLERİPROJE.Services
{
    public class AiAnalysisResult
    {
        public string Category { get; set; }
        public int Priority { get; set; }
    }
    public class AiService
    {
        public AiAnalysisResult AnalyzeDescription(string description)
        {
            var result = new AiAnalysisResult();
            description = description.ToLower();

            // Basit Kural Tabanlı AI Simülasyonu
            if (description.Contains("et") || description.Contains("tavuk") || description.Contains("süt"))
            {
                result.Category = "Hayvansal Gıda";
                result.Priority = 9; // Bozulma riski yüksek, acil!
            }
            else if (description.Contains("ekmek") || description.Contains("makarna"))
            {
                result.Category = "Tahıl";
                result.Priority = 5;
            }
            else if (description.Contains("domates") || description.Contains("elma"))
            {
                result.Category = "Sebze/Meyve";
                result.Priority = 7;
            }
            else
            {
                result.Category = "Genel Gıda";
                result.Priority = 3;
            }

            return result;
        }
    }
}

