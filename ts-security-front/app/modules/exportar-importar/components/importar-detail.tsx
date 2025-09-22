/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { Dropdown } from 'primereact/dropdown';
import { useAplicacionesByEmpresa, useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';

// React Hook Form & Yup
import { useForm, Controller, Resolver, SubmitHandler } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

// Services
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { classNames } from 'primereact/utils';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { FileUpload } from 'primereact/fileupload';
import { Tooltip } from 'primereact/tooltip';
import { Tag } from 'primereact/tag';
import { DataTable } from 'primereact/datatable';
import { Column } from 'primereact/column';
import { DOC_EXPORT_TYPE } from '@/app/shared/constants/document-export.interface';
import { downloadFile } from '@/app/shared/services/core/file-downloader-core.service';
import { RecursoExcelHoja, RecursoExcelResponse, RecursoImportExcelPaginated, RecursoImportExcelRequest } from '../interfaces/importar.interface';
import { useRecursoImportExcel } from '../hooks/exportar-importar.hook';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida'),
    aplicacionId: yup.number().positive('Seleccione una aplicación válida').required('La aplicación es requerida'),
    archivo: yup.string().required('El archivo es requerido')
});

type FormData = yup.InferType<typeof validationSchema>;

const ImportarDetail = () => {
    const route = MODULE_ROUTES.CONFIG.EXPORTAR_IMPORTAR_DETALLE_IMPORTAR;
    const { puedeBuscar, puedeGuardarAsignados } = usePermisos(route);

    const { layoutConfig } = useContext(LayoutContext);

    var emptySearchMenuRol: RecursoImportExcelRequest = {
        empresaId: 0,
        aplicacionId: 0,
        archivo: undefined
    };

    const [submitted, setSubmitted] = useState<boolean>(false);
    const [esVerResultado, setEsVerResultado] = useState(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicaciones, setAplicaciones] = useState<SelectOption[]>([]);
    const [archivoCarga, setArchivoCarga] = useState<File | null>(null);
    const [listRecursosImportExcel, setListRecursosImportExcel] = useState<RecursoExcelResponse | null>(null);
    const [listRecursosImportExcel2, setListRecursosImportExcel2] = useState<RecursoImportExcelPaginated | null>(null);

    const dt = useRef<DataTable<any>>(null);

    const [recursoImportExcelRequest, setRecursoImportExcelRequest] = useState<RecursoImportExcelRequest>(emptySearchMenuRol);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { refetch: fetchAplicaciones } = useAplicacionesByEmpresa(selectedEmpresaId, false);

    const [selectedAplicacionId, setSelectedAplicacionId] = useState<number>(0);

    const [firstLoad, setFirstLoad] = useState(true);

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
            aplicacionId: 0,
            archivo: undefined
        });
        setRecursoImportExcelRequest({
            empresaId: nuevaEmpresaId,
            aplicacionId: 0,
            archivo: undefined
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
        getValues,
        trigger,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as Resolver<FormData>,
        defaultValues: {
            empresaId: 0,
            aplicacionId: 0,
            archivo: undefined
        }
    });

    const importExcelMutation = useRecursoImportExcel();

    const handleDescargar = (data: RecursoExcelHoja) => {
        const nombreArchivoResultado = 'Resultado_Hoja_' + data.nombreHoja;
        downloadFile(DOC_EXPORT_TYPE.EXCEL, nombreArchivoResultado, data.base64);
    };

    // Manejar envío del formulario
    const onSubmit: SubmitHandler<FormData> = async (data) => {
        const allowedTypes = ['application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'application/vnd.ms-excel'];

        if (archivoCarga) {
            const formData = new FormData();
            formData.append('EmpresaId', data.empresaId.toString());
            formData.append('AplicacionId', data.aplicacionId.toString());
            formData.append('Archivo', archivoCarga ?? '');

            setEsVerResultado(false);
            setSubmitted(true);
            importExcelMutation.mutate(formData, {
                onSuccess: (data) => {
                    setSubmitted(false);
                    if (data.isSuccess) {
                        setEsVerResultado(true);
                        setListRecursosImportExcel(data.data as any);
                        setListRecursosImportExcel2(data.data.hojas as any);
                    }
                },
                onError: (error) => {
                    setSubmitted(false);
                }
            });
        }
    };

    // Adjuntar arhivo
    const fileUploadRef = useRef(null);

    const onTemplateSelect = (e: any) => {
        const file = e.files?.[0] || null;
        if (file) {
            setArchivoCarga(file);
            setValue('archivo', file.name);
        } else {
            setValue('archivo', '');
        }
        trigger('archivo');
    };

    const onTemplateUpload = (e: any) => {};

    const onTemplateRemove = (file: any, callback: any) => {
        setValue('archivo', '');
        trigger('archivo');
        setArchivoCarga(null);
        callback();
    };

    const onTemplateClear = () => {};

    const headerTemplate = (options: any) => {
        const { className, chooseButton, uploadButton, cancelButton } = options;

        return (
            <div className={className} style={{ backgroundColor: 'transparent', display: 'flex', alignItems: 'center' }}>
                {chooseButton}
                {/* {uploadButton}
                {cancelButton} */}
                <div className="flex align-items-center gap-3 ml-auto"></div>
            </div>
        );
    };

    const itemTemplate = (file: any, props: any) => {
        return (
            <div className="flex align-items-center flex-wrap">
                <div className="flex align-items-center" style={{ width: '40%' }}>
                    <span className="flex flex-column text-left ml-3">{file.name}</span>
                </div>
                <Tag value={props.formatSize} severity="warning" className="px-3 py-2 mr-2" />
                <div className="flex align-items-center gap-3 ml-auto">
                    <span className="cursor-pointer" onClick={() => onTemplateRemove(file, props.onRemove)}>
                        <i className="pi pi-times text-red-500"></i>
                    </span>
                </div>
            </div>
        );
    };

    const emptyTemplate = () => {
        return (
            <div className="flex align-items-center flex-column">
                <span style={{ fontSize: '1.0em', color: 'var(--text-color-secondary)' }} className="my-5">
                    Arrastra y suelta el Excel aquí.
                </span>
            </div>
        );
    };

    const chooseOptions = { icon: 'pi pi-fw pi-paperclip', iconOnly: true, className: 'custom-choose-btn p-button-rounded p-button-raised' };
    const uploadOptions = { icon: 'pi pi-fw pi-cloud-upload', iconOnly: true, className: 'custom-upload-btn p-button-success p-button-rounded p-button-raised' };
    const cancelOptions = { icon: 'pi pi-fw pi-times', iconOnly: true, className: 'custom-cancel-btn p-button-danger p-button-rounded p-button-raised' };

    const createGenericBodyTemplate = (field: string) => (rowData: any) => rowData[field];

    const accionBodyTemplate = (data: any) => (
        <div className="flex items-center gap-2">
            <span className="cursor-pointer" onClick={() => handleDescargar(data)}>
                <i className="pi pi-download text-primary-500"></i>
            </span>
        </div>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="card shadow-2">
                    <div className="col-12 pb-4">
                        <span className="text-xl font-bold text-primary-900">
                            <i className="pi pi-file-excel text-green-500 mr-2"></i>
                            <span>Importar Excel</span>
                        </span>
                    </div>
                    <form onSubmit={handleSubmit(onSubmit)}>
                        <div className="col-12">
                            <div className="formgrid grid">
                                <div className="field col-12 md:col-3 p-fluid">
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
                                                        setValue('aplicacionId', 0);
                                                        setSelectedEmpresaId(0);
                                                        setRecursoImportExcelRequest((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0 }));
                                                    } else {
                                                        setValue('empresaId', newValue);
                                                        setValue('aplicacionId', 0);
                                                        setSelectedEmpresaId(newValue);
                                                        setRecursoImportExcelRequest((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0 }));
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
                                                        setRecursoImportExcelRequest((prev) => ({ ...prev, aplicacionId: 0 }));
                                                    } else {
                                                        setValue('aplicacionId', newValue);
                                                        setRecursoImportExcelRequest((prev) => ({ ...prev, aplicacionId: newValue }));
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
                                <div className="field col-12 md:col-3 p-fluid"></div>
                                <div className="field col-12 md:col-6  p-fluid">
                                    <label htmlFor="arhivo">Archivo</label>
                                    <Tooltip target=".custom-choose-btn" content="Seleccionar" position="bottom" />
                                    <FileUpload
                                        ref={fileUploadRef}
                                        name="demo[]"
                                        multiple={false}
                                        accept=".xlsx, .xls, .xlsm"
                                        // maxFileSize={1000000}
                                        onUpload={onTemplateUpload}
                                        onSelect={onTemplateSelect}
                                        onError={onTemplateClear}
                                        onClear={onTemplateClear}
                                        headerTemplate={headerTemplate}
                                        itemTemplate={itemTemplate}
                                        emptyTemplate={emptyTemplate}
                                        chooseOptions={chooseOptions}
                                        uploadOptions={uploadOptions}
                                        cancelOptions={cancelOptions}
                                    />

                                    {errors.archivo && <small className="p-error">{errors.archivo.message}</small>}
                                </div>
                            </div>
                            <div className="formgrid grid">
                                <div className="field col-12 md:col-6 flex justify-content-start md:justify-content-end">
                                    <Button type="submit" label={!submitted ? 'Procesar' : 'Procesando...'} icon={!submitted ? '' : 'pi pi-spin pi-spinner'} raised disabled={submitted} size='small' />
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
                {esVerResultado && (
                    <div className="card shadow-2 mt-4">
                        <div className="col-12 pb-4">
                            <span className="font-bold text-xl text-primary-900">Resumen </span>
                        </div>
                        <div className="col-12 md:col-12">
                            <span className="font-bold text-1xl">Archivo: </span>
                            {listRecursosImportExcel?.nombreArchivo}
                        </div>
                        <div className="col-12 md:col-12">
                            <DataTable ref={dt} value={listRecursosImportExcel?.hojas} dataKey="nombreHoja" lazy emptyMessage="No se encontraron registros.">
                                <Column field="nombreHoja" header="Hoja" body={createGenericBodyTemplate('nombreHoja')}></Column>
                                <Column field="totalRegistro" header="Total registros" body={createGenericBodyTemplate('totalRegistro')}></Column>
                                <Column field="totalCorrectos" header="Total correctos" body={createGenericBodyTemplate('totalCorrectos')}></Column>
                                <Column field="totalConErrores" header="Total con errores" body={createGenericBodyTemplate('totalConErrores')}></Column>
                                <Column field="etapa" header="Etapa" body={createGenericBodyTemplate('etapa')}></Column>
                                <Column body={accionBodyTemplate} headerStyle={{ minWidth: '10rem' }}></Column>
                            </DataTable>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
};

export default ImportarDetail;
