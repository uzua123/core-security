'use client';

// contexts/ToastContext.tsx
import { createContext, ReactNode, useRef, useCallback, useMemo } from 'react';
import { Toast } from 'primereact/toast';

interface ToastContextType {
    showSuccess: (message: string, title?: string) => void;
    showError: (message: string, title?: string) => void;
    showWarning: (message: string, title?: string) => void;
    showInfo: (message: string, title?: string) => void;
}

export const ToastContext = createContext<ToastContextType | null>(null);

export const ToastProvider = ({ children }: { children: ReactNode }) => {
    const toastRef = useRef<Toast>(null);

    const showSuccess = useCallback((message: string, title = 'Éxito') => {
        toastRef.current?.show({ severity: 'success', summary: title, detail: message, life: 3000 });
    }, []);

    const showError = useCallback((message: string, title = 'Error') => {
        toastRef.current?.show({ severity: 'error', summary: title, detail: message, life: 5000 });
    }, []);

    const showWarning = useCallback((message: string, title = 'Advertencia') => {
        toastRef.current?.show({ severity: 'warn', summary: title, detail: message, life: 4000 });
    }, []);

    const showInfo = useCallback((message: string, title = 'Información') => {
        toastRef.current?.show({ severity: 'info', summary: title, detail: message, life: 3000 });
    }, []);

    const contextValue = useMemo(
        () => ({
            showSuccess,
            showError,
            showWarning,
            showInfo
        }),
        [showSuccess, showError, showWarning, showInfo]
    );

    return (
        <ToastContext.Provider value={contextValue}>
            {children}
            <Toast ref={toastRef} position="top-right" />
        </ToastContext.Provider>
    );
};
