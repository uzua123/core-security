/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, SortOrder } from 'primereact/datatable';
import { Dialog } from 'primereact/dialog';
import { InputText } from 'primereact/inputtext';
import React, { useEffect, useState } from 'react';
import { Badge } from 'primereact/badge';
import { ConfirmDialog, confirmDialog } from 'primereact/confirmdialog';

// Tipos
import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import AuthGuard from '@/app/guards/AuthGuard';
import { AplicacionPaginated } from '../interfaces/aplicacion.interface';
import { useAplicaciones, useDeleteAplicacion } from '../hooks/aplicacion.hook';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import AplicacionDetail from './aplicacion-detail';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

const AplicacionList = () => {
    const route = MODULE_ROUTES.CONFIG.APLICACIONES;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);
    const { showWarning } = useToast();

    // Paginacion
    const [totalRecords, setTotalRecords] = useState<number>(0);
    const [first, setFirst] = useState<number>(0);
    const [rows, setRows] = useState<number>(10);
    const [currentPage, setCurrentPage] = useState<number>(1);
    const [sortField, setSortField] = useState<string>('');
    const [sortOrder, setSortOrder] = useState<SortOrder>(1 as SortOrder);
    const [sortOrderNumber, setSortOrderNumber] = useState<number>(1);
    const [textSearch, setTextSearch] = useState<string>('');
    const debouncedSearch = useDebouncedValue(textSearch, 500);

    // Estados Refs
    const [aplicaciones, setAplicaciones] = useState<AplicacionPaginated[]>([]);
    const [aplicacionDialog, setAplicacionDialog] = useState<boolean>(false);

    const [selectedAplicacionId, setSelectedAplicacionId] = useState<number>(0);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState<boolean>(true);
    const { data, isLoading, refetch } = useAplicaciones(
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
            setAplicaciones(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setAplicaciones(data.data.items);
            setTotalRecords(data.data.totalCount);
        }
    }, [firstLoad, isLoading, data]);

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

    // Abrir diálogo para nueva aplicación
    const loadAplicacion = () => {
        refetch();
        setAplicacionDialog(false);
    };

    const deleteMutation = useDeleteAplicacion();

    const handleNuevo = () => {
        setSelectedAplicacionId(0);
        setAplicacionDialog(true);
    };

    // Editar aplicación
    const editAplicacion = (data: AplicacionPaginated) => {
        if (!puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }
        setSelectedAplicacionId(data.id);
        setAplicacionDialog(true);
    };

    // Eliminar aplicación
    const deleteAplicacion = (data: AplicacionPaginated) => {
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

    const hideDialog = () => {
        setAplicacionDialog(false);
    };

    const onSortHandler = (e: any) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
        setSortOrderNumber(e.sortOrder as number);
    };

    // Plantillas
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];
    const estadoBodyTemplate = (rowData: AplicacionPaginated) => (
        <span className="flex align-items-center justify-content-start">
            <Badge value={rowData.nombreEstado} severity={rowData.estado ? 'success' : 'danger'} />
        </span>
    );
    const accionBodyTemplate = (data: AplicacionPaginated) => (
        <div className="flex items-center gap-2">
            {puedeEditar && (
                <span className="cursor-pointer" onClick={() => editAplicacion(data)}>
                    <i className="pi pi-pencil text-black-500"></i>
                </span>
            )}
            {puedeEliminar && (
                <span className="cursor-pointer" onClick={() => deleteAplicacion(data)}>
                    <i className="pi pi-trash text-primary-500"></i>
                </span>
            )}
        </div>
    );

    const header = (
        <div className="flex flex-column sm:flex-row sm:justify-content-between gap-2">
            <div className="w-full sm:w-auto">{puedeCrear && <Button label="Nuevo" icon="pi pi-plus" raised onClick={handleNuevo} size="small" className="w-full sm:w-auto" />}</div>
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
                                <i className="pi pi-th-large text-primary-500 text-xl mr-2"></i>
                                <span>Listado aplicaciones</span>
                            </span>
                        </div>
                        <div className="col-12">{header}</div>
                        <div className="col-12">
                            <DataTable value={aplicaciones} dataKey="id" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                                <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')}></Column>
                                <Column field="nombre" header="Aplicación" body={createGenericBodyTemplate('nombre')} sortable></Column>
                                <Column field="empresa" header="Empresa" body={createGenericBodyTemplate('empresa')} sortable></Column>
                                <Column field="estado" header="Estado" body={estadoBodyTemplate}></Column>
                                <Column body={accionBodyTemplate} headerStyle={{ minWidth: '10rem' }}></Column>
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

                        <Dialog
                            visible={aplicacionDialog}
                            style={{ width: '450px' }}
                            header={selectedAplicacionId > 0 ? 'Editar aplicación' : 'Crear aplicación'}
                            className="p-fluid"
                            // footer={aplicacionDialogFooter}
                            onHide={hideDialog}
                        >
                            <AplicacionDetail aplicacionId={selectedAplicacionId} onSave={loadAplicacion} onCancel={hideDialog} />
                        </Dialog>
                        <ConfirmDialog />
                    </div>
                </div>
            </div>
        </AuthGuard>
    );
};

export default AplicacionList;
