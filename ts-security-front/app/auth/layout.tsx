import { Metadata } from 'next';
import React from 'react';
import { ToastProvider } from '../shared/contexts/toastcontext';

interface SimpleLayoutProps {
    readonly children: React.ReactNode;
}

export const metadata: Metadata = {
    title: 'TS - Security',
    description: 'Sistema de seguridad - TeamSoft.'
};

export default function SimpleLayout({ children }: SimpleLayoutProps) {
    return (
        <React.Fragment>
            {/* {children} */}
            {/* <AppConfig simple /> */}
            <ToastProvider>{children}</ToastProvider>
        </React.Fragment>
    );
}
