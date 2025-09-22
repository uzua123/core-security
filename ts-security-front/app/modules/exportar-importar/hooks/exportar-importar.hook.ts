import { useMutation } from "@tanstack/react-query";
import { ExportarImportarApiService } from "../services/exportar-importar-api.service";
import { useToast } from "@/app/shared/hooks/core/toast.hook";


export const useRecursoImportExcel = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (formData: FormData) => {
            return ExportarImportarApiService.importExcel(formData);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Importado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo importar el recurso';
            showError(msg);
        }
    });
};

export const useRecursoExportExcel = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (formData: FormData) => {
            return ExportarImportarApiService.exportExcel(formData);
        },
        onSuccess: (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Exportado correctamente');
            } else {
                showError(response.message || 'Ocurrió un error, intente mas tarde');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo importar el recurso';
            showError(msg);
        }
    });
};