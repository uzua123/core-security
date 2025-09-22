import { useMutation, useQuery } from '@tanstack/react-query';
import { LoginRequest, RestablecerContraseniaRequest, SolicitarRecuperacionRequest } from '../interfaces/auth.interface';
import { AuthApiService } from '../services/auth-api.service';
import { useRouter } from 'next/navigation';
import { useUser } from '@/layout/context/usercontext';
import { environment } from '@/app/shared/configs/config';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

export const useLogin = () => {
    const { setUsuario } = useUser();
    const router = useRouter();

    const { showError } = useToast();

    return useMutation({
        mutationFn: (usuario: LoginRequest) => {
            return AuthApiService.login(usuario);
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                // Guardar token en localStorage
                setUsuario(response.data);
                localStorage.setItem(environment.LOCAL_STORAGE.USER, JSON.stringify(response.data));
                // Llamar a API para obtener menú por rol
                try {
                    const menuResponse = await AuthApiService.getMenuById(response.data.rolId);
                    if (menuResponse.isSuccess) {
                        localStorage.setItem(environment.LOCAL_STORAGE.MENU, JSON.stringify(menuResponse.data));
                    }
                } catch (e) {
                    showError('Error al obtener el menú del usuario.');
                }

                // Redireccionar
                // window.location.href = '/';

                // router.push('/');
            } else {
                showError(response.message);
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'No se pudo iniciar sesión.';
            showError(msg);
        }
    });
};

export const useSecurityMenuByIdRol = (idRol: number, enabled = false) => {
    return useQuery({
        queryKey: ['keySecurityMenuByRol', idRol],
        queryFn: () => AuthApiService.getMenuById(idRol),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useSolicitarRecuperacion = (toastRef: React.RefObject<any>) => {
    return useMutation({
        mutationFn: (solicitud: SolicitarRecuperacionRequest) => {
            return AuthApiService.getSolicitarRecuperacion(solicitud);
        },
        onMutate: (solicitud) => {
            sessionStorage.setItem(environment.SESSION_STORAGE.EMAIL, solicitud.correo);
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                toastRef.current?.show({ severity: 'success', summary: 'Éxito', detail: response.message || 'Solicitud de recuperación enviada.', life: 3000 });
            } else {
                toastRef.current?.show({ severity: 'error', summary: 'Error', detail: response.message, life: 3000 });
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message || 'No se pudo enviar el código.';
            toastRef.current?.show({ severity: 'error', summary: 'Error', detail: msg, life: 3000 });
        }
    });
};

export const useRestablecerContrasenia = (toastRef: React.RefObject<any>) => {
    const router = useRouter();
    return useMutation({
        mutationFn: (solicitud: RestablecerContraseniaRequest) => {
            return AuthApiService.getRestablecerContrasenia(solicitud);
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                sessionStorage.removeItem(environment.SESSION_STORAGE.EMAIL);
                toastRef.current?.show({ severity: 'success', summary: 'Éxito', detail: response.message || 'Contraseña restablecida exitosamente.', life: 3000 });
                setTimeout(() => {
                    router.push('/auth/login');
                }, 1500);
            } else {
                toastRef.current?.show({ severity: 'error', summary: 'Error', detail: response.message, life: 3000 });
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'No se pudo restablecer la contraseña.';
            toastRef.current?.show({ severity: 'error', summary: 'Error', detail: msg, life: 3000 });
        }
    });
};

export const useSecurityAccionesByRecurso = (codigoRecurso: string, enabled = false) => {
    return useQuery({
        queryKey: ['keySecurityAccionesByRecurso', codigoRecurso],
        queryFn: () => AuthApiService.getAccionesByRecurso(codigoRecurso),
        select: (response) => response.data,
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useLogout = () => {
    const router = useRouter();

    const { showError } = useToast();

    return useMutation({
        mutationFn: () => {
            return AuthApiService.logout();
        },
        onSuccess: async (response) => {
            if (response.isSuccess) {
                const rememberedUser = localStorage.getItem('tssecurity_rememberme');
                if (!rememberedUser) {
                    localStorage.removeItem(environment.LOCAL_STORAGE.USER);
                }
                localStorage.removeItem(environment.LOCAL_STORAGE.MENU);
                localStorage.removeItem(environment.LOCAL_STORAGE.EMPRESA);

                // Redireccionar a login
                router.push('/auth/login');
            } else {
                showError(response.message);
            }
        },
        onError: (error: any) => {
            const msg = error?.response?.data?.message ?? 'No se pudo cerrar sesión.';
            showError(msg);
        }
    });
};
