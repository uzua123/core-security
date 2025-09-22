/* eslint-disable @next/next/no-img-element */
'use client';
import { Button } from 'primereact/button';
import React from 'react';

import { usePermisos } from '@/app/shared/hooks/usePermisos';
import { MODULE_ROUTES } from '@/app/shared/configs/routes.config';
import { useRouter } from 'next/navigation';

const ExportarImportarList = () => {
    const route = MODULE_ROUTES.CONFIG.ACCIONES;
    const { puedeCrear, puedeEditar, puedeEliminar } = usePermisos(route);

    const router = useRouter();

    const handleExportar = () =>  {
        router.push(MODULE_ROUTES.CONFIG.EXPORTAR_IMPORTAR_DETALLE_EXPORTAR);
    };
    const handleImportar = () => {
        router.push(MODULE_ROUTES.CONFIG.EXPORTAR_IMPORTAR_DETALLE_IMPORTAR);
    };

    // Templates
    const header = (
        <div className="flex justify-content-between">
            <div>
                <Button label="Exportar" icon="pi pi-download" className="mr-2" onClick={handleExportar} raised size="small" />
                <Button label="Importar" icon="pi pi-upload" className="mr-2" onClick={handleImportar} raised size="small" />
            </div>
            <span className="p-input-icon-left"></span>
        </div>
    );

    return (
        <>
            {/* <AuthGuard requiredPath={route}>*/}
            {/* </AuthGuard> */}
            <div className="grid">
                <div className="col-12">
                    <div className="card shadow-2">
                        <div className="col-12 pb-4">
                            <span className="text-xl font-bold text-primary-900">
                                <i className="pi pi-cloud text-primary-500 text-xl mr-2"></i>
                                <span>Exportar / Importar</span>
                            </span>
                        </div>
                        <div className="col-12">{header}</div>
                    </div>
                </div>
            </div>
        </>
    );
};

export default ExportarImportarList;
