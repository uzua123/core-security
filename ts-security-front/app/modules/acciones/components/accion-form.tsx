/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';
import React, { useEffect, useState } from 'react';
import { useForm, Controller, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { Dropdown } from 'primereact/dropdown';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { Parametro } from '@/app/shared/interfaces/parametro.interface';
import { useParametrosByPadre } from '@/app/shared/hooks/parametro-api.hook';
import { InputNumber } from 'primereact/inputnumber';
import { AccionSave } from '../interfaces/accion.interface';
import { useAccionById, useSaveOrUpdateAccion } from '../hooks/accion.hook';

const validationSchema = yup.object({
    codigo: yup.string().optional().default(''),
    nombre: yup.string().required('El nombre es obligatorio').min(3, 'Mínimo 3 caracteres'),
    tipoAccion: yup.number().typeError('Tipo acciòn es requerido').required('Tipo acciòn es requerido').moreThan(0, 'Tipo acciòn es requerido'),
    orden: yup.number().default(0).integer('Debe ser entero'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type AccionFormProps = {
    accionId?: number;
    recursoId?: number;
    onSave?: () => void;
    onDelete?: () => void;
};

const AccionForm = ({ accionId, recursoId, onSave, onDelete }: AccionFormProps) => {
    const isEdit = !!accionId;

    const route = MODULE_ROUTES.CONFIG.ACCIONES;

    const emptyAccion: AccionSave = {
        id: 0,
        recursoId: recursoId ?? 0,
        codigo: '',
        nombre: '',
        tipoAccion: 0,
        orden: 0,
        estado: true
    };
    const [submitted, setSubmitted] = useState<boolean>(false);
    const [listTipoAccion, setListTipoAccion] = useState<Parametro[]>([]);
    const [accion, setAccion] = useState<AccionSave>(emptyAccion);

    const [selectedAccionId, setSelectedAccionId] = useState<number>(0);
    const { data: accionById, refetch: fetchAccionById } = useAccionById(accionId as number, false);

    // Para controlar la primera carga
    const [firstLoad, setFirstLoad] = useState<boolean>(true);

    const { data: dataTipoAccion, isLoading: isLoadingTipoAccion } = useParametrosByPadre('TIPO_ACCION', firstLoad);
    useEffect(() => {
        if (isEdit) {
            setSelectedAccionId(accionId);
        } else {
            handleNuevo();
        }
    }, [accionId]);

    useEffect(() => {
        if (!isLoadingTipoAccion && dataTipoAccion) {
            setListTipoAccion(dataTipoAccion.data);
            setFirstLoad(false);
        }
    }, [dataTipoAccion, isLoadingTipoAccion]);

    useEffect(() => {
        if (selectedAccionId > 0) {
            fetchAccionById();
        }
    }, [selectedAccionId]);

    useEffect(() => {
        if (selectedAccionId && accionById?.data) {
            const acc = accionById.data;
            const newData: AccionSave = {
                id: acc.id,
                recursoId: recursoId ?? 0,
                codigo: acc.codigo,
                nombre: acc.nombre,
                tipoAccion: acc.tipoAccion,
                orden: acc.orden,
                estado: acc.estado === 1
            };
            setAccion(newData);
            reset(newData);
        }
    }, [selectedAccionId, accionById]);

    // react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            codigo: '',
            nombre: '',
            tipoAccion: 0,
            orden: 0,
            estado: true
        }
    });

    const handleNuevo = () => {
        setAccion(emptyAccion);
        reset(emptyAccion);
    };

    const mutation = useSaveOrUpdateAccion();

    const saveAccion: SubmitHandler<FormData> = (data) => {
        const accionToSave: AccionSave = {
            id: accion.id,
            recursoId: recursoId ?? 0,
            codigo: data.codigo,
            nombre: data.nombre,
            tipoAccion: data.tipoAccion,
            orden: data.orden,
            estado: data.estado
        };

        setSubmitted(true);
        mutation.mutate(accionToSave, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    if (accionToSave.id == 0) {
                        handleNuevo();
                    } else {
                        fetchAccionById();
                    }
                    onSave?.();
                }
            }
        });
    };

    const accionFooter = <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="accionForm" disabled={submitted} size="small" />;

    return (
        <>
            <div className="grid">
                <div className="col-12">
                    <form id="accionForm" onSubmit={handleSubmit(saveAccion)} className="p-fluid">
                        <div className="formgrid grid">
                            {accion.id > 0 ? (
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
                                <label htmlFor="nombre">Nombre</label>
                                <Controller name="nombre" control={control} render={({ field }) => <InputText id="nombre" {...field} className={classNames({ 'p-invalid': errors.nombre })} />} />
                                {errors.nombre && <small className="p-error">{errors.nombre.message}</small>}
                            </div>
                            <div className="field col-12 md:col-6 p-fluid">
                                <label htmlFor="tipoAccion">Tipo accón</label>
                                <Controller
                                    name="tipoAccion"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id="tipoAccion"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            options={listTipoAccion}
                                            optionLabel="nombre"
                                            optionValue="valorEntero"
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            className={classNames({ 'p-invalid': submitted && !!errors.tipoAccion })}
                                        />
                                    )}
                                />
                                {errors.tipoAccion && <small className="p-error">{errors.tipoAccion.message}</small>}
                            </div>
                            {(accionId as number) > 0 ? (
                                <div className="field col-12 md:col-4 p-fluid">
                                    <label htmlFor="orden">Orden</label>
                                    <Controller
                                        name="orden"
                                        control={control}
                                        render={({ field }) => <InputNumber id={field.name} value={field.value} onValueChange={(e) => field.onChange(e.value)} useGrouping={false} className={classNames({ 'p-invalid': errors.orden })} disabled />}
                                    />
                                </div>
                            ) : (
                                <div className="field col-12 md:col-4 p-fluid"></div>
                            )}
                        </div>
                    </form>
                    <div className="col-12">
                        <div className="col-12 flex justify-content-end">{accionFooter}</div>
                    </div>
                </div>
            </div>
        </>
    );
};

export default AccionForm;
