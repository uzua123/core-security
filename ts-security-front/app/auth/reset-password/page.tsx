/* eslint-disable @next/next/no-img-element */
'use client';
import { useRouter } from 'next/navigation';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { Button } from 'primereact/button';
import { Password } from 'primereact/password';
import { LayoutContext } from '../../../layout/context/layoutcontext';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';

import { useForm, Controller } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useRestablecerContrasenia, useSolicitarRecuperacion } from '../hooks/auth.hook';
import { Toast } from 'primereact/toast';
import { RestablecerContraseniaRequest, SolicitarRecuperacionRequest } from '../interfaces/auth.interface';
import { environment } from '@/app/shared/configs/config';

// Esquema de validación
const validationSchema = yup.object({
    email: yup.string().trim('No puede tener solo espacios').required('Correo electrónico es requerido').email('Correo electrónico no es válido'),
    codigo: yup.string().trim('No puede tener solo espacios').required('Código verificador es requerido'),
    password: yup.string().trim('No puede tener solo espacios').required('Nueva contraseña es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const ResetPasswordPage = () => {
    const { layoutConfig } = useContext(LayoutContext);

    const router = useRouter();
    const toast = useRef<Toast>(null);
    const segundosRestantes = 120; // 2 minutos
    const [secondsRemaining, setSecondsRemaining] = useState(segundosRestantes);
    const [canResendCode, setCanResendCode] = useState(false);

    const { mutate: mutateRestablecerContrasenia, isPending } = useRestablecerContrasenia(toast);
    const { mutate: mutateSolicitarRecuperacion, isPending: isPendingSolicitar } = useSolicitarRecuperacion(toast);
    const {
        control,
        handleSubmit,
        formState: { errors },
        setValue,
        getValues
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            email: '',
            codigo: '',
            password: ''
        }
    });

    useEffect(() => {
        const emailRecuperacion = sessionStorage.getItem(environment.SESSION_STORAGE.EMAIL);
        if (emailRecuperacion) {
            setValue('email', emailRecuperacion ?? '');
        }
    }, [setValue]);

    useEffect(() => {
        if (secondsRemaining > 0) {
            const interval = setInterval(() => {
                setSecondsRemaining((prev) => prev - 1);
            }, 1000);

            return () => clearInterval(interval);
        } else {
            setCanResendCode(true);
        }
    }, [secondsRemaining]);

    const onSubmit = (data: FormData) => {
        const dataRestablecer: RestablecerContraseniaRequest = {
            correoUsuario: data.email.trim(),
            codigoReseteoContrasenia: data.codigo.trim(),
            contrasenia: data.password.trim()
        };
        mutateRestablecerContrasenia(dataRestablecer);
    };

    const handleSolicitarRecuperacion = () => {
        const email = getValues('email').trim();
        if (email) {
            const dataSolicitud: SolicitarRecuperacionRequest = {
                correo: email.trim()
            };
            mutateSolicitarRecuperacion(dataSolicitud);

            setSecondsRemaining(segundosRestantes);
            setCanResendCode(false);
        } else {
            toast.current?.show({ severity: 'error', summary: 'Error', detail: 'El correo es requerido.', life: 3000 });
        }
    };

    const containerClassName = classNames('surface-ground flex align-items-center justify-content-center min-h-screen min-w-screen overflow-hidden', { 'p-input-filled': layoutConfig.inputStyle === 'filled' });

    return (
        <div className={containerClassName}>
            <Toast ref={toast} />
            <div className="flex flex-column align-items-center justify-content-center">
                <img src={`/layout/images/logo-ts.jpg`} alt="Sakai logo" className="mb-3 w-14rem flex-shrink-0" />
                <div
                    style={{
                        borderRadius: '56px',
                        padding: '0.3rem',
                        background: 'linear-gradient(180deg, var(--primary-color) 10%, rgba(33, 150, 243, 0) 30%)'
                    }}
                >
                    <form onSubmit={handleSubmit(onSubmit)}>
                        <div className="w-full surface-card py-8 px-5 sm:px-8" style={{ borderRadius: '53px' }}>
                            <div className="text-center mb-5">
                                <div className="text-900 text-3xl font-medium mb-3">Restablecer contraseña</div>
                                <span className="text-600 font-medium">
                                    Ingresa una nueva contraseña para tu cuenta <br />y evita que se repita con las que utilizaste anteriormente.
                                </span>
                            </div>

                            <div>
                                <label htmlFor="email" className="block text-900 text-xl font-medium mb-2">
                                    Correo electrónico
                                </label>
                                <Controller name="email" control={control} render={({ field }) => <InputText id="email" placeholder="Correo electrónico" autoComplete="username" className="w-full md:w-30rem mb-1" style={{ padding: '1rem' }} {...field} />} />
                                {errors.email && <span className="text-red-500 text-sm block mt-1 mb-3">{errors.email.message}</span>}
                                <label htmlFor="codigo" className="block text-900 text-xl font-medium mb-2">
                                    Código verificador
                                </label>
                                <Controller name="codigo" control={control} render={({ field }) => <InputText id="codigo" placeholder="Código" autoComplete="codigo" className="w-full md:w-30rem mb-1" style={{ padding: '1rem' }} {...field} />} />
                                {errors.codigo && <span className="text-red-500 text-sm block mt-1 mb-3">{errors.codigo.message}</span>}
                                <label htmlFor="password" className="block text-900 font-medium text-xl mb-2">
                                    Nueva contraseña
                                </label>
                                <Controller
                                    name="password"
                                    control={control}
                                    render={({ field }) => <Password inputId="password" placeholder="Contraseña" autoComplete="current-password" toggleMask feedback={true} className="w-full mb-1" inputClassName="w-full p-3 md:w-30rem" {...field} />}
                                />
                                {errors.password && <span className="text-red-500 text-sm block mt-0 mb-3">{errors.password.message}</span>}
                                <div className="flex align-items-center justify-content-between mb-5 mt-4 gap-5">
                                    <div className="flex align-items-center"></div>
                                </div>
                                <Button type="submit" label={isPending ? 'Restableciendo contraseña...' : 'Restablecer'} className="w-full p-3 text-xl" loading={isPending} size='small'/>
                                {!canResendCode ? (
                                    <div className="flex align-items-center justify-content-center mt-5 text-sm text-500">
                                        Puedes pedir un nuevo código en {Math.floor(secondsRemaining / 60)}:{String(secondsRemaining % 60).padStart(2, '0')} minutos
                                    </div>
                                ) : (
                                    <div className="flex align-items-center justify-content-center mt-5 gap-5">
                                        <button
                                            type="button"
                                            className="p-link layout-topbar-button text-primary-500 font-medium"
                                            onClick={() => {
                                                handleSolicitarRecuperacion();
                                            }}
                                        >
                                            <span>¿Aún no te llega? puedes pedir un nuevo código</span>
                                        </button>
                                    </div>
                                )}
                            </div>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default ResetPasswordPage;
