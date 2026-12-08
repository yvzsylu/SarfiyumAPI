using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SarfiyumAPI.Core.Entities;
using SarfiyumAPI.Core.Interfaces;
using SarfiyumAPI.Data.Context;
using SarfiyumAPI.Data.Repositories;
using SarfiyumAPI.Service.Services;
using SarfiyumAPI.Services;
using SarfiyumAPI.Hubs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Coravel;
using SarfiyumAPI.Service.Jobs;

// PostgreSQL: DateTime'lar SQL Server'daki datetime2 gibi "timestamp without time zone"
// olarak saklanır ve Kind'a bakılmaz. Kapalı olsaydı Npgsql, Kind'ı Utc olmayan her
// DateTime'ı timestamptz kolonuna yazarken hata verirdi (kodda DateTime.Now/Unspecified var).
// Bkz. AppDbContext'teki statik kurucu: EF araçları (dotnet ef) için de aynı ayar.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// ==================================================================
// 0. ZORUNLU SIRLAR (koda gömülmez — AGENTS.md §6 / §7)
// ==================================================================
// appsettings.json'da bu değerler bilinçli olarak BOŞTUR. Sunucuda ortam değişkeninden
// (docker-compose → /opt/sarfiyum/.env), lokalde `dotnet user-secrets`'tan gelir.
// Eksikse uygulama anlaşılır bir mesajla hiç açılmaz; aksi halde ilk istekte ya da
// ilk token üretiminde belirsiz bir hatayla düşerdi.
{
    var missing = new List<string>();
    if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("Default")))
        missing.Add("ConnectionStrings__Default (veritabanı bağlantısı)");

    var jwtKey = builder.Configuration["Jwt:Key"];
    if (string.IsNullOrWhiteSpace(jwtKey))
        missing.Add("Jwt__Key (JWT imzalama anahtarı)");
    else if (System.Text.Encoding.UTF8.GetByteCount(jwtKey) < 32)
        missing.Add("Jwt__Key en az 32 byte olmalı (HS256)");

    if (missing.Count > 0)
    {
        throw new InvalidOperationException(
            "Zorunlu yapılandırma eksik: " + string.Join(", ", missing) + ". " +
            "Sunucuda ortam değişkeni olarak verin (docker-compose / .env); lokalde " +
            "`dotnet user-secrets set \"Jwt:Key\" \"...\" --project SarfiyumAPI` kullanın (AGENTS.md §6).");
    }
}

// ==================================================================
// 1. TEMEL KONFİGÜRASYONLAR
// ==================================================================

builder.Services.AddControllers();
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// ==================================================================
// 2. IDENTITY & AUTHENTICATION
// ==================================================================

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

//Jobs & Scheduler
builder.Services.AddScheduler();
builder.Services.AddTransient<ExpirationJob>();

// ==================================================================
// 3. REAL-TIME & CACHING (Sarfiyum Motoru)
// ==================================================================

builder.Services.AddSignalR();
builder.Services.AddMemoryCache();

// ==================================================================
// 4. DEPENDENCY INJECTION (Servis Kayıtları)
// ==================================================================

builder.Services.AddScoped<IDataContext>(provider => provider.GetService<AppDbContext>());
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IMultiplierSettingsService, MultiplierSettingsService>();
builder.Services.AddScoped<ITenantSettingsService, TenantSettingsService>();
builder.Services.AddScoped<IVisitorSettingService, VisitorSettingService>();


builder.Services.AddScoped<IViewerAccountService, ViewerAccountService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISessionNotificationService, SarfiyumAPI.Services.SignalRSessionService>();

// Oturum doğrulamasını her istekte DB'ye gitmekten kurtaran önbellek (AGENTS.md P5/P6).
// Scoped: içinde scoped bir repository kullanıyor; önbelleğin kendisi singleton IMemoryCache.
builder.Services.AddScoped<IActiveSessionCache, ActiveSessionCache>();

// Hangi kullanıcının hangi SignalR bağlantılarına sahip olduğunu tutar.
// Singleton olmak ZORUNDA: tüm bağlantılar için tek bir kayıt defteri.
builder.Services.AddSingleton<SarfiyumAPI.Services.IHubConnectionRegistry, SarfiyumAPI.Services.HubConnectionRegistry>();

// Özel fiyat ayarı değişince viewer'ın yayın grubunu canlı olarak güncelleyen servis.
builder.Services.AddScoped<IViewerPricingNotifier, SarfiyumAPI.Services.ViewerPricingNotifier>();

// Fiyat hesabının TEK kaynağı. Singleton: durumsuz (yalnızca uyarı throttle'ı tutuyor),
// hem hosted service hem de ileride başka çağıranlar aynı kuralla çalışmalı.
builder.Services.AddSingleton<IPriceCalculator, PriceCalculator>();

// Yayın grubu başına "en son ne gönderildi" durumu. Snapshot/delta kararını verir.
// Singleton olmak ZORUNDA: durum yayın turları arasında yaşamalı.
builder.Services.AddSingleton<IPriceFeedStateTracker, PriceFeedStateTracker>();

// Bir yayın turunu baştan sona yürüten TEK yer. Hem canlı hem mock veri kaynağı
// buradan geçer; böylece lokalde test edilen davranış canlıdakiyle aynıdır.
builder.Services.AddSingleton<IPriceBroadcaster, SarfiyumAPI.Services.PriceBroadcaster>();

// Piyasadan gelen son ham durum. Singleton olmak ZORUNDA: hem yayın döngüsü yazıyor,
// hem de hub'lar bağlantı anında liste üretmek için okuyor.
builder.Services.AddSingleton<IMarketDataCache, SarfiyumAPI.Services.MarketDataCache>();

// Bağlanan istemciye gidecek tam listeyi üretir; grup daha önce hiç yayın almadıysa
// listeyi anında hesaplar. Scoped: içindeki tenant/viewer servisleri scoped.
builder.Services.AddScoped<SarfiyumAPI.Services.IConnectSnapshotProvider,
                           SarfiyumAPI.Services.ConnectSnapshotProvider>();

// Önce eski kaydı silin: builder.Services.AddHostedService<GoldPriceHostedService>();

// Yerine bu yapıyı kurun:
if (builder.Environment.IsDevelopment())
{
    // Lokal geliştirme sırasında (localhost) sahte veriler akacak.
    // Datshop yalnızca canlı sunucunun IP'sini whitelist'e aldığı için lokalde gerçek
    // veri akmaz; mock servis onun yerine geçer ve yayın hattının TAMAMI ortak koddan geçer.
    builder.Services.AddHostedService<MockGoldPriceHostedService>();

    // Lokal test ortamını kullanılabilir hâle getirir (firma, kullanıcı, viewer'lar).
    // Idempotenttir, var olanı bozmaz.
    builder.Services.AddHostedService<SarfiyumAPI.Services.DevDataSeeder>();
}
else
{
    // Sunucuda (Production) gerçek Datshop verileri akacak
    builder.Services.AddHostedService<GoldPriceHostedService>();
}

// Seed admin şifresini SeedAdmin__Password'dan uygular (boşsa no-op). Migration'dan sonra çalışır.
builder.Services.AddHostedService<SarfiyumAPI.Services.AdminPasswordBootstrapper>();


// ==================================================================
// 5. JWT AYARLARI
// ==================================================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = false, // Tek uygulama olduğu için false kalabilir
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"], // appsettings.json'dan okuyacak
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),

            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/goldhub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
});

// ==================================================================
// 6. CORS (GÜNCELLENDİ - Canlı ve Local Ayrımı)
// ==================================================================

builder.Services.AddCors(options =>
{
    // 🔥 PROD: Sadece senin domainin (Güvenlik için şart)
    options.AddPolicy("ProdCors", policy =>
    {
        policy.WithOrigins(
            "https://www.sarfiyum.com", 
            "https://sarfiyum.com", 
            "https://portal.cilcilaltin.com",
            "https://portal.altinkosenadirkuyumculuk.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // SignalR için zorunlu
    });

    // 🔥 DEV: Localhost her şeye izin ver
    options.AddPolicy("DevCors", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ==================================================================
// Açılışta migration (yalnızca Database:MigrateOnStartup = true ise)
// ==================================================================
// Sunucuda SQL Server aynı docker-compose içinde çalışıyor; sıfırdan kurulan bir
// veritabanının şeması (ve seed verisi: SystemCatalog, admin) burada oluşturulur,
// sonraki migration'lar da deploy ile otomatik uygulanır (AGENTS.md §5).
// Lokalde kapalıdır; ayar verilmezse davranış eskisiyle aynıdır.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    var migrationLogger = app.Services.GetRequiredService<ILogger<Program>>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var pending = db.Database.GetPendingMigrations().ToList();
            if (pending.Count > 0)
            {
                migrationLogger.LogInformation($"[MIGRATION] Uygulanacak migration'lar: {string.Join(", ", pending)}");
                db.Database.Migrate();
                migrationLogger.LogInformation("[MIGRATION] Veritabanı güncel.");
            }
            break;
        }
        catch (Exception ex) when (attempt < 12)
        {
            // SQL Server container'ı yeni açıldığında ilk saniyelerde bağlantı reddedebilir.
            migrationLogger.LogWarning($"[MIGRATION] Veritabanına ulaşılamadı (deneme {attempt}/12): {ex.Message}");
            Thread.Sleep(TimeSpan.FromSeconds(5));
        }
    }
}

// Scheduler Setup
app.Services.UseScheduler(scheduler =>
{
    scheduler.Schedule<ExpirationJob>()
             .DailyAt(0, 0)
             .Zoned(TimeZoneInfo.Local);
});

// ==================================================================
// 7. MIDDLEWARE PIPELINE (SIRALAMA ÇOK ÖNEMLİ)
// ==================================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Localde DevCors politikasını kullan
    app.UseCors("DevCors");
}
else
{
    // Canlıda ProdCors politikasını kullan
    app.UseCors("ProdCors");
}

app.UseHttpsRedirection();

// 🔥 ANGULAR DOSYALARINI SUNMAK İÇİN KRİTİK
app.UseStaticFiles();

app.UseAuthentication();
app.UseMiddleware<SarfiyumAPI.Middlewares.SessionCheckMiddleware>();
app.UseAuthorization();

app.MapControllers();
app.MapHub<GoldHub>("/goldhub");

// Girişsiz (public) fiyat ekranı. Ayrı hub: GoldHub'ın oturum/tek-cihaz mantığına
// hiç dokunmadan izole kalır. Erişim, query'deki `slug`'ın public yayını açık bir
// tenant'a çözülmesine bağlıdır (bkz. PublicPriceHub).
// ⚠️ Anonim uç nokta: nginx tarafında bağlantı/istek limiti uygulanmalı (AGENTS.md D7).
app.MapHub<PublicPriceHub>("/publichub");

// 🔥 EN ÖNEMLİ EKLEME: SPA FALLBACK 🔥
// Eğer gelen istek API değilse ve dosya değilse (resim, css vs.),
// kullanıcıyı Angular'ın index.html sayfasına gönder.
// Böylece sayfayı yenilediğinde 404 hatası almazsın.
app.MapFallbackToFile("index.html");

app.Run();