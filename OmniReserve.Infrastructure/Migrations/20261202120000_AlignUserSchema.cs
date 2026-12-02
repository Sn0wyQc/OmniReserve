using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OmniReserve.Infrastructure.Migrations;

public partial class AlignUserSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "Users",
            type: "character varying(150)",
            maxLength: 150,
            nullable: true);

        migrationBuilder.Sql("UPDATE \"Users\" SET \"Name\" = trim(concat(\"FirstName\", ' ', \"LastName\"))");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Users",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(150)",
            oldMaxLength: 150,
            oldNullable: true);

        migrationBuilder.DropColumn(name: "FirstName", table: "Users");
        migrationBuilder.DropColumn(name: "LastName", table: "Users");

        migrationBuilder.RenameColumn(
            name: "PaswordHash",
            table: "Users",
            newName: "PasswordHash");

        migrationBuilder.AlterColumn<string>(
            name: "Email",
            table: "Users",
            type: "character varying(255)",
            maxLength: 255,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)",
            oldMaxLength: 100);

        migrationBuilder.Sql("ALTER TABLE \"Users\" ALTER COLUMN \"Role\" TYPE character varying(30) USING (CASE WHEN \"Role\" = 1 THEN 'Admin' ELSE 'Client' END)");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Users_Email", table: "Users");

        migrationBuilder.Sql("ALTER TABLE \"Users\" ALTER COLUMN \"Role\" TYPE integer USING (CASE WHEN \"Role\" = 'Admin' THEN 1 ELSE 0 END)");

        migrationBuilder.RenameColumn(
            name: "PasswordHash",
            table: "Users",
            newName: "PaswordHash");

        migrationBuilder.AddColumn<string>(
            name: "FirstName",
            table: "Users",
            type: "character varying(75)",
            maxLength: 75,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "LastName",
            table: "Users",
            type: "character varying(75)",
            maxLength: 75,
            nullable: true);

        migrationBuilder.Sql("UPDATE \"Users\" SET \"FirstName\" = left(\"Name\", 75), \"LastName\" = substring(\"Name\" from 76 for 75)");

        migrationBuilder.DropColumn(name: "Name", table: "Users");

        migrationBuilder.AlterColumn<string>(
            name: "Email",
            table: "Users",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(255)",
            oldMaxLength: 255);
    }
}
