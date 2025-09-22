/* eslint-disable @next/next/no-img-element */
'use client';
import React, { useContext, useEffect, useRef, useState } from 'react';
import { InputText } from 'primereact/inputtext';
import { Toast } from 'primereact/toast';
import { useForm, Controller } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import * as yup from 'yup';

// Componentes PrimeReact
import { Dropdown, DropdownChangeEvent } from 'primereact/dropdown';
import { Checkbox, CheckboxChangeEvent } from 'primereact/checkbox';
import { classNames } from 'primereact/utils';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { useSaveOrUpdateUsuario, useUsuarioById } from '../hooks/usuario.hook';
import { useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';
import { Parametro } from '@/app/shared/interfaces/parametro.interface';
import { useParametrosByPadre } from '@/app/shared/hooks/parametro-api.hook';
import { LayoutContext } from '@/layout/context/layoutcontext';
import { Button } from 'primereact/button';
import { UsuarioSave } from '../interface/usuario.interface';

// Esquema Yup
const validationSchema = yup.object({
    empresaId: yup.number().required('La empresa es requerida').moreThan(0, 'La empresa es requerida'),
    tipoDocumento: yup.number().typeError('Tipo documento es requerido').required('Tipo documento es requerido').moreThan(0, 'Tipo documento es requerido'),
    login: yup.string().required('Login es requerido').min(3, 'Mínimo 3 caracteres'),
    nombres: yup.string().required('Nombres es requerido').min(3, 'Mínimo 3 caracteres'),
    apellidoPaterno: yup.string().required('Apellido paterno es requerido').min(3, 'Mínimo 3 caracteres'),
    apellidoMaterno: yup.string().required('Apellido materno es requerido').min(3, 'Mínimo 3 caracteres'),
    numeroDocumento: yup
        .string()
        .required('Número documento es requerido')
        .when('tipoDocumento', (tipo: unknown, schema: yup.StringSchema) => {
            const tipoDocumento = Number(tipo);

            switch (tipoDocumento) {
                case 1: // DNI: Solo números, 8 dígitos exactos
                    return schema.matches(/^\d+$/, 'Solo se permiten números').length(8, 'Debe tener 8 caracteres');
                case 2: // Carnet de extranjería: Alfanumérico, 9–12 caracteres
                    return schema
                        .matches(/^[a-zA-Z0-9]+$/, 'Solo se permiten letras y números')
                        .min(9, 'Debe tener al menos 9 caracteres')
                        .max(12, 'Máximo 12 caracteres');
                case 3: // Pasaporte: Alfanumérico, exactamente 9 caracteres
                    return schema.matches(/^[a-zA-Z0-9]+$/, 'Solo se permiten letras y números').length(9, 'Debe tener 9 caracteres');
                default:
                    return schema.min(6, 'Mínimo 6 caracteres').max(12, 'Máximo 12 caracteres');
            }
        }),
    correo: yup.string().optional().email('Correo inválido'),
    usarMFA: yup.boolean().default(false),
    mfaHabilitado: yup.boolean().default(false),
    tipoMFA: yup
        .number()
        .transform((value) => (isNaN(value) || value === null || value === undefined ? 0 : value))
        .when('usarMFA', {
            is: true,
            then: (schema) => schema.typeError('Tipo MFA es requerido').required('Tipo MFA es requerido').moreThan(0, 'Tipo MFA es requerido'),
            otherwise: (schema) =>
                schema
                    .notRequired()
                    .nullable()
                    .transform(() => 0)
        }),
    estado: yup.boolean().default(true)
});

type FormData = yup.InferType<typeof validationSchema>;

type UsuarioFormProps = {
    usuarioId: number;
    onSave?: () => void;
    onCancel?: () => void;
};

const UsuarioDetail = ({ usuarioId, onSave, onCancel }: UsuarioFormProps) => {
    const isEdit = !!usuarioId;

    const { layoutConfig } = useContext(LayoutContext);
    const emptyUsuario: UsuarioSave = {
        id: 0,
        empresaId: 0,
        tipoDocumento: 0,
        login: '',
        nombres: '',
        apellidoPaterno: '',
        apellidoMaterno: '',
        numeroDocumento: '',
        correo: '',
        usarMFA: false,
        mfaHabilitado: false,
        tipoMFA: 0,
        estado: true
    };

    // Estados
    const [empresas, setEmpresas] = useState<SelectOption[]>([]);
    const [tiposDocumento, setTiposDocumento] = useState<Parametro[]>([]);
    const [tiposMFA, setTiposMFA] = useState<Parametro[]>([]);
    const [usuario, setUsuario] = useState<UsuarioSave>(emptyUsuario);
    const [submitted, setSubmitted] = useState<boolean>(false);
    const toast = useRef<Toast>(null);
    const [maxLengthDocumento, setMaxLengthDocumento] = useState<number>(8);

    const [selectedUsuarioId, setSelectedUsuarioId] = useState<number>(0);
    const { data: usuarioById, refetch: fetchUsuarioById } = useUsuarioById(selectedUsuarioId, false);

    // Para controlar la primera carga paginacion
    const [firstLoad, setFirstLoad] = useState<boolean>(true);

    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);

    useEffect(() => {
        if (isEdit) {
            setSelectedUsuarioId(usuarioId);
        } else {
            handleNuevo();
        }
    }, [usuarioId]);

    useEffect(() => {
        if (selectedUsuarioId) {
            fetchUsuarioById();
        }
    }, [selectedUsuarioId]);

    useEffect(() => {
        if (selectedUsuarioId && usuarioById?.data) {
            const usua = usuarioById.data;
            const newData: UsuarioSave = {
                id: usua.id,
                empresaId: usua.empresaId,
                tipoDocumento: usua.tipoDocumento,
                login: usua.login,
                nombres: usua.nombres,
                apellidoPaterno: usua.apellidoPaterno,
                apellidoMaterno: usua.apellidoMaterno,
                numeroDocumento: usua.numeroDocumento,
                correo: usua.correo,
                usarMFA: usua.usarMFA,
                mfaHabilitado: usua.mfaHabilitado,
                tipoMFA: usua.tipoMFA,
                estado: usua.estado === 1
            };
            setUsuario(newData);
            reset(newData);
        }
    }, [selectedUsuarioId, usuarioById]);

    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setFirstLoad(false);
            setEmpresas(dataEmpresas.data);
        }
    }, [dataEmpresas, isLoadingEmpresas]);

    const { data: dataTiposDocumento, isLoading: isLoadingTiposDocumento } = useParametrosByPadre('TIPO_DOCUMENTO', firstLoad);
    useEffect(() => {
        if (!isLoadingTiposDocumento && dataTiposDocumento) {
            setTiposDocumento(dataTiposDocumento.data);
        }
    }, [dataTiposDocumento, isLoadingTiposDocumento]);

    const { data: dataTiposMFA, isLoading: isLoadingTiposMFA } = useParametrosByPadre('TIPO_MFA', firstLoad);
    useEffect(() => {
        if (!isLoadingTiposMFA && dataTiposMFA) {
            setTiposMFA(dataTiposMFA.data);
        }
    }, [dataTiposMFA, isLoadingTiposMFA]);

    // Formulario react-hook-form
    const {
        control,
        handleSubmit,
        reset,
        setValue,
        watch,
        formState: { errors }
    } = useForm<FormData>({
        resolver: yupResolver(validationSchema) as any,
        defaultValues: {
            empresaId: 0,
            tipoDocumento: 0,
            login: '',
            nombres: '',
            apellidoPaterno: '',
            apellidoMaterno: '',
            numeroDocumento: '',
            correo: '',
            usarMFA: false,
            mfaHabilitado: false,
            tipoMFA: 0,
            estado: true
        }
    });

    const handleNuevo = () => {
        const nuevaEmpresaId = layoutConfig?.empresa !== null ? layoutConfig?.empresa.id : 0;

        const nuevoUsuario: UsuarioSave = {
            ...emptyUsuario,
            empresaId: nuevaEmpresaId
        };

        setUsuario(nuevoUsuario);
        reset(nuevoUsuario);

        setSubmitted(false);
    };

    const usarMFA = watch('usarMFA');

    useEffect(() => {
        if (!usarMFA) {
            setValue('tipoMFA', 0, { shouldValidate: true });
        }
    }, [usarMFA, setValue]);

    const mutation = useSaveOrUpdateUsuario();

    // Guardar usuario
    const saveUsuario = handleSubmit((data) => {
        setSubmitted(true);
        const payload: UsuarioSave = {
            ...usuario,
            ...data
        };
        mutation.mutate(payload, {
            onSuccess: (data) => {
                setSubmitted(false);
                if (data.isSuccess) {
                    handleNuevo();
                    onSave?.();
                }
            },
            onError: () => {
                setSubmitted(false);
            }
        });
    });

    const handleCancelar = () => {
        onCancel?.();
    };

    const usuarioFooter = (
        <>
            <Button label="Cancelar" icon="pi pi-times" severity="secondary" outlined raised onClick={handleCancelar} className="mr-2" size="small" />
            <Button label={!submitted ? 'Guardar' : 'Guardando...'} icon={!submitted ? 'pi pi-save' : 'pi pi-spin pi-spinner'} raised type="submit" form="usuarioForm" disabled={submitted} size="small" />
        </>
    );

    return (
        <div className="grid">
            <div className="col-12">
                <div className="col-12">
                    <form id="usuarioForm" onSubmit={saveUsuario} className="p-fluid">
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="empresaId">Empresa</label>
                                <Controller
                                    name="empresaId"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id={field.name}
                                            value={field.value}
                                            options={empresas}
                                            optionLabel="descripcion"
                                            optionValue="id"
                                            onChange={(e: DropdownChangeEvent) => {
                                                field.onChange(e.value);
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
                            <div className="field col">
                                <label htmlFor="tipoDocumento">Tipo documento</label>
                                <Controller
                                    name="tipoDocumento"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id="tipoDocumento"
                                            value={field.value}
                                            onChange={(e) => {
                                                const nuevoValor = e.value;
                                                field.onChange(nuevoValor);

                                                const selected = tiposDocumento.find((td) => td.valorEntero === nuevoValor);

                                                if (selected) {
                                                    const maxLength = selected.valorEntero === 1 ? 8 : 12;
                                                    setMaxLengthDocumento(maxLength);
                                                } else {
                                                    setMaxLengthDocumento(12);
                                                }

                                                setValue('numeroDocumento', '');
                                            }}
                                            options={tiposDocumento}
                                            optionLabel="nombre"
                                            optionValue="valorEntero"
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            className={classNames({ 'p-invalid': submitted && !!errors.tipoDocumento })}
                                        />
                                    )}
                                />
                                {errors.tipoDocumento && <small className="p-error">{errors.tipoDocumento.message}</small>}
                            </div>
                        </div>
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="numeroDocumento">Número documento</label>
                                <Controller
                                    name="numeroDocumento"
                                    control={control}
                                    render={({ field }) => (
                                        <InputText
                                            id="numeroDocumento"
                                            {...field}
                                            inputMode="numeric"
                                            maxLength={maxLengthDocumento}
                                            onInput={(e) => {
                                                const onlyNumbers = e.currentTarget.value.replace(/\D/g, '');
                                                field.onChange(onlyNumbers.slice(0, maxLengthDocumento));
                                            }}
                                            className={classNames({ 'p-invalid': submitted && !!errors.numeroDocumento })}
                                        />
                                    )}
                                />
                                {errors.numeroDocumento && <small className="p-error">{errors.numeroDocumento.message}</small>}
                            </div>
                            <div className="field col">
                                <label htmlFor="nombres">Nombres</label>
                                <Controller name="nombres" control={control} render={({ field }) => <InputText id="nombres" {...field} className={classNames({ 'p-invalid': submitted && !!errors.nombres })} />} />
                                {errors.nombres && <small className="p-error">{errors.nombres.message}</small>}
                            </div>
                        </div>
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="apellidoPaterno">Apellido paterno</label>
                                <Controller name="apellidoPaterno" control={control} render={({ field }) => <InputText id="apellidoPaterno" {...field} className={classNames({ 'p-invalid': submitted && !!errors.apellidoPaterno })} />} />
                                {errors.apellidoPaterno && <small className="p-error">{errors.apellidoPaterno.message}</small>}
                            </div>
                            <div className="field col">
                                <label htmlFor="apellidoMaterno">Apellido materno</label>
                                <Controller name="apellidoMaterno" control={control} render={({ field }) => <InputText id="apellidoMaterno" {...field} className={classNames({ 'p-invalid': submitted && !!errors.apellidoMaterno })} />} />
                                {errors.apellidoMaterno && <small className="p-error">{errors.apellidoMaterno.message}</small>}
                            </div>
                        </div>
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="login">Login</label>
                                <Controller name="login" control={control} render={({ field }) => <InputText id="login" {...field} className={classNames({ 'p-invalid': submitted && !!errors.login })} disabled={usuario.id > 0} />} />
                                {errors.login && <small className="p-error">{errors.login.message}</small>}
                            </div>
                            <div className="field col">
                                <label htmlFor="correo">Correo</label>
                                <Controller name="correo" control={control} render={({ field }) => <InputText id="correo" {...field} className={classNames({ 'p-invalid': submitted && !!errors.correo })} />} />
                                {errors.correo && <small className="p-error">{errors.correo.message}</small>}
                            </div>
                        </div>
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="usarMFA">Usar MFA</label>
                                <div className="field-checkbox mt-2">
                                    <Controller name="usarMFA" control={control} render={({ field }) => <Checkbox inputId="usarMFA" checked={field.value} onChange={(e: CheckboxChangeEvent) => field.onChange(e.checked)} />} />
                                    <label htmlFor="usarMFA" className="ml-2">
                                        Si
                                    </label>
                                </div>
                            </div>
                            <div className="field col">
                                <label htmlFor="tipoMFA">Tipo MFA</label>
                                <Controller
                                    name="tipoMFA"
                                    control={control}
                                    render={({ field }) => (
                                        <Dropdown
                                            id="tipoMFA"
                                            value={field.value}
                                            onChange={(e) => field.onChange(e.value)}
                                            options={tiposMFA}
                                            optionLabel="nombre"
                                            optionValue="valorEntero"
                                            placeholder="Seleccione"
                                            filter
                                            showClear
                                            disabled={!usarMFA}
                                            className={classNames({ 'p-invalid': submitted && !!errors.tipoMFA })}
                                        />
                                    )}
                                />
                                {errors.tipoMFA && <small className="p-error">{errors.tipoMFA.message}</small>}
                            </div>
                        </div>
                        <div className="formgrid grid">
                            <div className="field col">
                                <label htmlFor="mfaHabilitado">MFA Habilitado</label>
                                <div className="field-checkbox mt-2">
                                    <Controller
                                        name="mfaHabilitado"
                                        control={control}
                                        render={({ field }) => <Checkbox inputId="mfaHabilitado" checked={field.value} onChange={(e: CheckboxChangeEvent) => field.onChange(e.checked)} disabled={true} />}
                                    />
                                    <label htmlFor="mfaHabilitado" className="ml-2">
                                        Si
                                    </label>
                                </div>
                            </div>
                            <div className="field col">
                                <label htmlFor="estado">Estado</label>
                                <div className="field-checkbox mt-2">
                                    <Controller name="estado" control={control} render={({ field }) => <Checkbox inputId="estado" checked={field.value} onChange={(e: CheckboxChangeEvent) => field.onChange(e.checked)} />} />
                                    <label htmlFor="estado" className="ml-2">
                                        Activo
                                    </label>
                                </div>
                            </div>
                        </div>
                    </form>
                </div>
                <div className="grid">
                    <div className="col-7"></div>
                    <div className="col-5">
                        <div className="flex justify-content-end">{usuarioFooter}</div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default UsuarioDetail;
