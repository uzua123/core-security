'use client';
import { LayoutProvider } from '../layout/context/layoutcontext';
import { PrimeReactProvider } from 'primereact/api';
import 'primereact/resources/primereact.css';
import 'primeflex/primeflex.css';
import 'primeicons/primeicons.css';
import '../styles/layout/layout.scss';
import '../styles/demo/Demos.scss';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { MenuProvider } from '@/layout/context/menucontext';
import { UserProvider } from '@/layout/context/usercontext';
import '/styles/globals.css';
import { ToastProvider } from './shared/contexts/toastcontext';

interface RootLayoutProps {
  readonly children: React.ReactNode;
}
const queryClient = new QueryClient();

export default function RootLayout({ children }: RootLayoutProps) {
    return (
        <html lang="es" suppressHydrationWarning>
            <head>
                <link id="theme-css" href={`/themes/lara-light-indigo/theme.css`} rel="stylesheet"></link>
            </head>
            <body>
                <QueryClientProvider client={queryClient}>
                    <PrimeReactProvider>
                        <LayoutProvider>
                            <UserProvider>
                                <MenuProvider>
                                    <ToastProvider>
                                        {children}
                                    </ToastProvider>
                                </MenuProvider>
                            </UserProvider>
                        </LayoutProvider>
                    </PrimeReactProvider>
                </QueryClientProvider>
            </body>
        </html>
    );
}
