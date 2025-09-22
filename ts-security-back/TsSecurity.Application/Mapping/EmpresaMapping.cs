using Mapster;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Empresa;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Mapping
{
    public static class EmpresaMapping
    {
        public static void Configure()
        {
            TypeAdapterConfig<EmpresaCreateRequestDto, Empresa>.NewConfig();
            TypeAdapterConfig<EmpresaUpdateRequestDto, Empresa>.NewConfig();
            TypeAdapterConfig<Empresa, EmpresaByIdDto>.NewConfig();
            TypeAdapterConfig<Empresa, SelectItemDto>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.RazonSocial);
        }
    }
}
