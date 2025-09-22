import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { useMutation, useQuery } from '@tanstack/react-query';

import { AplicacionPaginated, AplicacionPaginatedRequest, AplicacionSave } from '../interfaces/aplicacion.interface';
import { AplicacionApiService } from '../services/aplicacion-api.service';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useAplicaciones = (params: AplicacionPaginatedRequest, enabled: boolean) => {
    return useQuery<ResponseApi<PaginatedList<AplicacionPaginated>>>({
        queryKey: ['keyAplicaciones', params],
        queryFn: () => AplicacionApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useSaveOrUpdateAplicacion = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (empresaToSave: AplicacionSave) => {
            return empresaToSave.id > 0 ? AplicacionApiService.update(empresaToSave) : AplicacionApiService.save(empresaToSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar la aplicación';
            showError(msg);
        }
    });
};

export const useAplicacionById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['keyAplicacion', id],
        queryFn: () => AplicacionApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteAplicacion = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => AplicacionApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Aplicación eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la aplicación');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la aplicación';
            showError(msg);
        }
    });
};
