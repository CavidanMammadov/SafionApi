using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Safion.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddedAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AboutCards",
                columns: table => new
                {
                    AboutCardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AboutCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AboutCardCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutCards", x => x.AboutCardId);
                });

            migrationBuilder.CreateTable(
                name: "Advantages",
                columns: table => new
                {
                    AdvantageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdvantageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AdvantageDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdvantageCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advantages", x => x.AdvantageId);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    ApplicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationFullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ApplicationPosition = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ApplicationCompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApplicationEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ApplicationPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ApplicationSector = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApplicationEmployeeCount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ApplicationFacilityCount = table.Column<int>(type: "int", nullable: true),
                    ApplicationRequestedFacilityCount = table.Column<int>(type: "int", nullable: true),
                    ApplicationDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplicationFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApplicationCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.ApplicationId);
                });

            migrationBuilder.CreateTable(
                name: "Approaches",
                columns: table => new
                {
                    ApproachId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApproachTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApproachDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApproachIcon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApproachCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approaches", x => x.ApproachId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyValues",
                columns: table => new
                {
                    CompanyValueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyValueTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CompanyValueDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyValueIcon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CompanyValueCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyValues", x => x.CompanyValueId);
                });

            migrationBuilder.CreateTable(
                name: "Conditions",
                columns: table => new
                {
                    ConditionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConditionDuration = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConditionWorkingHours = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConditionWorkingDays = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConditionEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ConditionCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conditions", x => x.ConditionId);
                });

            migrationBuilder.CreateTable(
                name: "ContactInfos",
                columns: table => new
                {
                    ContactInfoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactInfoEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactInfoPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ContactInfoAddress = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ContactInfoCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactInfos", x => x.ContactInfoId);
                });

            migrationBuilder.CreateTable(
                name: "Difficulties",
                columns: table => new
                {
                    DifficultyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DifficultySector = table.Column<int>(type: "int", nullable: false),
                    DifficultyTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DifficultyDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DifficultyIcon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DifficultyCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Difficulties", x => x.DifficultyId);
                });

            migrationBuilder.CreateTable(
                name: "EssenceCards",
                columns: table => new
                {
                    EssenceCardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EssenceCardSector = table.Column<int>(type: "int", nullable: false),
                    EssenceCardTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EssenceCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EssenceCardIcon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EssenceCardCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EssenceCards", x => x.EssenceCardId);
                });

            migrationBuilder.CreateTable(
                name: "Essences",
                columns: table => new
                {
                    EssenceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EssenceSector = table.Column<int>(type: "int", nullable: false),
                    EssenceTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EssenceDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EssenceIcon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EssenceCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Essences", x => x.EssenceId);
                });

            migrationBuilder.CreateTable(
                name: "Landings",
                columns: table => new
                {
                    LandingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LandingTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LandingHighlight = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LandingDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LandingImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LandingCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Landings", x => x.LandingId);
                });

            migrationBuilder.CreateTable(
                name: "MissionVisions",
                columns: table => new
                {
                    MissionVisionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MissionVisionTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MissionVisionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MissionVisionIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MissionVisionCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MissionVisions", x => x.MissionVisionId);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.PackageId);
                });

            migrationBuilder.CreateTable(
                name: "Problems",
                columns: table => new
                {
                    ProblemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProblemTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProblemDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProblemIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProblemCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Problems", x => x.ProblemId);
                });

            migrationBuilder.CreateTable(
                name: "ProgramApplyments",
                columns: table => new
                {
                    ProgramApplymentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramApplymentApplyment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramApplymentCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramApplyments", x => x.ProgramApplymentId);
                });

            migrationBuilder.CreateTable(
                name: "ProgramPurposes",
                columns: table => new
                {
                    ProgramPurposeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgramPurposePurpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgramPurposeCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgramPurposes", x => x.ProgramPurposeId);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                columns: table => new
                {
                    ResourceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ResourceLegalActName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ResourceUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResourceCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.ResourceId);
                });

            migrationBuilder.CreateTable(
                name: "Results",
                columns: table => new
                {
                    ResultId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResultDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResultCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Results", x => x.ResultId);
                });

            migrationBuilder.CreateTable(
                name: "RiskFactors",
                columns: table => new
                {
                    RiskFactorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RiskFactorFactors = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RiskFactorCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskFactors", x => x.RiskFactorId);
                });

            migrationBuilder.CreateTable(
                name: "Sectors",
                columns: table => new
                {
                    SectorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectorType = table.Column<int>(type: "int", nullable: false),
                    SectorDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectorCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sectors", x => x.SectorId);
                });

            migrationBuilder.CreateTable(
                name: "Solutions",
                columns: table => new
                {
                    SolutionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SolutionSector = table.Column<int>(type: "int", nullable: false),
                    SolutionTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SolutionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SolutionIcon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SolutionCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Solutions", x => x.SolutionId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserRole = table.Column<int>(type: "int", nullable: false),
                    UserUserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserPasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIsAcTive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "WhySafions",
                columns: table => new
                {
                    WhySafionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WhySafionTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    WhySafionDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhySafionIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhySafionCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhySafions", x => x.WhySafionId);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationInterestedServices",
                columns: table => new
                {
                    ApplicationInterestedServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationInterestedServiceApplicationId = table.Column<int>(type: "int", nullable: false),
                    ApplicationInterestedServiceServiceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApplicationInterestedServiceCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationInterestedServices", x => x.ApplicationInterestedServiceId);
                    table.ForeignKey(
                        name: "FK_ApplicationInterestedServices_Applications_ApplicationInterestedServiceApplicationId",
                        column: x => x.ApplicationInterestedServiceApplicationId,
                        principalTable: "Applications",
                        principalColumn: "ApplicationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SocialMedias",
                columns: table => new
                {
                    SocialMediaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SocialMediaContactInfoId = table.Column<int>(type: "int", nullable: false),
                    SocialMediaPlatform = table.Column<int>(type: "int", nullable: false),
                    SocialMediaUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SocialMediaCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialMedias", x => x.SocialMediaId);
                    table.ForeignKey(
                        name: "FK_SocialMedias_ContactInfos_SocialMediaContactInfoId",
                        column: x => x.SocialMediaContactInfoId,
                        principalTable: "ContactInfos",
                        principalColumn: "ContactInfoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackageOptions",
                columns: table => new
                {
                    PackageOptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageOptionPackageId = table.Column<int>(type: "int", nullable: false),
                    PackageOptionSectionId = table.Column<int>(type: "int", nullable: false),
                    PackageOptionDataString = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PackageOptionCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageOptions", x => x.PackageOptionId);
                    table.ForeignKey(
                        name: "FK_PackageOptions_Packages_PackageOptionPackageId",
                        column: x => x.PackageOptionPackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    RefreshTokenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefreshTokenToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshTokenUserId = table.Column<int>(type: "int", nullable: false),
                    RefreshTokenExpireTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefreshTokenIsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    RefreshTokenCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.RefreshTokenId);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationInterestedServices_ApplicationInterestedServiceApplicationId",
                table: "ApplicationInterestedServices",
                column: "ApplicationInterestedServiceApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageOptions_PackageOptionPackageId",
                table: "PackageOptions",
                column: "PackageOptionPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SocialMedias_SocialMediaContactInfoId",
                table: "SocialMedias",
                column: "SocialMediaContactInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutCards");

            migrationBuilder.DropTable(
                name: "Advantages");

            migrationBuilder.DropTable(
                name: "ApplicationInterestedServices");

            migrationBuilder.DropTable(
                name: "Approaches");

            migrationBuilder.DropTable(
                name: "CompanyValues");

            migrationBuilder.DropTable(
                name: "Conditions");

            migrationBuilder.DropTable(
                name: "Difficulties");

            migrationBuilder.DropTable(
                name: "EssenceCards");

            migrationBuilder.DropTable(
                name: "Essences");

            migrationBuilder.DropTable(
                name: "Landings");

            migrationBuilder.DropTable(
                name: "MissionVisions");

            migrationBuilder.DropTable(
                name: "PackageOptions");

            migrationBuilder.DropTable(
                name: "Problems");

            migrationBuilder.DropTable(
                name: "ProgramApplyments");

            migrationBuilder.DropTable(
                name: "ProgramPurposes");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Resources");

            migrationBuilder.DropTable(
                name: "Results");

            migrationBuilder.DropTable(
                name: "RiskFactors");

            migrationBuilder.DropTable(
                name: "Sectors");

            migrationBuilder.DropTable(
                name: "SocialMedias");

            migrationBuilder.DropTable(
                name: "Solutions");

            migrationBuilder.DropTable(
                name: "WhySafions");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "ContactInfos");
        }
    }
}
