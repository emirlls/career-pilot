using CareerPilot.Assistant;
using Shouldly;
using Xunit;

namespace CareerPilot.CareerAssistant;

public class LexicalSearchTests
{
    [Fact]
    public void Stop_words_are_dropped_and_long_words_are_stemmed()
    {
        LexicalSearch.Terms("Benim Kubernetes deneyimim nedir? C# ve Go").ShouldBe(["kuber", "deney", "c#"]);
    }

    [Theory]
    [InlineData("Kubernetes deneyimim nedir", "Acme'de Kubernetes deneyimlerim oldu.", 1)]
    [InlineData("Kubernetes deneyimim nedir", "Kubernetes kullandım.", 0.5)]
    [InlineData("Kubernetes deneyimim nedir", "Tatil planı.", 0)]
    [InlineData("ne nasıl", "Her şey.", 0)]
    public void The_overlap_is_the_share_of_question_words_found(string question, string passage, double expected)
    {
        LexicalSearch.Overlap(LexicalSearch.Terms(question), passage).ShouldBe(expected);
    }
}
