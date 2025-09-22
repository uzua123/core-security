/* eslint-disable @next/next/no-img-element */
'use client';
import { useRouter } from 'next/navigation';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { Checkbox } from 'primereact/checkbox';
import { Button } from 'primereact/button';
import { Password } from 'primereact/password';
import { LayoutContext } from '../../../layout/context/layoutcontext';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';

import { useForm, Controller } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useLogin } from '../hooks/auth.hook';
import { environment } from '@/app/shared/configs/config';
import { LoginRequest } from '../interfaces/auth.interface';
import MfaQrForm from '../components/mfaqr-form';
import { useValidarMfa } from '../hooks/mfa.hook';
import { MfaValidarRequest } from '../interfaces/mfa.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

// Esquema de validación
const validationSchema = yup.object({
    username: yup.string().trim('No puede tener solo espacios').required('Usuario es requerido'),
    password: yup.string().trim('No puede tener solo espacios').required('Contraseña es requerida'),
    dynamicKey: yup.string().matches(/^\d*$/, 'Solo se permiten números').max(6, 'Máximo 6 dígitos').default('').optional()
});

type FormData = yup.InferType<typeof validationSchema>;

const LoginPage = () => {
    const { layoutConfig } = useContext(LayoutContext);
    const [checked, setChecked] = useState(false);

    const router = useRouter();
    const { showSuccess, showError } = useToast();

    const { mutate: muatationLogin, isPending } = useLogin();
    const { mutate: muatationValidarMfa, isPending: isPendingValidarMfa } = useValidarMfa();

    const [mfaHabilitar, setMfaHabilitar] = useState(false);

    const {
        control,
        handleSubmit,
        formState: { errors },
        setValue
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            username: '',
            password: ''
        }
    });

    useEffect(() => {
        const rememberedUser = localStorage.getItem('tssecurity_rememberme');
        if (rememberedUser) {
            const userData = JSON.parse(localStorage.getItem(environment.LOCAL_STORAGE.USER) ?? '{}');
            if (userData) {
                setValue('username', userData.nombreUsuario ?? '');
            }
            setChecked(true);
        }
    }, [setValue]);

    const onSubmit = (formData: FormData) => {
        saveRememberMeUser();
        const dataLogin: LoginRequest = {
            usuario: formData.username.trim(),
            contrasenia: formData.password.trim()
        };

        setMfaHabilitar(false);
        muatationLogin(dataLogin, {
            onSuccess: (respLogin) => {
                if (!respLogin.isSuccess) return;

                const { usarMFA, mfaHabilitado } = respLogin.data;

                // No usa MFA login directo
                if (!usarMFA) {
                    showSuccess(respLogin.message);
                    setTimeout(() => (window.location.href = '/'), 500);
                    return;
                }

                // Usa MFA pero no está habilitado pedir habilitación
                if (!mfaHabilitado) {
                    setMfaHabilitar(true);
                    return;
                }

                // MFA habilitado validar clave dinámica
                const dynamicKey = formData.dynamicKey?.trim();

                if (!dynamicKey) {
                    showError('La clave dinámica es requerida.');
                    return;
                }

                const dataValidar: MfaValidarRequest = { codigo: dynamicKey };
                muatationValidarMfa(dataValidar, {
                    onSuccess: (respValidar) => {
                        if (respValidar.isSuccess && respValidar.data) {
                            showSuccess(respLogin.message);
                            setTimeout(() => (window.location.href = '/'), 500);
                        } else {
                            setValue('dynamicKey', '');
                        }
                    },
                    onError: (error) => {}
                });
            }
        });
    };

    const handleRememberMe = (e: any) => {
        const isChecked = e.checked ?? false;
        setChecked(isChecked);
    };

    const saveRememberMeUser = () => {
        if (checked) {
            localStorage.setItem('tssecurity_rememberme', 'true');
        } else {
            localStorage.removeItem('tssecurity_rememberme');
            localStorage.removeItem(environment.LOCAL_STORAGE.USER);
        }
    };

    const handleRecoverPassword = () => {
        router.push('/auth/forgot-password');
    };

    const containerClassName = classNames('surface-ground flex align-items-center justify-content-center min-h-screen min-w-screen overflow-hidden', { 'p-input-filled': layoutConfig.inputStyle === 'filled' });

    const handleSave = (isSuccess: boolean) => {
        if (isSuccess) {
            setMfaHabilitar(false);
        }
    };

    return (
        <div className={containerClassName}>
            <div className="flex flex-column align-items-center justify-content-center">
                <img src={`/layout/images/logo-ts.jpg`} alt="Sakai logo" className="mb-3 w-14rem flex-shrink-0" />
                <div
                    style={{
                        borderRadius: '56px',
                        padding: '0.3rem',
                        background: 'linear-gradient(180deg, var(--primary-color) 10%, rgba(33, 150, 243, 0) 30%)'
                    }}
                >
                    {!mfaHabilitar && (
                        <form onSubmit={handleSubmit(onSubmit)}>
                            <div className="w-full surface-card py-8 px-5 sm:px-8" style={{ borderRadius: '53px' }}>
                                <div className="text-center mb-5">
                                    <div className="text-900 text-3xl font-medium mb-3">¡Bienvenido a TS - SECURITY!</div>
                                    <span className="text-600 font-medium">Inicia sesión</span>
                                </div>
                                <div>
                                    <label htmlFor="username" className="block text-900 text-xl font-medium mb-2">
                                        Usuario
                                    </label>
                                    <Controller
                                        name="username"
                                        control={control}
                                        render={({ field }) => <InputText id="username" placeholder="Usuario" autoComplete="username" className="w-full md:w-30rem mb-1" style={{ padding: '1rem' }} {...field} />}
                                    />
                                    {errors.username && <span className="text-red-500 text-sm block mt-1 mb-3">{errors.username.message}</span>}
                                    <label htmlFor="password" className="block text-900 font-medium text-xl mb-2">
                                        Contraseña
                                    </label>
                                    <Controller
                                        name="password"
                                        control={control}
                                        render={({ field }) => (
                                            <Password inputId="password" placeholder="Contraseña" autoComplete="current-password" toggleMask feedback={false} className="w-full mb-1" inputClassName="w-full p-3 md:w-30rem" {...field} />
                                        )}
                                    />
                                    {errors.password && <span className="text-red-500 text-sm block mt-0 mb-3">{errors.password.message}</span>}
                                    <label htmlFor="dynamicKey" className="block text-900 text-xl font-medium mb-2">
                                        Clave Dinámica
                                    </label>
                                    <Controller
                                        name="dynamicKey"
                                        control={control}
                                        render={({ field }) => (
                                            <InputText id="dynamicKey" placeholder="Clave Dinámica (solo si la activaste)" autoComplete="codigo" className="w-full md:w-30rem mb-1" style={{ padding: '1rem' }} {...field} maxLength={6} />
                                        )}
                                    />
                                    {errors.dynamicKey && <span className="text-red-500 text-sm block mt-1 mb-3">{errors.dynamicKey.message}</span>}
                                    <div className="flex align-items-center justify-content-between mb-5 mt-4 gap-5">
                                        <div className="flex align-items-center">
                                            <Checkbox inputId="rememberme1" checked={checked} onChange={handleRememberMe} className="mr-2" />
                                            <label htmlFor="rememberme1">Recuérdame</label>
                                        </div>
                                        <button type="button" className="p-link layout-topbar-button text-primary-500 font-medium" onClick={handleRecoverPassword}>
                                            <span>¿Has olvidado tu contraseña?</span>
                                        </button>
                                    </div>
                                    <Button type="submit" label={isPending ? 'Validando...' : 'Iniciar sesión'} className="w-full p-3 text-xl" loading={isPending} />
                                </div>
                            </div>
                        </form>
                    )}
                    {mfaHabilitar && (
                        <div className="w-full surface-card py-8 px-5 sm:px-8" style={{ borderRadius: '53px' }}>
                            <MfaQrForm mfaHabilitar={mfaHabilitar} onSave={handleSave}></MfaQrForm>
                        </div>
                    )}
                </div>
            </div>
        </div>
    );
};

export default LoginPage;
