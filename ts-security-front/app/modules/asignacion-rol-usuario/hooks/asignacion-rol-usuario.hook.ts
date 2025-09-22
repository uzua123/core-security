import { useMutation, useQuery } from '@tanstack/react-query';
import { PaginatedResponse, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { AsignacionRolUsuarioApiService } from '../services/asignacion-rol-usuario-api.service';
import { AsignacionRolUsuarioById, AsignacionRolUsuarioPaginated, AsignacionRolUsuarioPaginatedRequest, AsignacionRolUsuarioSave } from '../interfaces/asignacion-rol-usuario.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useAsignacioRolUsuarios = (params: AsignacionRolUsuarioPaginatedRequest, enabled: boolean) => {
    return useQuery<ResponseApi<PaginatedResponse<AsignacionRolUsuarioPaginated>>>({
        queryKey: ['keyAsignacionRolUsuarios', params],
        queryFn: () => AsignacionRolUsuarioApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

// Hook para guardar o actualizar
export const useSaveOrUpdateAsignacionRolUsuario = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (rolUsuarioSave: AsignacionRolUsuarioSave) => {
            return rolUsuarioSave.id > 0 ? AsignacionRolUsuarioApiService.update(rolUsuarioSave) : AsignacionRolUsuarioApiService.save(rolUsuarioSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar la empresa';
            showError(msg);
        }
    });
};

export const useRolUsuarioById = (id: number, enabled = false) => {
    return useQuery<ResponseApi<AsignacionRolUsuarioById>>({
        queryKey: ['keyRolUsuarioById', id],
        queryFn: () => AsignacionRolUsuarioApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteAsignacionRolUsuario = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => AsignacionRolUsuarioApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Asignación rol a usuario eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la asignación rol a usuario');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la asignación rol a usuario';
            showError(msg);
        }
    });
};
