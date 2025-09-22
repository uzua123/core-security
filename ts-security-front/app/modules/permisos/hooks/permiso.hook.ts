import { useMutation, useQuery } from '@tanstack/react-query';
import { PermisoApiService } from '../services/permiso-api.service';
import { PermisoSave } from '../interfaces/permiso.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useSaveOrUpdatePermiso = () => {
    const { showSuccess, showError } = useToast();
    return useMutation({
        mutationFn: (accionToSave: PermisoSave) => {
            return accionToSave.id > 0 ? PermisoApiService.update(accionToSave) : PermisoApiService.save(accionToSave);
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

export const usePermisoRolesByAccion = (accionId: number, enabled = false) =>
    useQuery({
        queryKey: ['permisoRolesByAccion', accionId],
        queryFn: () => PermisoApiService.getRolesByAccion(accionId), // ← asegúrate que devuelva List<int>
        enabled
    });
