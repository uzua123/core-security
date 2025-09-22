import React, { useState, createContext, useEffect, useMemo } from 'react';
import { AppMenuItem, ChildContainerProps, MenuContextProps } from '@/types';
import { environment } from '@/app/shared/configs/config';

export const MenuContext = createContext({} as MenuContextProps);

export const MenuProvider = ({ children }: ChildContainerProps) => {
    const [activeMenu, setActiveMenu] = useState('');
    const [menuItems, setMenuItems] = useState<AppMenuItem[]>([]);

    useEffect(() => {
        const storedMenu = localStorage.getItem(environment.LOCAL_STORAGE.MENU);
        if (storedMenu) {
            try {
                const parsedMenu = JSON.parse(storedMenu);
                setMenuItems(parsedMenu);
            } catch (error) {
                console.error('Error parsing menu from localStorage:', error);
            }
        }
    }, []);

    // Función recursiva para buscar menú por ruta
    const findMenuByPath = (items: AppMenuItem[], path: string): AppMenuItem | null => {
        for (const item of items) {
            if (item.to === path) return item;
            if (item.items) {
                const found = findMenuByPath(item.items, path);
                if (found) return found;
            }
        }
        return null;
    };
    const hasAction = (path: string, action: string): boolean => {
        const menu = findMenuByPath(menuItems, path);
        if (menu && Array.isArray(menu.actions)) {
            return menu.actions.includes(action);
        }
        return false;
    };

    const getActions = (path: string): string[] => {
        const menu = findMenuByPath(menuItems, path);
        return menu?.actions || [];
    };

    const value = useMemo(
        () => ({
            activeMenu,
            setActiveMenu,
            menuItems,
            setMenuItems,
            hasAction,
            getActions
        }),
        [activeMenu, menuItems]
    );

    return <MenuContext.Provider value={value}>{children}</MenuContext.Provider>;
};
