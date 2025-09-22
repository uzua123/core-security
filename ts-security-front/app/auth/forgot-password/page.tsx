/* eslint-disable @next/next/no-img-element */
'use client';
import { useRouter } from 'next/navigation';
import React, { useContext, useEffect, useRef } from 'react';
import { Button } from 'primereact/button';
import { LayoutContext } from '../../../layout/context/layoutcontext';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';

import { useForm, Controller } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useSolicitarRecuperacion } from '../hooks/auth.hook';
import { Toast } from 'primereact/toast';
import { environment } from '@/app/shared/configs/config';
import { SolicitarRecuperacionRequest } from '../interfaces/auth.interface';

// Esquema de validación
const validationSchema = yup.object({
    correo: yup.string().trim('No puede tener solo espacios').required('Usuario es requerido')
});

type FormData = yup.InferType<typeof validationSchema>;

const ForgotPasswordPage = () => {
    const { layoutConfig } = useContext(LayoutContext);

    const router = useRouter();
    const toast = useRef<Toast>(null);

    const { mutate: mutateSolicitarRecuperacion, isPending } = useSolicitarRecuperacion(toast);

    const {
        control,
        handleSubmit,
        formState: { errors },
        setValue
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            correo: ''
        }
    });

    useEffect(() => {
        const emailRecuperacion = sessionStorage.getItem(environment.SESSION_STORAGE.EMAIL);
        if (emailRecuperacion) {
            setValue('correo', emailRecuperacion ?? '');
        }
    }, [setValue]);

    const onSubmit = (data: FormData) => {
        const dataLogin: SolicitarRecuperacionRequest = {
            correo: data.correo.trim()
        };
        mutateSolicitarRecuperacion(dataLogin);
        router.push('/auth/reset-password');
    };

    const handleInicioSession = () => {
        router.push('/auth/login');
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
                                    {' '}
                                    Ingresa tu correo electrónico y te enviaremos
                                    <br /> las instrucciones para una nueva contraseña.
                                </span>
                            </div>
                            <div>
                                <label htmlFor="correo" className="block text-900 text-xl font-medium mb-2">
                                    Correo electrónico
                                </label>
                                <Controller
                                    name="correo"
                                    control={control}
                                    render={({ field }) => <InputText id="correo" placeholder="Correo electrónico" autoComplete="email" className="w-full md:w-30rem mb-1" style={{ padding: '1rem' }} {...field} />}
                                />
                                {errors.correo && <span className="text-red-500 text-sm block mt-1 mb-3">{errors.correo.message}</span>}
                                <div className="flex align-items-center justify-content-between mb-5 mt-4 gap-5">
                                    <div className="flex align-items-center"></div>
                                </div>
                                <Button type="submit" label={isPending ? 'Iniciando...' : 'Continuar'} className="w-full p-3 text-xl" loading={isPending} size='small' />
                                <div className="flex align-items-center justify-content-center mt-5 gap-5">
                                    <button type="button" className="p-link layout-topbar-button text-primary-500 font-medium" onClick={handleInicioSession}>
                                        <span>Volver a inicio sessión</span>
                                    </button>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default ForgotPasswordPage;
