import { useMutation, useQuery } from '@tanstack/react-query';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { RolApiService } from '../services/rol-api.service';
import { RolPaginated, RolSave } from '../interfaces/rol.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useRoles = (
    params: {
        pageNumber: number;
        pageSize: number;
        sortField: string;
        sortOrder: number;
        textSearch: string;
    },
    enabled: boolean
) => {
    return useQuery<ResponseApi<PaginatedList<RolPaginated>>>({
        queryKey: ['keyRoles', params.pageNumber, params.pageSize, params.sortField, params.sortOrder, params.textSearch],
        queryFn: () => RolApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

// Hook para guardar o actualizar
export const useSaveOrUpdateRol = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (empresaToSave: RolSave) => {
            return empresaToSave.id > 0 ? RolApiService.update(empresaToSave) : RolApiService.save(empresaToSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar la rol';
            showError(msg);
        }
    });
};

export const useRolById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['keyRol', id],
        queryFn: () => RolApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteRol = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => RolApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Rol eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la rol');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la rol';
            showError(msg);
        }
    });
};

export const useRolTreeNodeByEmpresa = (idEmpresa: number, enabled = false) => {
    return useQuery({
        queryKey: ['rolTreeNodeByEmpresa', idEmpresa],
        queryFn: () => RolApiService.getTreeNodeByEmpresa(idEmpresa),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useAplicacionesAsignadasByRol = (idRol: number, enabled = false) => {
    return useQuery({
        queryKey: ['keyAplicacionesAsignadasByRol'],
        queryFn: () => RolApiService.getAplicacionesAsignadasByRol(idRol),
        staleTime: 0,
        retry: 1,
        enabled
    });
};
