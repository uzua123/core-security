/* eslint-disable @next/next/no-img-element */
'use client';
import React, { useContext, useEffect, useState } from 'react';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, SortOrder } from 'primereact/datatable';
import { Dialog } from 'primereact/dialog';
import { InputText } from 'primereact/inputtext';

import { ConfirmDialog, confirmDialog } from 'primereact/confirmdialog';
import { Badge } from 'primereact/badge';
import { useRouter } from 'next/navigation';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import { useDeleteUsuario, useUsuarioEnviarCorreoBienvenida, useUsuarios } from '../hooks/usuario.hook';
import { useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import { LayoutContext } from '@/layout/context/layoutcontext';
import AuthGuard from '@/app/guards/AuthGuard';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { Tooltip } from 'primereact/tooltip';
import { useToast } from '@/app/shared/hooks/core/toast.hook';
import UsuarioDetail from './usuario-detail';
import { UsuarioPaginated } from '../interface/usuario.interface';

const UsuarioList = () => {
    const route = MODULE_ROUTES.CONFIG.USUARIOS;
    const { puedeCrear, puedeEditar, puedeEliminar, puedeVerRestriccionAcceso } = usePermisos(route);

    const { showSuccess, showError, showWarning } = useToast();

    const { layoutConfig } = useContext(LayoutContext);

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

    // Estados
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [usuarios, setUsuarios] = useState<UsuarioPaginated[]>([]);
    const [usuarioDialog, setUsuarioDialog] = useState<boolean>(false);
    const [selectedUsuarioId, setSelectedUsuarioId] = useState<number>(0);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState<boolean>(true);
    const { data, isLoading, refetch } = useUsuarios(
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
            setUsuarios(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setUsuarios(data.data.items);
            setTotalRecords(data.data.totalCount);
        }
    }, [data]);

    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);
    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setEmpresas(dataEmpresas.data);
        }
    }, [dataEmpresas, isLoadingEmpresas]);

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

    const router = useRouter();

    // Abrir diálogo
    const handleNuevo = () => {
        setSelectedUsuarioId(0);
        setUsuarioDialog(true);
    };

    const loadUsuario = () => {
        refetch();
        setUsuarioDialog(false);
    };

    const deleteMutation = useDeleteUsuario();

    const mutationEnviarCorreo = useUsuarioEnviarCorreoBienvenida();
    const handleReenviarCorreo = (data: UsuarioPaginated) => {
        confirmDialog({
            message: `¿Estás seguro de reenviar el correo de bienvenida a ${data.nombreCompleto}?`,
            header: 'Confirmar reenvío',
            icon: 'pi pi-envelope',
            acceptLabel: 'Sí, reenviar',
            rejectLabel: 'Cancelar',
            acceptClassName: 'p-button-raised',
            rejectClassName: 'p-button-secondary p-button-outlined p-button-raised',
            accept: () => {
                mutationEnviarCorreo.mutate({ usuarioId: data.id });
            }
        });
    };

    const handleRestriccionAccesso = (data: UsuarioPaginated) => {
        const id = data.id;

        if (!puedeVerRestriccionAcceso) {
            showWarning('No tienes permiso para ver restricción de acceso.', 'Acceso denegado');
            return;
        }

        router.push(MODULE_ROUTES.CONFIG.USUARIOS_RESTRICC_ACCESOS.replace('{id}', id.toString()));
    };

    const handleEditUsuario = (data: UsuarioPaginated) => {
        if (!puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }
        setSelectedUsuarioId(data.id);
        setUsuarioDialog(true);
    };

    const handleDeleteUsuario = (data: UsuarioPaginated) => {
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
        setSelectedUsuarioId(0);
        setUsuarioDialog(false);
    };

    const onSortHandler = (e: any) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
        setSortOrderNumber(e.sortOrder as number);
    };

    // Plantillas de tabla
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    const estadoBodyTemplate = (rowData: UsuarioPaginated) => (
        <span className="flex align-items-center justify-content-start">
            <Badge value={rowData.nombreEstado} severity={rowData.estado ? 'success' : 'danger'} />
        </span>
    );
    const mfaHabilitadoBodyTemplate = (rowData: UsuarioPaginated) => (
        <span className="flex align-items-center justify-content-start">
            <span className="ml-2">{rowData.usarMFA ? 'Sí' : 'No'}</span>
        </span>
    );

    const accionBodyTemplate = (rowData: UsuarioPaginated) => (
        <div className="flex items-center gap-2">
            <span className="cursor-pointer" onClick={() => handleReenviarCorreo(rowData)} data-pr-tooltip="Reenviar correo">
                <i className="pi pi-send text-blue-500"></i>
            </span>
            {puedeVerRestriccionAcceso && (
                <span className="cursor-pointer" onClick={() => handleRestriccionAccesso(rowData)} data-pr-tooltip="Ver restricción de acceso">
                    <i className="pi pi-ban text-red-500"></i>
                </span>
            )}
            {puedeEditar && (
                <span className="cursor-pointer" onClick={() => handleEditUsuario(rowData)} data-pr-tooltip="Editar usuario">
                    <i className="pi pi-pencil text-black-500"></i>
                </span>
            )}
            {puedeEliminar && (
                <span className="cursor-pointer" onClick={() => handleDeleteUsuario(rowData)} data-pr-tooltip="Eliminar usuario">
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
                        <div className="my-2 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-users text-primary-500 text-xl mr-2"></i>
                                <span>Listado usuarios</span>
                            </span>
                        </div>
                        <div className="col-12">{header}</div>
                        <div className="col-12">
                            <Tooltip target="[data-pr-tooltip]" position="top" showDelay={500} />
                            <DataTable value={usuarios} dataKey="id" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                                <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')}></Column>
                                <Column field="nombreCompleto" header="Nombre completo" body={createGenericBodyTemplate('nombreCompleto')} sortable></Column>
                                <Column field="empresa" header="Empresa" body={createGenericBodyTemplate('empresa')} sortable></Column>
                                <Column field="correo" header="Correo" body={createGenericBodyTemplate('correo')}></Column>
                                <Column field="usarMFA" header="Usa MFA" body={mfaHabilitadoBodyTemplate}></Column>
                                <Column field="tipoMFA" header="Tipo MFA" body={createGenericBodyTemplate('tipoMFA')}></Column>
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
                            visible={usuarioDialog}
                            style={{ width: '650px' }}
                            header={selectedUsuarioId > 0 ? 'Modificar usuario' : 'Crear usuario'}
                            modal
                            className="p-fluid"
                            // footer={usuarioDialogFooter}
                            onHide={hideDialog}
                        >
                            <UsuarioDetail usuarioId={selectedUsuarioId} onSave={loadUsuario} onCancel={hideDialog} />
                        </Dialog>
                        <ConfirmDialog />
                    </div>
                </div>
            </div>
        </AuthGuard>
    );
};

export default UsuarioList;
