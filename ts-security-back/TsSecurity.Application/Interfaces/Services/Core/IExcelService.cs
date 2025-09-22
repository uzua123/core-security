using Microsoft.AspNetCore.Http;
using TsSecurity.Application.DTOs.Exportar;
using TsSecurity.Application.DTOs.Importacion;

namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IExcelService
    {
        Task<bool> GuardarArchivoAsync(string rutaArchivo, string nombreArchivo, IFormFile archivo);
        Task<List<Dictionary<string, string>>> LeerHojaAsync(IFormFile archivo, string nombreHoja);
        string ReportGeneric<T>(string[] headers, List<T> items);
       

        Task<List<PermisoExcelDto>> LeerHojaRolesAsync(IFormFile archivo, string nombreHoja);
        string ReportGenericRoles<T>(string[] headers, List<T> items);

        string generarExcelSistema2(
            List<ExportarExcelRecursoDto> listRecurso, 
            string[] cabeceraRecurso, 
            List<ExportarExcelTipoRecursoDto> listTipoRecurso,
            List<ExportarExcelAccionDto> listAccion,
            string[] columnasEsperadasAccion,
            List<ExportarExcelTipoAccionDto> listTipoAccion,

            List<ExportarExcelUsuarioDto> listUsuario,
            string[] columnasEsperadasUsuario,
            List<ExportarExcelRolDto> listRol,

            List<ExportarExcelPermisoMatrizDto> listPermiso,
            string[] columnasEsperadasPermiso
            );


        string generarExcelSistema(string Empresa,
            string Accion,
            List<ExportarExcelRecursoDto> listRecurso,
            string[] cabeceraRecurso,
            List<ExportarExcelTipoRecursoDto> listTipoRecurso,
            List<ExportarExcelAccionDto> listAccion,
            string[] columnasEsperadasAccion,
            List<ExportarExcelTipoAccionDto> listTipoAccion,

            List<ExportarExcelUsuarioDto> listUsuario,
            string[] columnasEsperadasUsuario,
            List<ExportarExcelRolDto> listRol,

            List<ExportarExcelPermisoMatrizDto> listPermiso,
            string[] columnasEsperadasPermiso
            );

        
    }
}
