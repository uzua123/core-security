import { useMutation, useQuery } from '@tanstack/react-query';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { UsuarioRestriccionAccesoApiService } from '../services/restriccion-acceso-api.service';
import { RestriccionAccesoPaginated, RestriccionAccesoSave } from '../interface/restriccion-acceso.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useUsuarioRestriccionAccesos = (
    params: {
        pageNumber: number;
        pageSize: number;
        sortField: string;
        sortOrder: number;
        textSearch: string;
        usuarioId: number;
    },
    enabled: boolean
) => {
    return useQuery<ResponseApi<PaginatedList<RestriccionAccesoPaginated>>>({
        queryKey: ['keyUsuarioRestriccionAccesos', params.pageNumber, params.pageSize, params.sortField, params.sortOrder, params.textSearch, params.usuarioId],
        queryFn: () => UsuarioRestriccionAccesoApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

// Hook para guardar o actualizar
export const useSaveOrUpdateUsuarioRestriccionAcceso = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (restriccionAccesoToSave: RestriccionAccesoSave) => {
            return restriccionAccesoToSave.id > 0 ? UsuarioRestriccionAccesoApiService.update(restriccionAccesoToSave) : UsuarioRestriccionAccesoApiService.save(restriccionAccesoToSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar el usuario restricciòn de acceso';
            showError(msg);
        }
    });
};

export const useUsuarioRestriccionAccesoById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['keyUsuario', id],
        queryFn: () => UsuarioRestriccionAccesoApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteUsuarioRestriccionAcceso = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => UsuarioRestriccionAccesoApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Usuario restricciòn de acceso eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar el usuario restricciòn de acceso');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar el usuario restricciòn de acceso';
            showError(msg);
        }
    });
};
