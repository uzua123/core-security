/* eslint-disable @next/next/no-img-element */
'use client';
import React, { useEffect, useState } from 'react';
import { useMfaConfigurar, useHabilitarMfa } from '../hooks/mfa.hook';
import { MfaValidarRequest } from '../interfaces/mfa.interface';
import { InputText } from 'primereact/inputtext';
import { Button } from 'primereact/button';

type MfaQrFormProps = {
    mfaHabilitar: boolean;
    onSave?: (isSuccess: boolean) => void;
};

const MfaQrForm = ({ mfaHabilitar, onSave }: MfaQrFormProps) => {
    const { data: mfaSetupById, refetch: fetchMfaConfigurar } = useMfaConfigurar(false);

    // Hook para habilitar MFA
    const { mutate: habilitarMfa, isPending, isSuccess, error } = useHabilitarMfa();

    const [codigo, setCodigo] = useState('');

    useEffect(() => {
        if (mfaHabilitar) {
            fetchMfaConfigurar();
        }
    }, [mfaHabilitar]);

    const qrBase64 = mfaSetupById?.data?.qrBase64;

    const onSubmit = (e: React.FormEvent) => {
        e.preventDefault();
        if (codigo.length !== 6 || !/^\d{6}$/.test(codigo)) {
            return;
        }
        const dataRequest: MfaValidarRequest = {
            codigo: codigo
        };

        habilitarMfa(dataRequest, {
            onSuccess: (data) => {
                if (data.isSuccess) {
                    onSave?.(true);
                } else {
                    
                    onSave?.(false);
                }
            },
            onError: (error) => {
                onSave?.(false);
            }
        });
    };

    return (
        <div className="grid">
            <div className="col-12">
                <div className="field col-12 md:col-12 p-fluid">
                    <div className="text-center mb-4">
                        <span>Código QR para Microsoft Authenticator</span>
                    </div>
                    {qrBase64 ? (
                        <img
                            src={qrBase64}
                            alt="Escanea este código QR en Microsoft Authenticator"
                            style={{
                                width: 200,
                                height: 200,
                                border: '1px solid #ccc',
                                padding: '5px',
                                display: 'block',
                                margin: '10px auto'
                            }}
                        />
                    ) : (
                        <p style={{ textAlign: 'center', marginTop: '20px' }}>{mfaHabilitar ? 'Generando QR...' : 'Activa MFA para ver el código'}</p>
                    )}
                    {qrBase64 && (
                        <form onSubmit={onSubmit} className="mt-4">
                            <label htmlFor="codigo">Ingresa el código de 6 dígitos</label>
                            <div className="flex align-items-center gap-2 mt-2">
                                <InputText type="text" inputMode="numeric" value={codigo} onChange={(e) => setCodigo(e.target.value.replace(/\D/, ''))} maxLength={6} placeholder="Ej. 123456" />

                                <Button type="submit" label={isPending ? 'Validando...' : 'Habilitar'} disabled={isPending} />
                            </div>
                        </form>
                    )}
                    {error && !isPending && <small className="p-error block text-center mt-2">Código incorrecto o expirado. Intenta de nuevo.</small>}
                </div>
            </div>
        </div>
    );
};

export default MfaQrForm;
