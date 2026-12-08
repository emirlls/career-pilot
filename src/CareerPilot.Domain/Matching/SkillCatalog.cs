using System.Collections.Generic;
using System.Linq;

namespace CareerPilot.Matching;

/// <summary>
/// A small controlled vocabulary of skills. Aliases name the same skill (C# = csharp); <c>implies</c> is a
/// directed "is a kind of" (ASP.NET Core → .NET Core → .NET, PostgreSQL → SQL), so having the specific skill
/// satisfies the general requirement but not the other way round; skills of a family (Docker, Kubernetes) are
/// related, which is never shown as equivalent. Unknown skills still match by their own name.
/// </summary>
public static class SkillCatalog
{
    public const string Version = "skills-2026-12-08";

    private sealed record Entry(string Name, string[] Aliases, string[] Families, string[] Implies);

    private static readonly Entry[] Entries =
    [
        new(".NET", [".net", "dotnet", ".net 5", ".net 6", ".net 7", ".net 8", ".net 9", ".net 10"], ["dotnet"], []),
        new(".NET Core", [".net core", "net core", "dotnet core"], ["dotnet"], [".NET"]),
        new(".NET Framework", [".net framework", "net framework"], ["dotnet"], [".NET"]),
        new("ASP.NET Core", ["asp.net core", "aspnet core", "asp.net core mvc", "asp.net core web api"], ["dotnet", "web-backend"], [".NET Core"]),
        new("ASP.NET", ["asp.net", "asp.net mvc", "asp.net web api", "aspnet"], ["dotnet", "web-backend"], [".NET Framework"]),
        new("C#", ["c#", "csharp", "c sharp"], ["dotnet"], []),
        new("Entity Framework Core", ["entity framework core", "ef core", "efcore"], ["dotnet", "orm"], ["Entity Framework"]),
        new("Entity Framework", ["entity framework", "ef6"], ["dotnet", "orm"], []),
        new("ABP Framework", ["abp", "abp framework", "abp.io"], ["dotnet"], ["ASP.NET Core"]),
        new("Java", ["java"], ["jvm"], []),
        new("Spring Boot", ["spring boot", "springboot"], ["jvm", "web-backend"], ["Spring"]),
        new("Spring", ["spring", "spring framework"], ["jvm", "web-backend"], ["Java"]),
        new("Kotlin", ["kotlin"], ["jvm", "mobile"], []),
        new("Python", ["python", "python3"], ["python"], []),
        new("Django", ["django"], ["python", "web-backend"], ["Python"]),
        new("Flask", ["flask"], ["python", "web-backend"], ["Python"]),
        new("FastAPI", ["fastapi"], ["python", "web-backend"], ["Python"]),
        new("pandas", ["pandas"], ["python", "data"], ["Python"]),
        new("JavaScript", ["javascript", "js", "ecmascript", "es6"], ["javascript"], []),
        new("TypeScript", ["typescript", "ts"], ["javascript"], ["JavaScript"]),
        new("Node.js", ["node.js", "nodejs", "node"], ["javascript", "web-backend"], ["JavaScript"]),
        new("React", ["react", "react.js", "reactjs"], ["javascript", "frontend"], ["JavaScript"]),
        new("Next.js", ["next.js", "nextjs"], ["javascript", "frontend"], ["React"]),
        new("Angular", ["angular", "angular 2+"], ["javascript", "frontend"], ["TypeScript"]),
        new("AngularJS", ["angularjs", "angular.js"], ["javascript", "frontend"], ["JavaScript"]),
        new("Vue.js", ["vue", "vue.js", "vuejs"], ["javascript", "frontend"], ["JavaScript"]),
        new("HTML", ["html", "html5"], ["frontend"], []),
        new("CSS", ["css", "css3", "scss", "sass"], ["frontend"], []),
        new("PHP", ["php"], ["php", "web-backend"], []),
        new("Laravel", ["laravel"], ["php", "web-backend"], ["PHP"]),
        new("Go", ["go", "golang"], ["go"], []),
        new("SQL", ["sql"], ["database"], []),
        new("PostgreSQL", ["postgresql", "postgres", "psql"], ["database"], ["SQL"]),
        new("Microsoft SQL Server", ["sql server", "mssql", "ms sql", "microsoft sql server", "t-sql", "tsql"], ["database"], ["SQL"]),
        new("MySQL", ["mysql", "mariadb"], ["database"], ["SQL"]),
        new("Oracle Database", ["oracle", "oracle database", "pl/sql", "plsql"], ["database"], ["SQL"]),
        new("SQLite", ["sqlite"], ["database"], ["SQL"]),
        new("MongoDB", ["mongodb", "mongo"], ["database", "nosql"], []),
        new("Redis", ["redis"], ["database", "nosql"], []),
        new("Elasticsearch", ["elasticsearch", "elastic search", "opensearch"], ["database", "nosql"], []),
        new("Docker", ["docker", "docker compose", "docker-compose"], ["containers"], []),
        new("Kubernetes", ["kubernetes", "k8s"], ["containers"], []),
        new("OpenShift", ["openshift"], ["containers"], ["Kubernetes"]),
        new("Helm", ["helm"], ["containers"], ["Kubernetes"]),
        new("AWS", ["aws", "amazon web services"], ["cloud"], []),
        new("Azure", ["azure", "microsoft azure"], ["cloud"], []),
        new("Google Cloud", ["google cloud", "gcp", "google cloud platform"], ["cloud"], []),
        new("Terraform", ["terraform"], ["iac"], []),
        new("Ansible", ["ansible"], ["iac"], []),
        new("CI/CD", ["ci/cd", "ci cd", "cicd", "continuous integration", "continuous delivery", "continuous deployment"], ["cicd"], []),
        new("GitHub Actions", ["github actions"], ["cicd"], ["CI/CD"]),
        new("GitLab CI", ["gitlab ci", "gitlab ci/cd"], ["cicd"], ["CI/CD"]),
        new("Jenkins", ["jenkins"], ["cicd"], ["CI/CD"]),
        new("Azure DevOps", ["azure devops", "azure pipelines", "tfs"], ["cicd"], ["CI/CD"]),
        new("Git", ["git"], ["vcs"], []),
        new("RabbitMQ", ["rabbitmq", "rabbit mq"], ["messaging"], []),
        new("Apache Kafka", ["kafka", "apache kafka"], ["messaging"], []),
        new("REST API", ["rest", "rest api", "restful", "restful api", "web api"], ["api"], []),
        new("GraphQL", ["graphql"], ["api"], []),
        new("gRPC", ["grpc"], ["api"], []),
        new("Microservices", ["microservices", "microservice", "mikroservis", "mikroservisler", "micro services"], ["architecture"], []),
        new("Linux", ["linux", "ubuntu", "debian", "centos", "red hat", "rhel"], ["os"], []),
        new("Machine Learning", ["machine learning", "makine ogrenmesi", "makine öğrenmesi", "ml"], ["ml"], []),
        new("Deep Learning", ["deep learning", "derin ogrenme", "derin öğrenme"], ["ml"], ["Machine Learning"]),
        new("PyTorch", ["pytorch"], ["ml"], ["Deep Learning"]),
        new("TensorFlow", ["tensorflow", "keras"], ["ml"], ["Deep Learning"]),
        new("scikit-learn", ["scikit-learn", "sklearn", "scikit learn"], ["ml"], ["Machine Learning"]),
        new("NLP", ["nlp", "natural language processing", "dogal dil isleme", "doğal dil işleme"], ["ml"], ["Machine Learning"]),
        new("Power BI", ["power bi", "powerbi"], ["data"], []),
        new("Tableau", ["tableau"], ["data"], []),
        new("Excel", ["excel", "microsoft excel", "ms excel"], ["data"], []),
        new("Unit Testing", ["unit testing", "unit test", "birim test", "xunit", "nunit", "junit", "pytest", "jest"], ["testing"], []),
        new("Swift", ["swift"], ["mobile"], []),
        new("Flutter", ["flutter"], ["mobile"], []),
        new("React Native", ["react native"], ["mobile", "javascript"], ["JavaScript"]),
        new("Scrum", ["scrum", "agile", "çevik", "cevik"], ["process"], [])
    ];

    /// <summary>
    /// Names that are also everyday words ("react to", "go live", "the rest"); they still match a listed skill but are
    /// not searched for in free text, where they would produce false evidence.
    /// </summary>
    private static readonly HashSet<string> AmbiguousTerms = ["go", "ts", "node", "rest", "spring", "swift", "excel", "react", "ml"];

    private static readonly Dictionary<string, Entry> ByAlias = BuildAliasIndex();
    private static readonly Dictionary<string, Entry> ByName = Entries.ToDictionary(e => MatchText.Normalize(e.Name));

    /// <summary>A stable key of the skill: the catalog name for known skills, the normalized text otherwise.</summary>
    public static string GetKey(string skill)
    {
        var normalized = MatchText.Normalize(skill);
        return ByAlias.TryGetValue(normalized, out var entry) ? MatchText.Normalize(entry.Name) : normalized;
    }

    /// <summary>Whether a candidate with <paramref name="candidateSkill"/> has the <paramref name="requiredSkill"/>.</summary>
    public static bool Satisfies(string candidateSkill, string requiredSkill)
    {
        var requiredKey = GetKey(requiredSkill);
        return GetKey(candidateSkill) == requiredKey || GetImpliedKeys(GetKey(candidateSkill)).Contains(requiredKey);
    }

    /// <summary>Same family but neither satisfies the other, e.g. Docker and Kubernetes, MySQL and PostgreSQL.</summary>
    public static bool AreRelated(string candidateSkill, string requiredSkill)
    {
        if (Satisfies(candidateSkill, requiredSkill)
            || !ByName.TryGetValue(GetKey(candidateSkill), out var candidate)
            || !ByName.TryGetValue(GetKey(requiredSkill), out var required))
        {
            return false;
        }

        return candidate.Families.Intersect(required.Families).Any();
    }

    /// <summary>
    /// Normalized terms whose mention in a resume shows the skill: its own aliases and those of every more
    /// specific skill that implies it (a requirement of "SQL" is shown by "PostgreSQL").
    /// </summary>
    public static IReadOnlyList<string> GetSearchTerms(string skill)
    {
        var key = GetKey(skill);
        if (!ByName.ContainsKey(key))
        {
            return AmbiguousTerms.Contains(key) ? [] : [key];
        }

        return Entries
            .Where(e => MatchText.Normalize(e.Name) == key || GetImpliedKeys(MatchText.Normalize(e.Name)).Contains(key))
            .SelectMany(e => e.Aliases.Append(e.Name))
            .Select(MatchText.Normalize)
            .Where(term => !AmbiguousTerms.Contains(term))
            .Distinct()
            .OrderByDescending(term => term.Length)
            .ThenBy(term => term, System.StringComparer.Ordinal)
            .ToList();
    }

    private static HashSet<string> GetImpliedKeys(string key)
    {
        var implied = new HashSet<string>();
        var pending = new Stack<string>([key]);
        while (pending.Count > 0)
        {
            if (!ByName.TryGetValue(pending.Pop(), out var entry))
            {
                continue;
            }

            foreach (var parent in entry.Implies.Select(MatchText.Normalize))
            {
                if (implied.Add(parent))
                {
                    pending.Push(parent);
                }
            }
        }

        return implied;
    }

    private static Dictionary<string, Entry> BuildAliasIndex()
    {
        var index = new Dictionary<string, Entry>();
        foreach (var entry in Entries)
        {
            foreach (var alias in entry.Aliases.Append(entry.Name).Select(MatchText.Normalize))
            {
                index.TryAdd(alias, entry);
            }
        }

        return index;
    }
}
