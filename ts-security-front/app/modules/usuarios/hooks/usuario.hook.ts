import { useMutation, useQuery } from '@tanstack/react-query';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { UsuarioCorreoBienvenidaRequest, UsuarioPaginated, UsuarioSave } from '../interface/usuario.interface';
import { UsuarioApiService } from '../services/usuario-api.service';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useUsuarios = (
    params: {
        pageNumber: number;
        pageSize: number;
        sortField: string;
        sortOrder: number;
        textSearch: string;
    },
    enabled: boolean
) => {
    return useQuery<ResponseApi<PaginatedList<UsuarioPaginated>>>({
        queryKey: ['keyUsuarios', params.pageNumber, params.pageSize, params.sortField, params.sortOrder, params.textSearch],
        queryFn: () => UsuarioApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useSaveOrUpdateUsuario = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (empresaToSave: UsuarioSave) => {
            return empresaToSave.id > 0 ? UsuarioApiService.update(empresaToSave) : UsuarioApiService.save(empresaToSave);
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

export const useUsuarioById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['keyUsuario', id],
        queryFn: () => UsuarioApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteUsuario = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (id: number) => UsuarioApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Aplicación eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la aplicación');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la apliación';
            showError(msg);
        }
    });
};

export const useUsuarioEnviarCorreoBienvenida = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (correoBienvenida: UsuarioCorreoBienvenidaRequest) => {
            return UsuarioApiService.enviarCorreoBienvenida(correoBienvenida);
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
