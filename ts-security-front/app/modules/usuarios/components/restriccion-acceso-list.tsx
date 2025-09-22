/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import React, { useEffect, useState } from 'react';
import { confirmDialog, ConfirmDialog } from 'primereact/confirmdialog';
import { Dropdown } from 'primereact/dropdown';
import { Calendar } from 'primereact/calendar';
import { DataTable, SortOrder } from 'primereact/datatable';
import { Column } from 'primereact/column';

import { useParams, useRouter } from 'next/navigation';

// COLOR lara-light-indigo ORIGINAL
// border-color: #6366F1;
// background: #6366F1;

// nuevo color
// #035984 - este es el color empresa : #006aaa

import { useForm, Controller, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';
import { useDebouncedValue } from '@/app/shared/hooks/useDebouncedValue';
import { useParametrosByPadre } from '@/app/shared/hooks/parametro-api.hook';
import { Parametro } from '@/app/shared/interfaces/parametro.interface';
import { useDeleteUsuarioRestriccionAcceso, useSaveOrUpdateUsuarioRestriccionAcceso, useUsuarioRestriccionAccesoById, useUsuarioRestriccionAccesos } from '../hooks/restriccion-acceso.hook';
import { InputText } from 'primereact/inputtext';
import GenericPaginator from '@/app/shared/components/paginators/PaginatorBasic';
import { Dialog } from 'primereact/dialog';
import { classNames } from 'primereact/utils';
import { useUsuarioById } from '../hooks/usuario.hook';
import { UsuarioById } from '../interface/usuario.interface';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { PARAMETRO_COD_PADRE } from '@/app/shared/constants/parametro.const';
import { usePermisosAccionesPorRecurso } from '@/app/shared/hooks/usePermisos';
import { RestriccionAccesoPaginated, RestriccionAccesoSave } from '../interface/restriccion-acceso.interface';
import { useToast } from '@/app/shared/hooks/core/toast.hook';

const validationSchema = yup.object({
    usuarioId: yup.number().required('El usuario es obligatorio'),
    tipoMotivoId: yup.number().required('El tipo motivo es requerido').moreThan(0, 'La tipo motivo es requerido'),
    fechaInicio: yup.date().nullable().required('La fecha de inicio es obligatoria'),
    fechaFin: yup.date().nullable().required('La fecha de fin es obligatoria').min(yup.ref('fechaInicio'), 'La fecha de fin no puede ser anterior a la fecha de inicio')
});

type FormData = yup.InferType<typeof validationSchema>;

const RestriccionAccesoList = () => {
    const routeUsuarios = MODULE_ROUTES.CONFIG.USUARIOS;
    const routeRestriccionAcceso = MODULE_ROUTES.CONFIG.USUARIOS_RESTRICC_ACCESOS;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisosAccionesPorRecurso(routeUsuarios);

    const { showError } = useToast();

    const router = useRouter();
    const params = useParams();
    const idUsuario = Number(params.id);

    const [usuario, setUsuario] = useState<UsuarioById>({} as UsuarioById);
    const { refetch: fetchUsuarioById } = useUsuarioById(idUsuario, false);

    const loadUsuario = async () => {
        const result = await fetchUsuarioById();
        if (result.data?.isSuccess) {
            setUsuario(result.data.data);
        } else {
            showError('No se pudo obtener la información del usuario.');
            router.push(routeUsuarios);
        }
    };

    useEffect(() => {
        if (!idUsuario || isNaN(idUsuario) || idUsuario <= 0) {
            showError('El ID del usuario en la URL no es válido.');
            router.push(routeUsuarios);
        } else {
            loadUsuario();
        }
    }, [idUsuario]);

    let emptyUsuarioRestriccionAcceso: RestriccionAccesoSave = {
        id: 0,
        usuarioId: 0,
        tipoMotivoId: 0,
        fechaInicio: new Date(),
        fechaFin: new Date()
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

    // restriccion
    const [listTipoMotivo, setListTipoMotivo] = useState<Parametro[]>([]);
    const [usuarioRestriccionAccesos, setUsuarioRestriccionAccesos] = useState<RestriccionAccesoPaginated[]>([]);
    const [usuarioRestriccionAcceso, setUsuarioRestriccionAcceso] = useState<RestriccionAccesoSave>(emptyUsuarioRestriccionAcceso);
    const [usuarioRestriccionAccesoDialog, setUsuarioRestriccionAccesoDialog] = useState<boolean>(false);

    const [submitted, setSubmitted] = useState(false);

    const [selectedUsuarioRestriccionAccesoId, setSelectedUsuarioRestriccionAccesoId] = useState<number>(0);
    const { data: dataUsuarioRestriccionAccesoById, refetch: fetchUsuarioRestriccionAccesoById } = useUsuarioRestriccionAccesoById(selectedUsuarioRestriccionAccesoId, false);

    const [firstLoad, setFirstLoad] = useState(true);
    const { data, isLoading, refetch } = useUsuarioRestriccionAccesos(
        {
            pageNumber: currentPage,
            pageSize: rows,
            sortField,
            sortOrder: sortOrderNumber,
            textSearch: debouncedSearch,
            usuarioId: idUsuario
        },
        firstLoad
    );

    useEffect(() => {
        if (firstLoad && !isLoading && data) {
            setUsuarioRestriccionAccesos(data.data.items);
            setTotalRecords(data.data.totalCount);
            setFirstLoad(false);
        } else if (!firstLoad && data) {
            setUsuarioRestriccionAccesos(data.data.items);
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

    const { data: dataTipoMotivos, isLoading: isLoadingTipoMotivos } = useParametrosByPadre(PARAMETRO_COD_PADRE.MOTIVO_RESTRICCION, firstLoad);
    useEffect(() => {
        if (!isLoadingTipoMotivos && dataTipoMotivos) {
            setListTipoMotivo(dataTipoMotivos.data);
        }
    }, [dataTipoMotivos]);

    useEffect(() => {
        if (selectedUsuarioRestriccionAccesoId) {
            fetchUsuarioRestriccionAccesoById();
        }
    }, [selectedUsuarioRestriccionAccesoId]);

    useEffect(() => {
        if (selectedUsuarioRestriccionAccesoId && dataUsuarioRestriccionAccesoById?.data) {
            const usuarioRestAcceso = dataUsuarioRestriccionAccesoById.data;
            const newData: RestriccionAccesoSave = {
                id: usuarioRestAcceso.id,
                usuarioId: usuarioRestAcceso.usuarioId,
                tipoMotivoId: usuarioRestAcceso.tipoMotivoId,
                fechaInicio: new Date(usuarioRestAcceso.fechaInicio),
                fechaFin: new Date(usuarioRestAcceso.fechaFin)
            };
            setUsuarioRestriccionAcceso(newData);
            reset(newData);
            setUsuarioRestriccionAccesoDialog(true);
        }
    }, [selectedUsuarioRestriccionAccesoId, dataUsuarioRestriccionAccesoById]);

    // Formulario react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as any,
        defaultValues: {
            usuarioId: 0,
            tipoMotivoId: 0,
            fechaInicio: undefined,
            fechaFin: undefined
        }
    });

    // Abrir diálogo
    const openNew = () => {
        setUsuarioRestriccionAcceso(emptyUsuarioRestriccionAcceso);
        reset({
            usuarioId: 0,
            tipoMotivoId: 0,
            fechaInicio: undefined,
            fechaFin: undefined
        });
        setSubmitted(false);
        setUsuarioRestriccionAccesoDialog(true);
    };

    const mutation = useSaveOrUpdateUsuarioRestriccionAcceso();
    const deleteMutation = useDeleteUsuarioRestriccionAcceso();

    // Guardar usuario
    const saveUsuarioRestriccionAcceso: SubmitHandler<FormData> = (data) => {
        setSubmitted(true);
        const payload: RestriccionAccesoSave = {
            ...usuarioRestriccionAcceso,
            ...data,
            usuarioId: idUsuario
        };

        // Aquí se llama al hook de mutación
        mutation.mutate(payload, {
            onSuccess: (data) => {
                setSubmitted(false);
                setUsuarioRestriccionAccesoDialog(false);
                setUsuarioRestriccionAcceso(emptyUsuarioRestriccionAcceso);
                refetch();
            }
        });
    };

    const editUsuarioRestriccionAcceso = (data: RestriccionAccesoPaginated) => {
        setSelectedUsuarioRestriccionAccesoId(0);
        setTimeout(() => {
            setSelectedUsuarioRestriccionAccesoId(data.id);
        }, 0);
    };

    const deleteUsuarioRestriccionAcceso = (data: RestriccionAccesoPaginated) => {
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

    // Metodos
    const backUsuarios = () => {
        router.push(routeUsuarios);
    };

    const onSortHandler = (e: any) => {
        setSortField(e.sortField);
        setSortOrder(e.sortOrder);
        setSortOrderNumber(e.sortOrder as number);
    };

    // Plantillas de tabla
    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    const accionBodyTemplate = (rowData: RestriccionAccesoPaginated) => (
        <div className="flex align-items-center justify-content-center gap-2">
            {puedeEditar && (
                <span className="cursor-pointer" onClick={() => editUsuarioRestriccionAcceso(rowData)}>
                    <i className="pi pi-pencil text-black-500"></i>
                </span>
            )}
            {puedeEliminar && (
                <span className="cursor-pointer" onClick={() => deleteUsuarioRestriccionAcceso(rowData)}>
                    <i className="pi pi-trash text-primary-500"></i>
                </span>
            )}
        </div>
    );

    const header = (
        <div className="flex flex-column sm:flex-row sm:justify-content-between gap-2">
            <div className="w-full sm:w-auto">{puedeCrear && <Button label="Nuevo" icon="pi pi-plus" raised onClick={openNew} size="small" className="w-full sm:w-auto" />}</div>
            <span className="p-input-icon-left w-full sm:w-auto">
                <i className="pi pi-search" />
                <InputText placeholder="Buscar" value={textSearch} onChange={(e) => setTextSearch(e.target.value)} className="w-full sm:w-20rem" />
            </span>
        </div>
    );

    const hideDialog = () => {
        setSubmitted(false);
        setUsuarioRestriccionAccesoDialog(false);
    };
    const usuarioDialogFooter = (
        <>
            <Button label="Cancelar" icon="pi pi-times" severity="secondary" outlined raised onClick={hideDialog} size="small" />
            <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="usuarioRestriccionAccesoForm" disabled={submitted} size="small" />
        </>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="card">
                    <div className="col-12 pb-4">
                        <div className="flex align-items-center justify-content-between">
                            <div className="flex align-items-center">
                                <i className="pi pi-chevron-left text-xl cursor-pointer" onClick={backUsuarios} style={{ marginRight: '8px' }}></i>
                                <h5 className="m-0">Restricciones de acceso del usuario:</h5>
                            </div>
                            <div className="text-right">
                                <span className="text-primary font-bold uppercase">{usuario?.nombres ? `${usuario.nombres} ${usuario.apellidoPaterno} ${usuario.apellidoMaterno}` : 'Cargando...'}</span>
                            </div>
                        </div>
                    </div>
                    <div className="col-12">{header}</div>
                    <div className="col-12">
                        <DataTable value={usuarioRestriccionAccesos} dataKey="id" lazy onSort={onSortHandler} sortField={sortField} sortOrder={sortOrder} loading={isLoading} emptyMessage="No se encontraron registros.">
                            <Column field="numeroFila" header="#" body={createGenericBodyTemplate('numeroFila')}></Column>
                            <Column field="nombreCompleto" header="Motivo" body={createGenericBodyTemplate('motivo')}></Column>
                            <Column field="empresa" header="Fcha inicio" body={createGenericBodyTemplate('fechaInicio')}></Column>
                            <Column field="correo" header="Fecha fin" body={createGenericBodyTemplate('fechaFin')}></Column>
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
                        visible={usuarioRestriccionAccesoDialog}
                        style={{ width: '450px' }}
                        header={usuarioRestriccionAcceso.id == 0 ? 'Crear usuario restricción de acceso' : 'Modificar usuario restricción de acceso'}
                        modal
                        className="p-fluid"
                        footer={usuarioDialogFooter}
                        onHide={hideDialog}
                    >
                        <form id="usuarioRestriccionAccesoForm" onSubmit={handleSubmit(saveUsuarioRestriccionAcceso)}>
                            <div className="field">
                                <label htmlFor="tipoMotivoId">Tipo motivo</label>
                                <Controller
                                    name="tipoMotivoId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id={field.name}
                                            value={field.value}
                                            options={listTipoMotivo}
                                            optionLabel="nombre"
                                            optionValue="valorEntero"
                                            onChange={(e) => {
                                                field.onChange(e.value);
                                            }}
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            className={classNames({ 'p-invalid': submitted && !!errors.tipoMotivoId })}
                                        />
                                    )}
                                />
                                {errors.tipoMotivoId && <small className="p-error">{errors.tipoMotivoId.message}</small>}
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
                                <label htmlFor="fechaFin">Fecha fin</label>
                                <Controller
                                    name="fechaFin"
                                    control={control}
                                    render={({ field }) => (
                                        <Calendar
                                            id="fechaFin"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            className={classNames({
                                                'p-invalid': submitted && !!errors.fechaFin
                                            })}
                                            dateFormat="dd/mm/yy"
                                            showIcon
                                        />
                                    )}
                                />
                                {errors.fechaFin && <small className="p-error">{errors.fechaFin.message}</small>}
                            </div>
                        </form>
                    </Dialog>
                    <ConfirmDialog />
                </div>
            </div>
        </div>
    );
};

export default RestriccionAccesoList;
