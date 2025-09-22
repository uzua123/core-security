using Mapster;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Rol;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Mapping
{
    public static class RolMapping
    {
        public static void Configure()
        {
            TypeAdapterConfig<RolCreateRequestDto, Rol>.NewConfig();
            TypeAdapterConfig<RolUpdateRequestDto, Rol>.NewConfig();
            TypeAdapterConfig<Rol, RolByIdDto>.NewConfig();
            TypeAdapterConfig<Rol, SelectItemDto>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Nombre);
            TypeAdapterConfig<Rol, RolTreeNodeByEmpresaDto>.NewConfig();
        }
    }
}
