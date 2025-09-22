using Mapster;
using TsSecurity.Application.DTOs.Aplicacion;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Empresa;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Mapping
{
    public static class AplicacionMapping
    {
        public static void Configure()
        {
            TypeAdapterConfig<AplicacionCreateRequestDto, Aplicacion>.NewConfig();
            TypeAdapterConfig<AplicacionUpdateRequestDto, Aplicacion>.NewConfig();
            TypeAdapterConfig<Aplicacion, AplicacionByIdDto>.NewConfig();
            TypeAdapterConfig<Aplicacion, SelectItemDto>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Nombre);
        }
    }
}
