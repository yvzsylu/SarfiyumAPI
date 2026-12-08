using Microsoft.AspNetCore.Identity;
using SarfiyumAPI.Core.Entities;
using SarfiyumAPI.Data.Context;

namespace SarfiyumAPI.Services
{
    /// <summary>
    /// Seed edilen SuperAdmin hesabının şifresini <c>SeedAdmin:Password</c> ayarından uygular
    /// (sunucuda ortam değişkeni: <c>SeedAdmin__Password</c>).
    ///
    /// <para>
    /// Eskiden şifre <see cref="AppDbContext"/> seed'inde düz metin duruyordu ve git geçmişinde
    /// hâlâ duruyor; bu yüzden seed'deki hash <b>sızmış kabul edilir</b>. Bu servis açılışta
    /// admin'in şifresi ayardakiyle eşleşmiyorsa onu ayardakiyle değiştirir.
    /// </para>
    ///
    /// <para>
    /// ⚠️ Ayar doluyken <b>doğruluk kaynağı ortam değişkenidir</b>: admin şifresi panelden
    /// değiştirilse bile bir sonraki açılışta ayardakine döner. Şifreyi değiştirmek için ortam
    /// değişkeni değiştirilir. Ayar boşsa hiçbir şey yapılmaz (yalnızca uyarı loglanır).
    /// </para>
    ///
    /// <para>
    /// Açılış migration'ından SONRA çalışır (hosted service'ler <c>app.Run</c> ile başlar),
    /// yani sıfırdan kurulan bir veritabanında seed'in eklediği admin'i de düzeltir.
    /// </para>
    /// </summary>
    public class AdminPasswordBootstrapper : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<AdminPasswordBootstrapper> _logger;

        public AdminPasswordBootstrapper(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            IHostEnvironment environment,
            ILogger<AdminPasswordBootstrapper> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var password = _configuration["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                if (!_environment.IsDevelopment())
                {
                    _logger.LogWarning("[SEED_ADMIN] SeedAdmin__Password tanımlı değil; admin şifresine dokunulmadı. " +
                                       "Seed'deki şifre git geçmişinde olduğu için bu değişkenin tanımlanması önerilir.");
                }
                return;
            }

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

                var admin = await userManager.FindByIdAsync(AppDbContext.SeedAdminUserId);
                if (admin == null)
                {
                    _logger.LogWarning("[SEED_ADMIN] Seed admin kullanıcısı bulunamadı; şifre uygulanmadı.");
                    return;
                }

                if (await userManager.CheckPasswordAsync(admin, password))
                {
                    return; // Zaten güncel.
                }

                // Şifreyi kaldırmadan ÖNCE politikaya uyduğunu doğrula; aksi halde hesap şifresiz kalırdı.
                foreach (var validator in userManager.PasswordValidators)
                {
                    var check = await validator.ValidateAsync(userManager, admin, password);
                    if (!check.Succeeded)
                    {
                        _logger.LogError("[SEED_ADMIN] SeedAdmin__Password şifre kurallarına uymuyor, uygulanmadı: {Errors}",
                            string.Join("; ", check.Errors.Select(e => e.Description)));
                        return;
                    }
                }

                var removed = await userManager.RemovePasswordAsync(admin);
                var added = removed.Succeeded ? await userManager.AddPasswordAsync(admin, password) : removed;
                if (added.Succeeded)
                {
                    _logger.LogWarning("[SEED_ADMIN] Admin şifresi SeedAdmin__Password değeriyle güncellendi.");
                }
                else
                {
                    _logger.LogError("[SEED_ADMIN] Admin şifresi güncellenemedi: {Errors}",
                        string.Join("; ", added.Errors.Select(e => e.Description)));
                }
            }
            catch (Exception ex)
            {
                // Uygulamanın açılmasını engellemesin; admin eski şifresiyle kalır.
                _logger.LogError(ex, "[SEED_ADMIN] Admin şifresi uygulanırken hata oluştu.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
