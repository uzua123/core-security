'use client';

import { PrimeReactContext } from 'primereact/api';
import { InputSwitchChangeEvent } from 'primereact/inputswitch';
import { RadioButtonChangeEvent } from 'primereact/radiobutton';
import { Sidebar } from 'primereact/sidebar';
import React, { useContext, useEffect, useState } from 'react';
import { AppConfigProps, LayoutConfig, LayoutState } from '@/types';
import { LayoutContext } from './context/layoutcontext';
import { useRouter } from 'next/navigation';
import { Divider } from 'primereact/divider';
import { Dropdown, DropdownChangeEvent } from 'primereact/dropdown';
import { SelectOption } from '@/app/shared/interfaces/common.interface';
import { useUser } from './context/usercontext';
import { useSelectItemEmpresas } from '@/app/shared/hooks/common-api.hook';
import { environment } from '@/app/shared/configs/config';
import { useLogout } from '@/app/auth/hooks/auth.hook';

const AppConfig = (props: AppConfigProps) => {
    const router = useRouter();
    const { usuario } = useUser();

    const { layoutConfig, setLayoutConfig, layoutState, setLayoutState } = useContext(LayoutContext);
    const { setRipple, changeTheme } = useContext(PrimeReactContext);

    const onConfigButtonClick = () => {
        setLayoutState((prevState: LayoutState) => ({ ...prevState, configSidebarVisible: true }));
    };

    const onConfigSidebarHide = () => {
        setLayoutState((prevState: LayoutState) => ({ ...prevState, configSidebarVisible: false }));
    };

    const changeInputStyle = (e: RadioButtonChangeEvent) => {
        setLayoutConfig((prevState: LayoutConfig) => ({ ...prevState, inputStyle: e.value }));
    };

    const changeRipple = (e: InputSwitchChangeEvent) => {
        setRipple?.(e.value as boolean);
        setLayoutConfig((prevState: LayoutConfig) => ({ ...prevState, ripple: e.value as boolean }));
    };

    const _changeTheme = (theme: string, colorScheme: string) => {
        changeTheme?.(layoutConfig.theme, theme, 'theme-css', () => {
            setLayoutConfig((prevState: LayoutConfig) => ({ ...prevState, theme, colorScheme }));
        });
    };

    const applyScale = () => {
        document.documentElement.style.fontSize = layoutConfig.scale + 'px';
    };

    useEffect(() => {
        applyScale();
    }, [layoutConfig.scale]);

    const { mutate: mutateLogout } = useLogout();

    const cerrarSession = () => {
        onConfigSidebarHide();
        // const rememberedUser = localStorage.getItem('tssecurity_rememberme');
        // if (!rememberedUser) {
        //     localStorage.removeItem(environment.LOCAL_STORAGE.USER);
        // }

        mutateLogout();

        // localStorage.removeItem(environment.LOCAL_STORAGE.MENU);
        // localStorage.removeItem(environment.LOCAL_STORAGE.EMPRESA);
        // router.push('/auth/login');
    };

    // Estado
    const [listEmpresa, setListEmpresa] = useState<SelectOption[]>([]);
    const [empresa, setEmpresa] = useState<SelectOption | null>(null);

    const [firstLoad, setFirstLoad] = useState<boolean>(true);
    const { data: dataEmpresas, isLoading: isLoadingEmpresas } = useSelectItemEmpresas(firstLoad);
    useEffect(() => {
        if (!isLoadingEmpresas && dataEmpresas) {
            setListEmpresa(dataEmpresas.data);
            const storedEmpresa = localStorage.getItem(environment.LOCAL_STORAGE.EMPRESA);
            if (storedEmpresa) {
                try {
                    const empresaGuardada: SelectOption = JSON.parse(storedEmpresa);
                    const seleccionada = dataEmpresas.data.find((e: SelectOption) => e.id === empresaGuardada.id);
                    if (seleccionada) {
                        setEmpresa(seleccionada);
                        setEmpresaSeleccionada(seleccionada);
                    }
                } catch (error) {
                    console.error('Error al parsear usuario del localStorage:', error);
                }
            }
            setFirstLoad(false);
        }
    }, [dataEmpresas, isLoadingEmpresas]);

    // Evento de selección
    const setEmpresaSeleccionada = (empresa: SelectOption | null) => {
        if (empresa) {
            setLayoutConfig((prev) => ({ ...prev, empresa: empresa }));
            localStorage.setItem(environment.LOCAL_STORAGE.EMPRESA, JSON.stringify(empresa));
        } else {
            setLayoutConfig((prev) => ({ ...prev, empresa: null }));
            localStorage.removeItem(environment.LOCAL_STORAGE.EMPRESA);
        }
    };

    const onSelectChange = (e: DropdownChangeEvent) => {
        setEmpresa(e.value);
        setEmpresaSeleccionada(e.value); // aquí ya maneja tanto layout como localStorage
    };

    return (
        <Sidebar visible={layoutState.configSidebarVisible} onHide={onConfigSidebarHide} position="right" className="layout-config-sidebar w-20rem">
            {!props.simple && (
                <>
                    <div>
                        <div className="flex flex-column align-items-center sm:align-items-start">
                            <span className="text-700 font-medium mb-1 md:mb-0">{usuario?.nombreCompleto || 'Usuario'}</span>
                            <div className="mt-1 text-500">{usuario?.nombreRol ?? 'Sin rol'}</div>
                        </div>
                    </div>
                    <Divider></Divider>
                    <h6>Seleccionar empresa</h6>
                    <div className="flex align-items-center">
                        <div className="field w-12 ">
                            <label htmlFor="empresaId">Empresa</label>
                            <Dropdown id="empresaId" value={empresa} onChange={onSelectChange} options={listEmpresa} optionLabel="descripcion" placeholder="Seleccione" className="w-12" filter showClear />
                        </div>
                    </div>
                    <Divider></Divider>
                    <h6></h6>
                    <div className="flex align-items-center">
                        <button type="button" className="p-link layout-topbar-button">
                            <i className="pi pi-user mr-2"></i>
                            <span>Perfil</span>
                        </button>
                    </div>
                    <h5></h5>
                    <div className="flex align-items-center">
                        <button type="button" className="p-link layout-topbar-button text-primary-500 font-bold" onClick={cerrarSession}>
                            <i className="pi pi-sign-out mr-2"></i>
                            <span className="">Cerrar Sesión</span>
                        </button>
                    </div>
                </>
            )}
        </Sidebar>
    );
};

export default AppConfig;
