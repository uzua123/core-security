/* eslint-disable @next/next/no-img-element */
'use client';

import { Button } from 'primereact/button';
import React, { useContext, useEffect, useState } from 'react';
import { confirmDialog, ConfirmDialog } from 'primereact/confirmdialog';
import { Dropdown } from 'primereact/dropdown';
import { useAplicacionesByEmpresa, useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';

import { useForm, Controller, Resolver, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { ProgressBar } from 'primereact/progressbar';
import AccionForm from './accion-form';
import { AccionTreeNode, RecursoAccionTreeNodeByAplicacion, AccionTreeNodeRequest } from '../interfaces/accion.interface';
import { useDeleteAccion, useRecursoAccionesTreeNodeByAplicacion } from '../hooks/accion.hook';
import { useToast } from '@/app/shared/hooks/core/toast.hook';
import { TreeTable } from 'primereact/treetable';
import { Column } from 'primereact/column';
import { Skeleton } from 'primereact/skeleton';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida'),
    aplicacionId: yup.number().positive('Seleccione una aplicación válida').required('La aplicación es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const AccionDetail = () => {
    const route = MODULE_ROUTES.CONFIG.ACCIONES;
    const { puedeBuscar } = usePermisos(route);
    const { showError } = useToast();

    const { layoutConfig } = useContext(LayoutContext);
    var emptyAccionTreeNodeRequest: AccionTreeNodeRequest = {
        empresaId: 0,
        aplicacionId: 0
    };

    const [esVerAccionDetalle, setEsVerAccionDetalle] = useState<boolean>(false);
    const [esVerResultado, setEsVerResultado] = useState<boolean>(false);
    const [isCargandoDetalle, setIsCargandoDetalle] = useState(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicaciones, setAplicaciones] = useState<SelectOption[]>([]);
    const [accionTreeNodeRequest, setAccionTreeNodeRequest] = useState<AccionTreeNodeRequest>(emptyAccionTreeNodeRequest);
    const [recursoTreeNode, setRecursoTreeNode] = useState<RecursoAccionTreeNodeByAplicacion[]>([]);
    const [selectedTreeNode, setSelectedTreeNode] = useState<AccionTreeNode>({} as AccionTreeNode);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { refetch: fetchAplicaciones } = useAplicacionesByEmpresa(selectedEmpresaId, false);

    const [selectedAplicacionId, setSelectedAplicacionId] = useState<number>(0);

    const [firstLoad, setFirstLoad] = useState(true);
    const { isFetching: isFetchingRecursoTreeNode, refetch: refetchRecursoTreeNode } = useRecursoAccionesTreeNodeByAplicacion(selectedAplicacionId, false);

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
            empresaId: nuevaEmpresaId,
            aplicacionId: 0
        });
        setAccionTreeNodeRequest({
            empresaId: nuevaEmpresaId,
            aplicacionId: 0
        });
    }, [empresas, layoutConfig?.empresa?.id]);

    // Cargar menús estáticos
    useEffect(() => {
        if (selectedEmpresaId > 0) {
            loadAplicaciones();
        } else {
            setAplicaciones([]);
        }
    }, [selectedEmpresaId]);

    const loadAplicaciones = async () => {
        setAplicaciones([]);
        const result = await fetchAplicaciones();
        if (result.data?.isSuccess) {
            setAplicaciones(result.data.data);
        }
    };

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
            empresaId: 0,
            aplicacionId: 0
        }
    });

    // Manejar envío del formulario
    const handleBuscar: SubmitHandler<FormData> = async (data) => {
        const empresa = empresas.find((e) => e.id === data.empresaId);
        const aplicacion = aplicaciones.find((a) => a.id === data.aplicacionId);

        if (empresa && aplicacion) {
            setSelectedTreeNode({
                empresaId: empresa.id,
                empresaNombre: empresa.descripcion,
                aplicacionId: aplicacion.id,
                aplicacionNombre: aplicacion.descripcion,
                recursoId: 0,
                accionId: 0
            });
            loadRecursosNodeTree();
        }
        setEsVerAccionDetalle(false);
    };

    const loadRecursosNodeTree = async () => {
        try {
            const res = await refetchRecursoTreeNode();
            if (res?.data?.isSuccess) {
                setEsVerResultado(true);
                setRecursoTreeNode(res.data.data);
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

    const deleteMutation = useDeleteAccion();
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
                {data.key !== 'root' && !data.key.includes('accion') && (
                    <span className="cursor-pointer" onClick={(e) => handleNuevo(e, data)}>
                        <i className="pi pi-plus text-primary-500"></i>
                    </span>
                )}
                {data.key !== 'root' && data.key.includes('accion') && (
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

    const handleNuevo = (event: any, data: any) => {
        event.stopPropagation();

        setSelectedNodeKey(data.key);
        setEsVerAccionDetalle(true);
        const recursoTreeNodeSeleccionado: AccionTreeNode = {
            ...selectedTreeNode,
            recursoId: data.data.recursoId as number,
            accionId: 0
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
        const recursoTreeNodeSeleccionado: AccionTreeNode = {
            ...selectedTreeNode,
            recursoId: data.data.recursoId as number,
            accionId: data.data.accionId as number
        };

        setIsCargandoDetalle(true);
        setSelectedTreeNode(recursoTreeNodeSeleccionado);
        setTimeout(() => {
            setIsCargandoDetalle(false);
        }, 300);
    };

    const handleEliminar = (data: any) => {
        showConfirm(data.data.accionId);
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

    const handleSelectionChange = (e: any) => {
        const isActionButton = e.originalEvent?.target?.closest('.action-button');

        if (!isActionButton) {
            setEsVerAccionDetalle(false);
        }

        setSelectedNodeKey(e.value);
    };

    return (
        <>
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-bolt text-primary-500 text-xl mr-2"></i>
                                <span>Acciones - Búsqueda</span>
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
                                                            setValue('aplicacionId', 0);
                                                            setSelectedEmpresaId(0);
                                                            setSelectedAplicacionId(0);
                                                            setAccionTreeNodeRequest((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0, rolId: 0 }));
                                                        } else {
                                                            setValue('empresaId', newValue);
                                                            setValue('aplicacionId', 0);
                                                            setSelectedEmpresaId(newValue);
                                                            setSelectedAplicacionId(0);
                                                            setAccionTreeNodeRequest((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0, rolId: 0 }));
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
                                    <div className="field col-12 md:col-3 p-fluid">
                                        <label htmlFor="aplicacionId">Aplicación</label>
                                        <Controller
                                            name="aplicacionId"
                                            control={control}
                                            render={({ field }) => (
                                                <Dropdown
                                                    key={field.value}
                                                    id="aplicacionId"
                                                    value={field.value}
                                                    options={aplicaciones}
                                                    optionLabel="descripcion"
                                                    optionValue="id"
                                                    onChange={(e) => {
                                                        const newValue = e.value;
                                                        if (!newValue) {
                                                            setValue('aplicacionId', 0);
                                                            setSelectedAplicacionId(0);
                                                            setAccionTreeNodeRequest((prev) => ({ ...prev, aplicacionId: 0, rolId: 0 }));
                                                        } else {
                                                            setValue('aplicacionId', newValue);
                                                            setSelectedAplicacionId(newValue);
                                                            setAccionTreeNodeRequest((prev) => ({ ...prev, aplicacionId: newValue, rolId: 0 }));
                                                        }
                                                        trigger('aplicacionId');
                                                    }}
                                                    placeholder="Seleccione"
                                                    filter
                                                    showClear
                                                />
                                            )}
                                        />
                                        {errors.aplicacionId && <small className="p-error">{errors.aplicacionId.message}</small>}
                                    </div>
                                    <div className="field col-12 md:col-3">
                                        <label htmlFor=""></label>
                                        <div className="flex align-items-end mt-2">
                                            <Button type="submit" label="Buscar" raised disabled={isFetchingRecursoTreeNode} size="small" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </form>
                    </div>
                    {isFetchingRecursoTreeNode && <ProgressBar mode="indeterminate" style={{ height: '6px' }} />}
                </div>
                {esVerResultado && (
                    <div className="col-12">
                        <div className="card shadow-2">
                            <div className="grid">
                                <div className="col-12">
                                    <div className="p-panel">
                                        <div className="p-panel-header myapp-bg-secondary-panel ">
                                            <span className="text-lg font-medium font-bold">Administrar acciones</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-secondary">
                                            <div className="pb-2 flex flex-col md:flex-row justify-between items-start md:items-center gap-3">
                                                <div>
                                                    <div className="text-lg font-medium">
                                                        <span className="opacity-80">Empresa:</span> <span className="font-bold">{selectedTreeNode.empresaNombre}</span>
                                                    </div>
                                                    <div className="text-lg font-medium mt-3">
                                                        <span className="opacity-80">Aplicación:</span> <span className="font-bold">{selectedTreeNode.aplicacionNombre}</span>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div className="col-12 md:col-6">
                                    <div className="p-panel">
                                        <div className="p-panel-header myapp-bg-primary-panel ">
                                            <span className="text-lg font-medium font-bold">Recursos</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-primary">
                                            {recursoTreeNode?.length > 0 ? (
                                                <TreeTable value={recursoTreeNode} tableStyle={{ minWidth: '100%' }} selectionMode="single" selectionKeys={selectedNodeKey} onSelectionChange={handleSelectionChange}>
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
                                                <span className="text-lg font-medium font-bold">Acción detalle</span>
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
                                                                    <div className="field col-12 md:col-6 p-fluid"></div>
                                                                    <div className="field col-12 md:col-12 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="40%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                    <div className="field col-12 md:col-4 p-fluid">
                                                                        <Skeleton width="40%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                </div>
                                                                <div className="col-12 flex justify-content-end mt-2">
                                                                    <Skeleton width="120px" height="36px" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                ) : (
                                                    <AccionForm accionId={selectedTreeNode.accionId} recursoId={selectedTreeNode.recursoId} onSave={handleSave}></AccionForm>
                                                )}
                                            </div>
                                        </div>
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

export default AccionDetail;
