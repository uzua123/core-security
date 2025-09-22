'use client';
import React, { useEffect, useRef, useState } from 'react';
import { useForm, Controller, SubmitHandler, Resolver } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { classNames } from 'primereact/utils';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { Button } from 'primereact/button';
import { Checkbox } from 'primereact/checkbox';
import { RecursoSave } from '../interfaces/recurso.interface';
import { useRecursoById, useSaveOrUpdateRecurso } from '../hooks/recurso.hook';
import { useParametrosByPadre } from '@/app/shared/hooks/parametro-api.hook';
import { Parametro } from '@/app/shared/interfaces/parametro.interface';
import { Dropdown } from 'primereact/dropdown';
import { InputTextarea } from 'primereact/inputtextarea';
import { InputText } from 'primereact/inputtext';
import { InputNumber } from 'primereact/inputnumber';

const validationSchema = yup.object({
    codigo: yup.string().min(6, 'Mínimo 6 caracteres'),
    nombre: yup
        .string()
        .required('Nombre del menú requerido')
        .min(3, 'Mínimo 3 caracteres')
        .matches(/^[a-zA-Z0-9_-]+$/, 'Solo se permiten letras, números, guion y guion bajo'),
    enlaceEnrutador: yup.string().nullable().optional(),
    descripcion: yup.string().nullable().optional().max(255, 'Máximo 255 caracteres'),
    tipoRecurso: yup.number().required('El tipo de recurso es requerido').positive('Seleccione un tipo de recurso válido'),
    icono: yup.string().nullable().optional(),
    orden: yup.number().integer('Debe ser entero'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type RecursoDetailProps = {
    aplicacionId: number;
    recursoId: number;
    recursoPadreId: number | null;
    onSave?: () => void;
};

const RecursoForm = ({ aplicacionId, recursoId, recursoPadreId, onSave }: RecursoDetailProps) => {
    const isEdit = !!recursoId;
    const route = MODULE_ROUTES.CONFIG.RECURSOS;
    const { puedeCrear, puedeEditar } = usePermisos(route);

    const emptyRecurso: RecursoSave = {
        id: 0,
        aplicacionId: 0,
        recursoPadreId: null,
        nombre: '',
        descripcion: '',
        tipoRecurso: 0,
        enlaceEnrutador: '',
        orden: 0,
        estado: true
    };

    // Estados
    const [listTipoRecurso, setListTipoRecurso] = useState<Parametro[]>([]);
    const [recurso, setRecurso] = useState<RecursoSave>(emptyRecurso);
    const [submitted, setSubmitted] = useState<boolean>(false);

    // Refs
    const [selectedRecursoId, setSelectedRecursoId] = useState<number>(0);
    const { data: dataRecursoById, refetch: fetchRecursoById } = useRecursoById(selectedRecursoId, false);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState(true);
    const { data: dataTipoRecurso, isLoading: isLoadingTipoRecurso } = useParametrosByPadre('TIPO_RECURSO', firstLoad);

    useEffect(() => {
        if (recursoId > 0) {
            setSelectedRecursoId(recursoId);
        } else {
            handleNuevo();
        }
    }, [recursoId, recursoPadreId]);

    useEffect(() => {
        if (!isLoadingTipoRecurso && dataTipoRecurso) {
            setListTipoRecurso(dataTipoRecurso.data);
            setFirstLoad(false);
        }
    }, [dataTipoRecurso, isLoadingTipoRecurso]);

    useEffect(() => {
        if (selectedRecursoId) {
            fetchRecursoById();
        }
    }, [selectedRecursoId]);

    useEffect(() => {
        if (selectedRecursoId && dataRecursoById?.data) {
            const recurso = dataRecursoById.data;
            const newData: RecursoSave = {
                id: recurso.id,
                aplicacionId: aplicacionId,
                recursoPadreId: recursoPadreId ?? null,
                nombre: recurso.nombre,
                descripcion: recurso.descripcion ?? null,
                tipoRecurso: recurso.tipoRecurso,
                enlaceEnrutador: recurso.enlaceEnrutador ?? '',
                orden: recurso.orden,
                estado: recurso.estado === 1
            };
            setRecurso(newData);
            reset(newData);
        }
    }, [selectedRecursoId, dataRecursoById]);

    // Formulario react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        watch,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as Resolver<FormData>,
        defaultValues: {
            codigo: '',
            nombre: '',
            enlaceEnrutador: '',
            descripcion: '',
            tipoRecurso: 0,
            icono: '',
            orden: 0,
            estado: true
        }
    });

    const handleNuevo = async () => {
        const nuevoRecurso: RecursoSave = {
            ...emptyRecurso,
            aplicacionId: aplicacionId,
            id: 0,
            recursoPadreId: recursoPadreId && recursoPadreId > 0 ? recursoPadreId : null
        };

        setRecurso(nuevoRecurso);
        reset(nuevoRecurso);
        setSubmitted(false);
    };

    const mutation = useSaveOrUpdateRecurso();

    const handleSave: SubmitHandler<FormData> = (data) => {
        setSubmitted(true);
        const payload: RecursoSave = {
            ...recurso,
            ...data
        };

        mutation.mutate(payload, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    if (recurso.id == 0) {
                        handleNuevo();
                    } else {
                        fetchRecursoById();
                    }
                    setTimeout(() => {
                        onSave?.();
                    }, 1000);
                }
            }
        });
    };

    const recursoFooter = <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="recursoForm" disabled={submitted} size="small" />;

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">
                    <form id="recursoForm" onSubmit={handleSubmit(handleSave)} className="p-fluid">
                        <div className="formgrid grid">
                            <div className="field col-12 md:col-6 p-fluid">
                                <label htmlFor="tipoRecurso">Tipo</label>
                                <Controller
                                    name="tipoRecurso"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id="tipoRecurso"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            options={listTipoRecurso}
                                            optionLabel="nombre"
                                            optionValue="valorEntero"
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            className={classNames({ 'p-invalid': submitted && !!errors.tipoRecurso })}
                                        />
                                    )}
                                />
                                {errors.tipoRecurso && <small className="p-error">{errors.tipoRecurso.message}</small>}
                            </div>
                            <div className="field col-12 md:col-6 p-fluid">
                                <label htmlFor="nombre">Nombre</label>
                                <Controller name="nombre" control={control} render={({ field }) => <InputText id="nombre" {...field} className={classNames({ 'p-invalid': submitted && !!errors.nombre })} />} />
                                {errors.nombre && <small className="p-error">{errors.nombre.message}</small>}
                            </div>
                            <div className="field col-12 md:col-12 p-fluid">
                                <label htmlFor="descripcion">Descripción</label>
                                <Controller
                                    name="descripcion"
                                    control={control}
                                    defaultValue={null}
                                    render={({ field }) => <InputTextarea id="descripcion" {...field} value={field.value ?? ''} rows={1} className={classNames({ 'p-invalid': submitted && !!errors.descripcion })} />}
                                />
                            </div>
                            {watch('tipoRecurso') === 5 && (
                                <div className="field col-12 md:col-6 p-fluid">
                                    <label htmlFor="enlaceEnrutador">Ruta o Url del recurso</label>
                                    <Controller
                                        name="enlaceEnrutador"
                                        control={control}
                                        defaultValue=""
                                        render={({ field }) => <InputText id="enlaceEnrutador" {...field} value={field.value ?? ''} className={classNames({ 'p-invalid': submitted && !!errors.enlaceEnrutador })} />}
                                    />
                                </div>
                            )}
                            {recurso.id > 0 && (
                                <div className="field col-12 md:col-6 p-fluid">
                                    <label htmlFor="orden">Orden</label>
                                    <Controller
                                        name="orden"
                                        control={control}
                                        render={({ field }) => <InputNumber id={field.name} value={field.value} onValueChange={(e) => field.onChange(e.value)} useGrouping={false} className={classNames({ 'p-invalid': errors.orden })} disabled />}
                                    />
                                </div>
                            )}
                            <div className="field col-12 md:col-6 p-fluid">
                                <label htmlFor="estado">Estado</label>
                                <div className="field-checkbox mt-3">
                                    <Controller name="estado" control={control} render={({ field }) => <Checkbox inputId="estado" checked={field.value} onChange={(e) => field.onChange(e.checked)} />} />
                                    <label htmlFor="estado" className="ml-2">
                                        Activo
                                    </label>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
                <div className="col-12">
                    <div className="col-12 flex justify-content-end">{recursoFooter}</div>
                </div>
            </div>
        </div>
    );
};

export default RecursoForm;
