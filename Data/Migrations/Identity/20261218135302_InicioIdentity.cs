using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeVideo.Data.Migrations.Identity
{
    /// <inheritdoc />
    public partial class InicioIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "content",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    source_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    content_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    date_added = table.Column<DateOnly>(type: "date", nullable: true),
                    release_year = table.Column<short>(type: "smallint", nullable: true),
                    rating = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    duration_value = table.Column<int>(type: "integer", nullable: true),
                    duration_unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    duration_text = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("content_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "country",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "genre",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("genre_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "person",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("person_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "content_country",
                columns: table => new
                {
                    content_id = table.Column<int>(type: "integer", nullable: false),
                    country_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("content_country_pkey", x => new { x.content_id, x.country_id });
                    table.ForeignKey(
                        name: "fk_cc_content",
                        column: x => x.content_id,
                        principalTable: "content",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cc_country",
                        column: x => x.country_id,
                        principalTable: "country",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "content_genre",
                columns: table => new
                {
                    content_id = table.Column<int>(type: "integer", nullable: false),
                    genre_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("content_genre_pkey", x => new { x.content_id, x.genre_id });
                    table.ForeignKey(
                        name: "fk_cg_content",
                        column: x => x.content_id,
                        principalTable: "content",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cg_genre",
                        column: x => x.genre_id,
                        principalTable: "genre",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "content_person",
                columns: table => new
                {
                    content_id = table.Column<int>(type: "integer", nullable: false),
                    person_id = table.Column<int>(type: "integer", nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    credit_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("content_person_pkey", x => new { x.content_id, x.person_id, x.role });
                    table.ForeignKey(
                        name: "fk_cp_content",
                        column: x => x.content_id,
                        principalTable: "content",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cp_person",
                        column: x => x.person_id,
                        principalTable: "person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "content_source_id_key",
                table: "content",
                column: "source_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_content_title",
                table: "content",
                column: "title");

            migrationBuilder.CreateIndex(
                name: "idx_content_type",
                table: "content",
                column: "content_type");

            migrationBuilder.CreateIndex(
                name: "idx_content_year",
                table: "content",
                column: "release_year");

            migrationBuilder.CreateIndex(
                name: "idx_cc_country",
                table: "content_country",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "idx_cg_genre",
                table: "content_genre",
                column: "genre_id");

            migrationBuilder.CreateIndex(
                name: "idx_cp_person",
                table: "content_person",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "country_name_key",
                table: "country",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "genre_name_key",
                table: "genre",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "content_country");

            migrationBuilder.DropTable(
                name: "content_genre");

            migrationBuilder.DropTable(
                name: "content_person");

            migrationBuilder.DropTable(
                name: "country");

            migrationBuilder.DropTable(
                name: "genre");

            migrationBuilder.DropTable(
                name: "content");

            migrationBuilder.DropTable(
                name: "person");
        }
    }
}
