/* eslint-disable @next/next/no-img-element */
'use client';
import { Column } from 'primereact/column';
import { DataTable, DataTableFilterMeta } from 'primereact/datatable';
import { Toast } from 'primereact/toast';
import React, { useEffect, useRef, useState } from 'react';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { InputText } from 'primereact/inputtext';
import { FilterMatchMode } from 'primereact/api';
import { useAplicacionesAsignadasByRol } from '../hooks/rol.hook';

const validationSchema = yup.object({
    razonSocial: yup.string().required('La razón social es obligatoria').min(3, 'Mínimo 3 caracteres'),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type PermisoListProps = {
    rolId: number;
};

const RolAplicacionesAsignadasList = ({ rolId }: PermisoListProps) => {
    const isEdit = !!rolId;
    const route = MODULE_ROUTES.CONFIG.EMPRESAS;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);

    const [submitted, setSubmitted] = useState<boolean>(false);
    const [roles, setRoles] = useState<SelectOption[]>([]);
    const toast = useRef<Toast>(null);

    const [filters, setFilters] = useState<DataTableFilterMeta>({
        global: { value: null, matchMode: FilterMatchMode.CONTAINS }
    });

    const [selectedRoles, setSelectedRoles] = useState<SelectOption[]>([]);
    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);

    const { data: dataRoles, refetch: fetchRoles } = useAplicacionesAsignadasByRol(rolId, false);

    const [selectedAccionId, setSelectedAccionId] = useState<number>(0);
    const { data: dataPermisoRolesByAccion, refetch: fetchPermisoRolesByAccion } = useAplicacionesAsignadasByRol(rolId as number, false);

    useEffect(() => {
        if (isEdit) {
            setSelectedEmpresaId(rolId);
        } else {
            setRoles([]);
        }
    }, [rolId]);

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
        if (selectedAccionId > 0) {
            fetchPermisoRolesByAccion();
        }
    }, [selectedAccionId]);

    // react-hook-form
    const {
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema),
        defaultValues: {
            razonSocial: '',
            estado: true
        }
    });

    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">
                    <DataTable
                        value={roles}
                        dataKey="id"
                        tableStyle={{ minWidth: '15rem' }}
                        emptyMessage="Este rol no tiene aplicaciones asignadas."
                        filters={filters}
                        onFilter={(e) => setFilters(e.filters)}
                        globalFilterFields={['descripcion']}
                        scrollable
                        scrollHeight="400px"
                    >
                        <Column field="descripcion" header="Aplicación" body={createGenericBodyTemplate('descripcion')} />
                    </DataTable>
                </div>
            </div>
        </div>
    );
};

export default RolAplicacionesAsignadasList;
