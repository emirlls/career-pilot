using CareerPilot.Entities.Companies;

namespace CareerPilot.Models.Companies;

public sealed record CreatedCompanyInvitation(CompanyInvitation Invitation, string Token);
