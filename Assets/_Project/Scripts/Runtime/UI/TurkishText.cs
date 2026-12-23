namespace FeverDream.UI
{
    /// <summary>Casing for the lettering font, which only has capitals and draws a lower-case i without its dot.</summary>
    public static class TurkishText
    {
        /// <summary>Turkish needs İ for i and I for ı, which ToUpperInvariant gets wrong.</summary>
        public static string Upper(string text) =>
            string.IsNullOrEmpty(text) ? text : text.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();
    }
}
