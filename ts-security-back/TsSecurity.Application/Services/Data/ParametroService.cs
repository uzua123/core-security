using MediatR;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Parametro;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Data;

namespace TsSecurity.Application.Services.Data
{
    public class ParametroService : IParametroService
    {
        private readonly IParametroRepository _parametroRepository;

        public ParametroService(IParametroRepository parametroRepository)
        {
            _parametroRepository = parametroRepository;
        }

        public async Task<Response<List<ParametroByCodigoPadreDto>>> GetSelectByCodigoPadreAsync(string codigoPadre, CancellationToken cancellationToken)
        {
            if (codigoPadre == string.Empty)
            {
                return Response<List<ParametroByCodigoPadreDto>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var result = await _parametroRepository.GetSelectByCodigoPadre(codigoPadre, cancellationToken);

            return Response<List<ParametroByCodigoPadreDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }





    }
}
