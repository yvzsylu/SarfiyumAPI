using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SarfiyumAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    SmtpHost = table.Column<string>(type: "text", nullable: false),
                    SmtpPort = table.Column<int>(type: "integer", nullable: false),
                    SmtpEmail = table.Column<string>(type: "text", nullable: false),
                    SmtpPassword = table.Column<string>(type: "text", nullable: false),
                    SmtpEnableSsl = table.Column<bool>(type: "boolean", nullable: false),
                    SmtpDisplayName = table.Column<string>(type: "text", nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemCatalogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    SourceKey = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCatalogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantProductCategories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantId = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OrderIndex = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantProductCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tenants",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    TaxNumber = table.Column<string>(type: "text", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    Website = table.Column<string>(type: "text", nullable: true),
                    LogoUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    City = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    District = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Country = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ZipCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FullAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SubscriptionEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsPublicFeedEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    PublicSlug = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TenantSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantId = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "text", nullable: true),
                    DashboardTheme = table.Column<string>(type: "text", nullable: true),
                    UiSettingsJson = table.Column<string>(type: "text", nullable: true),
                    CustomColorsJson = table.Column<string>(type: "text", nullable: true),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserActiveSessions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    ClientSource = table.Column<int>(type: "integer", nullable: false),
                    SessionId = table.Column<string>(type: "text", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ConnectionId = table.Column<string>(type: "text", nullable: true),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActiveSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserLoginHistories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    LoginDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsSuccess = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLoginHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TenantProducts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantId = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantProductCategoryId = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    SourceKey = table.Column<string>(type: "text", nullable: false),
                    BuyMultiplier = table.Column<decimal>(type: "numeric(18,10)", nullable: false),
                    SellMultiplier = table.Column<decimal>(type: "numeric(18,10)", nullable: false),
                    AddonAmount = table.Column<decimal>(type: "numeric(18,10)", nullable: false),
                    OrderIndex = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ShowOnWeb = table.Column<bool>(type: "boolean", nullable: false),
                    ShowOnMobile = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TenantProducts_TenantProductCategories_TenantProductCategor~",
                        column: x => x.TenantProductCategoryId,
                        principalTable: "TenantProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<string>(type: "character varying(36)", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TenantPaymentHistories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantId = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    PlanType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantPaymentHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TenantPaymentHistories_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VisitorProductSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    VisitorId = table.Column<string>(type: "text", nullable: false),
                    TenantProductId = table.Column<string>(type: "character varying(36)", nullable: false),
                    SpecialBuyMultiplier = table.Column<decimal>(type: "numeric(18,10)", nullable: true),
                    SpecialSellMultiplier = table.Column<decimal>(type: "numeric(18,10)", nullable: true),
                    SpecialAddonAmount = table.Column<decimal>(type: "numeric(18,10)", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    CreatedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    ModifiedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ModifiedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    RemovedByName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    RemovedById = table.Column<string>(type: "character varying(36)", maxLength: 36, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RemovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitorProductSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisitorProductSettings_AspNetUsers_VisitorId",
                        column: x => x.VisitorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VisitorProductSettings_TenantProducts_TenantProductId",
                        column: x => x.TenantProductId,
                        principalTable: "TenantProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "341743f0-asd2-42de-afbf-59kmkkmk72cf6", null, "Admin", "ADMIN" },
                    { "5b0f3c2e-8d4a-4f6b-9a1e-7c2d9e4f1a60", "c6a1d7e2-3b4f-4a5c-8d9e-0f1a2b3c4d5e", "Viewer", "VIEWER" },
                    { "80f83660-321f-43f1-abc4-325256252256", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TenantId", "TwoFactorEnabled", "UserName" },
                values: new object[] { "9245fe4a-d402-451c-b9ed-9c1a04247482", 0, "1732f5f1-4cd4-4abb-b106-f683133982e1", "yvzsylu@gmail.com", true, "Yavuz Soylu", true, false, null, "YVZSYLU@GMAIL.COM", "YVZSYLU", "AQAAAAIAAYagAAAAEBej2KnuI1stSY2jZb79QnHV5fhTg7tujf+uMfC0tBsU3R4inTHZO2oBt8fnVRrG7A==", null, false, "67fbbd2e-2065-4ce4-82fc-526ed7055f07", null, false, "yvzsylu" });

            migrationBuilder.InsertData(
                table: "SystemCatalogs",
                columns: new[] { "Id", "CreatedAt", "CreatedById", "CreatedByName", "IsDeleted", "ModifiedAt", "ModifiedById", "ModifiedByName", "Name", "RemovedAt", "RemovedById", "RemovedByName", "SourceKey" },
                values: new object[,]
                {
                    { "03a26f14-3541-ce44-0fc5-1dc2ac10042d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Parite Euro", null, null, null, "PAREUR" },
                    { "03b5121b-91f8-2e3e-4f84-8c613cc86dca", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni Ata", null, null, null, "ATA_YENI" },
                    { "07edd5e2-9ac9-e0a0-3e81-e22a6e33e1f3", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Paladyum", null, null, null, "XPDUSD" },
                    { "0be70396-bcc1-c1a3-1cc4-707e52e97465", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski 5'li Ata", null, null, null, "ATA5_ESKI" },
                    { "0de93c12-a9f2-5434-3e66-865b9881e42f", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Parite İsviçre Frangı", null, null, null, "PARCHF" },
                    { "0e09859f-52a6-35d1-3898-c079a6a20fb6", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski Yarım", null, null, null, "YARIM_ESKI" },
                    { "0e1df900-c438-a325-501a-6e90e5fb06a5", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / TL (Spot)", null, null, null, "XUSDTRY" },
                    { "0e793a8e-9e72-36b9-e877-6a03ba89336f", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "14 Ayar Gram", null, null, null, "AYAR14" },
                    { "0ed12e17-a223-9c48-c422-585a7e1ec5f0", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Altın", null, null, null, "XAUUSD" },
                    { "0ff451c4-0265-7711-2095-721553f145dd", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Euro / Dolar (Sanal)", null, null, null, "EURUSDS" },
                    { "11564d42-5e75-0f3a-1c96-c55db16ce9a4", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Platin (TL)", null, null, null, "PLATIN" },
                    { "1975467f-d737-2031-5194-25450fa363b1", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "50 Gram Altın", null, null, null, "50 Gr Gram Altın" },
                    { "227c03c7-f095-1ec6-26c5-5780285e3e68", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Norveç Kronu", null, null, null, "NOKTRY" },
                    { "2789dde3-591e-92e0-2516-4a978c637f4c", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni Gremse", null, null, null, "GREMESE_YENI" },
                    { "2b29a5c2-15ed-eaa0-dad9-f61f99942032", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Euro / Dolar", null, null, null, "EURUSD" },
                    { "2e7c72b7-c104-770c-a02d-c7a7bd8ada9e", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Avustralya Doları", null, null, null, "AUDTRY" },
                    { "34985827-91e6-e72b-067b-5c6e3bf5da4e", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Gümüş (TL)", null, null, null, "GUMTRY" },
                    { "353e7b20-d47a-ece0-9466-e910d3c2342f", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "İsviçre Frangı", null, null, null, "CHFTRY" },
                    { "4a845d8e-da56-3b5a-2f18-053e9da337e5", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Parite USD", null, null, null, "PARUSD" },
                    { "4b5c7de6-82fe-b048-b2fb-0d52391bbe0d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski Gremse", null, null, null, "GREMESE_ESKI" },
                    { "4bf9c1ce-6749-60f8-e918-e049ce1319e8", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "22 Ayar Gram", null, null, null, "AYAR22" },
                    { "55881a7c-2c32-7ccd-221d-60d35c937f49", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski Tam", null, null, null, "TEK_ESKI" },
                    { "585bcc3d-2995-4320-d8e0-0bdd195ab56c", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Gümüş (USD)", null, null, null, "GUMUSD" },
                    { "5ff278a9-7d3e-d5c3-5923-ebd6c7daf3db", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Platin", null, null, null, "XPTUSD" },
                    { "62df1b46-d114-0888-0edd-cc5be6eafd7e", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Kanada Doları", null, null, null, "CADTRY" },
                    { "657f5b86-9f64-3076-0a7d-8bd5bf996af6", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Norveç Kronu", null, null, null, "USDNOK" },
                    { "66efda81-a847-5a00-b6e3-962a35265d65", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "İsveç Kronu", null, null, null, "SEKTRY" },
                    { "6d19589f-53c6-5335-f5dc-690274d225f1", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Altın (Sanal)", null, null, null, "XAUUSDS" },
                    { "7512acdb-419b-8fc9-225e-fd39f568d1fb", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Parite Sterlin", null, null, null, "PARGBP" },
                    { "7af87eed-ebd0-0811-35e6-10ed471bd709", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "100 Gram Altın", null, null, null, "100 Gr Gram Altın" },
                    { "7f881c83-8661-85aa-10c2-4576cd457d4c", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni 5'li Ata", null, null, null, "ATA5_YENI" },
                    { "844b64ab-8119-7262-a468-c7b96ff21eaf", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni Yarım", null, null, null, "YARIM_YENI" },
                    { "88e4403a-7dc5-6ca7-0b7b-7b37a8bc6763", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Fark Altın", null, null, null, "FARK" },
                    { "895e280f-0616-fba0-9a2c-274d0be39c6d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / TL", null, null, null, "USDTRY" },
                    { "943dd1af-6cce-dd45-1572-ea87d55799e1", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / İsviçre Frangı", null, null, null, "USDCHF" },
                    { "966bf511-77a1-fe71-7771-bbd3daae4fa5", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni Tam", null, null, null, "TEK_YENI" },
                    { "9a4616ee-8f52-a1bb-493d-4757bacdd1e5", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Avustralya Doları / Dolar", null, null, null, "AUDUSD" },
                    { "9ab4f19b-5270-09c8-2349-09719d768926", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Altın (Euro)", null, null, null, "XAUEUR" },
                    { "9dcae72c-c44e-e8ad-2dce-a39e0c96c739", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "5 Gram Altın", null, null, null, "5 Gr Gram Altın" },
                    { "9dd3474b-945e-5401-bfa2-f38eb0c424c7", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Suudi Riyali", null, null, null, "USDSAR" },
                    { "a2668502-b4da-480f-6468-b15c8b2e95e1", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Danimarka Kronu", null, null, null, "DKKTRY" },
                    { "a6497315-7b94-2b62-5083-d6f524c84c54", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Vade Farkı", null, null, null, "VADE FARK" },
                    { "a6d7851f-710b-2633-627b-44c36c7d78f3", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Ruble", null, null, null, "USDRUB" },
                    { "ab2ba654-0e2a-5f6a-a89a-27f53c7a9628", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Sterlin / Dolar", null, null, null, "GBPUSD" },
                    { "ab4a8b40-0212-a0d8-abbc-d58fac3e360f", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Kanada Doları", null, null, null, "USDCAD" },
                    { "b3a8fee0-3d7c-b0cf-382b-5d9bcefabfcf", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Fark Euro", null, null, null, "FARKEUR" },
                    { "b48773f5-c83d-9565-22e9-de1731033532", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / İsveç Kronu", null, null, null, "USDSEK" },
                    { "b79e43a6-08ba-75af-4eca-80e6debe57db", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Has Altın", null, null, null, "ALTIN" },
                    { "b91e7dbe-4c2f-a61b-29c5-28e740c35df6", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "10 Gram Altın", null, null, null, "10 Gr Gram Altın" },
                    { "b9463eba-e59e-4d4f-2fe7-b0b766a82c13", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Yeni Çeyrek", null, null, null, "CEYREK_YENI" },
                    { "ba68bd80-e901-bf55-208e-5dafc403ae9d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Euro / TL", null, null, null, "EURTRY" },
                    { "bc9e7703-e2fc-71fc-251e-17477b0ec906", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Suudi Arabistan Riyali", null, null, null, "SARTRY" },
                    { "d1992c47-7167-5346-6f76-5b708d2d6e6d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "20 Gram Altın", null, null, null, "20 Gr Gram Altın" },
                    { "d1ab1e0b-eff3-3784-ff8a-902b4cecd996", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Euro / İsviçre Frangı", null, null, null, "EURCHF" },
                    { "d1c87a74-5010-f21e-6343-9dce5373b0da", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Külçe Altın", null, null, null, "KULCEALTIN" },
                    { "d58e2e9e-270c-a360-d668-191079ed898d", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski Ata", null, null, null, "ATA_ESKI" },
                    { "dc12094a-410e-dea3-0405-e3ad2ba5d9c7", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Altın / Gümüş Rasyosu", null, null, null, "XAUXAG" },
                    { "de68423c-196f-9e18-8324-7284a4969fdd", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Japon Yeni", null, null, null, "USDJPY" },
                    { "dfab566c-cc89-784e-7a41-1c1cd82ee047", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Kilo Gümüş (USD)", null, null, null, "KXAGUSD" },
                    { "e1297431-74c3-9630-a624-d992494768d4", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Eski Çeyrek", null, null, null, "CEYREK_ESKI" },
                    { "e84a3554-e40c-490e-4c4c-48b1e7130a77", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Ons Gümüş", null, null, null, "XAGUSD" },
                    { "e9ae4d41-535d-797d-cb34-21057dac7cb9", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Euro / Sterlin", null, null, null, "EURGBP" },
                    { "ec21dc31-b233-f42b-d360-9fa0c55a3aec", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Paladyum (TL)", null, null, null, "PALADYUM" },
                    { "f2df8cef-2e3a-f2d5-c6e8-aa2be04a03e9", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Dolar / Danimarka Kronu", null, null, null, "USDDKK" },
                    { "f8afd6a0-1e0a-bb32-aa2f-0d4a3204dd25", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Sterlin / TL", null, null, null, "GBPTRY" },
                    { "fbd600bb-648f-1384-84fd-99f3a41a3146", new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "", false, null, null, null, "Japon Yeni", null, null, null, "JPYTRY" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "341743f0-asd2-42de-afbf-59kmkkmk72cf6", "9245fe4a-d402-451c-b9ed-9c1a04247482" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TenantId",
                table: "AspNetUsers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TenantPaymentHistories_TenantId",
                table: "TenantPaymentHistories",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantProducts_TenantProductCategoryId",
                table: "TenantProducts",
                column: "TenantProductCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantSettings_TenantId",
                table: "TenantSettings",
                column: "TenantId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VisitorProductSettings_TenantProductId",
                table: "VisitorProductSettings",
                column: "TenantProductId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitorProductSettings_VisitorId",
                table: "VisitorProductSettings",
                column: "VisitorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "SystemCatalogs");

            migrationBuilder.DropTable(
                name: "TenantPaymentHistories");

            migrationBuilder.DropTable(
                name: "TenantSettings");

            migrationBuilder.DropTable(
                name: "UserActiveSessions");

            migrationBuilder.DropTable(
                name: "UserLoginHistories");

            migrationBuilder.DropTable(
                name: "VisitorProductSettings");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "TenantProducts");

            migrationBuilder.DropTable(
                name: "Tenants");

            migrationBuilder.DropTable(
                name: "TenantProductCategories");
        }
    }
}
