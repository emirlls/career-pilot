using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Extensions;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Assistant;

/// <summary>
/// Answers a career-assistant task: searches the user's sources, labels the passages S1..Sn, asks the model and maps
/// the cited ids back to the resume, job or note they came from.
/// </summary>
public class CareerAssistantResponder : ITransientDependency
{
    private readonly CareerKnowledgeRetriever _careerKnowledgeRetriever;
    private readonly ICareerAssistantProvider _iCareerAssistantProvider;

    public CareerAssistantResponder(CareerKnowledgeRetriever careerKnowledgeRetriever, ICareerAssistantProvider careerAssistantProvider)
    {
        _careerKnowledgeRetriever = careerKnowledgeRetriever;
        _iCareerAssistantProvider = careerAssistantProvider;
    }

    /// <returns>The <see cref="CareerAssistantAnswerDto"/> as JSON, stored as the task result.</returns>
    public async Task<ChatCompletionResult> AnswerAsync(AiTask aiTask, CareerAssistantTaskInput input, CancellationToken cancellationToken = default)
    {
        var retrieval = await _careerKnowledgeRetriever.RetrieveAsync(
            aiTask.TenantId, aiTask.UserId, input.Question, aiTask.IsLastAttempt, cancellationToken);
        if (retrieval.Failure is not null)
        {
            return ChatCompletionResult.Failed(retrieval.Failure);
        }

        var labelled = retrieval.Passages
            .Select((passage, index) => (Id: CareerAssistantConstants.SourceIdPrefix + (index + 1), Passage: passage))
            .ToList();
        var request = new CareerAssistantRequest(
            input.Question,
            input.History ?? [],
            labelled.Select(l => new CareerAssistantSource(l.Id, l.Passage.Passage.Title, l.Passage.Passage.Text)).ToList());

        var result = await _iCareerAssistantProvider.AnswerAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            return ChatCompletionResult.Failed(result.Failure!);
        }

        var byId = labelled.ToDictionary(l => l.Id, l => l.Passage, StringComparer.Ordinal);
        var citations = result.Citations!
            .Where(byId.ContainsKey)
            .Select(id => ToCitation(id, byId[id]))
            .ToList();
        var answer = new CareerAssistantAnswerDto(result.Answer!, citations.Count > 0, retrieval.Mode, labelled.Count, citations);
        return ChatCompletionResult.Success(result.ModelName!, JsonSerializer.Serialize(answer, JsonSerializerOptionsProvider.Web));
    }

    private static CareerAssistantCitationDto ToCitation(string id, RetrievedPassage passage)
    {
        var text = passage.Passage.Text;
        var excerpt = text.Length <= CareerAssistantConstants.ExcerptMaxLength
            ? text
            : text[..CareerAssistantConstants.ExcerptMaxLength].TrimEnd() + "…";
        return new CareerAssistantCitationDto(id, passage.Source.Type, passage.Source.SourceId, passage.Source.Label, excerpt);
    }
}
