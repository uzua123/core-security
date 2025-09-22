/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, DataTableSortEvent, SortOrder } from 'primereact/datatable';
import { Dialog } from 'primereact/dialog';
import { InputText } from 'primereact/inputtext';
import React, { useEffect, useState } from 'react';
import { Badge } from 'primereact/badge';
import { ConfirmDialog, confirmDialog } from 'primereact/confirmdialog';

// Interfaces
import { EmpresaPaginated } from '../interfaces/empresa.interface';

// Service
import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import AuthGuard from '@/app/guards/AuthGuard';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { useDeleteEmpresa, useEmpresas } from '../hooks/empresa.hook';
import { useToast } from '@/app/shared/hooks/core/toast.hook';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import EmpresaDetail from './empresa-detail';

const EmpresaList = () => {
    const route = MODULE_ROUTES.CONFIG.EMPRESAS;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);
    const { showWarning } = useToast();

    const [totalRecords, setTotalRecords] = useState<number>(0);
    const [first, setFirst] = useState<number>(0);
    const [rows, setRows] = useState<number>(10);
    const [currentPage, setCurrentPage] = useState<number>(1);
    const [sortField, setSortField] = useState<string>('');
    const [sortOrder, setSortOrder] = useState<SortOrder>(1);
    const [textSearch, setTextSearch] = useState<string>('');
    const debouncedSearch = useDebouncedValue(textSearch, 500);

    const [empresas, setEmpresas] = useState<EmpresaPaginated[]>([]);
    const [empresaDialog, setEmpresaDialog] = useState<boolean>(false);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);

    // Para controlar la primera carga
    const [firstLoad, setFirstLoad] = useState<boolean>(true);
    const { data, isLoading, refetch } = useEmpresas(
        {
            pageNumber: currentPage,
            pageSize: rows,
            sortField,
            sortOrder: sortOrder as number,
            textSearch: debouncedSearch
        },
        firstLoad
    );

    useEffect(() => {
        if (firstLoad && !isLoading && data) {
            setEmpresas(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setEmpresas(data.data.items);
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
    }, [currentPage, rows, sortField, sortOrder]);

    const loadEmpresa = () => {
        refetch();
        setEmpresaDialog(false);
    };

    const handleNuevo = () => {
        setSelectedEmpresaId(0);
        setEmpresaDialog(true);
    };

    const deleteMutation = useDeleteEmpresa();

    const editEmpresa = (empresaData: EmpresaPaginated) => {
        if (!puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }
        setSelectedEmpresaId(empresaData.id);
        setEmpresaDialog(true);
    };

    const deleteEmpresa = (empresaData: EmpresaPaginated) => {
        if (!puedeEliminar) {
            showWarning('No tienes permiso para eliminar.', 'Acceso denegado');
            return;
        }
        showConfirm(empresaData.id);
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
        setSelectedEmpresaId(0);
        setEmpresaDialog(false);
    };

    // Templates
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];
    const estadoBodyTemplate = (rowData: EmpresaPaginated) => <Badge value={rowData.nombreEstado} severity={rowData.estado ? 'success' : 'danger'} />;
    const accionBodyTemplate = (rowData: EmpresaPaginated) => (
        <div className="flex align-items-center justify-content-center gap-2">
            {puedeEditar && (
                <span className="cursor-pointer" onClick={() => editEmpresa(rowData)}>
                    <i className="pi pi-pencil text-black-500"></i>
                </span>
            )}
            {puedeEliminar && (
                <span className="cursor-pointer" onClick={() => deleteEmpresa(rowData)}>
                    <i className="pi pi-trash text-primary-500"></i>
                </span>
            )}
        </div>
    );

    const header = (
        <div className="flex flex-column sm:flex-row sm:justify-content-between gap-2">
            <div className="w-full sm:w-auto">{puedeCrear && <Button label="Nuevo" icon="pi pi-plus" className="w-full sm:w-auto" onClick={handleNuevo} raised size="small" />}</div>
            <span className="p-input-icon-left w-full sm:w-auto">
                <i className="pi pi-search" />
                <InputText placeholder="Buscar" value={textSearch} onChange={(e) => setTextSearch(e.target.value)} className="w-full sm:w-20rem" />
            </span>
        </div>
    );

    const onSortHandler = (e: DataTableSortEvent) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
    };

    return (
        <AuthGuard requiredPath={route}>
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-building text-primary-500 text-xl mr-2"></i>
                                <span>Listado empresas</span>
                            </span>
                        </div>
                        <div className="col-12">{header}</div>
                        <div className="col-12">
                            <DataTable value={empresas} dataKey="id" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                                <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')} />
                                <Column field="razonSocial" header="Razón Social" body={createGenericBodyTemplate('razonSocial')} sortable />
                                <Column field="estado" header="Estado" body={estadoBodyTemplate} headerStyle={{ textAlign: 'center' }} />
                                <Column body={accionBodyTemplate} headerStyle={{ minWidth: '10rem', textAlign: 'center' }} />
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
                            visible={empresaDialog}
                            style={{ width: '450px' }}
                            header={selectedEmpresaId > 0 ? 'Editar empresa' : 'Crear empresa'}
                            modal
                            className="p-fluid"
                            // footer={empresaDialogFooter}
                            onHide={hideDialog}
                        >
                            <EmpresaDetail empresaId={selectedEmpresaId} onSave={loadEmpresa} onCancel={hideDialog} />
                        </Dialog>
                        <ConfirmDialog />
                    </div>
                </div>
            </div>
        </AuthGuard>
    );
};

export default EmpresaList;
