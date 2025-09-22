/* eslint-disable @next/next/no-img-element */

import React, { useContext, useEffect, useState } from 'react';
import AppMenuitem from './AppMenuitem';
import { LayoutContext } from './context/layoutcontext';
import { MenuContext, MenuProvider } from './context/menucontext';
import { AppMenuItem } from '@/types';
import { SecurityMenuItem } from '@/app/auth/interfaces/auth.interface';

const AppMenu = () => {
    const { layoutConfig } = useContext(LayoutContext);
    const { menuItems } = useContext(MenuContext);  // usa los items del contexto

    // const [model1, setModel1] = useState<AppMenuItem[]>([]);
    //  const [model, setModel] = useState<SecurityMenuItem[]>([]);
    // const [model, setModel] = useState<any[]>([]);

    // useEffect(() => {
    //     const storedMenu = localStorage.getItem('tssecurity_menu');
    //     if (storedMenu) {
    //         try {
    //             const parsedMenu = JSON.parse(storedMenu);
    //             setModel(parsedMenu);
    //         } catch (error) {
    //             console.error('Error parsing menu from localStorage:', error);
    //         }
    //     }
    // }, []);

    // const model: AppMenuItem[] = [
    //     {
    //         label: 'Inicio',
    //         items: [{ label: 'Dashboard', icon: 'pi pi-chart-line', to: '/' }]
    //     },
    //     {
    //         label: 'Configuración',
    //         items: [
    //             { label: 'Empresas', icon: 'pi pi-building', to: '/modules/empresas' },
    //             { label: 'Aplicación', icon: 'pi pi-th-large', to: '/modules/aplicaciones' },
    //             { label: 'Menú', icon: 'pi pi-bars', to: '/modules/menus' },
    //             { label: 'Roles', icon: 'pi pi-id-card', to: '/modules/roles', class: 'rotated-icon' },
    //             { label: 'Asignación menú a rol', icon: 'pi pi-share-alt', to: '/modules/asignacion-menu-rol' },
    //             { label: 'Usuarios', icon: 'pi pi-users', to: '/modules/usuarios' },
    //             { label: 'Asignación rol a usuario', icon: 'pi pi-user-edit', to: '/modules/asignacion-rol-usuario' }
    //         ]
    //     }
    // ];

    //  const model: AppMenuItem[] = [
    //     {
    //         label: 'Inicio',
    //         items: [{ label: 'Dashboard', icon: 'pi pi-chart-line', to: '/' }]
    //     },
    //     {
    //         label: 'Configuración',
    //         items: [
    //             { label: 'Empresas', icon: 'pi pi-building', to: '/modules/empresas' },
    //             { label: 'Aplicación', icon: 'pi pi-th-large', to: '/modules/aplicaciones' },
    //             { label: 'Menú', icon: 'pi pi-bars', to: '/modules/menus' },
    //             { label: 'Roles', icon: 'pi pi-id-card', to: '/modules/roles', class: 'rotated-icon' },
    //             { label: 'Asignación menú a rol', icon: 'pi pi-share-alt', to: '/modules/asignacion-menu-rol' },
    //             { label: 'Usuarios', icon: 'pi pi-users', to: '/modules/usuarios' },
    //             { label: 'Asignación rol a usuario', icon: 'pi pi-user-edit', to: '/modules/asignacion-rol-usuario' },
    //             // { label: 'Parámetros', icon: 'pi pi-cog', to: '/modules/parametros' },
    //             // { label: 'Prueba', icon: 'pi pi-cog', to: '/modules/prueba' }

    //             // { label: 'Empresas', icon: 'pi pi-building', to: '/pages/empresas' },
    //             // { label: 'Aplicación', icon: 'pi pi-th-large', to: '/pages/aplicaciones' },
    //             // { label: 'Menú', icon: 'pi pi-bars', to: '/pages/menus' },
    //             // { label: 'Roles', icon: 'pi pi-id-card', to: '/pages/roles', class: 'rotated-icon' },
    //             // { label: 'Asignación menú a rol', icon: 'pi pi-share-alt', to: '/pages/asignacion-menu-rol' },
    //             // { label: 'Usuarios', icon: 'pi pi-users', to: '/pages/usuarios' },
    //             // { label: 'Asignación rol a usuario', icon: 'pi pi-user-edit', to: '/pages/asignacion-rol-usuario' },
    //             // { label: 'Parámetros', icon: 'pi pi-cog', to: '/pages/parametros' },
    //         ]
    //     }
    // ];

    // return (
    //     <MenuProvider>
    //         <ul className="layout-menu">
    //             {menuItems.map((item, i) => {
    //                 return !item?.seperator ? <AppMenuitem item={item} root={true} index={i} key={item.label} /> : <li className="menu-separator"></li>;
    //             })}
    //         </ul>
    //     </MenuProvider>
    // );

 return (
        <ul className="layout-menu">
            {menuItems.map((item, i) =>
                !item?.seperator ? (
                    <AppMenuitem item={item} root={true} index={i} key={item.label} />
                ) : (
                    <li className="menu-separator" key={`sep-${i}`}></li>
                )
            )}
        </ul>
    );
};

export default AppMenu;
