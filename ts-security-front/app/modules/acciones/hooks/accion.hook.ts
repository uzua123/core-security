import { PaginatedList, ResponseApi } from "@/app/shared/interfaces/common.interface";
import { AccionPaginated, AccionSave } from "../interfaces/accion.interface";
import { useMutation, useQuery } from "@tanstack/react-query";
import { AccionApiService } from "../services/accion-api.service";
import { RecursoApiService } from "../../recursos/services/recurso-api.service";
import { useToast } from "@/app/shared/hooks/core/toast.hook";

export const useAccionPaginated = (
    params: {
        pageNumber: number;
        pageSize: number;
        sortField: string;
        sortOrder: number;
        textSearch: string;
    },
    enabled: boolean
) => {
    return useQuery<ResponseApi<PaginatedList<AccionPaginated>>>({
        queryKey: ['keyAccionPaginated', params.pageNumber, params.pageSize, params.sortField, params.sortOrder, params.textSearch],
        queryFn: () => AccionApiService.getPaginated(params),
        staleTime: 0, 
        retry: 1,
        enabled 
    });
};

export const useSaveOrUpdateAccion = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (accionToSave: AccionSave) => {
            return accionToSave.id > 0 ? AccionApiService.update(accionToSave) : AccionApiService.save(accionToSave);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Guardado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo guardar la acción';
            showError(msg);
        }
    });
};

export const useAccionById = (id: number, enabled = false) => {
    return useQuery({
        queryKey: ['accion', id],
        queryFn: () => AccionApiService.getById(id),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDeleteAccion = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (id: number) => AccionApiService.delete(id),
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Acción eliminada correctamente');
            } else {
                showError(response.message || 'No se pudo eliminar la acción');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'Error al eliminar la acción';
            showError(msg);
        }
    });
};

export const useRecursoAccionesTreeNodeByAplicacion = (idAplicacion: number, enabled = false) => {
    return useQuery({
        queryKey: ['recursoAccionTreeNodeByAplicacion', idAplicacion],
        queryFn: () => RecursoApiService.getRecursoAccionesTreeNodeByAplicacion(idAplicacion),
        staleTime: 0, 
        retry: 1,
        enabled
    });
};