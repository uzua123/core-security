/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import { Column } from 'primereact/column';
import { DataTable, SortOrder } from 'primereact/datatable';
import { Dialog } from 'primereact/dialog';
import { InputText } from 'primereact/inputtext';
import { classNames } from 'primereact/utils';
import React, { useContext, useEffect, useState } from 'react';
import { ConfirmDialog, confirmDialog } from 'primereact/confirmdialog';
import { Dropdown } from 'primereact/dropdown';
import { Calendar } from 'primereact/calendar';
import { AsignacionRolUsuarioPaginated, AsignacionRolUsuarioSave } from '../interfaces/asignacion-rol-usuario.interface';
import { useForm, Controller, SubmitHandler, Resolver } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import { useAsignacioRolUsuarios, useDeleteAsignacionRolUsuario, useRolUsuarioById, useSaveOrUpdateAsignacionRolUsuario } from '../hooks/asignacion-rol-usuario.hook';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import { useAplicacionesByEmpresa, useRolesByEmpresa, useSelectItemEmpresas, useUsuariosByEmpresa } from '@/app/shared/hooks/common-api.hook';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

const validationSchema = yup.object().shape({
    empresaId: yup.number().min(1, 'Seleccione una empresa').required('Empresa es requerida'),
    // aplicacionId: yup.number().min(1, 'Seleccione una aplicación').required('La aplicación es requerida'),
    rolId: yup.number().min(1, 'Seleccione un rol').required('Rol es requerida'),
    usuarioId: yup.number().min(1, 'Seleccione un usuario').required('Usuario es requerida'),
    fechaInicio: yup.date().required('Fecha de inicio es requerida'),
    fechaExpiracion: yup
        .date()
        .nullable()
        .optional()
        .when('fechaInicio', (fechaInicio, schema) => {
            return fechaInicio ? schema.min(fechaInicio, 'La fecha de expiración debe ser posterior a la fecha de inicio') : schema;
        })
});

type FormData = yup.InferType<typeof validationSchema>;

const AsignacionRolUsuarioList = () => {
    const route = MODULE_ROUTES.CONFIG.ASIGNACION_ROL_USUARIO;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);
    const { showWarning } = useToast();

    const { layoutConfig } = useContext(LayoutContext);
    let emptyAsignacionRolUsuario: AsignacionRolUsuarioSave = {
        id: 0,
        empresaId: 0,
        rolId: 0,
        usuarioId: 0,
        fechaInicio: new Date(),
        fechaExpiracion: null
    };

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

    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [roles, setRoles] = useState<SelectOption[]>([]);
    const [usuarios, setUsuarios] = useState<SelectOption[]>([]);
    const [asignacionRolUsuarios, setAsignacionRolUsuarios] = useState<AsignacionRolUsuarioPaginated[]>([]);
    const [asignacionRolUsuarioDialog, setAsignacionRolUsuarioDialog] = useState(false);
    const [asignacionRolUsuario, setAsignacionRolUsuario] = useState<AsignacionRolUsuarioSave>(emptyAsignacionRolUsuario);
    const [submitted, setSubmitted] = useState(false);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState(true);
    const { data, isLoading, refetch } = useAsignacioRolUsuarios(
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
            setAsignacionRolUsuarios(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setAsignacionRolUsuarios(data.data.items);
            setTotalRecords(data.data.totalCount);
        }
    }, [data]);

    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);
    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { refetch: fetchAplicaciones } = useAplicacionesByEmpresa(selectedEmpresaId, false);
    const [selectedAplicacionId, setSelectedAplicacionId] = useState<number>(0);
    const { refetch: fetchRoles } = useRolesByEmpresa(selectedEmpresaId, false);

    const { refetch: fetchUsuarios } = useUsuariosByEmpresa(selectedEmpresaId, false);

    const [selectedRolUsuarioId, setSelectedRolUsuarioId] = useState<number>(0);
    const { data: dataRolUsuario, refetch: fetchRolUsuarioById } = useRolUsuarioById(selectedRolUsuarioId, false);

    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setEmpresas(dataEmpresas.data);
        }
    }, [dataEmpresas]);

    // Cargar menús estáticos
    useEffect(() => {
        if (selectedEmpresaId > 0) {
            // loadAplicaciones();
            loadRoles();
            loadUsuarios();
        } else {
            setRoles([]);
            setUsuarios([]);
        }
    }, [selectedEmpresaId]);

    const loadUsuarios = async () => {
        setUsuarios([]);
        const result = await fetchUsuarios();
        if (result.data?.isSuccess) {
            setUsuarios(result.data.data);
        }
    };
    useEffect(() => {
        if (selectedAplicacionId > 0) {
            loadRoles();
        } else {
            setRoles([]);
        }
    }, [selectedAplicacionId]);

    const loadRoles = async () => {
        setRoles([]);
        const result = await fetchRoles();
        if (result.data?.isSuccess) {
            setRoles(result.data.data);
        }
    };

    useEffect(() => {
        if (selectedRolUsuarioId) {
            fetchRolUsuarioById();
        }
    }, [selectedRolUsuarioId]);

    useEffect(() => {
        if (selectedRolUsuarioId && dataRolUsuario?.data) {
            const usuaRol = dataRolUsuario.data;
            const newData: AsignacionRolUsuarioSave = {
                id: usuaRol.id,
                empresaId: usuaRol.idEmpresa,
                rolId: usuaRol.idRol,
                usuarioId: usuaRol.idUsuario,
                fechaInicio: new Date(usuaRol.fechaInicio),
                fechaExpiracion: usuaRol.fechaExpiracion ? new Date(usuaRol.fechaExpiracion) : null
            };
            setAsignacionRolUsuario(newData);
            setValue('empresaId', newData.empresaId);
            setValue('rolId', newData.rolId);
            setValue('usuarioId', newData.usuarioId);

            setSelectedEmpresaId(newData.empresaId);

            reset(newData);
            setAsignacionRolUsuarioDialog(true);
        }
    }, [dataRolUsuario]);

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

    const {
        control,
        handleSubmit,
        reset,
        setValue,
        trigger,
        watch,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as Resolver<FormData>,
        defaultValues: {
            empresaId: 0,
            // aplicacionId: 0,
            rolId: 0,
            usuarioId: 0,
            fechaInicio: new Date(),
            fechaExpiracion: undefined
        }
    });

    const fechaInicio = watch('fechaInicio');

    // Metodos
    const openNew = () => {
        const empresaValida = empresas.some((e) => e.id === layoutConfig?.empresa?.id);
        const nuevaEmpresaId = empresaValida ? (layoutConfig?.empresa?.id as number) : 0;

        const nuevoAsignacionRolUsuario: AsignacionRolUsuarioSave = {
            ...emptyAsignacionRolUsuario,
            empresaId: nuevaEmpresaId
        };

        setAsignacionRolUsuario(nuevoAsignacionRolUsuario);
        reset(nuevoAsignacionRolUsuario);
        setSelectedEmpresaId(nuevaEmpresaId);

        setSubmitted(false);
        setAsignacionRolUsuarioDialog(true);
    };

    const mutation = useSaveOrUpdateAsignacionRolUsuario();
    const deleteMutation = useDeleteAsignacionRolUsuario();

    const saveAsignacionRolUsuario: SubmitHandler<FormData> = (data) => {
        if (asignacionRolUsuario.id <= 0 && !puedeCrear) {
            showWarning('No tienes permiso para guardar.', 'Acceso denegado');
            return;
        }

        if (asignacionRolUsuario.id > 0 && !puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }

        setSubmitted(true);
        const payload: AsignacionRolUsuarioSave = {
            id: asignacionRolUsuario.id,
            empresaId: data.empresaId,
            // aplicacionId: data.aplicacionId,
            rolId: data.rolId,
            usuarioId: data.usuarioId,
            fechaInicio: data.fechaInicio as Date,
            fechaExpiracion: data.fechaExpiracion ?? null
        };

        // Aquí se llama al hook de mutación
        mutation.mutate(payload, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    setAsignacionRolUsuarioDialog(false);
                    setAsignacionRolUsuario(emptyAsignacionRolUsuario);
                    refetch();
                }
            }
        });
    };

    const editAsignacionRolUsuario = (data: AsignacionRolUsuarioPaginated) => {
        if (!puedeEditar) {
            showWarning('No tienes permiso para editar.', 'Acceso denegado');
            return;
        }
        setSelectedRolUsuarioId(0);
        setTimeout(() => {
            setSelectedRolUsuarioId(data.id);
        }, 0);
    };

    const deleteAsignacionRolUsuario = (data: AsignacionRolUsuarioPaginated) => {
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
            acceptLabel: 'Si, eliminar',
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
        setSubmitted(false);
        setSelectedRolUsuarioId(0);
        setAsignacionRolUsuario(emptyAsignacionRolUsuario);
        setAsignacionRolUsuarioDialog(false);
    };

    const onSortHandler = (e: any) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
        setSortOrderNumber(e.sortOrder as number);
    };

    // Metodo template
    const createGenericBodyTemplate = (field: string) => (rowData: any) => {
        return rowData[field];
    };

    const accionBodyTemplate = (rowData: AsignacionRolUsuarioPaginated) => {
        return (
            <div className="flex align-items-center justify-content-center gap-2">
                {puedeEditar && (
                    <span className="cursor-pointer" onClick={() => editAsignacionRolUsuario(rowData)}>
                        <i className="pi pi-pencil text-black-500"></i>
                    </span>
                )}
                {puedeEliminar && (
                    <span className="cursor-pointer" onClick={() => deleteAsignacionRolUsuario(rowData)}>
                        <i className="pi pi-trash text-primary-500"></i>
                    </span>
                )}
            </div>
        );
    };

    // Componentes
    const header = (
        <div className="flex flex-column sm:flex-row sm:justify-content-between gap-2">
            <div className="w-full sm:w-auto">{puedeCrear && <Button label="Nuevo" icon="pi pi-plus" raised onClick={openNew} size="small" className="w-full sm:w-auto" />}</div>
            <span className="p-input-icon-left w-full sm:w-auto">
                <i className="pi pi-search" />
                <InputText placeholder="Buscar" value={textSearch} onChange={(e) => setTextSearch(e.target.value)} className="w-full sm:w-20rem" />
            </span>
        </div>
    );

    // Dialog
    const asignacionRolUsuarioDialogFooter = (
        <>
            <Button label="Cancelar" icon="pi pi-times" severity="secondary" outlined raised onClick={hideDialog} size="small" />
            <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="asignacionRolUsuarioForm" disabled={submitted} size="small" />
        </>
    );

    return (
        // <AuthGuard requiredPath={route}>
        // </AuthGuard>
        <div className="grid">
            <div className="col-12">
                <div className="card shadow-2">
                    <div className="col-12 pb-4">
                        <span className="text-xl font-bold text-primary-900">
                            <i className="pi pi-users text-primary-500 text-xl mr-2"></i>
                            <span>Listado asignación rol a usuario</span>
                        </span>
                    </div>

                    <div className="col-12">{header}</div>
                    <div className="col-12">
                        <DataTable value={asignacionRolUsuarios} dataKey="numeroFila" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                            <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')}></Column>
                            <Column field="usuario" header="Usuario" body={createGenericBodyTemplate('usuario')} sortable></Column>
                            <Column field="rol" header="Rol" body={createGenericBodyTemplate('rol')} sortable></Column>
                            <Column field="empresa" header="Empresa" body={createGenericBodyTemplate('empresa')} sortable></Column>
                            <Column field="fechaAsignacion" header="Fecha Asignación" body={createGenericBodyTemplate('fechaAsignacion')}></Column>
                            <Column field="fechaInicio" header="Fecha Inicio" body={createGenericBodyTemplate('fechaInicio')}></Column>
                            <Column field="fechaExpiracion" header="Fecha Expiración" body={createGenericBodyTemplate('fechaExpiracion')}></Column>
                            <Column body={accionBodyTemplate} headerStyle={{ minWidth: '10rem', textAlign: 'center' }}></Column>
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
                        visible={asignacionRolUsuarioDialog}
                        style={{ width: '450px' }}
                        header={asignacionRolUsuario.id == 0 ? 'Crear asignación rol a Usuario' : 'Modificar asignación rol a usuario'}
                        footer={asignacionRolUsuarioDialogFooter}
                        onHide={hideDialog}
                    >
                        <form id="asignacionRolUsuarioForm" onSubmit={handleSubmit(saveAsignacionRolUsuario)} className="p-fluid">
                            <div className="field">
                                <label htmlFor="empresaId">Empresa</label>
                                <Controller
                                    name="empresaId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            key={field.value}
                                            id="empresaId"
                                            value={field.value}
                                            options={empresas}
                                            optionLabel="descripcion"
                                            optionValue="id"
                                            onChange={(e) => {
                                                const newValue = e.value;
                                                if (!newValue) {
                                                    setValue('empresaId', 0);
                                                    setValue('rolId', 0);
                                                    setValue('usuarioId', 0);
                                                    setSelectedEmpresaId(0);
                                                    setSelectedAplicacionId(0);
                                                    setAsignacionRolUsuario((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0, rolId: 0, usuarioId: 0 }));
                                                } else {
                                                    setValue('empresaId', newValue);
                                                    setValue('rolId', 0);
                                                    setValue('usuarioId', 0);
                                                    setSelectedEmpresaId(newValue);
                                                    setSelectedAplicacionId(0);
                                                    setAsignacionRolUsuario((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0, rolId: 0, usuarioId: 0 }));
                                                }
                                                trigger('empresaId');
                                            }}
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            className={classNames({ 'p-invalid': submitted && !!errors.empresaId })}
                                        />
                                    )}
                                />
                                {errors.empresaId && <small className="p-error">{errors.empresaId.message}</small>}
                            </div>
                            <div className="field">
                                <label htmlFor="rolId">Rol</label>
                                <Controller
                                    name="rolId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown key={field.value} id="rolId" value={field.value} options={roles} optionLabel="descripcion" optionValue="id" onChange={(e) => field.onChange(e.value)} placeholder="Seleccione" filter showClear />
                                    )}
                                />
                                {errors.rolId && <small className="p-error">{errors.rolId.message}</small>}
                            </div>
                            <div className="field">
                                <label htmlFor="usuarioId">Usuario</label>
                                <Controller
                                    name="usuarioId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            key={field.value}
                                            id="usuarioId"
                                            value={field.value}
                                            options={usuarios}
                                            optionLabel="descripcion"
                                            optionValue="id"
                                            onChange={(e) => field.onChange(e.value)}
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                        />
                                    )}
                                />
                                {errors.usuarioId && <small className="p-error">{errors.usuarioId.message}</small>}
                            </div>
                            <div className="field">
                                <label htmlFor="fechaInicio">Fecha inicio</label>
                                <Controller
                                    name="fechaInicio"
                                    control={control}
                                    render={({ field }) => (
                                        <Calendar
                                            id="fechaInicio"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            className={classNames({
                                                'p-invalid': submitted && !!errors.fechaInicio
                                            })}
                                            dateFormat="dd/mm/yy"
                                            showIcon
                                            minDate={new Date()}
                                        />
                                    )}
                                />
                                {errors.fechaInicio && <small className="p-error">{errors.fechaInicio.message}</small>}
                            </div>
                            <div className="field">
                                <label htmlFor="fechaExpiracion">Fecha Expiración</label>
                                <Controller
                                    name="fechaExpiracion"
                                    control={control}
                                    render={({ field }) => (
                                        <Calendar
                                            id="fechaExpiracion"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            className={classNames({
                                                'p-invalid': submitted && !!errors.fechaExpiracion
                                            })}
                                            dateFormat="dd/mm/yy"
                                            showIcon
                                            minDate={fechaInicio || new Date()}
                                            disabled={!fechaInicio}
                                        />
                                    )}
                                />
                                {errors.fechaExpiracion && <small className="p-error">{errors.fechaExpiracion.message}</small>}
                            </div>
                        </form>
                    </Dialog>
                    <ConfirmDialog />
                </div>
            </div>
        </div>
    );
};

export default AsignacionRolUsuarioList;
