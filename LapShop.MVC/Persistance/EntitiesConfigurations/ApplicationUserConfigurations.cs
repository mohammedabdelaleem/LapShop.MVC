namespace LapShop.MVC.Persistance.EntitiesConfigurations;

public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		builder.Property(x => x.FirstName)
			.HasMaxLength(100);

		builder.Property(x => x.LastName)
			.HasMaxLength(100);

		// =========================
		// Admin
		// =========================
		builder.HasData(new ApplicationUser
		{
			Id = DefaultUsers.AdminId,
			FirstName = DefaultUsers.AdminFirstName,
			LastName = DefaultUsers.AdminLastName,
			Email = DefaultUsers.AdminEmail,
			NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
			UserName = DefaultUsers.AdminEmail,
			NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
			Address = DefaultUsers.AdminAddress,
			City = DefaultUsers.AdminCity,
			PhoneNumber = DefaultUsers.AdminPhone,
			ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
			SecurityStamp = DefaultUsers.AdminSecurityStamp,
			EmailConfirmed = true,
			PasswordHash = DefaultUsers.AdminPasswordHash
		});

		// =========================
		// Members
		// =========================
		builder.HasData(

			// Member 1
			new ApplicationUser
			{
				Id = DefaultUsers.Member1Id,
				FirstName = DefaultUsers.Member1FirstName,
				LastName = DefaultUsers.Member1LastName,
				Email = DefaultUsers.Member1Email,
				NormalizedEmail = DefaultUsers.Member1Email.ToUpper(),
				UserName = DefaultUsers.Member1Email,
				NormalizedUserName = DefaultUsers.Member1Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member1Phone,
				Address = DefaultUsers.Member1Address,
				City = DefaultUsers.Member1City,
				SecurityStamp = DefaultUsers.Member1SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member1ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member1PasswordHash
			},

			// Member 2
			new ApplicationUser
			{
				Id = DefaultUsers.Member2Id,
				FirstName = DefaultUsers.Member2FirstName,
				LastName = DefaultUsers.Member2LastName,
				Email = DefaultUsers.Member2Email,
				NormalizedEmail = DefaultUsers.Member2Email.ToUpper(),
				UserName = DefaultUsers.Member2Email,
				NormalizedUserName = DefaultUsers.Member2Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member2Phone,
				Address = DefaultUsers.Member2Address,
				City = DefaultUsers.Member2City,
				SecurityStamp = DefaultUsers.Member2SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member2ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member2PasswordHash
			},

			// Member 3
			new ApplicationUser
			{
				Id = DefaultUsers.Member3Id,
				FirstName = DefaultUsers.Member3FirstName,
				LastName = DefaultUsers.Member3LastName,
				Email = DefaultUsers.Member3Email,
				NormalizedEmail = DefaultUsers.Member3Email.ToUpper(),
				UserName = DefaultUsers.Member3Email,
				NormalizedUserName = DefaultUsers.Member3Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member3Phone,
				Address = DefaultUsers.Member3Address,
				City = DefaultUsers.Member3City,
				SecurityStamp = DefaultUsers.Member3SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member3ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member3PasswordHash
			},

			// Member 4
			new ApplicationUser
			{
				Id = DefaultUsers.Member4Id,
				FirstName = DefaultUsers.Member4FirstName,
				LastName = DefaultUsers.Member4LastName,
				Email = DefaultUsers.Member4Email,
				NormalizedEmail = DefaultUsers.Member4Email.ToUpper(),
				UserName = DefaultUsers.Member4Email,
				NormalizedUserName = DefaultUsers.Member4Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member4Phone,
				Address = DefaultUsers.Member4Address,
				City = DefaultUsers.Member4City,
				SecurityStamp = DefaultUsers.Member4SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member4ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member4PasswordHash
			},

			// Member 5
			new ApplicationUser
			{
				Id = DefaultUsers.Member5Id,
				FirstName = DefaultUsers.Member5FirstName,
				LastName = DefaultUsers.Member5LastName,
				Email = DefaultUsers.Member5Email,
				NormalizedEmail = DefaultUsers.Member5Email.ToUpper(),
				UserName = DefaultUsers.Member5Email,
				NormalizedUserName = DefaultUsers.Member5Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member5Phone,
				Address = DefaultUsers.Member5Address,
				City = DefaultUsers.Member5City,
				SecurityStamp = DefaultUsers.Member5SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member5ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member5PasswordHash
			},

			// Member 6
			new ApplicationUser
			{
				Id = DefaultUsers.Member6Id,
				FirstName = DefaultUsers.Member6FirstName,
				LastName = DefaultUsers.Member6LastName,
				Email = DefaultUsers.Member6Email,
				NormalizedEmail = DefaultUsers.Member6Email.ToUpper(),
				UserName = DefaultUsers.Member6Email,
				NormalizedUserName = DefaultUsers.Member6Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member6Phone,
				Address = DefaultUsers.Member6Address,
				City = DefaultUsers.Member6City,
				SecurityStamp = DefaultUsers.Member6SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member6ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member6PasswordHash
			},

			// Member 7
			new ApplicationUser
			{
				Id = DefaultUsers.Member7Id,
				FirstName = DefaultUsers.Member7FirstName,
				LastName = DefaultUsers.Member7LastName,
				Email = DefaultUsers.Member7Email,
				NormalizedEmail = DefaultUsers.Member7Email.ToUpper(),
				UserName = DefaultUsers.Member7Email,
				NormalizedUserName = DefaultUsers.Member7Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member7Phone,
				Address = DefaultUsers.Member7Address,
				City = DefaultUsers.Member7City,
				SecurityStamp = DefaultUsers.Member7SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member7ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member7PasswordHash
			},

			// Member 8
			new ApplicationUser
			{
				Id = DefaultUsers.Member8Id,
				FirstName = DefaultUsers.Member8FirstName,
				LastName = DefaultUsers.Member8LastName,
				Email = DefaultUsers.Member8Email,
				NormalizedEmail = DefaultUsers.Member8Email.ToUpper(),
				UserName = DefaultUsers.Member8Email,
				NormalizedUserName = DefaultUsers.Member8Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member8Phone,
				Address = DefaultUsers.Member8Address,
				City = DefaultUsers.Member8City,
				SecurityStamp = DefaultUsers.Member8SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member8ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member8PasswordHash
			},

			// Member 9
			new ApplicationUser
			{
				Id = DefaultUsers.Member9Id,
				FirstName = DefaultUsers.Member9FirstName,
				LastName = DefaultUsers.Member9LastName,
				Email = DefaultUsers.Member9Email,
				NormalizedEmail = DefaultUsers.Member9Email.ToUpper(),
				UserName = DefaultUsers.Member9Email,
				NormalizedUserName = DefaultUsers.Member9Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member9Phone,
				Address = DefaultUsers.Member9Address,
				City = DefaultUsers.Member9City,
				SecurityStamp = DefaultUsers.Member9SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member9ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member9PasswordHash
			},

			// Member 10
			new ApplicationUser
			{
				Id = DefaultUsers.Member10Id,
				FirstName = DefaultUsers.Member10FirstName,
				LastName = DefaultUsers.Member10LastName,
				Email = DefaultUsers.Member10Email,
				NormalizedEmail = DefaultUsers.Member10Email.ToUpper(),
				UserName = DefaultUsers.Member10Email,
				NormalizedUserName = DefaultUsers.Member10Email.ToUpper(),
				PhoneNumber = DefaultUsers.Member10Phone,
				Address = DefaultUsers.Member10Address,
				City = DefaultUsers.Member10City,
				SecurityStamp = DefaultUsers.Member10SecurityStamp,
				ConcurrencyStamp = DefaultUsers.Member10ConcurrencyStamp,
				EmailConfirmed = true,
				PasswordHash = DefaultUsers.Member10PasswordHash
			}
		);
	}
}
