/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';
import React, { useContext, useEffect, useState } from 'react';
import { Checkbox, CheckboxChangeEvent } from 'primereact/checkbox';
import { useForm, Controller, SubmitHandler, Resolver } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

// Tipos
import { Dropdown } from 'primereact/dropdown';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { AplicacionSave } from '../interfaces/aplicacion.interface';
import { useAplicacionById, useSaveOrUpdateAplicacion } from '../hooks/aplicacion.hook';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';

// Esquema de validación con Yup
const validationSchema = yup.object({
    codigo: yup.string().optional().default(''),
    empresaId: yup.number().required('La empresa es requerida').moreThan(0, 'La empresa es requerida'),
    nombre: yup.string().required('El nombre es requerido').min(3, 'Mínimo 3 caracteres'),
    descripcion: yup.string().max(255, 'Máximo 255 caracteres'),
    version: yup.string().max(50, 'Máximo 50 caracteres'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;
type AplicacionFormProps = {
    aplicacionId: number;
    onSave?: () => void;
    onCancel?: () => void;
};

const AplicacionDetail = ({ aplicacionId, onSave, onCancel }: AplicacionFormProps) => {
    const isEdit = !!aplicacionId;

    const route = MODULE_ROUTES.CONFIG.APLICACIONES;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);

    const { layoutConfig } = useContext(LayoutContext);
    const emptyAplicacion: AplicacionSave = {
        id: 0,
        empresaId: 0,
        nombre: '',
        descripcion: '',
        version: '',
        estado: true
    };

    // Estados Refs
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicacion, setAplicacion] = useState<AplicacionSave>(emptyAplicacion);
    const [submitted, setSubmitted] = useState<boolean>(false);

    const [selectedEmpresaId, setSelectedAplicacionId] = useState<number>(0);
    const { data: dataEmpresaById, refetch: fetchEmpresaById } = useAplicacionById(selectedEmpresaId, false);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState<boolean>(true);

    useEffect(() => {
        if (isEdit) {
            setSelectedAplicacionId(aplicacionId);
        } else {
            handleNuevo();
        }
    }, [aplicacionId]);

    useEffect(() => {
        if (selectedEmpresaId) {
            fetchEmpresaById();
        }
    }, [selectedEmpresaId]);

    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);
    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setEmpresas(dataEmpresas.data);
            setFirstLoad(false);
        }
    }, [dataEmpresas, isLoadingEmpresas]);

    useEffect(() => {
        if (selectedEmpresaId && dataEmpresaById?.data) {
            const apli = dataEmpresaById.data;
            const newData: AplicacionSave = {
                id: apli.id,
                empresaId: apli.empresaId,
                nombre: apli.nombre,
                descripcion: apli.descripcion,
                version: apli.version,
                estado: apli.estado === 1
            };
            setAplicacion(newData);
            reset({ ...newData, codigo: apli.codigo });
        }
    }, [selectedEmpresaId, dataEmpresaById]);

    // Formulario react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as Resolver<FormData>,
        defaultValues: {
            empresaId: 0,
            nombre: '',
            descripcion: '',
            version: '',
            estado: true
        }
    });

    const handleNuevo = () => {
        const nuevaEmpresaId = layoutConfig?.empresa !== null ? layoutConfig?.empresa.id : 0;

        const nuevaAplicacion: AplicacionSave = {
            ...emptyAplicacion,
            empresaId: nuevaEmpresaId
        };

        setAplicacion(nuevaAplicacion);
        reset(nuevaAplicacion);

        setSubmitted(false);
    };

    const mutation = useSaveOrUpdateAplicacion();

    const saveAplicacion: SubmitHandler<FormData> = (data) => {
        const payload: AplicacionSave = {
            id: aplicacion.id,
            empresaId: data.empresaId,
            nombre: data.nombre,
            descripcion: data.descripcion || '',
            version: data.version || '',
            estado: data.estado
        };

        setSubmitted(true);
        mutation.mutate(payload, {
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

    const aplicacionFooter = (
        <>
            <Button label="Cancelar" icon="pi pi-times" severity="secondary" outlined raised onClick={handleCancelar} className="mr-2" size="small" />
            <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="aplicacionForm" disabled={submitted} size="small" />
        </>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">
                    <form id="aplicacionForm" onSubmit={handleSubmit(saveAplicacion)}>
                        <div className="formgrid grid">
                            {aplicacion.id > 0 ? (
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
                                <label htmlFor="empresaId">Empresa</label>
                                <Controller
                                    name="empresaId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id="empresaId"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            options={empresas}
                                            optionLabel="descripcion"
                                            optionValue="id"
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            autoFocus
                                            className={classNames({ 'p-invalid': submitted && !!errors.empresaId })}
                                        />
                                    )}
                                />
                                {errors.empresaId && <small className="p-error">{errors.empresaId.message}</small>}
                            </div>
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="nombre">Nombre</label>
                                <Controller name="nombre" control={control} render={({ field }) => <InputText id="nombre" {...field} className={classNames({ 'p-invalid': submitted && !!errors.nombre })} />} />
                                {errors.nombre && <small className="p-error">{errors.nombre.message}</small>}
                            </div>
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="descripcion">Descripción</label>
                                <Controller name="descripcion" control={control} render={({ field }) => <InputText id="descripcion" {...field} />} />
                            </div>
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="version">Versión</label>
                                <Controller name="version" control={control} render={({ field }) => <InputText id="version" {...field} />} />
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
                        <div className="flex justify-content-end">{aplicacionFooter}</div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default AplicacionDetail;
