/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';
import React, { useEffect, useState } from 'react';
import { Checkbox, CheckboxChangeEvent } from 'primereact/checkbox';
import { useForm, Controller, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

// Interfaces
import { EmpresaSave } from '../interfaces/empresa.interface';

// Service
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { useEmpresaById, useSaveOrUpdateEmpresa } from '../hooks/empresa.hook';

// Esquema de validación con Yup
const validationSchema = yup.object({
    codigo: yup.string().optional().default(''),
    razonSocial: yup.string().required('La razón social es obligatoria').min(3, 'Mínimo 3 caracteres'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type EmpresaFormProps = {
    empresaId: number;
    onSave?: () => void;
    onCancel?: () => void;
};

const EmpresaDetail = ({ empresaId, onSave, onCancel }: EmpresaFormProps) => {
    const isEdit = !!empresaId;

    const route = MODULE_ROUTES.CONFIG.EMPRESAS;
    const { puedeCrear, puedeEditar } = usePermisos(route);

    const emptyEmpresa: EmpresaSave = {
        id: 0,
        razonSocial: '',
        estado: true
    };

    const [submitted, setSubmitted] = useState<boolean>(false);
    const [empresa, setEmpresa] = useState<EmpresaSave>(emptyEmpresa);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { data: empresaById, refetch: fetchEmpresaById } = useEmpresaById(selectedEmpresaId, false);

    useEffect(() => {
        if (isEdit) {
            setSelectedEmpresaId(empresaId);
        } else {
            handleNuevo();
        }
    }, [empresaId]);

    useEffect(() => {
        if (selectedEmpresaId) {
            fetchEmpresaById();
        }
    }, [selectedEmpresaId]);

    useEffect(() => {
        if (selectedEmpresaId && empresaById?.data) {
            const emp = empresaById.data;
            const newData: EmpresaSave = {
                id: emp.id,
                razonSocial: emp.razonSocial,
                estado: emp.estado === 1
            };
            setEmpresa(newData);
            reset({
                ...newData,
                codigo: emp.codigo
            });
        }
    }, [selectedEmpresaId, empresaById]);

    // react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            ...emptyEmpresa
        }
    });

    const handleNuevo = () => {
        setEmpresa(emptyEmpresa);
        reset(emptyEmpresa);
    };

    const mutation = useSaveOrUpdateEmpresa();

    const saveEmpresa: SubmitHandler<FormData> = (data) => {
        const empresaToSave: EmpresaSave = {
            id: empresa.id,
            razonSocial: data.razonSocial,
            estado: data.estado
        };

        setSubmitted(true);
        mutation.mutate(empresaToSave, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    handleNuevo();
                    onSave?.();
                }
            }
        });
    };

    const handleCancelar = () => {
        onCancel?.();
    };

    // Templates
    const empresaFooter = (
        <>
            <Button label="Cancelar" icon="pi pi-times" severity="secondary" outlined raised onClick={handleCancelar} className="mr-2" size="small" />
            <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="empresaForm" disabled={submitted} size="small" />
        </>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">
                    <form id="empresaForm" onSubmit={handleSubmit(saveEmpresa)}>
                        <div className="formgrid grid">
                            {empresa.id > 0 ? (
                                <>
                                    <div className="field col-12 md:col-6 p-fluid">
                                        <label htmlFor="codigo">Código</label>
                                        <Controller name="codigo" control={control} render={({ field }) => <InputText id="codigo" {...field} autoFocus className={classNames({ 'p-invalid': errors.codigo })} disabled />} />
                                        {errors.codigo && <small className="p-error">{errors.codigo.message}</small>}
                                    </div>
                                    <div className="field col-12 md:col-6 p-fluid"></div>
                                </>
                            ) : (
                                <div className="field col-12 md:col-12 p-fluid"></div>
                            )}
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="razonSocial">Razón Social</label>
                                <Controller name="razonSocial" control={control} render={({ field }) => <InputText id="razonSocial" {...field} autoFocus className={classNames({ 'p-invalid': errors.razonSocial })} />} />
                                {errors.razonSocial && <small className="p-error">{errors.razonSocial.message}</small>}
                            </div>
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="estado">Estado</label>
                                <div className="field-checkbox mt-3">
                                    <Controller name="estado" control={control} render={({ field }) => <Checkbox inputId="estado" checked={field.value} onChange={(e: CheckboxChangeEvent) => field.onChange(e.checked)} />} />
                                    <label htmlFor="estado" className="ml-2">
                                        Activo
                                    </label>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
                <div className="grid">
                    <div className="col-5"></div>
                    <div className="col-7 ">
                        <div className="flex justify-content-end">{empresaFooter}</div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default EmpresaDetail;
