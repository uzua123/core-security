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
import { RecursoTreeNode, RecursoTreeNodeByAplicacion, RecursoTreeNodeRequest } from '../interfaces/recurso.interface';
import { useDeleteRecurso, useRecursoTreeNodeByAplicacion } from '../hooks/recurso.hook';
import RecursoForm from './recurso-form';
import { useRouter } from 'next/navigation';
import { Skeleton } from 'primereact/skeleton';
import { TreeTable } from 'primereact/treetable';
import { Column } from 'primereact/column';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida'),
    aplicacionId: yup.number().positive('Seleccione una aplicación válida').required('La aplicación es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const RecursoDetail = () => {
    const router = useRouter();

    const route = MODULE_ROUTES.CONFIG.ACCIONES;
    const { puedeBuscar } = usePermisos(route);
    const { showError, showWarning } = useToast();

    const { layoutConfig } = useContext(LayoutContext);
    var emptyRecursoTreeNodeRequest: RecursoTreeNodeRequest = {
        empresaId: 0,
        aplicacionId: 0
    };

    const [isVerResultado, setIsVerResultado] = useState<boolean>(false);
    const [isVerAccionDetalle, setIsVerAccionDetalle] = useState<boolean>(false);
    const [isCargandoDetalle, setIsCargandoDetalle] = useState(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicaciones, setAplicaciones] = useState<SelectOption[]>([]);
    const [recursoTreeNodeRequest, setRecursoTreeNodeRequest] = useState<RecursoTreeNodeRequest>(emptyRecursoTreeNodeRequest);
    const [recursoTreeNode, setRecursoTreeNode] = useState<RecursoTreeNodeByAplicacion[]>([]);
    const [selectedTreeNode, setSelectedTreeNode] = useState<RecursoTreeNode>({} as RecursoTreeNode);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { refetch: fetchAplicaciones } = useAplicacionesByEmpresa(selectedEmpresaId, false);

    const [selectedAplicacionId, setSelectedAplicacionId] = useState<number>(0);

    const [firstLoad, setFirstLoad] = useState(true);
    const { isFetching: isFetchingRecursoTreeNode, refetch: refetchRecursoTreeNode } = useRecursoTreeNodeByAplicacion(selectedAplicacionId, false);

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
        setRecursoTreeNodeRequest({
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
            const dataAplicaciones = result.data.data;
            setAplicaciones(dataAplicaciones);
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
                recursoPadreId: 0
            });
            setIsVerAccionDetalle(false);
            loadRecursosNodeTree();
        }
    };

    const loadRecursosNodeTree = async () => {
        try {
            const res = await refetchRecursoTreeNode();
            if (res?.data?.isSuccess) {
                setIsVerResultado(true);
                setRecursoTreeNode(res.data.data as any);
            }
        } catch (error) {
            showError('No se pudo cargar el árbol de recursos');
        } finally {
            
        }
    };

    const handleCancelar = () => {
        router.push('/pages/recursos');
    };

    const handleSave = async () => {
        await loadRecursosNodeTree();
    };

    const [selectedNodeKey, setSelectedNodeKey] = useState<string>('');

    const deleteMutation = useDeleteRecurso();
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
                <span className="cursor-pointer" onClick={(e) => handleNuevo(e, data)}>
                    <i className="pi pi-plus text-primary-500"></i>
                </span>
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

    const handleNuevo = (event: any, data: any) => {
        event.stopPropagation();

        setIsVerAccionDetalle(true);
        const recursoTreeNodeSeleccionado: RecursoTreeNode = {
            ...selectedTreeNode,
            recursoId: 0,
            recursoPadreId: data.data.recursoId
        };

        setSelectedTreeNode(recursoTreeNodeSeleccionado);

        setIsCargandoDetalle(true);
        setSelectedNodeKey(data.key);
        setTimeout(() => {
            setIsCargandoDetalle(false);
        }, 500);
    };

    const handleEditar = (event: any, data: any) => {
        event.stopPropagation();
        setIsVerAccionDetalle(true);
        const recursoTreeNodeSeleccionado: RecursoTreeNode = {
            ...selectedTreeNode,
            recursoId: data.data.recursoId,
            recursoPadreId: data.data.recursoPadreId
        };

        setSelectedTreeNode(recursoTreeNodeSeleccionado);

        setIsCargandoDetalle(true);
        setSelectedNodeKey(data.key);
        setTimeout(() => {
            setIsCargandoDetalle(false);
        }, 500);
    };

    const handleEliminar = (data: any) => {
        const recursoTreeNodeSeleccionado: RecursoTreeNode = {
            ...selectedTreeNode,
            recursoId: data.data.recursoId,
            recursoPadreId: data.data.recursoPadreId
        };
        showConfirm(recursoTreeNodeSeleccionado.recursoId);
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
                            setIsVerAccionDetalle(false);
                        }
                    }
                });
            }
        });
    };

    const handleSelectionChange = (e: any) => {
        const isActionButton = e.originalEvent?.target?.closest('.action-button');

        if (!isActionButton) {
            setIsVerAccionDetalle(false);
        }

        setSelectedNodeKey(e.value);
    };

    return (
        <>
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="font-bold text-xl text-primary-900 mb-2">Búsqueda </span>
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
                                                            setRecursoTreeNodeRequest((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0, rolId: 0 }));
                                                        } else {
                                                            setValue('empresaId', newValue);
                                                            setValue('aplicacionId', 0);
                                                            setSelectedEmpresaId(newValue);
                                                            setSelectedAplicacionId(0);
                                                            setRecursoTreeNodeRequest((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0, rolId: 0 }));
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
                                                            setRecursoTreeNodeRequest((prev) => ({ ...prev, aplicacionId: 0, rolId: 0 }));
                                                        } else {
                                                            setValue('aplicacionId', newValue);
                                                            setSelectedAplicacionId(newValue);
                                                            setRecursoTreeNodeRequest((prev) => ({ ...prev, aplicacionId: newValue, rolId: 0 }));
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
                                            <Button type="submit" label="Buscar" raised disabled={isFetchingRecursoTreeNode} className="mr-2" size="small" />
                                            <Button type="button" label="Volver" outlined raised onClick={handleCancelar} size="small" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </form>
                    </div>
                    {isFetchingRecursoTreeNode && <ProgressBar mode="indeterminate" style={{ height: '6px' }} />}
                </div>
                {isVerResultado && (
                    <div className="col-12">
                        <div className="card shadow-2">
                            <div className="grid">
                                <div className="col-12">
                                    <div className="p-panel">
                                        <div className="p-panel-header myapp-bg-secondary-panel ">
                                            <span className="text-lg font-medium font-bold">Administrar recurso</span>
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
                                            <span className="text-lg font-medium font-bold">Recurso</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-primary">
                                            {recursoTreeNode?.length > 0 ? (
                                                <TreeTable value={recursoTreeNode} tableStyle={{ minWidth: '100%' }} selectionMode="single" selectionKeys={selectedNodeKey} onSelectionChange={handleSelectionChange}>
                                                    <Column field="nombre" header="" body={createGenericBodyTemplate} expander></Column>
                                                    <Column body={actionTemplate} headerClassName="w-5rem" />
                                                </TreeTable>
                                            ) : (
                                                <p className="text-sm text-gray-600 italic mt-4">No se encontraron registros.</p>
                                            )}
                                        </div>
                                    </div>
                                </div>
                                {isVerAccionDetalle && (
                                    <div className="col-12 md:col-6">
                                        <div className="p-panel">
                                            <div className="p-panel-header myapp-bg-primary-panel">
                                                <span className="text-lg font-medium font-bold">Detalle</span>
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
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                    <div className="field col-12 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="3rem" />
                                                                    </div>
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="40%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <Skeleton height="2.5rem" />
                                                                    </div>
                                                                    <div className="field col-12 md:col-6 p-fluid">
                                                                        <Skeleton width="30%" height="1rem" className="mb-2" />
                                                                        <div className="flex align-items-center mt-3">
                                                                            <Skeleton width="20px" height="20px" className="mr-2" />
                                                                            <Skeleton width="60px" height="1rem" />
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div className="col-12 flex justify-content-end mt-2">
                                                                    <Skeleton width="120px" height="36px" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                ) : (
                                                    <RecursoForm aplicacionId={selectedTreeNode.aplicacionId} recursoId={selectedTreeNode.recursoId} recursoPadreId={selectedTreeNode.recursoPadreId} onSave={handleSave} />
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

export default RecursoDetail;
