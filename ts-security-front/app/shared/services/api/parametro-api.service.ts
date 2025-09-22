import _axios from '@/app/shared/configs/axios';
import { ResponseApi } from '@/app/shared/interfaces/common.interface';
import { Parametro } from '../../interfaces/parametro.interface';

export const ParametroApiService = {
    getSelectByCodigoPadre: async (codigoPadre:string): Promise<ResponseApi<Parametro[]>> => {
        const response = await _axios.get<ResponseApi<Parametro[]>>(`/api/parametro/select-by-codigo-padre/${codigoPadre}`);
        return response.data;
    }
};