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
import { DOC_EXPORT_TYPE } from '@/app/shared/constants/document-export.interface';
import { downloadFile } from '@/app/shared/services/core/file-downloader-core.service';
import { useRecursoExportExcel } from '../hooks/exportar-importar.hook';
import { ExportarExcelRequest } from '../interfaces/exportar.interface';

const validationSchema = yup.object({
    empresaId: yup.number().positive('Seleccione una empresa válida').required('La empresa es requerida'),
    aplicacionId: yup.number().positive('Seleccione una aplicación válida').required('La aplicación es requerida')
});

type FormData = yup.InferType<typeof validationSchema>;

const ExportarDetail = () => {
    const route = MODULE_ROUTES.CONFIG.EXPORTAR_IMPORTAR_DETALLE_IMPORTAR;
    const { puedeBuscar, puedeGuardarAsignados } = usePermisos(route);

    const { layoutConfig } = useContext(LayoutContext);

    var emptyExportarExcelRequest: ExportarExcelRequest = {
        empresaId: 0,
        aplicacionId: 0
    };

    const [submitted, setSubmitted] = useState<boolean>(false);

    // Estados para cargar datos
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [aplicaciones, setAplicaciones] = useState<SelectOption[]>([]);

    const [recursoExportExcelRequest, setRecursoExportExcelRequest] = useState<ExportarExcelRequest>(emptyExportarExcelRequest);

    const [selectedEmpresaId, setSelectedEmpresaId] = useState<number>(0);
    const { refetch: fetchAplicaciones } = useAplicacionesByEmpresa(selectedEmpresaId, false);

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
            aplicacionId: 0
        });
        setRecursoExportExcelRequest({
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

    const exportarExcelMutation = useRecursoExportExcel();

    // Manejar envío del formulario
    const onSubmit: SubmitHandler<FormData> = async (data) => {
        const formData = new FormData();
        formData.append('EmpresaId', data.empresaId.toString());
        formData.append('AplicacionId', data.aplicacionId.toString());

        setSubmitted(true);
        exportarExcelMutation.mutate(formData, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    downloadFile(DOC_EXPORT_TYPE.EXCEL_XLSM, data.data.nombreArchivo, data.data.base64);
                }
            },
            onError: (error) => {
                setSubmitted(false);
            }
        });
    };

    return (
        <div className="grid">
            <div className="col-12">
                <div className="card shadow-2">
                    <div className="col-12 pb-4">
                        <span className="text-xl font-bold text-primary-900">
                            <i className="pi pi-file-excel text-green-500 mr-2"></i>
                            <span>Exportar Excel</span>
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
                                                        setRecursoExportExcelRequest((prev) => ({ ...prev, empresaId: 0, aplicacionId: 0 }));
                                                    } else {
                                                        setValue('empresaId', newValue);
                                                        setValue('aplicacionId', 0);
                                                        setSelectedEmpresaId(newValue);
                                                        setRecursoExportExcelRequest((prev) => ({ ...prev, empresaId: newValue, aplicacionId: 0 }));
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
                                                        setRecursoExportExcelRequest((prev) => ({ ...prev, aplicacionId: 0 }));
                                                    } else {
                                                        setValue('aplicacionId', newValue);
                                                        setRecursoExportExcelRequest((prev) => ({ ...prev, aplicacionId: newValue }));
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
                                        <Button type="submit" label={!submitted ? 'Exportar' : 'Generando...'} icon={!submitted ? '' : 'pi pi-spin pi-spinner'} raised disabled={submitted} size='small' />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default ExportarDetail;
