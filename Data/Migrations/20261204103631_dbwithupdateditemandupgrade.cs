using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class dbwithupdateditemandupgrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArmourItems");

            migrationBuilder.DropTable(
                name: "WeaponItems");

            migrationBuilder.AddColumn<int>(
                name: "BaseDamage",
                table: "Players",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DamageReduction",
                table: "Players",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ItemType = table.Column<int>(type: "int", nullable: false),
                    BaseCost = table.Column<double>(type: "float", nullable: false),
                    CostGrowth = table.Column<double>(type: "float", nullable: false),
                    MaxLevel = table.Column<int>(type: "int", nullable: false),
                    PrimaryStat = table.Column<int>(type: "int", nullable: false),
                    StatGrowth = table.Column<double>(type: "float", nullable: false),
                    PrimaryStatType = table.Column<int>(type: "int", nullable: false),
                    SecondaryStat = table.Column<int>(type: "int", nullable: false),
                    SecondaryStatType = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Upgrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxLevel = table.Column<int>(type: "int", nullable: false),
                    StatusToUpdate = table.Column<int>(type: "int", nullable: false),
                    BaseCost = table.Column<double>(type: "float", nullable: false),
                    CostGrowth = table.Column<double>(type: "float", nullable: false),
                    UpgradeValue = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Upgrades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayersItems",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    CurrentLevel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayersItems", x => new { x.PlayerId, x.ItemId });
                    table.ForeignKey(
                        name: "FK_PlayersItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayersItems_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayersStatUpgrades",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    StatUpgradeId = table.Column<int>(type: "int", nullable: false),
                    CurrentLevel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayersStatUpgrades", x => new { x.PlayerId, x.StatUpgradeId });
                    table.ForeignKey(
                        name: "FK_PlayersStatUpgrades_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayersStatUpgrades_Upgrades_StatUpgradeId",
                        column: x => x.StatUpgradeId,
                        principalTable: "Upgrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayersItems_ItemId",
                table: "PlayersItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayersStatUpgrades_StatUpgradeId",
                table: "PlayersStatUpgrades",
                column: "StatUpgradeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayersItems");

            migrationBuilder.DropTable(
                name: "PlayersStatUpgrades");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Upgrades");

            migrationBuilder.DropColumn(
                name: "BaseDamage",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "DamageReduction",
                table: "Players");

            migrationBuilder.CreateTable(
                name: "ArmourItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    HealthPoints = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmourItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArmourItems_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WeaponItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    DamagePoints = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StrengthModifier = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeaponItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeaponItems_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArmourItems_PlayerId",
                table: "ArmourItems",
                column: "PlayerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WeaponItems_PlayerId",
                table: "WeaponItems",
                column: "PlayerId",
                unique: true);
        }
    }
}
