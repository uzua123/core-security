/* eslint-disable @next/next/no-img-element */

import Link from 'next/link';
import { classNames } from 'primereact/utils';
import React, { forwardRef, useContext, useEffect, useImperativeHandle, useRef, useState } from 'react';
import { AppTopbarRef, LayoutState } from '@/types';
import { LayoutContext } from './context/layoutcontext';
import { useUser } from './context/usercontext';

const AppTopbar = forwardRef<AppTopbarRef>((props, ref) => {
    const { layoutConfig, layoutState, onMenuToggle, showProfileSidebar, setLayoutState } = useContext(LayoutContext);
    const { usuario } = useUser();

    const menubuttonRef = useRef(null);
    const topbarmenuRef = useRef(null);
    const topbarmenubuttonRef = useRef(null);

    useImperativeHandle(ref, () => ({
        menubutton: menubuttonRef.current,
        topbarmenu: topbarmenuRef.current,
        topbarmenubutton: topbarmenubuttonRef.current
    }));

    const onConfigButtonClick = () => {
        setLayoutState((prevState: LayoutState) => ({ ...prevState, configSidebarVisible: true }));
    };

    return (
        <div className="layout-topbar shadow-4">
            <Link href="/" className="layout-topbar-logo">
                {/* <img src={`/layout/images/logo-${layoutConfig.colorScheme !== 'light' ? 'white' : 'dark'}.svg`} width="47.22px" height={'35px'} alt="logo" /> */}
                <img src={`/layout/images/ts_logo.jpg`} alt="logo" style={{ width: '77px', height: '70px' }} />
                <span className="font-bold" style={{ color: '#0769a8' }}>
                    TS SECURITY
                </span>
            </Link>

            <button ref={menubuttonRef} type="button" className="p-link layout-menu-button layout-topbar-button" onClick={onMenuToggle}>
                <i className="pi pi-bars" />
            </button>

            <div>
                <span className="layout-topbar-title">{layoutConfig.empresa?.descripcion}</span>
            </div>

            {/* Boton de 3 puntos vertical
            <button ref={topbarmenubuttonRef} type="button" className="p-link layout-topbar-menu-button layout-topbar-button" onClick={showProfileSidebar}>
                <i className="pi pi-ellipsis-v" />
            </button> 
            */}
            <button ref={topbarmenubuttonRef} type="button" className="p-link layout-topbar-menu-button layout-topbar-button" onClick={onConfigButtonClick}>
                <i className="pi pi-ellipsis-v" />
            </button>

            <div ref={topbarmenuRef} className={classNames('layout-topbar-menu', { 'layout-topbar-menu-mobile-active': layoutState.profileSidebarVisible })}>
                {/* <span style={{marginRight:"10px"}} onClick={onConfigButtonClick}> <i className="pi pi-chevron-down"></i></span> */}

                <div>
                    <div className="flex flex-column align-items-center sm:align-items-end">
                        <span className="text-700 font-medium mb-1 md:mb-0">{usuario?.nombreCompleto ?? 'Usuario'}</span>
                        <div className="mt-1 text-500">{usuario?.nombreRol ?? 'Sin rol'}</div>
                    </div>
                </div>
                <button type="button" className="p-link layout-topbar-button text-primary-500" onClick={onConfigButtonClick}>
                    <i className="pi pi-user"></i>
                    <span>Cuenta</span>
                </button>
            </div>
        </div>
    );
});

AppTopbar.displayName = 'AppTopbar';

export default AppTopbar;
