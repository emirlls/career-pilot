using CareerPilot.Entities.Documents;
using CareerPilot.Repositories.Documents;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Testing;
using Volo.Abp.Uow;
using Xunit;

namespace CareerPilot.Documents;

public sealed class ResumeDocumentOwnershipTests : AbpIntegratedTest<CareerPilotApplicationTestModule>
{
    protected override void SetAbpApplicationCreationOptions(AbpApplicationCreationOptions options)
    {
        options.UseAutofac();
    }

    [Fact]
    public async Task Personal_documents_remain_user_scoped_when_a_company_tenant_is_selected()
    {
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var document = new ResumeDocument(
            Guid.NewGuid(), userId, "resume.pdf", "application/pdf", Guid.NewGuid().ToString("N"),
            new string('A', 64), 128, DateTime.UtcNow);
        var otherDocument = new ResumeDocument(
            Guid.NewGuid(), otherUserId, "other.pdf", "application/pdf", Guid.NewGuid().ToString("N"),
            new string('B', 64), 128, DateTime.UtcNow);

        await InsertPersonalDocumentAsync(document);
        await InsertPersonalDocumentAsync(otherDocument);

        using (GetRequiredService<ICurrentTenant>().Change(tenantId))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            var repository = GetRequiredService<IResumeDocumentRepository>();
            var ownedDocument = await repository.FindOwnedAsync(document.Id, userId);
            var foreignDocument = await repository.FindOwnedAsync(otherDocument.Id, userId);
            var ownedList = await repository.GetListOwnedAsync(userId);

            Assert.Equal(document.Id, ownedDocument?.Id);
            Assert.Null(foreignDocument);
            Assert.Single(ownedList);
            await unitOfWork.CompleteAsync();
        }
    }

    private async Task InsertPersonalDocumentAsync(ResumeDocument document)
    {
        using (GetRequiredService<ICurrentTenant>().Change(null))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            await GetRequiredService<IResumeDocumentRepository>().InsertAsync(document, autoSave: true);
            await unitOfWork.CompleteAsync();
        }
    }
}
