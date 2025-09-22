import { useMutation, useQuery } from "@tanstack/react-query";
import { MfaApiService } from "../services/mfa-api.service";
import { useToast } from "@/app/shared/hooks/core/toast.hook";
import { MfaValidarRequest } from "../interfaces/mfa.interface";

export const useMfaConfigurar = (enabled = false) => {
    return useQuery({
        queryKey: ['mfaConfigurar'],
        queryFn: () => MfaApiService.getConfigurar(),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useHabilitarMfa = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (data: MfaValidarRequest) => {
            return MfaApiService.Habilitar(data);
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Ha sido habilitado correctamente.');
            } else {
                showError(response.message);
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'No se pudo habilitar.';
            showError(msg);
        }
    });
};

export const useDeshabilitarMfa = () => {
    const { showSuccess, showError } = useToast();

    return useMutation({
        mutationFn: (data: MfaValidarRequest) => {
            return MfaApiService.Habilitar(data);
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                showSuccess(response.message || 'Ha sido deshabilitado correctamente.');
            } else {
                showError(response.message);
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'No se pudo deshabilitar.';
            showError(msg);
        }
    });
};

export const useValidarMfa = () => {
    const { showError } = useToast();

    return useMutation({
        mutationFn: (data: MfaValidarRequest) => {
            return MfaApiService.Validar(data);
        },
        onSuccess: (response) => {
            if (!response.isSuccess) {
                showError(response.message || 'La clave dinámica es inválida.');
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'La clave dinámica no es válida.';
            showError(msg);
        }
    });
};