using FitnessCenter.Application.Decorators;
using FitnessCenter.Application.Interfaces;
using FitnessCenter.Application.Patterns.Factory;
using FitnessCenter.Application.Patterns.Observer;
using FitnessCenter.Application.Patterns.Strategy;
using FitnessCenter.Application.Services;
using FitnessCenter.Infrastructure.Logging;
using FitnessCenter.Infrastructure.Persistence;
using FitnessCenter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=fitnesscenter.db";

builder.Services.AddDbContext<FitnessCenterDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddSingleton<IFitnessCenterLogger, FitnessCenterLogger>();
builder.Services.AddSingleton<INotificationLogStore, InMemoryNotificationLogStore>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IFitnessClassRepository, FitnessClassRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddSingleton<MembershipPlanCreator, BasicPlanCreator>();
builder.Services.AddSingleton<MembershipPlanCreator, StandardPlanCreator>();
builder.Services.AddSingleton<MembershipPlanCreator, VipPlanCreator>();
builder.Services.AddSingleton<IMembershipPlanFactory, MembershipPlanFactory>();

builder.Services.AddSingleton<IDiscountStrategy, StandardDurationDiscountStrategy>();
builder.Services.AddSingleton<IDiscountStrategy, SeasonalPromotionDiscountStrategy>();
builder.Services.AddSingleton<IDiscountStrategy, NoDiscountStrategy>();
builder.Services.AddSingleton<IFeeCalculationService, FeeCalculationService>();

builder.Services.AddScoped<IClassNotificationObserver, EmailNotificationObserver>();
builder.Services.AddScoped<IClassNotificationObserver, SmsNotificationObserver>();
builder.Services.AddScoped<IClassNotificationObserver, PushNotificationObserver>();
builder.Services.AddScoped<IClassNotificationSubject, ClassNotificationDispatcher>();

builder.Services.AddScoped<FitnessClassService>();
builder.Services.AddScoped<CachedFitnessClassService>(sp =>
    new CachedFitnessClassService(
        sp.GetRequiredService<FitnessClassService>(),
        sp.GetRequiredService<IMemoryCache>(),
        sp.GetRequiredService<IFitnessCenterLogger>()));
builder.Services.AddScoped<IFitnessClassService>(sp =>
    sp.GetRequiredService<CachedFitnessClassService>());
builder.Services.AddScoped<IClassCacheInvalidator>(sp =>
    sp.GetRequiredService<CachedFitnessClassService>());

builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IBookingService, BookingService>();

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    FitnessCenterDbContext dbContext = scope.ServiceProvider.GetRequiredService<FitnessCenterDbContext>();
    IFeeCalculationService feeService = scope.ServiceProvider.GetRequiredService<IFeeCalculationService>();
    IFitnessCenterLogger logger = scope.ServiceProvider.GetRequiredService<IFitnessCenterLogger>();
    await DbInitializer.InitializeAsync(dbContext, feeService, logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
