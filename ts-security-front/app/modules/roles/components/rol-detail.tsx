/* eslint-disable @next/next/no-img-element */
'use client';

import { Button } from 'primereact/button';
import React, { useContext, useEffect, useState } from 'react';
import { confirmDialog, ConfirmDialog } from 'primereact/confirmdialog';
import { Dropdown } from 'primereact/dropdown';
import { useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';

import { useForm, Controller, Resolver, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { ProgressBar } from 'primereact/progressbar';
import { useDeleteRol, useRolTreeNodeByEmpresa } from '../hooks/rol.hook';
import { RolTreeNode, RolTreeNodeRequest, RolTreeNodeResponse } from '../interfaces/rol.interface';
import RolForm from './rol-form';
import RolAplicacionesAsignadasList from './rol-aplicaciones-asignadas-list';
import { TreeTable } from 'primereact/treetable';
import { Column } from 'primereact/column';
import { useToast } from '@/app/shared/hooks/core/toast.hook';
import { Skeleton } from 'primereact/skeleton';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const RolDetail = () => {
    const route = MODULE_ROUTES.CONFIG.ACCIONES;
    const { puedeBuscar } = usePermisos(route);

    const { showError } = useToast();

    const { layoutConfig } = useContext(LayoutContext);
    var emptyRolTreeNodeRequest: RolTreeNodeRequest = {
        empresaId: 0
    };

    const [esVerAccionDetalle, setEsVerAccionDetalle] = useState<boolean>(false);
    const [esVerResultado, setEsVerResultado] = useState<boolean>(false);
    const [isCargandoDetalle, setIsCargandoDetalle] = useState(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [asignacionMenuRolRequest, setRolTreeNodeRequest] = useState<RolTreeNodeRequest>(emptyRolTreeNodeRequest);
    const [rolTreeNode, setRolTreeNode] = useState<RolTreeNodeResponse[]>([]);
    const [selectedTreeNode, setSelectedTreeNode] = useState<RolTreeNode>({} as RolTreeNode);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);

    const [firstLoad, setFirstLoad] = useState(true);
    const { isFetching: isFetchingRolTreeNode, refetch: refetchRolTreeNode } = useRolTreeNodeByEmpresa(selectedEmpresaId, false);

    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);
    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setEmpresas(dataEmpresas.data);
            setFirstLoad(false);
        }
    }, [dataEmpresas]);

    useEffect(() => {
        if (!empresas || !layoutConfig?.empresa?.id) return;
        const empresaValida = empresas.some((e) => e.id === layoutConfig?.empresa?.id);
        const nuevaEmpresaId = empresaValida ? (layoutConfig?.empresa?.id as number) : 0;
        setSelectedEmpresaId(nuevaEmpresaId);
        reset({
            empresaId: nuevaEmpresaId
        });
        setRolTreeNodeRequest({
            empresaId: nuevaEmpresaId
        });
    }, [empresas, layoutConfig?.empresa?.id]);

    // React Hook Form setup
    const {
        control,
        handleSubmit,
        reset,
        setValue,
        trigger,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as Resolver<FormData>,
        defaultValues: {
            empresaId: 0
        }
    });

    // Manejar envío del formulario
    const handleBuscar: SubmitHandler<FormData> = async (data) => {
        const empresa = empresas.find((e) => e.id === data.empresaId);

        if (empresa) {
            setSelectedTreeNode({
                empresaId: empresa.id,
                empresaNombre: empresa.descripcion,
                rolId: 0,
                rolNombre: ''
            });
            setEsVerAccionDetalle(false);
            loadRecursosNodeTree();
        }
    };

    const loadRecursosNodeTree = async () => {
        try {
            const res = await refetchRolTreeNode();
            if (res?.data?.isSuccess) {
                setEsVerResultado(true);
                setRolTreeNode(res.data.data as any);
            }
        } catch (error) {
            showError('No se pudo cargar el árbol de menús');
        } finally {
        }
    };

    const handleSave = async () => {
        await loadRecursosNodeTree();
    };

    const [selectedNodeKey, setSelectedNodeKey] = useState<string>('');

    const deleteMutation = useDeleteRol();
    const createGenericBodyTemplate = (data: any) => {
        return (
            <>
                <span className="cursor-pointer">
                    <i className={`pi ${data.icon} text-black-500`}></i>
                </span>
                <span className="ml-2">{data.label}</span>
            </>
        );
    };

    const actionTemplate = (data: any) => {
        return (
            <div className="flex items-center gap-2">
                {data.key === 'root' && (
                    <span className="cursor-pointer" onClick={(e) => handleNuevo(e, data)}>
                        <i className="pi pi-plus text-primary-500"></i>
                    </span>
                )}
                {data.key !== 'root' && (
                    <>
                        <span className="cursor-pointer" onClick={(e) => handleEditar(e, data)}>
                            <i className="pi pi-pencil text-black-500"></i>
                        </span>
                        <span className="cursor-pointer" onClick={() => handleEliminar(data)}>
                            <i className="pi pi-trash text-red-500"></i>
                        </span>
                    </>
                )}
            </div>
        );
    };

    const handleSelectionChange = (e: any) => {
        const isActionButton = e.originalEvent?.target?.closest('.action-button');

        if (!isActionButton) {
            setEsVerAccionDetalle(false);
        }

        setSelectedNodeKey(e.value);
    };

    const handleNuevo = (event: any, data: any) => {
        event.stopPropagation();

        setSelectedNodeKey(data.key);
        setEsVerAccionDetalle(true);
        const recursoTreeNodeSeleccionado: RolTreeNode = {
            ...selectedTreeNode,
            rolId: 0,
            rolNombre: ''
        };
        setSelectedTreeNode(recursoTreeNodeSeleccionado);

        setIsCargandoDetalle(true);
        setTimeout(() => {
            setIsCargandoDetalle(false);
        }, 300);
    };

    const handleEditar = (event: any, data: any) => {
        event.stopPropagation();

        setSelectedNodeKey(data.key);
        setEsVerAccionDetalle(true);
        const recursoTreeNodeSeleccionado: RolTreeNode = {
            ...selectedTreeNode,
            rolId: data.data,
            rolNombre: ''
        };

        setIsCargandoDetalle(true);
        setSelectedTreeNode(recursoTreeNodeSeleccionado);
        setTimeout(() => {
            setIsCargandoDetalle(false);
        }, 300);
    };

    const handleEliminar = async (data: any) => {
        showConfirm(data.data);
    };

    const showConfirm = async (id: number) => {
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
                    onSuccess: async (resp) => {
                        if (resp.isSuccess) {
                            await loadRecursosNodeTree();
                            setEsVerAccionDetalle(false);
                        }
                    }
                });
            }
        });
    };

    return (
        <>
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-id-card text-primary-500 text-xl mr-2"></i>
                                Roles - Búsqueda
                            </span>
                        </div>
                        <form onSubmit={handleSubmit(handleBuscar)}>
                            <div className="col-12">
                                <div className="formgrid grid">
                                    <div className="field col-12 md:col-3 p-fluid">
                                        <label htmlFor="empresaId">Empresa</label>
                                        <Controller
                                            name="empresaId"
                                            control={control}
                                            render={({ field }) => (
                                                <Dropdown
                                                    id="empresaId"
                                                    value={field.value}
                                                    options={empresas}
                                                    optionLabel="descripcion"
                                                    optionValue="id"
                                                    onChange={(e) => {
                                                        const newValue = e.value;
                                                        if (!newValue) {
                                                            setValue('empresaId', 0);
                                                            setSelectedEmpresaId(0);
                                                            setRolTreeNodeRequest((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0, rolId: 0 }));
                                                        } else {
                                                            setValue('empresaId', newValue);
                                                            setSelectedEmpresaId(newValue);
                                                            setRolTreeNodeRequest((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0, rolId: 0 }));
                                                        }
                                                        trigger('empresaId');
                                                    }}
                                                    placeholder="Seleccione"
                                                    filter
                                                    showClear
                                                />
                                            )}
                                        />
                                        {errors.empresaId && <small className="p-error">{errors.empresaId.message}</small>}
                                    </div>
                                    <div className="field col-12 md:col-3">
                                        <label htmlFor=""></label>
                                        <div className="flex align-items-end mt-2">
                                            <Button type="submit" label="Buscar" raised disabled={isFetchingRolTreeNode} size="small" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </form>
                    </div>
                    {isFetchingRolTreeNode && <ProgressBar mode="indeterminate" style={{ height: '6px' }} />}
                </div>
                {esVerResultado && (
                    <div className="col-12">
                        <div className="card shadow-2">
                            <div className="grid">
                                <div className="col-12">
                                    <div className="p-panel">
                                        <div className="p-panel-header myapp-bg-secondary-panel ">
                                            <span className="text-lg font-medium font-bold">Administrar roles</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-secondary">
                                            <div className="pb-2 flex flex-col md:flex-row justify-between items-start md:items-center gap-3">
                                                <div>
                                                    <div className="text-lg font-medium">
                                                        <span className="opacity-80">Empresa:</span> <span className="font-bold">{selectedTreeNode.empresaNombre}</span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div className="col-12 md:col-6">
                                    <div className="p-panel">
                                        <div className="p-panel-header myapp-bg-primary-panel ">
                                            <span className="text-lg font-medium font-bold">LIstado roles</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-primary">
                                            {rolTreeNode?.length > 0 ? (
                                                <TreeTable 
                                                value={rolTreeNode} 
                                                tableStyle={{ minWidth: '100%' }} 
                                                selectionMode="single" 
                                                selectionKeys={selectedNodeKey} onSelectionChange={handleSelectionChange}>
                                                    <Column body={createGenericBodyTemplate} expander></Column>
                                                    <Column body={actionTemplate} headerClassName="w-5rem" />
                                                </TreeTable>
                                            ) : (
                                                <p className="text-sm text-gray-600 italic mt-4">No se encontraron registros.</p>
                                            )}
                                        </div>
                                    </div>
                                </div>
                                {esVerAccionDetalle && (
                                    <div className="col-12 md:col-6">
                                        <div className="p-panel">
                                            <div className="p-panel-header myapp-bg-primary-panel">
                                                <span className="text-lg font-medium font-bold">Detalle rol</span>
                                            </div>
                                            <div className="p-panel-content myapp-border-primary">
                                                {isCargandoDetalle ? (
                                                    <div className="grid">
                                                        <div className="col-12">
                                                            <div className="p-fluid">
                                                                <div className="formgrid grid">
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                </div>
                                                                <div className="formgrid grid">
                                                                    <div className="field col">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="3rem" />
                                                                    </div>
                                                                </div>
                                                                <div className="formgrid grid">
                                                                    <div className="field col">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="3rem" />
                                                                    </div>
                                                                </div>
                                                                <div className="formgrid grid">
                                                                    <div className="field col">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <div className="flex align-items-center mt-3">
                                                                            <Skeleton width="20px" height="20px" className="mr-2" />
                                                                            <Skeleton width="60px" height="1rem" />
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div className="col-12">
                                                                <div className="col-12 flex justify-content-end mt-2">
                                                                    <Skeleton width="120px" height="36px" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                ) : (
                                                    <RolForm empresaId={selectedTreeNode.empresaId} rolId={selectedTreeNode.rolId} onSave={handleSave}></RolForm>
                                                )}
                                            </div>
                                        </div>

                                        {selectedTreeNode.rolId > 0 ? (
                                            <div className="p-panel mt-2">
                                                <div className="p-panel-header myapp-bg-primary-panel">
                                                    <span className="text-lg font-medium font-bold">Aplicaciones asignadas</span>
                                                </div>
                                                <div className="p-panel-content myapp-border-primary">
                                                    {isCargandoDetalle ? (
                                                        <div className="flex flex-column gap-2">
                                                            {[...Array(5)].map((_, i) => (
                                                                <Skeleton key={i} width="100%" height="2rem" />
                                                            ))}
                                                        </div>
                                                    ) : (
                                                        <RolAplicacionesAsignadasList rolId={selectedTreeNode.rolId}></RolAplicacionesAsignadasList>
                                                    )}
                                                </div>
                                            </div>
                                        ) : (
                                            <div></div>
                                        )}
                                    </div>
                                )}
                            </div>
                        </div>
                    </div>
                )}
            </div>
            <ConfirmDialog />
        </>
    );
};

export default RolDetail;
