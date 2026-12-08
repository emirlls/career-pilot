using System;
using System.Collections.Generic;
using CareerPilot.Models.Matching;

namespace CareerPilot.Matching;

public static class SemanticSearch
{
    /// <summary>Cosine similarity of two vectors of the same size; 0 when either is empty or zero.</summary>
    public static double Cosine(IReadOnlyList<float> left, IReadOnlyList<float> right)
    {
        if (left.Count == 0 || left.Count != right.Count)
        {
            return 0;
        }

        double dot = 0, leftNorm = 0, rightNorm = 0;
        for (var i = 0; i < left.Count; i++)
        {
            dot += left[i] * right[i];
            leftNorm += left[i] * left[i];
            rightNorm += right[i] * right[i];
        }

        return leftNorm == 0 || rightNorm == 0 ? 0 : dot / (Math.Sqrt(leftNorm) * Math.Sqrt(rightNorm));
    }

    /// <summary>The passage most similar to the query; the earlier passage wins a tie, so results are reproducible.</summary>
    public static SemanticHit? FindBest(IReadOnlyList<float> query, IReadOnlyList<(MatchPassage Passage, float[] Vector)> passages)
    {
        SemanticHit? best = null;
        foreach (var (passage, vector) in passages)
        {
            var similarity = Cosine(query, vector);
            if (best is null || similarity > best.Similarity)
            {
                best = new SemanticHit(passage, similarity);
            }
        }

        return best;
    }
}
