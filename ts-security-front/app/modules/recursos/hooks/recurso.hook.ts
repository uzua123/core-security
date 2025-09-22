import { useMutation, useQuery } from '@tanstack/react-query';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { RecursoApiService } from '../services/recurso-api.service';
import { RecursoPaginated, RecursoPaginatedRequest, RecursoSave } from '../interfaces/recurso.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useRecursos = (
    params: RecursoPaginatedRequest,
    enabled: boolean
) => {
    return useQuery<ResponseApi<PaginatedList<RecursoPaginated>>>({
        queryKey: ['recursoPaginated', params],
        queryFn: () => RecursoApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

// Hook para guardar o actualizar
export const useSaveOrUpdateRecurso = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (recursoToSave: RecursoSave) => {
            return recursoToSave.id > 0 ? RecursoApiService.update(recursoToSave) : RecursoApiService.save(recursoToSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar el recurso';
            showError(msg);
        }
    });
};

export const useRecursoById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['recursoById', id],
        queryFn: () => RecursoApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteRecurso = () => {
    // const queryClient = new QueryClient();
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => RecursoApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Recurso eliminado correctamente');
                //  queryClient.invalidateQueries({ queryKey: ['keyRecursos'] });
            } else {
                showError(response.message || 'No se pudo eliminar el recurso');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar el recurso';
            showError(msg);
        }
    });
};

export const useRecursoSelectByAplicacion = (idAplicacion: number, enabled = false) => {
    return useQuery({
        queryKey: ['recursoSelectByAplicacion', idAplicacion],
        queryFn: () => RecursoApiService.getSelectByAplicacion(idAplicacion),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useRecursoTreeNodeByAplicacion = (idAplicacion: number, enabled = false) => {
    return useQuery({
        queryKey: ['recursoTreeNodeByAplicacion', idAplicacion],
        queryFn: () => RecursoApiService.getRecursoTreeNodeByAplicacion(idAplicacion),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useRecursoAccionesTreeNodeByAplicacion = (idAplicacion: number, enabled = false) => {
    return useQuery({
        queryKey: ['recursoAccionesTreeNodeByAplicacion', idAplicacion],
        queryFn: () => RecursoApiService.getRecursoAccionesTreeNodeByAplicacion(idAplicacion),
        staleTime: 0,
        retry: 1,
        enabled
    });
};
