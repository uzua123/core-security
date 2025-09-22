/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { useForm, Controller, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { RolSave } from '../interfaces/rol.interface';
import { useRolById, useSaveOrUpdateRol } from '../hooks/rol.hook';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { InputTextarea } from 'primereact/inputtextarea';
import { Checkbox, CheckboxChangeEvent } from 'primereact/checkbox';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa').required('La empresa es requerida'),
    codigo: yup.string().optional().default(''),
    nombre: yup.string().required('Nombre requerido').min(3, 'Mínimo 3 caracteres'),
    descripcion: yup.string().max(255, 'Máximo 255 caracteres'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type RolFormProps = {
    empresaId: number;
    rolId?: number;
    onSave?: () => void;
};

const RolForm = ({ empresaId, rolId, onSave }: RolFormProps) => {
    const isEdit = !!rolId;
    const route = MODULE_ROUTES.CONFIG.ROLES;

    const { layoutConfig } = useContext(LayoutContext);

    const emptyRol: RolSave = {
        id: 0,
        empresaId: empresaId ?? 0,
        codigo: '',
        nombre: '',
        descripcion: '',
        estado: true
    };

    const [rol, setRol] = useState<RolSave>(emptyRol);
    const [submitted, setSubmitted] = useState<boolean>(false);

    const [selectedRolId, setSelectedRolId] = useState<number>(0);
    const { data: rolById, refetch: fetchRolById } = useRolById(selectedRolId, false);

    useEffect(() => {
        if (isEdit) {
            setSelectedRolId(rolId);
        } else {
            handleNuevo();
        }
    }, [rolId]);

    useEffect(() => {
        if (selectedRolId) {
            fetchRolById();
        }
    }, [selectedRolId]);

    useEffect(() => {
        if (selectedRolId && rolById?.data) {
            const rol = rolById.data;
            const newData: RolSave = {
                id: rol.id,
                empresaId: rol.empresaId,
                codigo: rol.codigo,
                nombre: rol.nombre,
                descripcion: rol.descripcion ?? null,
                estado: rol.estado === 1
            };

            setRol(newData);
            reset(newData);
        }
    }, [selectedRolId, rolById]);

    // Formulario react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as any,
        defaultValues: {
            nombre: '',
            codigo: '',
            descripcion: '',
            estado: true,
            empresaId: 0
        }
    });

    const handleNuevo = () => {
        const nuevoRol: RolSave = {
            ...emptyRol,
            empresaId: empresaId as number
        };

        setRol(nuevoRol);
        reset(nuevoRol);
        setSubmitted(false);
    };

    const mutation = useSaveOrUpdateRol();

    // Guardar rol
    const saveRol: SubmitHandler<FormData> = (data) => {
        setSubmitted(true);
        const payload: RolSave = {
            ...rol,
            ...data
        };

        // Aquí se llama al hook de mutación
        mutation.mutate(payload, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    if (payload.id == 0) {
                        handleNuevo();
                    } else {
                        fetchRolById();
                    }
                    onSave?.();
                }
            }
        });
    };

    const rolFooter = <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="rolForm" size="small" disabled={submitted} />;

    return (
        <div className="grid">
            <div className="col-12">
                <form id="rolForm" onSubmit={handleSubmit(saveRol)} className="p-fluid">
                    <div className="formgrid grid">
                        {rol.id > 0 ? (
                            <>
                                <div className="field col-12 md:col-6 p-fluid">
                                    <label htmlFor="codigo">Código</label>
                                    <Controller name="codigo" control={control} render={({ field }) => <InputText id="codigo" {...field} disabled />} />
                                </div>
                                <div className="field col-12 md:col-6 p-fluid"></div>
                            </>
                        ) : (
                            <div className="field col-12 md:col-12 p-fluid"></div>
                        )}
                        <div className="field col">
                            <label htmlFor="nombre">Nombre</label>
                            <Controller name="nombre" control={control} render={({ field }) => <InputText id="nombre" {...field} className={classNames({ 'p-invalid': submitted && !!errors.nombre })} />} />
                            {errors.nombre && <small className="p-error">{errors.nombre.message}</small>}
                        </div>
                    </div>
                    <div className="formgrid grid">
                        <div className="field col">
                            <label htmlFor="descripcion">Descripción</label>
                            <Controller name="descripcion" control={control} render={({ field }) => <InputTextarea id="descripcion" {...field} rows={1} cols={20} />} />
                        </div>
                    </div>
                    <div className="formgrid grid">
                        <div className="field col">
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
                <div className="col-12">
                    <div className="col-12 flex justify-content-end">{rolFooter}</div>
                </div>
            </div>
        </div>
    );
};

export default RolForm;
