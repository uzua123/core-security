import { PaginatedResponse, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { useMutation, useQuery } from '@tanstack/react-query';
import { EmpresaApiService } from '../services/empresa-api.service';
import { EmpresaPaginated, EmpresaPaginatedRequest, EmpresaSave } from '../interfaces/empresa.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useEmpresas = (params: EmpresaPaginatedRequest, enabled: boolean) => {
    return useQuery<ResponseApi<PaginatedResponse<EmpresaPaginated>>>({
        queryKey: ['empresaPaginated', params],
        queryFn: () => EmpresaApiService.getPaginated(params),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

// Hook para guardar o actualizar empresa
export const useSaveOrUpdateEmpresa = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (empresaToSave: EmpresaSave) => {
            return empresaToSave.id > 0 ? EmpresaApiService.update(empresaToSave) : EmpresaApiService.save(empresaToSave);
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

export const useEmpresaById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['empresaById', id],
        queryFn: () => EmpresaApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteEmpresa = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (id: number) => EmpresaApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Empresa eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la empresa');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la empresa';
            showError(msg);
        }
    });
};
