/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, SortOrder } from 'primereact/datatable';
import { InputText } from 'primereact/inputtext';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { Badge } from 'primereact/badge';
import { ConfirmDialog, confirmDialog } from 'primereact/confirmdialog';

import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import AuthGuard from '@/app/guards/AuthGuard';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { useRouter } from 'next/navigation';
import { RecursoPaginated } from '../interfaces/recurso.interface';
import { useDeleteRecurso, useRecursos } from '../hooks/recurso.hook';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

const RecursoLIst = () => {
    const route = MODULE_ROUTES.CONFIG.RECURSOS;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);

    const { layoutConfig } = useContext(LayoutContext);
    const router = useRouter();
    const { showWarning } = useToast();

    // Paginacion
    const [totalRecords, setTotalRecords] = useState(0);
    const [first, setFirst] = useState(0);
    const [rows, setRows] = useState(10);
    const [currentPage, setCurrentPage] = useState(1);
    const [sortField, setSortField] = useState('');
    const [sortOrder, setSortOrder] = useState(1 as SortOrder);
    const [sortOrderNumber, setSortOrderNumber] = useState(1);
    const [textSearch, setTextSearch] = useState('');
    const debouncedSearch = useDebouncedValue(textSearch, 500);

    // Estados
    const [menus, setMenus] = useState<RecursoPaginated[] | null>(null);

    // Refs
    const dt = useRef<DataTable<any>>(null);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState(true);
    const { data, isLoading, refetch } = useRecursos(
        {
            pageNumber: currentPage,
            pageSize: rows,
            sortField,
            sortOrder: sortOrderNumber,
            textSearch: debouncedSearch
        },
        firstLoad
    );
    useEffect(() => {
        if (firstLoad && !isLoading && data) {
            setMenus(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setMenus(data.data.items);
            setTotalRecords(data.data.totalCount);
        }
    }, [data]);

    // Escucha los cambios y ejecuta manualmente
    useEffect(() => {
        if (!firstLoad) {
            setCurrentPage(1);
            refetch();
        }
    }, [debouncedSearch]);

    // Solo debe reaccionar a paginación y orden
    useEffect(() => {
        if (!firstLoad) {
            refetch();
        }
    }, [currentPage, rows, sortField, sortOrderNumber]);

    const deleteMutation = useDeleteRecurso();

    const handleNuevo = () => {
        if (!puedeCrear) {
            showWarning('No tienes permiso para crear', 'Acceso denegado');
            return;
        }

        router.push('/configuracion/recursos/detalle');
    };

    const handleEditar = (data: RecursoPaginated) => {
        if (!puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }

        router.push(`/pages/recursos/detalle/${data.id}`);
    };

    const handleEliminar = (data: RecursoPaginated) => {
        if (!puedeEliminar) {
            showWarning('No tienes permiso para eliminar.', 'Acceso denegado');
            return;
        }

        showConfirm(data.id);
    };

    const showConfirm = (id: number) => {
        confirmDialog({
            message: '¿Estás seguro de eliminar este registro?',
            header: 'Confirmación',
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Sí, eliminar',
            rejectLabel: 'Cancelar',
            acceptIcon: 'pi pi-thumbs-up',
            rejectIcon: 'pi pi-thumbs-down',
            acceptClassName: 'p-button-raised',
            rejectClassName: 'p-button-secondary p-button-outlined p-button-raised',
            accept: () => {
                deleteMutation.mutate(id, {
                    onSuccess: () => {
                        refetch();
                    }
                });
            }
        });
    };

    const onSortHandler = (e: any) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
        setSortOrderNumber(e.sortOrder as number);
    };

    // Plantillas de tabla
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    const estadoBodyTemplate = (rowData: RecursoPaginated) => (
        <span className="flex align-items-center justify-content-start">
            <Badge value={rowData.nombreEstado} severity={rowData.estado ? 'success' : 'danger'} />
        </span>
    );

    const header = (
        <div className="flex flex-column sm:flex-row sm:justify-content-between gap-2">
            <div className="w-full sm:w-auto">{puedeCrear && <Button label="Administrar" icon="pi pi-cog" raised onClick={handleNuevo} size="small" className="w-full sm:w-auto" />}</div>
            <span className="p-input-icon-left w-full sm:w-auto">
                <i className="pi pi-search" />
                <InputText placeholder="Buscar" value={textSearch} onChange={(e) => setTextSearch(e.target.value)} className="w-full sm:w-20rem" />
            </span>
        </div>
    );

    return (
        <AuthGuard requiredPath={route}>
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-list text-primary-500 text-xl mr-2"></i>
                                <span>Listado recursos</span>
                            </span>
                        </div>
                        <div className="col-12">{header}</div>
                        <div className="col-12">
                            <DataTable ref={dt} value={menus} dataKey="id" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                                <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')}></Column>
                                <Column field="aplicacion" header="Aplicación" body={createGenericBodyTemplate('aplicacion')} sortable></Column>
                                <Column field="tipo" header="Tipo" body={createGenericBodyTemplate('tipo')}></Column>
                                <Column field="nombre" header="Recurso" body={createGenericBodyTemplate('nombre')} sortable></Column>
                                <Column field="recursoPadre" header="Pertenece a" body={createGenericBodyTemplate('recursoPadre')}></Column>
                                <Column field="orden" header="Orden" body={createGenericBodyTemplate('orden')}></Column>
                                <Column field="estado" header="Estado" body={estadoBodyTemplate}></Column>
                            </DataTable>
                            <GenericPaginator
                                first={first}
                                rows={rows}
                                totalRecords={totalRecords}
                                onPageChange={(event) => {
                                    setFirst(event.first);
                                    setRows(event.rows);
                                    setCurrentPage(event.page + 1);
                                }}
                            />
                        </div>
                        <ConfirmDialog />
                    </div>
                </div>
            </div>
        </AuthGuard>
    );
};

export default RecursoLIst;
