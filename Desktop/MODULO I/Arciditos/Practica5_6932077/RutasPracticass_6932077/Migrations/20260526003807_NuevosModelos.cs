using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RutasPracticass_6932077.Migrations
{
    /// <inheritdoc />
    public partial class NuevosModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Oficina");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Oficina",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Oficina",
                newName: "ubicacion");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Cliente",
                newName: "nombre");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Cliente",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Direccion",
                table: "Cliente",
                newName: "telefono");

            migrationBuilder.AddColumn<bool>(
                name: "atencionClientes",
                table: "Oficina",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "cantidadMaximaEmpleados",
                table: "Oficina",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "cantidadCompras",
                table: "Cliente",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "Cliente",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "EmpleadoContable",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegistrosCreados = table.Column<int>(type: "int", nullable: false),
                    FacturasCreadas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpleadoContable", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "EmpleadoDeveloper",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BugsReparados = table.Column<int>(type: "int", nullable: false),
                    AplicacionesCreadas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpleadoDeveloper", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmpleadoContable");

            migrationBuilder.DropTable(
                name: "EmpleadoDeveloper");

            migrationBuilder.DropColumn(
                name: "atencionClientes",
                table: "Oficina");

            migrationBuilder.DropColumn(
                name: "cantidadMaximaEmpleados",
                table: "Oficina");

            migrationBuilder.DropColumn(
                name: "cantidadCompras",
                table: "Cliente");

            migrationBuilder.DropColumn(
                name: "email",
                table: "Cliente");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Oficina",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ubicacion",
                table: "Oficina",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "Cliente",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Cliente",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "telefono",
                table: "Cliente",
                newName: "Direccion");

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Oficina",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
