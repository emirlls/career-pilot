using System.Linq;
using CareerPilot.Constants;
using Shouldly;
using Xunit;

namespace CareerPilot.Matching;

public class AssistantPassageTests
{
    [Fact]
    public void Free_text_is_split_into_labelled_masked_passages()
    {
        var description = string.Join("\n", Enumerable.Range(1, 40).Select(i => $"- Madde {i}: uzun bir açıklama cümlesi burada yer alıyor."));

        var passages = MatchPassageBuilder.BuildText("Backend — Acme", description + "\nİletişim: ik@acme.com", ["Aranan nitelikler: C#"]);

        passages.Count.ShouldBeGreaterThan(1);
        passages.ShouldAllBe(p => p.StartsWith("Backend — Acme\n") && p.Length <= JobMatchConstants.MaxPassageCharacters);
        passages.ShouldNotContain(p => p.Contains("ik@acme.com"));
        passages.Last().ShouldEndWith("Aranan nitelikler: C#");
    }

    [Fact]
    public void A_label_without_text_is_one_passage_and_nothing_gives_none()
    {
        MatchPassageBuilder.BuildText("Plan", null).ShouldBe(["Plan"]);
        MatchPassageBuilder.BuildText(null, " ").ShouldBeEmpty();
    }
}
