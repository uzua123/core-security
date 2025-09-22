/* eslint-disable @next/next/no-img-element */
'use client';

import { Button } from 'primereact/button';
import { Toast } from 'primereact/toast';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { ConfirmDialog } from 'primereact/confirmdialog';
import { Dropdown } from 'primereact/dropdown';
import { Tree, TreeEventNodeEvent } from 'primereact/tree';
import { useAplicacionesByEmpresa, useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';

// React Hook Form & Yup
import { useForm, Controller, Resolver, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

// Services
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { ProgressBar } from 'primereact/progressbar';
import { RecursoAccionTreeNodeByAplicacion } from '../../acciones/interfaces/accion.interface';
import { useRecursoAccionesTreeNodeByAplicacion } from '../../acciones/hooks/accion.hook';
import PermisoRolList from './permiso-rol-list';
import { PermisoTreeNode } from '../interfaces/permiso.interface';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida'),
    aplicacionId: yup.number().positive('Seleccione una aplicación válida').required('La aplicación es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const PermisoDetail = () => {
    const route = MODULE_ROUTES.CONFIG.ACCIONES;
    const { puedeBuscar } = usePermisos(route);

    const { layoutConfig } = useContext(LayoutContext);

    const toast = useRef<Toast>(null);
    const [esVerAccionDetalle, setEsVerAccionDetalle] = useState<boolean>(false);
    const [esVerResultado, setEsVerResultado] = useState<boolean>(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicaciones, setAplicaciones] = useState<SelectOption[]>([]);
    const [recursoTreeNode, setRecursoTreeNode] = useState<RecursoAccionTreeNodeByAplicacion[]>([]);
    const [selectedTreeNode, setSelectedTreeNode] = useState<PermisoTreeNode>({} as PermisoTreeNode);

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
    };

    const loadRecursosNodeTree = async () => {
        try {
            const res = await refetchRecursoTreeNode();
            if (res?.data?.isSuccess) {
                setEsVerResultado(true);
                setRecursoTreeNode(res.data.data);
            }
        } catch (error) {
            toast.current?.show({
                severity: 'error',
                summary: 'Error',
                detail: 'No se pudo cargar el árbol de menús'
            });
        } finally {
            setEsVerAccionDetalle(false);
        }
    };

    const [selectedNodeKey, setSelectedNodeKey] = useState<string>('');

    const onSelect = (event: TreeEventNodeEvent) => {
        const node = event.node;
        const accionTreeNodeSeleccionado: PermisoTreeNode = {
            ...selectedTreeNode,
            recursoId: node.data.recursoId,
            accionId: node.data.accionId
        };

        setSelectedTreeNode(accionTreeNodeSeleccionado);
        setEsVerAccionDetalle(true);
    };

    return (
        <>
            {/* <AuthGuard requiredPath={route}> */}
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-shield text-primary-500 text-xl mr-2"></i>
                                <span>Permisos - Búsqueda</span>
                            </span>
                        </div>
                        <Toast ref={toast} />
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
                                                        } else {
                                                            setValue('empresaId', newValue);
                                                            setValue('aplicacionId', 0);
                                                            setSelectedEmpresaId(newValue);
                                                            setSelectedAplicacionId(0);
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
                                                        } else {
                                                            setValue('aplicacionId', newValue);
                                                            setSelectedAplicacionId(newValue);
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
                                            <span className="text-lg font-medium font-bold">Asignación de permisos a rol</span>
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
                                            <span className="text-lg font-medium font-bold">Acciones disponibles</span>
                                        </div>
                                        <div className="p-panel-content myapp-border-primary">
                                            {recursoTreeNode?.length > 0 ? (
                                                <Tree
                                                    value={recursoTreeNode}
                                                    selectionMode="single"
                                                    selectionKeys={selectedNodeKey}
                                                    onSelectionChange={(e) => setSelectedNodeKey(e.value as any)}
                                                    onSelect={onSelect}
                                                    filter
                                                    className="w-full pt-2 border-0"
                                                />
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
                                                <span className="text-lg font-medium font-bold">Permisos por roles</span>
                                            </div>
                                            <div className="p-panel-content myapp-border-primary">
                                                {/* <div className="mb-4 text-gray-700">
                                                <p>
                                                    <strong>Recurso:</strong> {selectedTreeNode.recursoId} - {selectedTreeNode.nombre}
                                                </p>
                                                <p>
                                                    <strong>Acción:</strong> {selectedTreeNode.accionId} - {selectedTreeNode.nombre}
                                                </p>
                                            </div> */}
                                                {selectedTreeNode.empresaId > 0 && <PermisoRolList accionId={selectedTreeNode.accionId} empresaId={selectedTreeNode.empresaId} />}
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
            {/* </AuthGuard> */}
        </>
    );
};

export default PermisoDetail;
