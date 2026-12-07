using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class SnakeCaseDatabaseNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpOrganizationUnitRoles_AbpOrganizationUnits_OrganizationU~",
                table: "AbpOrganizationUnitRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpOrganizationUnitRoles_AbpRoles_RoleId",
                table: "AbpOrganizationUnitRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpRoleClaims_AbpRoles_RoleId",
                table: "AbpRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpTenantConnectionStrings_AbpTenants_TenantId",
                table: "AbpTenantConnectionStrings");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserClaims_AbpUsers_UserId",
                table: "AbpUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserLogins_AbpUsers_UserId",
                table: "AbpUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpOrganizationUnits_OrganizationU~",
                table: "AbpUserOrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                table: "AbpUserOrganizationUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserPasskeys_AbpUsers_UserId",
                table: "AbpUserPasskeys");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserPasswordHistories_AbpUsers_UserId",
                table: "AbpUserPasswordHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserRoles_AbpRoles_RoleId",
                table: "AbpUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserRoles_AbpUsers_UserId",
                table: "AbpUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AbpUserTokens_AbpUsers_UserId",
                table: "AbpUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_OpenIddictAuthorizations_OpenIddictApplications_Application~",
                table: "OpenIddictAuthorizations");

            migrationBuilder.DropForeignKey(
                name: "FK_OpenIddictTokens_OpenIddictApplications_ApplicationId",
                table: "OpenIddictTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_OpenIddictTokens_OpenIddictAuthorizations_AuthorizationId",
                table: "OpenIddictTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_individual_profiles",
                schema: "career_pilot",
                table: "individual_profiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_company_memberships",
                schema: "career_pilot",
                table: "company_memberships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_company_invitations",
                schema: "career_pilot",
                table: "company_invitations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OpenIddictTokens",
                table: "OpenIddictTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OpenIddictScopes",
                table: "OpenIddictScopes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OpenIddictAuthorizations",
                table: "OpenIddictAuthorizations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OpenIddictApplications",
                table: "OpenIddictApplications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserTokens",
                table: "AbpUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUsers",
                table: "AbpUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserRoles",
                table: "AbpUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserPasswordHistories",
                table: "AbpUserPasswordHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserPasskeys",
                table: "AbpUserPasskeys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserOrganizationUnits",
                table: "AbpUserOrganizationUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserLogins",
                table: "AbpUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserDelegations",
                table: "AbpUserDelegations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpUserClaims",
                table: "AbpUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpTenants",
                table: "AbpTenants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpTenantConnectionStrings",
                table: "AbpTenantConnectionStrings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpSettings",
                table: "AbpSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpSettingDefinitions",
                table: "AbpSettingDefinitions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpSessions",
                table: "AbpSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpSecurityLogs",
                table: "AbpSecurityLogs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpRoles",
                table: "AbpRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpRoleClaims",
                table: "AbpRoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpResourcePermissionGrants",
                table: "AbpResourcePermissionGrants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpPermissions",
                table: "AbpPermissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpPermissionGroups",
                table: "AbpPermissionGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpPermissionGrants",
                table: "AbpPermissionGrants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpOrganizationUnits",
                table: "AbpOrganizationUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpOrganizationUnitRoles",
                table: "AbpOrganizationUnitRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpLinkUsers",
                table: "AbpLinkUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpClaimTypes",
                table: "AbpClaimTypes");

            migrationBuilder.RenameTable(
                name: "OpenIddictTokens",
                newName: "open_iddict_tokens");

            migrationBuilder.RenameTable(
                name: "OpenIddictScopes",
                newName: "open_iddict_scopes");

            migrationBuilder.RenameTable(
                name: "OpenIddictAuthorizations",
                newName: "open_iddict_authorizations");

            migrationBuilder.RenameTable(
                name: "OpenIddictApplications",
                newName: "open_iddict_applications");

            migrationBuilder.RenameTable(
                name: "AbpUserTokens",
                newName: "abp_user_tokens");

            migrationBuilder.RenameTable(
                name: "AbpUsers",
                newName: "abp_users");

            migrationBuilder.RenameTable(
                name: "AbpUserRoles",
                newName: "abp_user_roles");

            migrationBuilder.RenameTable(
                name: "AbpUserPasswordHistories",
                newName: "abp_user_password_histories");

            migrationBuilder.RenameTable(
                name: "AbpUserPasskeys",
                newName: "abp_user_passkeys");

            migrationBuilder.RenameTable(
                name: "AbpUserOrganizationUnits",
                newName: "abp_user_organization_units");

            migrationBuilder.RenameTable(
                name: "AbpUserLogins",
                newName: "abp_user_logins");

            migrationBuilder.RenameTable(
                name: "AbpUserDelegations",
                newName: "abp_user_delegations");

            migrationBuilder.RenameTable(
                name: "AbpUserClaims",
                newName: "abp_user_claims");

            migrationBuilder.RenameTable(
                name: "AbpTenants",
                newName: "abp_tenants");

            migrationBuilder.RenameTable(
                name: "AbpTenantConnectionStrings",
                newName: "abp_tenant_connection_strings");

            migrationBuilder.RenameTable(
                name: "AbpSettings",
                newName: "abp_settings");

            migrationBuilder.RenameTable(
                name: "AbpSettingDefinitions",
                newName: "abp_setting_definitions");

            migrationBuilder.RenameTable(
                name: "AbpSessions",
                newName: "abp_sessions");

            migrationBuilder.RenameTable(
                name: "AbpSecurityLogs",
                newName: "abp_security_logs");

            migrationBuilder.RenameTable(
                name: "AbpRoles",
                newName: "abp_roles");

            migrationBuilder.RenameTable(
                name: "AbpRoleClaims",
                newName: "abp_role_claims");

            migrationBuilder.RenameTable(
                name: "AbpResourcePermissionGrants",
                newName: "abp_resource_permission_grants");

            migrationBuilder.RenameTable(
                name: "AbpPermissions",
                newName: "abp_permissions");

            migrationBuilder.RenameTable(
                name: "AbpPermissionGroups",
                newName: "abp_permission_groups");

            migrationBuilder.RenameTable(
                name: "AbpPermissionGrants",
                newName: "abp_permission_grants");

            migrationBuilder.RenameTable(
                name: "AbpOrganizationUnits",
                newName: "abp_organization_units");

            migrationBuilder.RenameTable(
                name: "AbpOrganizationUnitRoles",
                newName: "abp_organization_unit_roles");

            migrationBuilder.RenameTable(
                name: "AbpLinkUsers",
                newName: "abp_link_users");

            migrationBuilder.RenameTable(
                name: "AbpClaimTypes",
                newName: "abp_claim_types");

            migrationBuilder.RenameIndex(
                name: "IX_individual_profiles_user_id",
                schema: "career_pilot",
                table: "individual_profiles",
                newName: "ix_individual_profiles_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_company_memberships_user_id_is_active",
                schema: "career_pilot",
                table: "company_memberships",
                newName: "ix_company_memberships_user_id_is_active");

            migrationBuilder.RenameIndex(
                name: "IX_company_memberships_tenant_id_user_id",
                schema: "career_pilot",
                table: "company_memberships",
                newName: "ix_company_memberships_tenant_id_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_company_invitations_tenant_id_token_hash",
                schema: "career_pilot",
                table: "company_invitations",
                newName: "ix_company_invitations_tenant_id_token_hash");

            migrationBuilder.RenameIndex(
                name: "IX_company_invitations_tenant_id_email_accepted_at",
                schema: "career_pilot",
                table: "company_invitations",
                newName: "ix_company_invitations_tenant_id_email_accepted_at");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "open_iddict_tokens",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "open_iddict_tokens",
                newName: "subject");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "open_iddict_tokens",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Properties",
                table: "open_iddict_tokens",
                newName: "properties");

            migrationBuilder.RenameColumn(
                name: "Payload",
                table: "open_iddict_tokens",
                newName: "payload");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "open_iddict_tokens",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ReferenceId",
                table: "open_iddict_tokens",
                newName: "reference_id");

            migrationBuilder.RenameColumn(
                name: "RedemptionDate",
                table: "open_iddict_tokens",
                newName: "redemption_date");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "open_iddict_tokens",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "ExpirationDate",
                table: "open_iddict_tokens",
                newName: "expiration_date");

            migrationBuilder.RenameColumn(
                name: "CreationDate",
                table: "open_iddict_tokens",
                newName: "creation_date");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "open_iddict_tokens",
                newName: "concurrency_stamp");

            migrationBuilder.RenameColumn(
                name: "AuthorizationId",
                table: "open_iddict_tokens",
                newName: "authorization_id");

            migrationBuilder.RenameColumn(
                name: "ApplicationId",
                table: "open_iddict_tokens",
                newName: "application_id");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictTokens_ReferenceId",
                table: "open_iddict_tokens",
                newName: "ix_open_iddict_tokens_reference_id");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictTokens_AuthorizationId",
                table: "open_iddict_tokens",
                newName: "ix_open_iddict_tokens_authorization_id");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictTokens_ApplicationId_Status_Subject_Type",
                table: "open_iddict_tokens",
                newName: "ix_open_iddict_tokens_application_id_status_subject_type");

            migrationBuilder.RenameColumn(
                name: "Resources",
                table: "open_iddict_scopes",
                newName: "resources");

            migrationBuilder.RenameColumn(
                name: "Properties",
                table: "open_iddict_scopes",
                newName: "properties");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "open_iddict_scopes",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Descriptions",
                table: "open_iddict_scopes",
                newName: "descriptions");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "open_iddict_scopes",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "open_iddict_scopes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "LastModifierId",
                table: "open_iddict_scopes",
                newName: "last_modifier_id");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "open_iddict_scopes",
                newName: "last_modification_time");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "open_iddict_scopes",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "open_iddict_scopes",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DisplayNames",
                table: "open_iddict_scopes",
                newName: "display_names");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "open_iddict_scopes",
                newName: "display_name");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "open_iddict_scopes",
                newName: "deletion_time");

            migrationBuilder.RenameColumn(
                name: "DeleterId",
                table: "open_iddict_scopes",
                newName: "deleter_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "open_iddict_scopes",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "open_iddict_scopes",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "open_iddict_scopes",
                newName: "concurrency_stamp");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictScopes_Name",
                table: "open_iddict_scopes",
                newName: "ix_open_iddict_scopes_name");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "open_iddict_authorizations",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "open_iddict_authorizations",
                newName: "subject");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "open_iddict_authorizations",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Scopes",
                table: "open_iddict_authorizations",
                newName: "scopes");

            migrationBuilder.RenameColumn(
                name: "Properties",
                table: "open_iddict_authorizations",
                newName: "properties");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "open_iddict_authorizations",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "open_iddict_authorizations",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "CreationDate",
                table: "open_iddict_authorizations",
                newName: "creation_date");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "open_iddict_authorizations",
                newName: "concurrency_stamp");

            migrationBuilder.RenameColumn(
                name: "ApplicationId",
                table: "open_iddict_authorizations",
                newName: "application_id");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictAuthorizations_ApplicationId_Status_Subject_Type",
                table: "open_iddict_authorizations",
                newName: "ix_open_iddict_authorizations_application_id_status_subject_ty~");

            migrationBuilder.RenameColumn(
                name: "Settings",
                table: "open_iddict_applications",
                newName: "settings");

            migrationBuilder.RenameColumn(
                name: "Requirements",
                table: "open_iddict_applications",
                newName: "requirements");

            migrationBuilder.RenameColumn(
                name: "Properties",
                table: "open_iddict_applications",
                newName: "properties");

            migrationBuilder.RenameColumn(
                name: "Permissions",
                table: "open_iddict_applications",
                newName: "permissions");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "open_iddict_applications",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RedirectUris",
                table: "open_iddict_applications",
                newName: "redirect_uris");

            migrationBuilder.RenameColumn(
                name: "PostLogoutRedirectUris",
                table: "open_iddict_applications",
                newName: "post_logout_redirect_uris");

            migrationBuilder.RenameColumn(
                name: "LogoUri",
                table: "open_iddict_applications",
                newName: "logo_uri");

            migrationBuilder.RenameColumn(
                name: "LastModifierId",
                table: "open_iddict_applications",
                newName: "last_modifier_id");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "open_iddict_applications",
                newName: "last_modification_time");

            migrationBuilder.RenameColumn(
                name: "JsonWebKeySet",
                table: "open_iddict_applications",
                newName: "json_web_key_set");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "open_iddict_applications",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "FrontChannelLogoutUri",
                table: "open_iddict_applications",
                newName: "front_channel_logout_uri");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "open_iddict_applications",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DisplayNames",
                table: "open_iddict_applications",
                newName: "display_names");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "open_iddict_applications",
                newName: "display_name");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "open_iddict_applications",
                newName: "deletion_time");

            migrationBuilder.RenameColumn(
                name: "DeleterId",
                table: "open_iddict_applications",
                newName: "deleter_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "open_iddict_applications",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "open_iddict_applications",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConsentType",
                table: "open_iddict_applications",
                newName: "consent_type");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "open_iddict_applications",
                newName: "concurrency_stamp");

            migrationBuilder.RenameColumn(
                name: "ClientUri",
                table: "open_iddict_applications",
                newName: "client_uri");

            migrationBuilder.RenameColumn(
                name: "ClientType",
                table: "open_iddict_applications",
                newName: "client_type");

            migrationBuilder.RenameColumn(
                name: "ClientSecret",
                table: "open_iddict_applications",
                newName: "client_secret");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "open_iddict_applications",
                newName: "client_id");

            migrationBuilder.RenameColumn(
                name: "ApplicationType",
                table: "open_iddict_applications",
                newName: "application_type");

            migrationBuilder.RenameIndex(
                name: "IX_OpenIddictApplications_ClientId",
                table: "open_iddict_applications",
                newName: "ix_open_iddict_applications_client_id");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "abp_user_tokens",
                newName: "value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_user_tokens",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_tokens",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "LoginProvider",
                table: "abp_user_tokens",
                newName: "login_provider");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_tokens",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "Surname",
                table: "abp_users",
                newName: "surname");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_users",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Leaved",
                table: "abp_users",
                newName: "leaved");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "abp_users",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "abp_users",
                newName: "user_name");

            migrationBuilder.RenameColumn(
                name: "TwoFactorEnabled",
                table: "abp_users",
                newName: "two_factor_enabled");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_users",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ShouldChangePasswordOnNextLogin",
                table: "abp_users",
                newName: "should_change_password_on_next_login");

            migrationBuilder.RenameColumn(
                name: "SecurityStamp",
                table: "abp_users",
                newName: "security_stamp");

            migrationBuilder.RenameColumn(
                name: "PhoneNumberConfirmed",
                table: "abp_users",
                newName: "phone_number_confirmed");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "abp_users",
                newName: "phone_number");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "abp_users",
                newName: "password_hash");

            migrationBuilder.RenameColumn(
                name: "NormalizedUserName",
                table: "abp_users",
                newName: "normalized_user_name");

            migrationBuilder.RenameColumn(
                name: "NormalizedEmail",
                table: "abp_users",
                newName: "normalized_email");

            migrationBuilder.RenameColumn(
                name: "LockoutEnd",
                table: "abp_users",
                newName: "lockout_end");

            migrationBuilder.RenameColumn(
                name: "LockoutEnabled",
                table: "abp_users",
                newName: "lockout_enabled");

            migrationBuilder.RenameColumn(
                name: "LastSignInTime",
                table: "abp_users",
                newName: "last_sign_in_time");

            migrationBuilder.RenameColumn(
                name: "LastPasswordChangeTime",
                table: "abp_users",
                newName: "last_password_change_time");

            migrationBuilder.RenameColumn(
                name: "LastModifierId",
                table: "abp_users",
                newName: "last_modifier_id");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "abp_users",
                newName: "last_modification_time");

            migrationBuilder.RenameColumn(
                name: "IsExternal",
                table: "abp_users",
                newName: "is_external");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "abp_users",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "abp_users",
                newName: "is_active");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_users",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "EntityVersion",
                table: "abp_users",
                newName: "entity_version");

            migrationBuilder.RenameColumn(
                name: "EmailConfirmed",
                table: "abp_users",
                newName: "email_confirmed");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "abp_users",
                newName: "deletion_time");

            migrationBuilder.RenameColumn(
                name: "DeleterId",
                table: "abp_users",
                newName: "deleter_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "abp_users",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_users",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_users",
                newName: "concurrency_stamp");

            migrationBuilder.RenameColumn(
                name: "AccessFailedCount",
                table: "abp_users",
                newName: "access_failed_count");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_UserName",
                table: "abp_users",
                newName: "ix_abp_users_user_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_NormalizedUserName",
                table: "abp_users",
                newName: "ix_abp_users_normalized_user_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_NormalizedEmail",
                table: "abp_users",
                newName: "ix_abp_users_normalized_email");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUsers_Email",
                table: "abp_users",
                newName: "ix_abp_users_email");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_roles",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "abp_user_roles",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_roles",
                newName: "user_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUserRoles_RoleId_UserId",
                table: "abp_user_roles",
                newName: "ix_abp_user_roles_role_id_user_id");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "abp_user_password_histories",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_password_histories",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "abp_user_password_histories",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_password_histories",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_passkeys",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_passkeys",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "CredentialId",
                table: "abp_user_passkeys",
                newName: "credential_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUserPasskeys_UserId",
                table: "abp_user_passkeys",
                newName: "ix_abp_user_passkeys_user_id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_organization_units",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "abp_user_organization_units",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_user_organization_units",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_organization_units",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "OrganizationUnitId",
                table: "abp_user_organization_units",
                newName: "organization_unit_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUserOrganizationUnits_UserId_OrganizationUnitId",
                table: "abp_user_organization_units",
                newName: "ix_abp_user_organization_units_user_id_organization_unit_id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_logins",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ProviderKey",
                table: "abp_user_logins",
                newName: "provider_key");

            migrationBuilder.RenameColumn(
                name: "ProviderDisplayName",
                table: "abp_user_logins",
                newName: "provider_display_name");

            migrationBuilder.RenameColumn(
                name: "LoginProvider",
                table: "abp_user_logins",
                newName: "login_provider");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_logins",
                newName: "user_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUserLogins_LoginProvider_ProviderKey",
                table: "abp_user_logins",
                newName: "ix_abp_user_logins_login_provider_provider_key");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_user_delegations",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_delegations",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "TargetUserId",
                table: "abp_user_delegations",
                newName: "target_user_id");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "abp_user_delegations",
                newName: "start_time");

            migrationBuilder.RenameColumn(
                name: "SourceUserId",
                table: "abp_user_delegations",
                newName: "source_user_id");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "abp_user_delegations",
                newName: "end_time");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_user_claims",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_user_claims",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_user_claims",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ClaimValue",
                table: "abp_user_claims",
                newName: "claim_value");

            migrationBuilder.RenameColumn(
                name: "ClaimType",
                table: "abp_user_claims",
                newName: "claim_type");

            migrationBuilder.RenameIndex(
                name: "IX_AbpUserClaims_UserId",
                table: "abp_user_claims",
                newName: "ix_abp_user_claims_user_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_tenants",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_tenants",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "NormalizedName",
                table: "abp_tenants",
                newName: "normalized_name");

            migrationBuilder.RenameColumn(
                name: "LastModifierId",
                table: "abp_tenants",
                newName: "last_modifier_id");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "abp_tenants",
                newName: "last_modification_time");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "abp_tenants",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_tenants",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "EntityVersion",
                table: "abp_tenants",
                newName: "entity_version");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "abp_tenants",
                newName: "deletion_time");

            migrationBuilder.RenameColumn(
                name: "DeleterId",
                table: "abp_tenants",
                newName: "deleter_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "abp_tenants",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_tenants",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_tenants",
                newName: "concurrency_stamp");

            migrationBuilder.RenameIndex(
                name: "IX_AbpTenants_NormalizedName",
                table: "abp_tenants",
                newName: "ix_abp_tenants_normalized_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpTenants_Name",
                table: "abp_tenants",
                newName: "ix_abp_tenants_name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "abp_tenant_connection_strings",
                newName: "value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_tenant_connection_strings",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_tenant_connection_strings",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "abp_settings",
                newName: "value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_settings",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_settings",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ProviderName",
                table: "abp_settings",
                newName: "provider_name");

            migrationBuilder.RenameColumn(
                name: "ProviderKey",
                table: "abp_settings",
                newName: "provider_key");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSettings_Name_ProviderName_ProviderKey",
                table: "abp_settings",
                newName: "ix_abp_settings_name_provider_name_provider_key");

            migrationBuilder.RenameColumn(
                name: "Providers",
                table: "abp_setting_definitions",
                newName: "providers");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_setting_definitions",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "abp_setting_definitions",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_setting_definitions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "IsVisibleToClients",
                table: "abp_setting_definitions",
                newName: "is_visible_to_clients");

            migrationBuilder.RenameColumn(
                name: "IsInherited",
                table: "abp_setting_definitions",
                newName: "is_inherited");

            migrationBuilder.RenameColumn(
                name: "IsEncrypted",
                table: "abp_setting_definitions",
                newName: "is_encrypted");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_setting_definitions",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "abp_setting_definitions",
                newName: "display_name");

            migrationBuilder.RenameColumn(
                name: "DefaultValue",
                table: "abp_setting_definitions",
                newName: "default_value");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSettingDefinitions_Name",
                table: "abp_setting_definitions",
                newName: "ix_abp_setting_definitions_name");

            migrationBuilder.RenameColumn(
                name: "Device",
                table: "abp_sessions",
                newName: "device");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_sessions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_sessions",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_sessions",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "SignedIn",
                table: "abp_sessions",
                newName: "signed_in");

            migrationBuilder.RenameColumn(
                name: "SessionId",
                table: "abp_sessions",
                newName: "session_id");

            migrationBuilder.RenameColumn(
                name: "LastAccessed",
                table: "abp_sessions",
                newName: "last_accessed");

            migrationBuilder.RenameColumn(
                name: "IpAddresses",
                table: "abp_sessions",
                newName: "ip_addresses");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_sessions",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DeviceInfo",
                table: "abp_sessions",
                newName: "device_info");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "abp_sessions",
                newName: "client_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSessions_TenantId_UserId",
                table: "abp_sessions",
                newName: "ix_abp_sessions_tenant_id_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSessions_SessionId",
                table: "abp_sessions",
                newName: "ix_abp_sessions_session_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSessions_Device",
                table: "abp_sessions",
                newName: "ix_abp_sessions_device");

            migrationBuilder.RenameColumn(
                name: "Identity",
                table: "abp_security_logs",
                newName: "identity");

            migrationBuilder.RenameColumn(
                name: "Action",
                table: "abp_security_logs",
                newName: "action");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_security_logs",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "abp_security_logs",
                newName: "user_name");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "abp_security_logs",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "TenantName",
                table: "abp_security_logs",
                newName: "tenant_name");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_security_logs",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_security_logs",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_security_logs",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "CorrelationId",
                table: "abp_security_logs",
                newName: "correlation_id");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_security_logs",
                newName: "concurrency_stamp");

            migrationBuilder.RenameColumn(
                name: "ClientIpAddress",
                table: "abp_security_logs",
                newName: "client_ip_address");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "abp_security_logs",
                newName: "client_id");

            migrationBuilder.RenameColumn(
                name: "BrowserInfo",
                table: "abp_security_logs",
                newName: "browser_info");

            migrationBuilder.RenameColumn(
                name: "ApplicationName",
                table: "abp_security_logs",
                newName: "application_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSecurityLogs_TenantId_UserId",
                table: "abp_security_logs",
                newName: "ix_abp_security_logs_tenant_id_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSecurityLogs_TenantId_Identity",
                table: "abp_security_logs",
                newName: "ix_abp_security_logs_tenant_id_identity");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSecurityLogs_TenantId_ApplicationName",
                table: "abp_security_logs",
                newName: "ix_abp_security_logs_tenant_id_application_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpSecurityLogs_TenantId_Action",
                table: "abp_security_logs",
                newName: "ix_abp_security_logs_tenant_id_action");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_roles",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_roles",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_roles",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "NormalizedName",
                table: "abp_roles",
                newName: "normalized_name");

            migrationBuilder.RenameColumn(
                name: "IsStatic",
                table: "abp_roles",
                newName: "is_static");

            migrationBuilder.RenameColumn(
                name: "IsPublic",
                table: "abp_roles",
                newName: "is_public");

            migrationBuilder.RenameColumn(
                name: "IsDefault",
                table: "abp_roles",
                newName: "is_default");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_roles",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "EntityVersion",
                table: "abp_roles",
                newName: "entity_version");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_roles",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_roles",
                newName: "concurrency_stamp");

            migrationBuilder.RenameIndex(
                name: "IX_AbpRoles_NormalizedName",
                table: "abp_roles",
                newName: "ix_abp_roles_normalized_name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_role_claims",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_role_claims",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "abp_role_claims",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "ClaimValue",
                table: "abp_role_claims",
                newName: "claim_value");

            migrationBuilder.RenameColumn(
                name: "ClaimType",
                table: "abp_role_claims",
                newName: "claim_type");

            migrationBuilder.RenameIndex(
                name: "IX_AbpRoleClaims_RoleId",
                table: "abp_role_claims",
                newName: "ix_abp_role_claims_role_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_resource_permission_grants",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_resource_permission_grants",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_resource_permission_grants",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ResourceName",
                table: "abp_resource_permission_grants",
                newName: "resource_name");

            migrationBuilder.RenameColumn(
                name: "ResourceKey",
                table: "abp_resource_permission_grants",
                newName: "resource_key");

            migrationBuilder.RenameColumn(
                name: "ProviderName",
                table: "abp_resource_permission_grants",
                newName: "provider_name");

            migrationBuilder.RenameColumn(
                name: "ProviderKey",
                table: "abp_resource_permission_grants",
                newName: "provider_key");

            migrationBuilder.RenameIndex(
                name: "IX_AbpResourcePermissionGrants_TenantId_Name_ResourceName_Reso~",
                table: "abp_resource_permission_grants",
                newName: "ix_abp_resource_permission_grants_tenant_id_name_resource_name~");

            migrationBuilder.RenameColumn(
                name: "Providers",
                table: "abp_permissions",
                newName: "providers");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_permissions",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_permissions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "StateCheckers",
                table: "abp_permissions",
                newName: "state_checkers");

            migrationBuilder.RenameColumn(
                name: "ResourceName",
                table: "abp_permissions",
                newName: "resource_name");

            migrationBuilder.RenameColumn(
                name: "ParentName",
                table: "abp_permissions",
                newName: "parent_name");

            migrationBuilder.RenameColumn(
                name: "MultiTenancySide",
                table: "abp_permissions",
                newName: "multi_tenancy_side");

            migrationBuilder.RenameColumn(
                name: "ManagementPermissionName",
                table: "abp_permissions",
                newName: "management_permission_name");

            migrationBuilder.RenameColumn(
                name: "IsEnabled",
                table: "abp_permissions",
                newName: "is_enabled");

            migrationBuilder.RenameColumn(
                name: "GroupName",
                table: "abp_permissions",
                newName: "group_name");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_permissions",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "abp_permissions",
                newName: "display_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpPermissions_ResourceName_Name",
                table: "abp_permissions",
                newName: "ix_abp_permissions_resource_name_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpPermissions_GroupName",
                table: "abp_permissions",
                newName: "ix_abp_permissions_group_name");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_permission_groups",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_permission_groups",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_permission_groups",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "abp_permission_groups",
                newName: "display_name");

            migrationBuilder.RenameIndex(
                name: "IX_AbpPermissionGroups_Name",
                table: "abp_permission_groups",
                newName: "ix_abp_permission_groups_name");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_permission_grants",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_permission_grants",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_permission_grants",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ProviderName",
                table: "abp_permission_grants",
                newName: "provider_name");

            migrationBuilder.RenameColumn(
                name: "ProviderKey",
                table: "abp_permission_grants",
                newName: "provider_key");

            migrationBuilder.RenameIndex(
                name: "IX_AbpPermissionGrants_TenantId_Name_ProviderName_ProviderKey",
                table: "abp_permission_grants",
                newName: "ix_abp_permission_grants_tenant_id_name_provider_name_provider~");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "abp_organization_units",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_organization_units",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_organization_units",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "ParentId",
                table: "abp_organization_units",
                newName: "parent_id");

            migrationBuilder.RenameColumn(
                name: "LastModifierId",
                table: "abp_organization_units",
                newName: "last_modifier_id");

            migrationBuilder.RenameColumn(
                name: "LastModificationTime",
                table: "abp_organization_units",
                newName: "last_modification_time");

            migrationBuilder.RenameColumn(
                name: "IsDeleted",
                table: "abp_organization_units",
                newName: "is_deleted");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_organization_units",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "EntityVersion",
                table: "abp_organization_units",
                newName: "entity_version");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "abp_organization_units",
                newName: "display_name");

            migrationBuilder.RenameColumn(
                name: "DeletionTime",
                table: "abp_organization_units",
                newName: "deletion_time");

            migrationBuilder.RenameColumn(
                name: "DeleterId",
                table: "abp_organization_units",
                newName: "deleter_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "abp_organization_units",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_organization_units",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_organization_units",
                newName: "concurrency_stamp");

            migrationBuilder.RenameIndex(
                name: "IX_AbpOrganizationUnits_ParentId",
                table: "abp_organization_units",
                newName: "ix_abp_organization_units_parent_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpOrganizationUnits_Code",
                table: "abp_organization_units",
                newName: "ix_abp_organization_units_code");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "abp_organization_unit_roles",
                newName: "tenant_id");

            migrationBuilder.RenameColumn(
                name: "CreatorId",
                table: "abp_organization_unit_roles",
                newName: "creator_id");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_organization_unit_roles",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "abp_organization_unit_roles",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "OrganizationUnitId",
                table: "abp_organization_unit_roles",
                newName: "organization_unit_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpOrganizationUnitRoles_RoleId_OrganizationUnitId",
                table: "abp_organization_unit_roles",
                newName: "ix_abp_organization_unit_roles_role_id_organization_unit_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_link_users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TargetUserId",
                table: "abp_link_users",
                newName: "target_user_id");

            migrationBuilder.RenameColumn(
                name: "TargetTenantId",
                table: "abp_link_users",
                newName: "target_tenant_id");

            migrationBuilder.RenameColumn(
                name: "SourceUserId",
                table: "abp_link_users",
                newName: "source_user_id");

            migrationBuilder.RenameColumn(
                name: "SourceTenantId",
                table: "abp_link_users",
                newName: "source_tenant_id");

            migrationBuilder.RenameIndex(
                name: "IX_AbpLinkUsers_SourceUserId_SourceTenantId_TargetUserId_Targe~",
                table: "abp_link_users",
                newName: "ix_abp_link_users_source_user_id_source_tenant_id_target_user_~");

            migrationBuilder.RenameColumn(
                name: "Required",
                table: "abp_claim_types",
                newName: "required");

            migrationBuilder.RenameColumn(
                name: "Regex",
                table: "abp_claim_types",
                newName: "regex");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "abp_claim_types",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "abp_claim_types",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "abp_claim_types",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ValueType",
                table: "abp_claim_types",
                newName: "value_type");

            migrationBuilder.RenameColumn(
                name: "RegexDescription",
                table: "abp_claim_types",
                newName: "regex_description");

            migrationBuilder.RenameColumn(
                name: "IsStatic",
                table: "abp_claim_types",
                newName: "is_static");

            migrationBuilder.RenameColumn(
                name: "ExtraProperties",
                table: "abp_claim_types",
                newName: "extra_properties");

            migrationBuilder.RenameColumn(
                name: "CreationTime",
                table: "abp_claim_types",
                newName: "creation_time");

            migrationBuilder.RenameColumn(
                name: "ConcurrencyStamp",
                table: "abp_claim_types",
                newName: "concurrency_stamp");

            migrationBuilder.AddPrimaryKey(
                name: "pk_individual_profiles",
                schema: "career_pilot",
                table: "individual_profiles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_company_memberships",
                schema: "career_pilot",
                table: "company_memberships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_company_invitations",
                schema: "career_pilot",
                table: "company_invitations",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_open_iddict_tokens",
                table: "open_iddict_tokens",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_open_iddict_scopes",
                table: "open_iddict_scopes",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_open_iddict_authorizations",
                table: "open_iddict_authorizations",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_open_iddict_applications",
                table: "open_iddict_applications",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_tokens",
                table: "abp_user_tokens",
                columns: new[] { "user_id", "login_provider", "name" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_users",
                table: "abp_users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_roles",
                table: "abp_user_roles",
                columns: new[] { "user_id", "role_id" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_password_histories",
                table: "abp_user_password_histories",
                columns: new[] { "user_id", "password" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_passkeys",
                table: "abp_user_passkeys",
                column: "credential_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_organization_units",
                table: "abp_user_organization_units",
                columns: new[] { "organization_unit_id", "user_id" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_logins",
                table: "abp_user_logins",
                columns: new[] { "user_id", "login_provider" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_delegations",
                table: "abp_user_delegations",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_user_claims",
                table: "abp_user_claims",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_tenants",
                table: "abp_tenants",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_tenant_connection_strings",
                table: "abp_tenant_connection_strings",
                columns: new[] { "tenant_id", "name" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_settings",
                table: "abp_settings",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_setting_definitions",
                table: "abp_setting_definitions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_sessions",
                table: "abp_sessions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_security_logs",
                table: "abp_security_logs",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_roles",
                table: "abp_roles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_role_claims",
                table: "abp_role_claims",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_resource_permission_grants",
                table: "abp_resource_permission_grants",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_permissions",
                table: "abp_permissions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_permission_groups",
                table: "abp_permission_groups",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_permission_grants",
                table: "abp_permission_grants",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_organization_units",
                table: "abp_organization_units",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_organization_unit_roles",
                table: "abp_organization_unit_roles",
                columns: new[] { "organization_unit_id", "role_id" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_link_users",
                table: "abp_link_users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_abp_claim_types",
                table: "abp_claim_types",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_abp_organization_unit_roles_abp_organization_units_organiza~",
                table: "abp_organization_unit_roles",
                column: "organization_unit_id",
                principalTable: "abp_organization_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_organization_unit_roles_abp_roles_role_id",
                table: "abp_organization_unit_roles",
                column: "role_id",
                principalTable: "abp_roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_organization_units_abp_organization_units_parent_id",
                table: "abp_organization_units",
                column: "parent_id",
                principalTable: "abp_organization_units",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_abp_role_claims_abp_roles_role_id",
                table: "abp_role_claims",
                column: "role_id",
                principalTable: "abp_roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_tenant_connection_strings_abp_tenants_tenant_id",
                table: "abp_tenant_connection_strings",
                column: "tenant_id",
                principalTable: "abp_tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_claims_abp_users_user_id",
                table: "abp_user_claims",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_logins_abp_users_user_id",
                table: "abp_user_logins",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_organization_units_abp_organization_units_organiza~",
                table: "abp_user_organization_units",
                column: "organization_unit_id",
                principalTable: "abp_organization_units",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_organization_units_abp_users_user_id",
                table: "abp_user_organization_units",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_passkeys_abp_users_user_id",
                table: "abp_user_passkeys",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_password_histories_abp_users_user_id",
                table: "abp_user_password_histories",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_roles_abp_roles_role_id",
                table: "abp_user_roles",
                column: "role_id",
                principalTable: "abp_roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_roles_abp_users_user_id",
                table: "abp_user_roles",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_abp_user_tokens_abp_users_user_id",
                table: "abp_user_tokens",
                column: "user_id",
                principalTable: "abp_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_open_iddict_authorizations_open_iddict_applications_applica~",
                table: "open_iddict_authorizations",
                column: "application_id",
                principalTable: "open_iddict_applications",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_open_iddict_tokens_open_iddict_applications_application_id",
                table: "open_iddict_tokens",
                column: "application_id",
                principalTable: "open_iddict_applications",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_open_iddict_tokens_open_iddict_authorizations_authorization~",
                table: "open_iddict_tokens",
                column: "authorization_id",
                principalTable: "open_iddict_authorizations",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_abp_organization_unit_roles_abp_organization_units_organiza~",
                table: "abp_organization_unit_roles");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_organization_unit_roles_abp_roles_role_id",
                table: "abp_organization_unit_roles");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_organization_units_abp_organization_units_parent_id",
                table: "abp_organization_units");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_role_claims_abp_roles_role_id",
                table: "abp_role_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_tenant_connection_strings_abp_tenants_tenant_id",
                table: "abp_tenant_connection_strings");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_claims_abp_users_user_id",
                table: "abp_user_claims");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_logins_abp_users_user_id",
                table: "abp_user_logins");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_organization_units_abp_organization_units_organiza~",
                table: "abp_user_organization_units");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_organization_units_abp_users_user_id",
                table: "abp_user_organization_units");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_passkeys_abp_users_user_id",
                table: "abp_user_passkeys");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_password_histories_abp_users_user_id",
                table: "abp_user_password_histories");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_roles_abp_roles_role_id",
                table: "abp_user_roles");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_roles_abp_users_user_id",
                table: "abp_user_roles");

            migrationBuilder.DropForeignKey(
                name: "fk_abp_user_tokens_abp_users_user_id",
                table: "abp_user_tokens");

            migrationBuilder.DropForeignKey(
                name: "fk_open_iddict_authorizations_open_iddict_applications_applica~",
                table: "open_iddict_authorizations");

            migrationBuilder.DropForeignKey(
                name: "fk_open_iddict_tokens_open_iddict_applications_application_id",
                table: "open_iddict_tokens");

            migrationBuilder.DropForeignKey(
                name: "fk_open_iddict_tokens_open_iddict_authorizations_authorization~",
                table: "open_iddict_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "pk_individual_profiles",
                schema: "career_pilot",
                table: "individual_profiles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_company_memberships",
                schema: "career_pilot",
                table: "company_memberships");

            migrationBuilder.DropPrimaryKey(
                name: "pk_company_invitations",
                schema: "career_pilot",
                table: "company_invitations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_open_iddict_tokens",
                table: "open_iddict_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "pk_open_iddict_scopes",
                table: "open_iddict_scopes");

            migrationBuilder.DropPrimaryKey(
                name: "pk_open_iddict_authorizations",
                table: "open_iddict_authorizations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_open_iddict_applications",
                table: "open_iddict_applications");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_users",
                table: "abp_users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_tokens",
                table: "abp_user_tokens");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_roles",
                table: "abp_user_roles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_password_histories",
                table: "abp_user_password_histories");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_passkeys",
                table: "abp_user_passkeys");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_organization_units",
                table: "abp_user_organization_units");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_logins",
                table: "abp_user_logins");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_delegations",
                table: "abp_user_delegations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_user_claims",
                table: "abp_user_claims");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_tenants",
                table: "abp_tenants");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_tenant_connection_strings",
                table: "abp_tenant_connection_strings");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_settings",
                table: "abp_settings");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_setting_definitions",
                table: "abp_setting_definitions");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_sessions",
                table: "abp_sessions");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_security_logs",
                table: "abp_security_logs");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_roles",
                table: "abp_roles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_role_claims",
                table: "abp_role_claims");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_resource_permission_grants",
                table: "abp_resource_permission_grants");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_permissions",
                table: "abp_permissions");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_permission_groups",
                table: "abp_permission_groups");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_permission_grants",
                table: "abp_permission_grants");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_organization_units",
                table: "abp_organization_units");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_organization_unit_roles",
                table: "abp_organization_unit_roles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_link_users",
                table: "abp_link_users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_abp_claim_types",
                table: "abp_claim_types");

            migrationBuilder.RenameTable(
                name: "open_iddict_tokens",
                newName: "OpenIddictTokens");

            migrationBuilder.RenameTable(
                name: "open_iddict_scopes",
                newName: "OpenIddictScopes");

            migrationBuilder.RenameTable(
                name: "open_iddict_authorizations",
                newName: "OpenIddictAuthorizations");

            migrationBuilder.RenameTable(
                name: "open_iddict_applications",
                newName: "OpenIddictApplications");

            migrationBuilder.RenameTable(
                name: "abp_users",
                newName: "AbpUsers");

            migrationBuilder.RenameTable(
                name: "abp_user_tokens",
                newName: "AbpUserTokens");

            migrationBuilder.RenameTable(
                name: "abp_user_roles",
                newName: "AbpUserRoles");

            migrationBuilder.RenameTable(
                name: "abp_user_password_histories",
                newName: "AbpUserPasswordHistories");

            migrationBuilder.RenameTable(
                name: "abp_user_passkeys",
                newName: "AbpUserPasskeys");

            migrationBuilder.RenameTable(
                name: "abp_user_organization_units",
                newName: "AbpUserOrganizationUnits");

            migrationBuilder.RenameTable(
                name: "abp_user_logins",
                newName: "AbpUserLogins");

            migrationBuilder.RenameTable(
                name: "abp_user_delegations",
                newName: "AbpUserDelegations");

            migrationBuilder.RenameTable(
                name: "abp_user_claims",
                newName: "AbpUserClaims");

            migrationBuilder.RenameTable(
                name: "abp_tenants",
                newName: "AbpTenants");

            migrationBuilder.RenameTable(
                name: "abp_tenant_connection_strings",
                newName: "AbpTenantConnectionStrings");

            migrationBuilder.RenameTable(
                name: "abp_settings",
                newName: "AbpSettings");

            migrationBuilder.RenameTable(
                name: "abp_setting_definitions",
                newName: "AbpSettingDefinitions");

            migrationBuilder.RenameTable(
                name: "abp_sessions",
                newName: "AbpSessions");

            migrationBuilder.RenameTable(
                name: "abp_security_logs",
                newName: "AbpSecurityLogs");

            migrationBuilder.RenameTable(
                name: "abp_roles",
                newName: "AbpRoles");

            migrationBuilder.RenameTable(
                name: "abp_role_claims",
                newName: "AbpRoleClaims");

            migrationBuilder.RenameTable(
                name: "abp_resource_permission_grants",
                newName: "AbpResourcePermissionGrants");

            migrationBuilder.RenameTable(
                name: "abp_permissions",
                newName: "AbpPermissions");

            migrationBuilder.RenameTable(
                name: "abp_permission_groups",
                newName: "AbpPermissionGroups");

            migrationBuilder.RenameTable(
                name: "abp_permission_grants",
                newName: "AbpPermissionGrants");

            migrationBuilder.RenameTable(
                name: "abp_organization_units",
                newName: "AbpOrganizationUnits");

            migrationBuilder.RenameTable(
                name: "abp_organization_unit_roles",
                newName: "AbpOrganizationUnitRoles");

            migrationBuilder.RenameTable(
                name: "abp_link_users",
                newName: "AbpLinkUsers");

            migrationBuilder.RenameTable(
                name: "abp_claim_types",
                newName: "AbpClaimTypes");

            migrationBuilder.RenameIndex(
                name: "ix_individual_profiles_user_id",
                schema: "career_pilot",
                table: "individual_profiles",
                newName: "IX_individual_profiles_user_id");

            migrationBuilder.RenameIndex(
                name: "ix_company_memberships_user_id_is_active",
                schema: "career_pilot",
                table: "company_memberships",
                newName: "IX_company_memberships_user_id_is_active");

            migrationBuilder.RenameIndex(
                name: "ix_company_memberships_tenant_id_user_id",
                schema: "career_pilot",
                table: "company_memberships",
                newName: "IX_company_memberships_tenant_id_user_id");

            migrationBuilder.RenameIndex(
                name: "ix_company_invitations_tenant_id_token_hash",
                schema: "career_pilot",
                table: "company_invitations",
                newName: "IX_company_invitations_tenant_id_token_hash");

            migrationBuilder.RenameIndex(
                name: "ix_company_invitations_tenant_id_email_accepted_at",
                schema: "career_pilot",
                table: "company_invitations",
                newName: "IX_company_invitations_tenant_id_email_accepted_at");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "OpenIddictTokens",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "subject",
                table: "OpenIddictTokens",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "OpenIddictTokens",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "properties",
                table: "OpenIddictTokens",
                newName: "Properties");

            migrationBuilder.RenameColumn(
                name: "payload",
                table: "OpenIddictTokens",
                newName: "Payload");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OpenIddictTokens",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "reference_id",
                table: "OpenIddictTokens",
                newName: "ReferenceId");

            migrationBuilder.RenameColumn(
                name: "redemption_date",
                table: "OpenIddictTokens",
                newName: "RedemptionDate");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "OpenIddictTokens",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "expiration_date",
                table: "OpenIddictTokens",
                newName: "ExpirationDate");

            migrationBuilder.RenameColumn(
                name: "creation_date",
                table: "OpenIddictTokens",
                newName: "CreationDate");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "OpenIddictTokens",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "authorization_id",
                table: "OpenIddictTokens",
                newName: "AuthorizationId");

            migrationBuilder.RenameColumn(
                name: "application_id",
                table: "OpenIddictTokens",
                newName: "ApplicationId");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_tokens_reference_id",
                table: "OpenIddictTokens",
                newName: "IX_OpenIddictTokens_ReferenceId");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_tokens_authorization_id",
                table: "OpenIddictTokens",
                newName: "IX_OpenIddictTokens_AuthorizationId");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_tokens_application_id_status_subject_type",
                table: "OpenIddictTokens",
                newName: "IX_OpenIddictTokens_ApplicationId_Status_Subject_Type");

            migrationBuilder.RenameColumn(
                name: "resources",
                table: "OpenIddictScopes",
                newName: "Resources");

            migrationBuilder.RenameColumn(
                name: "properties",
                table: "OpenIddictScopes",
                newName: "Properties");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "OpenIddictScopes",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "descriptions",
                table: "OpenIddictScopes",
                newName: "Descriptions");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "OpenIddictScopes",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OpenIddictScopes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "last_modifier_id",
                table: "OpenIddictScopes",
                newName: "LastModifierId");

            migrationBuilder.RenameColumn(
                name: "last_modification_time",
                table: "OpenIddictScopes",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "OpenIddictScopes",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "OpenIddictScopes",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "display_names",
                table: "OpenIddictScopes",
                newName: "DisplayNames");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "OpenIddictScopes",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "deletion_time",
                table: "OpenIddictScopes",
                newName: "DeletionTime");

            migrationBuilder.RenameColumn(
                name: "deleter_id",
                table: "OpenIddictScopes",
                newName: "DeleterId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "OpenIddictScopes",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "OpenIddictScopes",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "OpenIddictScopes",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_scopes_name",
                table: "OpenIddictScopes",
                newName: "IX_OpenIddictScopes_Name");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "OpenIddictAuthorizations",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "subject",
                table: "OpenIddictAuthorizations",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "OpenIddictAuthorizations",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "scopes",
                table: "OpenIddictAuthorizations",
                newName: "Scopes");

            migrationBuilder.RenameColumn(
                name: "properties",
                table: "OpenIddictAuthorizations",
                newName: "Properties");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OpenIddictAuthorizations",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "OpenIddictAuthorizations",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "creation_date",
                table: "OpenIddictAuthorizations",
                newName: "CreationDate");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "OpenIddictAuthorizations",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "application_id",
                table: "OpenIddictAuthorizations",
                newName: "ApplicationId");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_authorizations_application_id_status_subject_ty~",
                table: "OpenIddictAuthorizations",
                newName: "IX_OpenIddictAuthorizations_ApplicationId_Status_Subject_Type");

            migrationBuilder.RenameColumn(
                name: "settings",
                table: "OpenIddictApplications",
                newName: "Settings");

            migrationBuilder.RenameColumn(
                name: "requirements",
                table: "OpenIddictApplications",
                newName: "Requirements");

            migrationBuilder.RenameColumn(
                name: "properties",
                table: "OpenIddictApplications",
                newName: "Properties");

            migrationBuilder.RenameColumn(
                name: "permissions",
                table: "OpenIddictApplications",
                newName: "Permissions");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OpenIddictApplications",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "redirect_uris",
                table: "OpenIddictApplications",
                newName: "RedirectUris");

            migrationBuilder.RenameColumn(
                name: "post_logout_redirect_uris",
                table: "OpenIddictApplications",
                newName: "PostLogoutRedirectUris");

            migrationBuilder.RenameColumn(
                name: "logo_uri",
                table: "OpenIddictApplications",
                newName: "LogoUri");

            migrationBuilder.RenameColumn(
                name: "last_modifier_id",
                table: "OpenIddictApplications",
                newName: "LastModifierId");

            migrationBuilder.RenameColumn(
                name: "last_modification_time",
                table: "OpenIddictApplications",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "json_web_key_set",
                table: "OpenIddictApplications",
                newName: "JsonWebKeySet");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "OpenIddictApplications",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "front_channel_logout_uri",
                table: "OpenIddictApplications",
                newName: "FrontChannelLogoutUri");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "OpenIddictApplications",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "display_names",
                table: "OpenIddictApplications",
                newName: "DisplayNames");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "OpenIddictApplications",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "deletion_time",
                table: "OpenIddictApplications",
                newName: "DeletionTime");

            migrationBuilder.RenameColumn(
                name: "deleter_id",
                table: "OpenIddictApplications",
                newName: "DeleterId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "OpenIddictApplications",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "OpenIddictApplications",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "consent_type",
                table: "OpenIddictApplications",
                newName: "ConsentType");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "OpenIddictApplications",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "client_uri",
                table: "OpenIddictApplications",
                newName: "ClientUri");

            migrationBuilder.RenameColumn(
                name: "client_type",
                table: "OpenIddictApplications",
                newName: "ClientType");

            migrationBuilder.RenameColumn(
                name: "client_secret",
                table: "OpenIddictApplications",
                newName: "ClientSecret");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "OpenIddictApplications",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "application_type",
                table: "OpenIddictApplications",
                newName: "ApplicationType");

            migrationBuilder.RenameIndex(
                name: "ix_open_iddict_applications_client_id",
                table: "OpenIddictApplications",
                newName: "IX_OpenIddictApplications_ClientId");

            migrationBuilder.RenameColumn(
                name: "surname",
                table: "AbpUsers",
                newName: "Surname");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpUsers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "leaved",
                table: "AbpUsers",
                newName: "Leaved");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "AbpUsers",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpUsers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_name",
                table: "AbpUsers",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "two_factor_enabled",
                table: "AbpUsers",
                newName: "TwoFactorEnabled");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUsers",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "should_change_password_on_next_login",
                table: "AbpUsers",
                newName: "ShouldChangePasswordOnNextLogin");

            migrationBuilder.RenameColumn(
                name: "security_stamp",
                table: "AbpUsers",
                newName: "SecurityStamp");

            migrationBuilder.RenameColumn(
                name: "phone_number_confirmed",
                table: "AbpUsers",
                newName: "PhoneNumberConfirmed");

            migrationBuilder.RenameColumn(
                name: "phone_number",
                table: "AbpUsers",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "AbpUsers",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "normalized_user_name",
                table: "AbpUsers",
                newName: "NormalizedUserName");

            migrationBuilder.RenameColumn(
                name: "normalized_email",
                table: "AbpUsers",
                newName: "NormalizedEmail");

            migrationBuilder.RenameColumn(
                name: "lockout_end",
                table: "AbpUsers",
                newName: "LockoutEnd");

            migrationBuilder.RenameColumn(
                name: "lockout_enabled",
                table: "AbpUsers",
                newName: "LockoutEnabled");

            migrationBuilder.RenameColumn(
                name: "last_sign_in_time",
                table: "AbpUsers",
                newName: "LastSignInTime");

            migrationBuilder.RenameColumn(
                name: "last_password_change_time",
                table: "AbpUsers",
                newName: "LastPasswordChangeTime");

            migrationBuilder.RenameColumn(
                name: "last_modifier_id",
                table: "AbpUsers",
                newName: "LastModifierId");

            migrationBuilder.RenameColumn(
                name: "last_modification_time",
                table: "AbpUsers",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "is_external",
                table: "AbpUsers",
                newName: "IsExternal");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "AbpUsers",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "is_active",
                table: "AbpUsers",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpUsers",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "entity_version",
                table: "AbpUsers",
                newName: "EntityVersion");

            migrationBuilder.RenameColumn(
                name: "email_confirmed",
                table: "AbpUsers",
                newName: "EmailConfirmed");

            migrationBuilder.RenameColumn(
                name: "deletion_time",
                table: "AbpUsers",
                newName: "DeletionTime");

            migrationBuilder.RenameColumn(
                name: "deleter_id",
                table: "AbpUsers",
                newName: "DeleterId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "AbpUsers",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpUsers",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpUsers",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "access_failed_count",
                table: "AbpUsers",
                newName: "AccessFailedCount");

            migrationBuilder.RenameIndex(
                name: "ix_abp_users_user_name",
                table: "AbpUsers",
                newName: "IX_AbpUsers_UserName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_users_normalized_user_name",
                table: "AbpUsers",
                newName: "IX_AbpUsers_NormalizedUserName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_users_normalized_email",
                table: "AbpUsers",
                newName: "IX_AbpUsers_NormalizedEmail");

            migrationBuilder.RenameIndex(
                name: "ix_abp_users_email",
                table: "AbpUsers",
                newName: "IX_AbpUsers_Email");

            migrationBuilder.RenameColumn(
                name: "value",
                table: "AbpUserTokens",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpUserTokens",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserTokens",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "login_provider",
                table: "AbpUserTokens",
                newName: "LoginProvider");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserTokens",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserRoles",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "role_id",
                table: "AbpUserRoles",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserRoles",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_user_roles_role_id_user_id",
                table: "AbpUserRoles",
                newName: "IX_AbpUserRoles_RoleId_UserId");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "AbpUserPasswordHistories",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserPasswordHistories",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "AbpUserPasswordHistories",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserPasswordHistories",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserPasskeys",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserPasskeys",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "credential_id",
                table: "AbpUserPasskeys",
                newName: "CredentialId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_user_passkeys_user_id",
                table: "AbpUserPasskeys",
                newName: "IX_AbpUserPasskeys_UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserOrganizationUnits",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "AbpUserOrganizationUnits",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpUserOrganizationUnits",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserOrganizationUnits",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "organization_unit_id",
                table: "AbpUserOrganizationUnits",
                newName: "OrganizationUnitId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_user_organization_units_user_id_organization_unit_id",
                table: "AbpUserOrganizationUnits",
                newName: "IX_AbpUserOrganizationUnits_UserId_OrganizationUnitId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserLogins",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "provider_key",
                table: "AbpUserLogins",
                newName: "ProviderKey");

            migrationBuilder.RenameColumn(
                name: "provider_display_name",
                table: "AbpUserLogins",
                newName: "ProviderDisplayName");

            migrationBuilder.RenameColumn(
                name: "login_provider",
                table: "AbpUserLogins",
                newName: "LoginProvider");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserLogins",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_user_logins_login_provider_provider_key",
                table: "AbpUserLogins",
                newName: "IX_AbpUserLogins_LoginProvider_ProviderKey");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpUserDelegations",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserDelegations",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "target_user_id",
                table: "AbpUserDelegations",
                newName: "TargetUserId");

            migrationBuilder.RenameColumn(
                name: "start_time",
                table: "AbpUserDelegations",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "source_user_id",
                table: "AbpUserDelegations",
                newName: "SourceUserId");

            migrationBuilder.RenameColumn(
                name: "end_time",
                table: "AbpUserDelegations",
                newName: "EndTime");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpUserClaims",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpUserClaims",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpUserClaims",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "claim_value",
                table: "AbpUserClaims",
                newName: "ClaimValue");

            migrationBuilder.RenameColumn(
                name: "claim_type",
                table: "AbpUserClaims",
                newName: "ClaimType");

            migrationBuilder.RenameIndex(
                name: "ix_abp_user_claims_user_id",
                table: "AbpUserClaims",
                newName: "IX_AbpUserClaims_UserId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpTenants",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpTenants",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "normalized_name",
                table: "AbpTenants",
                newName: "NormalizedName");

            migrationBuilder.RenameColumn(
                name: "last_modifier_id",
                table: "AbpTenants",
                newName: "LastModifierId");

            migrationBuilder.RenameColumn(
                name: "last_modification_time",
                table: "AbpTenants",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "AbpTenants",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpTenants",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "entity_version",
                table: "AbpTenants",
                newName: "EntityVersion");

            migrationBuilder.RenameColumn(
                name: "deletion_time",
                table: "AbpTenants",
                newName: "DeletionTime");

            migrationBuilder.RenameColumn(
                name: "deleter_id",
                table: "AbpTenants",
                newName: "DeleterId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "AbpTenants",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpTenants",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpTenants",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameIndex(
                name: "ix_abp_tenants_normalized_name",
                table: "AbpTenants",
                newName: "IX_AbpTenants_NormalizedName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_tenants_name",
                table: "AbpTenants",
                newName: "IX_AbpTenants_Name");

            migrationBuilder.RenameColumn(
                name: "value",
                table: "AbpTenantConnectionStrings",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpTenantConnectionStrings",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpTenantConnectionStrings",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "value",
                table: "AbpSettings",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpSettings",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpSettings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "provider_name",
                table: "AbpSettings",
                newName: "ProviderName");

            migrationBuilder.RenameColumn(
                name: "provider_key",
                table: "AbpSettings",
                newName: "ProviderKey");

            migrationBuilder.RenameIndex(
                name: "ix_abp_settings_name_provider_name_provider_key",
                table: "AbpSettings",
                newName: "IX_AbpSettings_Name_ProviderName_ProviderKey");

            migrationBuilder.RenameColumn(
                name: "providers",
                table: "AbpSettingDefinitions",
                newName: "Providers");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpSettingDefinitions",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "AbpSettingDefinitions",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpSettingDefinitions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "is_visible_to_clients",
                table: "AbpSettingDefinitions",
                newName: "IsVisibleToClients");

            migrationBuilder.RenameColumn(
                name: "is_inherited",
                table: "AbpSettingDefinitions",
                newName: "IsInherited");

            migrationBuilder.RenameColumn(
                name: "is_encrypted",
                table: "AbpSettingDefinitions",
                newName: "IsEncrypted");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpSettingDefinitions",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "AbpSettingDefinitions",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "default_value",
                table: "AbpSettingDefinitions",
                newName: "DefaultValue");

            migrationBuilder.RenameIndex(
                name: "ix_abp_setting_definitions_name",
                table: "AbpSettingDefinitions",
                newName: "IX_AbpSettingDefinitions_Name");

            migrationBuilder.RenameColumn(
                name: "device",
                table: "AbpSessions",
                newName: "Device");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpSessions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpSessions",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpSessions",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "signed_in",
                table: "AbpSessions",
                newName: "SignedIn");

            migrationBuilder.RenameColumn(
                name: "session_id",
                table: "AbpSessions",
                newName: "SessionId");

            migrationBuilder.RenameColumn(
                name: "last_accessed",
                table: "AbpSessions",
                newName: "LastAccessed");

            migrationBuilder.RenameColumn(
                name: "ip_addresses",
                table: "AbpSessions",
                newName: "IpAddresses");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpSessions",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "device_info",
                table: "AbpSessions",
                newName: "DeviceInfo");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "AbpSessions",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_sessions_tenant_id_user_id",
                table: "AbpSessions",
                newName: "IX_AbpSessions_TenantId_UserId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_sessions_session_id",
                table: "AbpSessions",
                newName: "IX_AbpSessions_SessionId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_sessions_device",
                table: "AbpSessions",
                newName: "IX_AbpSessions_Device");

            migrationBuilder.RenameColumn(
                name: "identity",
                table: "AbpSecurityLogs",
                newName: "Identity");

            migrationBuilder.RenameColumn(
                name: "action",
                table: "AbpSecurityLogs",
                newName: "Action");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpSecurityLogs",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_name",
                table: "AbpSecurityLogs",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "AbpSecurityLogs",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "tenant_name",
                table: "AbpSecurityLogs",
                newName: "TenantName");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpSecurityLogs",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpSecurityLogs",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpSecurityLogs",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "correlation_id",
                table: "AbpSecurityLogs",
                newName: "CorrelationId");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpSecurityLogs",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameColumn(
                name: "client_ip_address",
                table: "AbpSecurityLogs",
                newName: "ClientIpAddress");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "AbpSecurityLogs",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "browser_info",
                table: "AbpSecurityLogs",
                newName: "BrowserInfo");

            migrationBuilder.RenameColumn(
                name: "application_name",
                table: "AbpSecurityLogs",
                newName: "ApplicationName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_security_logs_tenant_id_user_id",
                table: "AbpSecurityLogs",
                newName: "IX_AbpSecurityLogs_TenantId_UserId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_security_logs_tenant_id_identity",
                table: "AbpSecurityLogs",
                newName: "IX_AbpSecurityLogs_TenantId_Identity");

            migrationBuilder.RenameIndex(
                name: "ix_abp_security_logs_tenant_id_application_name",
                table: "AbpSecurityLogs",
                newName: "IX_AbpSecurityLogs_TenantId_ApplicationName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_security_logs_tenant_id_action",
                table: "AbpSecurityLogs",
                newName: "IX_AbpSecurityLogs_TenantId_Action");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpRoles",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpRoles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpRoles",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "normalized_name",
                table: "AbpRoles",
                newName: "NormalizedName");

            migrationBuilder.RenameColumn(
                name: "is_static",
                table: "AbpRoles",
                newName: "IsStatic");

            migrationBuilder.RenameColumn(
                name: "is_public",
                table: "AbpRoles",
                newName: "IsPublic");

            migrationBuilder.RenameColumn(
                name: "is_default",
                table: "AbpRoles",
                newName: "IsDefault");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpRoles",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "entity_version",
                table: "AbpRoles",
                newName: "EntityVersion");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpRoles",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpRoles",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameIndex(
                name: "ix_abp_roles_normalized_name",
                table: "AbpRoles",
                newName: "IX_AbpRoles_NormalizedName");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpRoleClaims",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpRoleClaims",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "role_id",
                table: "AbpRoleClaims",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "claim_value",
                table: "AbpRoleClaims",
                newName: "ClaimValue");

            migrationBuilder.RenameColumn(
                name: "claim_type",
                table: "AbpRoleClaims",
                newName: "ClaimType");

            migrationBuilder.RenameIndex(
                name: "ix_abp_role_claims_role_id",
                table: "AbpRoleClaims",
                newName: "IX_AbpRoleClaims_RoleId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpResourcePermissionGrants",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpResourcePermissionGrants",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpResourcePermissionGrants",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "resource_name",
                table: "AbpResourcePermissionGrants",
                newName: "ResourceName");

            migrationBuilder.RenameColumn(
                name: "resource_key",
                table: "AbpResourcePermissionGrants",
                newName: "ResourceKey");

            migrationBuilder.RenameColumn(
                name: "provider_name",
                table: "AbpResourcePermissionGrants",
                newName: "ProviderName");

            migrationBuilder.RenameColumn(
                name: "provider_key",
                table: "AbpResourcePermissionGrants",
                newName: "ProviderKey");

            migrationBuilder.RenameIndex(
                name: "ix_abp_resource_permission_grants_tenant_id_name_resource_name~",
                table: "AbpResourcePermissionGrants",
                newName: "IX_AbpResourcePermissionGrants_TenantId_Name_ResourceName_Reso~");

            migrationBuilder.RenameColumn(
                name: "providers",
                table: "AbpPermissions",
                newName: "Providers");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpPermissions",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpPermissions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "state_checkers",
                table: "AbpPermissions",
                newName: "StateCheckers");

            migrationBuilder.RenameColumn(
                name: "resource_name",
                table: "AbpPermissions",
                newName: "ResourceName");

            migrationBuilder.RenameColumn(
                name: "parent_name",
                table: "AbpPermissions",
                newName: "ParentName");

            migrationBuilder.RenameColumn(
                name: "multi_tenancy_side",
                table: "AbpPermissions",
                newName: "MultiTenancySide");

            migrationBuilder.RenameColumn(
                name: "management_permission_name",
                table: "AbpPermissions",
                newName: "ManagementPermissionName");

            migrationBuilder.RenameColumn(
                name: "is_enabled",
                table: "AbpPermissions",
                newName: "IsEnabled");

            migrationBuilder.RenameColumn(
                name: "group_name",
                table: "AbpPermissions",
                newName: "GroupName");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpPermissions",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "AbpPermissions",
                newName: "DisplayName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_permissions_resource_name_name",
                table: "AbpPermissions",
                newName: "IX_AbpPermissions_ResourceName_Name");

            migrationBuilder.RenameIndex(
                name: "ix_abp_permissions_group_name",
                table: "AbpPermissions",
                newName: "IX_AbpPermissions_GroupName");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpPermissionGroups",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpPermissionGroups",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpPermissionGroups",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "AbpPermissionGroups",
                newName: "DisplayName");

            migrationBuilder.RenameIndex(
                name: "ix_abp_permission_groups_name",
                table: "AbpPermissionGroups",
                newName: "IX_AbpPermissionGroups_Name");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpPermissionGrants",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpPermissionGrants",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpPermissionGrants",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "provider_name",
                table: "AbpPermissionGrants",
                newName: "ProviderName");

            migrationBuilder.RenameColumn(
                name: "provider_key",
                table: "AbpPermissionGrants",
                newName: "ProviderKey");

            migrationBuilder.RenameIndex(
                name: "ix_abp_permission_grants_tenant_id_name_provider_name_provider~",
                table: "AbpPermissionGrants",
                newName: "IX_AbpPermissionGrants_TenantId_Name_ProviderName_ProviderKey");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "AbpOrganizationUnits",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpOrganizationUnits",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpOrganizationUnits",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "parent_id",
                table: "AbpOrganizationUnits",
                newName: "ParentId");

            migrationBuilder.RenameColumn(
                name: "last_modifier_id",
                table: "AbpOrganizationUnits",
                newName: "LastModifierId");

            migrationBuilder.RenameColumn(
                name: "last_modification_time",
                table: "AbpOrganizationUnits",
                newName: "LastModificationTime");

            migrationBuilder.RenameColumn(
                name: "is_deleted",
                table: "AbpOrganizationUnits",
                newName: "IsDeleted");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpOrganizationUnits",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "entity_version",
                table: "AbpOrganizationUnits",
                newName: "EntityVersion");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "AbpOrganizationUnits",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "deletion_time",
                table: "AbpOrganizationUnits",
                newName: "DeletionTime");

            migrationBuilder.RenameColumn(
                name: "deleter_id",
                table: "AbpOrganizationUnits",
                newName: "DeleterId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "AbpOrganizationUnits",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpOrganizationUnits",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpOrganizationUnits",
                newName: "ConcurrencyStamp");

            migrationBuilder.RenameIndex(
                name: "ix_abp_organization_units_parent_id",
                table: "AbpOrganizationUnits",
                newName: "IX_AbpOrganizationUnits_ParentId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_organization_units_code",
                table: "AbpOrganizationUnits",
                newName: "IX_AbpOrganizationUnits_Code");

            migrationBuilder.RenameColumn(
                name: "tenant_id",
                table: "AbpOrganizationUnitRoles",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "creator_id",
                table: "AbpOrganizationUnitRoles",
                newName: "CreatorId");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpOrganizationUnitRoles",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "role_id",
                table: "AbpOrganizationUnitRoles",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "organization_unit_id",
                table: "AbpOrganizationUnitRoles",
                newName: "OrganizationUnitId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_organization_unit_roles_role_id_organization_unit_id",
                table: "AbpOrganizationUnitRoles",
                newName: "IX_AbpOrganizationUnitRoles_RoleId_OrganizationUnitId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpLinkUsers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "target_user_id",
                table: "AbpLinkUsers",
                newName: "TargetUserId");

            migrationBuilder.RenameColumn(
                name: "target_tenant_id",
                table: "AbpLinkUsers",
                newName: "TargetTenantId");

            migrationBuilder.RenameColumn(
                name: "source_user_id",
                table: "AbpLinkUsers",
                newName: "SourceUserId");

            migrationBuilder.RenameColumn(
                name: "source_tenant_id",
                table: "AbpLinkUsers",
                newName: "SourceTenantId");

            migrationBuilder.RenameIndex(
                name: "ix_abp_link_users_source_user_id_source_tenant_id_target_user_~",
                table: "AbpLinkUsers",
                newName: "IX_AbpLinkUsers_SourceUserId_SourceTenantId_TargetUserId_Targe~");

            migrationBuilder.RenameColumn(
                name: "required",
                table: "AbpClaimTypes",
                newName: "Required");

            migrationBuilder.RenameColumn(
                name: "regex",
                table: "AbpClaimTypes",
                newName: "Regex");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "AbpClaimTypes",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "AbpClaimTypes",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "AbpClaimTypes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "value_type",
                table: "AbpClaimTypes",
                newName: "ValueType");

            migrationBuilder.RenameColumn(
                name: "regex_description",
                table: "AbpClaimTypes",
                newName: "RegexDescription");

            migrationBuilder.RenameColumn(
                name: "is_static",
                table: "AbpClaimTypes",
                newName: "IsStatic");

            migrationBuilder.RenameColumn(
                name: "extra_properties",
                table: "AbpClaimTypes",
                newName: "ExtraProperties");

            migrationBuilder.RenameColumn(
                name: "creation_time",
                table: "AbpClaimTypes",
                newName: "CreationTime");

            migrationBuilder.RenameColumn(
                name: "concurrency_stamp",
                table: "AbpClaimTypes",
                newName: "ConcurrencyStamp");

            migrationBuilder.AddPrimaryKey(
                name: "PK_individual_profiles",
                schema: "career_pilot",
                table: "individual_profiles",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_company_memberships",
                schema: "career_pilot",
                table: "company_memberships",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_company_invitations",
                schema: "career_pilot",
                table: "company_invitations",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OpenIddictTokens",
                table: "OpenIddictTokens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OpenIddictScopes",
                table: "OpenIddictScopes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OpenIddictAuthorizations",
                table: "OpenIddictAuthorizations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OpenIddictApplications",
                table: "OpenIddictApplications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUsers",
                table: "AbpUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserTokens",
                table: "AbpUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserRoles",
                table: "AbpUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserPasswordHistories",
                table: "AbpUserPasswordHistories",
                columns: new[] { "UserId", "Password" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserPasskeys",
                table: "AbpUserPasskeys",
                column: "CredentialId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserOrganizationUnits",
                table: "AbpUserOrganizationUnits",
                columns: new[] { "OrganizationUnitId", "UserId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserLogins",
                table: "AbpUserLogins",
                columns: new[] { "UserId", "LoginProvider" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserDelegations",
                table: "AbpUserDelegations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpUserClaims",
                table: "AbpUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpTenants",
                table: "AbpTenants",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpTenantConnectionStrings",
                table: "AbpTenantConnectionStrings",
                columns: new[] { "TenantId", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpSettings",
                table: "AbpSettings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpSettingDefinitions",
                table: "AbpSettingDefinitions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpSessions",
                table: "AbpSessions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpSecurityLogs",
                table: "AbpSecurityLogs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpRoles",
                table: "AbpRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpRoleClaims",
                table: "AbpRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpResourcePermissionGrants",
                table: "AbpResourcePermissionGrants",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpPermissions",
                table: "AbpPermissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpPermissionGroups",
                table: "AbpPermissionGroups",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpPermissionGrants",
                table: "AbpPermissionGrants",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpOrganizationUnits",
                table: "AbpOrganizationUnits",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpOrganizationUnitRoles",
                table: "AbpOrganizationUnitRoles",
                columns: new[] { "OrganizationUnitId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpLinkUsers",
                table: "AbpLinkUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpClaimTypes",
                table: "AbpClaimTypes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpOrganizationUnitRoles_AbpOrganizationUnits_OrganizationU~",
                table: "AbpOrganizationUnitRoles",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpOrganizationUnitRoles_AbpRoles_RoleId",
                table: "AbpOrganizationUnitRoles",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId",
                table: "AbpOrganizationUnits",
                column: "ParentId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpRoleClaims_AbpRoles_RoleId",
                table: "AbpRoleClaims",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpTenantConnectionStrings_AbpTenants_TenantId",
                table: "AbpTenantConnectionStrings",
                column: "TenantId",
                principalTable: "AbpTenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserClaims_AbpUsers_UserId",
                table: "AbpUserClaims",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserLogins_AbpUsers_UserId",
                table: "AbpUserLogins",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpOrganizationUnits_OrganizationU~",
                table: "AbpUserOrganizationUnits",
                column: "OrganizationUnitId",
                principalTable: "AbpOrganizationUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                table: "AbpUserOrganizationUnits",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserPasskeys_AbpUsers_UserId",
                table: "AbpUserPasskeys",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserPasswordHistories_AbpUsers_UserId",
                table: "AbpUserPasswordHistories",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserRoles_AbpRoles_RoleId",
                table: "AbpUserRoles",
                column: "RoleId",
                principalTable: "AbpRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserRoles_AbpUsers_UserId",
                table: "AbpUserRoles",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUserTokens_AbpUsers_UserId",
                table: "AbpUserTokens",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OpenIddictAuthorizations_OpenIddictApplications_Application~",
                table: "OpenIddictAuthorizations",
                column: "ApplicationId",
                principalTable: "OpenIddictApplications",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OpenIddictTokens_OpenIddictApplications_ApplicationId",
                table: "OpenIddictTokens",
                column: "ApplicationId",
                principalTable: "OpenIddictApplications",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OpenIddictTokens_OpenIddictAuthorizations_AuthorizationId",
                table: "OpenIddictTokens",
                column: "AuthorizationId",
                principalTable: "OpenIddictAuthorizations",
                principalColumn: "Id");
        }
    }
}
