import { useQuery } from '@tanstack/react-query';
import { ParametroApiService } from '../services/api/parametro-api.service';

export const useParametrosByPadre= (codigoPadre:string,enabled = false) => {
    return useQuery({
        queryKey: ['keyParametrosByPadre', codigoPadre],
        queryFn: () => ParametroApiService.getSelectByCodigoPadre(codigoPadre),
        staleTime: 0,
        retry: 1,
        enabled
    });
};