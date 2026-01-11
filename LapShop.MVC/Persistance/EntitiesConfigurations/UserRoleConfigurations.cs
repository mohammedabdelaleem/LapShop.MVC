namespace LapShop.MVC.Persistance.EntitiesConfigurations;

public class UserRoleConfigurations : IEntityTypeConfiguration<IdentityUserRole<string>>
{
	public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
	{

		builder.HasData(
		new IdentityUserRole<string>
		{
			UserId = DefaultUsers.AdminId,
			RoleId = DefaultRoles.AdminRoleId
		},
		new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member1Id,
			RoleId = DefaultRoles.MemberRoleId
		},
		new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member2Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member3Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member4Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member5Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member6Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member7Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member8Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member9Id,
			RoleId = DefaultRoles.MemberRoleId
		}, new IdentityUserRole<string>
		{
			UserId = DefaultUsers.Member10Id,
			RoleId = DefaultRoles.MemberRoleId
		}
		
			);
	}
}