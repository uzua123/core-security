using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TsSecurity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitMigra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parametro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoParametro = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    NombreParametro = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    DescripcionParametro = table.Column<string>(type: "nvarchar(150)", nullable: false),
                    ValorParametro = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    ValorEnteroParametro = table.Column<int>(type: "int", nullable: true),
                    OrdenParametro = table.Column<int>(type: "int", nullable: false),
                    PorDefectoParametro = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CodigoPadreParametro = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parametro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Aplicacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aplicacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aplicacion_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rol_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    TipoDocumento = table.Column<int>(type: "int", nullable: false),
                    Login = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    ContraseniaHash = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    UsarMFA = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    MfaHabilitado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TipoMFA = table.Column<byte>(type: "tinyint", nullable: false),
                    ClaveSecretaMFA = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    UltimaValidacionLogin = table.Column<DateTime>(type: "datetime", nullable: true),
                    IntentosFallidosLogin = table.Column<int>(type: "int", nullable: false),
                    UltimaValidacionMFA = table.Column<DateTime>(type: "datetime", nullable: true),
                    IntentosFallidosMFA = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recurso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AplicacionId = table.Column<int>(type: "int", nullable: false),
                    RecursoPadreId = table.Column<int>(type: "int", nullable: true),
                    Codigo = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    TipoRecurso = table.Column<int>(type: "int", nullable: false),
                    EnlaceEnrutador = table.Column<string>(type: "nvarchar(150)", nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recurso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recurso_Aplicacion_AplicacionId",
                        column: x => x.AplicacionId,
                        principalTable: "Aplicacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recurso_Recurso_RecursoPadreId",
                        column: x => x.RecursoPadreId,
                        principalTable: "Recurso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialAcceso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaAcceso = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    LoginUsuario = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    TipoAcceso = table.Column<int>(type: "int", nullable: false),
                    Exitoso = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: true),
                    AplicacionId = table.Column<int>(type: "int", nullable: true),
                    EmpresaId = table.Column<int>(type: "int", nullable: true),
                    DireccionIp = table.Column<string>(type: "nvarchar(45)", nullable: false),
                    Detalle = table.Column<string>(type: "nvarchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialAcceso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialAcceso_Aplicacion_AplicacionId",
                        column: x => x.AplicacionId,
                        principalTable: "Aplicacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialAcceso_Empresa_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialAcceso_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlataformaToken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VidaToken = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlataformaToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlataformaToken_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecuperacionContrasenia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    FechaExpiracion = table.Column<DateTime>(type: "datetime", nullable: false),
                    EsUsado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaUso = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecuperacionContrasenia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecuperacionContrasenia_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RestriccionAcceso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    TipoMotivoId = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestriccionAcceso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestriccionAcceso_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioRol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime", nullable: false),
                    FechaExpiracion = table.Column<DateTime>(type: "datetime", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioRol", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuarioRol_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Accion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecursoId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(6)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    TipoAccion = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<byte>(type: "tinyint", nullable: false),
                    EsEliminado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accion_Recurso_RecursoId",
                        column: x => x.RecursoId,
                        principalTable: "Recurso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Permiso",
                columns: table => new
                {
                    AccionId = table.Column<int>(type: "int", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "getdate()"),
                    UsuarioCreacion = table.Column<string>(type: "nvarchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permiso", x => new { x.AccionId, x.RolId });
                    table.ForeignKey(
                        name: "FK_Permiso_Accion_AccionId",
                        column: x => x.AccionId,
                        principalTable: "Accion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Permiso_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accion_RecursoId",
                table: "Accion",
                column: "RecursoId");

            migrationBuilder.CreateIndex(
                name: "IX_Aplicacion_EmpresaId",
                table: "Aplicacion",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAcceso_AplicacionId",
                table: "HistorialAcceso",
                column: "AplicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAcceso_EmpresaId",
                table: "HistorialAcceso",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialAcceso_UsuarioId",
                table: "HistorialAcceso",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Permiso_RolId",
                table: "Permiso",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_PlataformaToken_UsuarioId",
                table: "PlataformaToken",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_RecuperacionContrasenia_UsuarioId",
                table: "RecuperacionContrasenia",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Recurso_AplicacionId",
                table: "Recurso",
                column: "AplicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Recurso_RecursoPadreId",
                table: "Recurso",
                column: "RecursoPadreId");

            migrationBuilder.CreateIndex(
                name: "IX_RestriccionAcceso_UsuarioId",
                table: "RestriccionAcceso",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Rol_EmpresaId",
                table: "Rol",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_EmpresaId_Login",
                table: "Usuario",
                columns: new[] { "EmpresaId", "Login" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_RolId",
                table: "UsuarioRol",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRol_UsuarioId",
                table: "UsuarioRol",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorialAcceso");

            migrationBuilder.DropTable(
                name: "Parametro");

            migrationBuilder.DropTable(
                name: "Permiso");

            migrationBuilder.DropTable(
                name: "PlataformaToken");

            migrationBuilder.DropTable(
                name: "RecuperacionContrasenia");

            migrationBuilder.DropTable(
                name: "RestriccionAcceso");

            migrationBuilder.DropTable(
                name: "UsuarioRol");

            migrationBuilder.DropTable(
                name: "Accion");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Recurso");

            migrationBuilder.DropTable(
                name: "Aplicacion");

            migrationBuilder.DropTable(
                name: "Empresa");
        }
    }
}
