public class ChromaOptions
{
    public const string SectionName = "Chroma";

    public string BaseUrl { get; set; } = "http://localhost:8000";

        public string Tenant { get; set; }
        = "default_tenant";

        public string Database { get; set; }
            = "default_database";

        public string CollectionName { get; set; }
            = "documents";
}