using LapShop.MVC.Persistance;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Reflection;

namespace LapShop.MVC;

public static class DependencyInjection
{
	public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
	{

		services.AddControllersWithViews();

		services
			.AddSessionConfig()
			.AddDatabaseConfig(configuration).
			AddMappsterrConfig();

		services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
		{

				options.User.RequireUniqueEmail = true;
				options.SignIn.RequireConfirmedAccount = false;
				options.SignIn.RequireConfirmedEmail = false;
				options.SignIn.RequireConfirmedPhoneNumber = false;

		})
				.AddEntityFrameworkStores<AppDBContext>()
				.AddDefaultTokenProviders();

		services.AddApplicationCookieConfig();

		services.AddRazorPages().AddRazorRuntimeCompilation();

		services.Configure<StripeKeys>(configuration.GetSection(nameof(StripeKeys)));

		services.AddOptions<EmailSettings>()
					.BindConfiguration(nameof(EmailSettings))
					.ValidateDataAnnotations()
					.ValidateOnStart();

		#region Adding Custome Services
		services.AddScoped<ICategoryService, CategoryService>();
		services.AddScoped<IFileService, FileService>();
		services.AddScoped<IItemService, ItemService>();
		services.AddScoped<IItemTypeService, ItemTypeService>();
		services.AddScoped<IOsService, OsService>();
		services.AddScoped<IItemImagesService, ItemImagesService>();
		services.AddScoped<ISalesInvoiceService, SalesInvoiceService>();
		services.AddScoped<ISalesInvoiceItemsService, SalesInvoiceItemsService>();
		services.AddScoped<ISliderService, SliderService>();
		services.AddScoped<ISettingsService, SettingsService>();
		services.AddScoped<IPageService, PageService>();
		services.AddScoped<ICartService, CartService>();
		services.AddScoped<IReviewService, ReviewService>();
		services.AddScoped<IUserService, UserService>();

		services.AddTransient<IEmailService, EmailService>();


		#endregion




		return services;
	} 


	private static IServiceCollection AddDatabaseConfig(this IServiceCollection services, IConfiguration configuration)
	{

		var constr = configuration.GetConnectionString("constr") ??
			throw new InvalidOperationException("There is no Connection String For The 'DefaultConStr' Key ");

		services.AddDbContext<AppDBContext>(options =>
		{
			options.UseSqlServer(constr);
		});

		return services;
	}

	private static IServiceCollection AddSessionConfig(this IServiceCollection services)
	{
		services.AddSession();
		services.AddHttpContextAccessor();
		services.AddDistributedMemoryCache(); // if any error happend at client , caching the session info at server not client

		return services;
	}

	private static IServiceCollection AddApplicationCookieConfig(this IServiceCollection services)
	{
		services.ConfigureApplicationCookie(option =>
		{
			option.LoginPath = "/Auth/Login";
			option.AccessDeniedPath = "/Auth/AccessDenied";
			option.Cookie.Name = "Cookie";
			option.Cookie.HttpOnly = true;
			option.ExpireTimeSpan = TimeSpan.FromMinutes(800);
			option.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
			option.SlidingExpiration = true;
		});

		return services;
	}

	private static IServiceCollection AddMappsterrConfig(this IServiceCollection services)
	{
		var mappingConfigurations = TypeAdapterConfig.GlobalSettings;
		mappingConfigurations.Scan(Assembly.GetExecutingAssembly());

		services.AddSingleton<IMapper>(new Mapper(mappingConfigurations));

		return services;
	}
}
