/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, DataTableFilterMeta } from 'primereact/datatable';
import React, { useEffect, useRef, useState } from 'react';
import { ConfirmDialog } from 'primereact/confirmdialog';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { useRolesByEmpresa } from '@/app/shared/hooks/common-api.hook';
import { usePermisoRolesByAccion, useSaveOrUpdatePermiso } from '../hooks/permiso.hook';
import { PermisoSave } from '../interfaces/permiso.interface';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { InputText } from 'primereact/inputtext';
import { FilterMatchMode } from 'primereact/api';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

// Esquema de validación con Yup
const validationSchema = yup.object({
    razonSocial: yup.string().required('La razón social es obligatoria').min(3, 'Mínimo 3 caracteres'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type PermisoListProps = {
    accionId?: number;
    empresaId: number;
};

const PermisoRolList = ({ accionId, empresaId }: PermisoListProps) => {
    const isEdit = !!accionId;

    const { showError } = useToast();

    const [submitted, setSubmitted] = useState<boolean>(false);
    const [roles, setRoles] = useState<SelectOption[]>([]);

    const [filters, setFilters] = useState<DataTableFilterMeta>({
        global: { value: null, matchMode: FilterMatchMode.CONTAINS }
    });

    const [selectedRoles, setSelectedRoles] = useState<SelectOption[]>([]);
    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);

    const { data: dataRoles, refetch: fetchRoles } = useRolesByEmpresa(empresaId, false);

    const [selectedAccionId, setSelectedAccionId] = useState<number>(0);
    const { data: dataPermisoRolesByAccion, refetch: fetchPermisoRolesByAccion } = usePermisoRolesByAccion(accionId as number, false);

    useEffect(() => {
        if (empresaId > 0 || isEdit) {
            setSelectedEmpresaId(empresaId);
        } else {
            setRoles([]);
        }
    }, [empresaId]);

    useEffect(() => {
        if (selectedEmpresaId > 0) {
            fetchRoles();
        }
    }, [selectedEmpresaId]);

    useEffect(() => {
        if (selectedEmpresaId && dataRoles?.data) {
            const roles = dataRoles?.data;
            setRoles(roles);
        }
    }, [selectedEmpresaId, dataRoles]);

    useEffect(() => {
        if (isEdit) {
            setSelectedAccionId(accionId as number);
        } else {
            setSelectedRoles([]);
        }
    }, [accionId]);

    useEffect(() => {
        if (selectedAccionId > 0) {
            fetchPermisoRolesByAccion();
        }
    }, [selectedAccionId]);
    useEffect(() => {
        if (selectedAccionId && dataPermisoRolesByAccion?.data) {
            const seleccionados = dataPermisoRolesByAccion.data;
            const rolesSeleccionados = roles.filter((rol: SelectOption) => seleccionados.includes(rol.id));
            setSelectedRoles(rolesSeleccionados);
        }
    }, [selectedAccionId, dataPermisoRolesByAccion]);

    // react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            razonSocial: '',
            estado: true
        }
    });

    // Templates
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    const mutation = useSaveOrUpdatePermiso();

    const handleGuardar = () => {
        const listRoles: number[] = selectedRoles?.map((opcion) => opcion.id);

        const permisoToSave: PermisoSave = {
            id: 0,
            accionId: accionId as number,
            roles: listRoles
        };

        if ((permisoToSave.accionId as number) <= 0) {
            showError('Debe selecccionar una accción.');
            return;
        }

        setSubmitted(true);
        // Aquí se llama al hook de mutación
        mutation.mutate(permisoToSave, {
            onSuccess: (data) => {
                setSubmitted(false);
            }
        });
    };

    const header = (
        <div className="grid pt-0">
            <div className="col-6">
                <span className="p-input-icon-left p-fluid">
                    <i className="pi pi-search" />
                    <InputText
                        type="search"
                        onInput={(e) =>
                            setFilters({
                                global: {
                                    value: e.currentTarget.value || '',
                                    matchMode: FilterMatchMode.CONTAINS
                                }
                            })
                        }
                        placeholder="Buscar..."
                    />
                </span>
            </div>
            <div className="col-6 flex md:justify-content-end">
                <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="button" disabled={submitted} onClick={handleGuardar} size="small" />
            </div>
        </div>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">{header}</div>
                <div className="col-12">
                    <DataTable
                        value={roles}
                        dataKey="id"
                        selectionMode={'multiple'}
                        selection={selectedRoles}
                        onSelectionChange={(e) => setSelectedRoles(e.value)}
                        tableStyle={{ minWidth: '15rem' }}
                        emptyMessage="No se encontraron registros."
                        filters={filters}
                        onFilter={(e) => setFilters(e.filters)}
                        globalFilterFields={['descripcion']}
                        scrollable
                        scrollHeight="400px"
                    >
                        <Column selectionMode="multiple" headerStyle={{ width: '3rem' }}></Column>
                        <Column field="descripcion" header="Rol" body={createGenericBodyTemplate('descripcion')} />
                    </DataTable>
                </div>
                <ConfirmDialog />
            </div>
        </div>
    );
};

export default PermisoRolList;
