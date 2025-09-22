'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { environment } from '../shared/configs/config';
import { Skeleton } from 'primereact/skeleton';

interface Props {
    children: React.ReactNode;
    requiredPath?: string;
}
// Función recursiva para buscar acceso en menú anidado
const hasAccessToPath = (menuItems: any[], requiredPath: string): boolean => {
    for (const item of menuItems) {
        if (item.to === requiredPath) {
            return true;
        }
        if (item.items && hasAccessToPath(item.items, requiredPath)) {
            return true;
        }
    }
    return false;
};

const AuthGuard = ({ children, requiredPath }: Props) => {
    const router = useRouter();
    const [isChecking, setIsChecking] = useState(true);

    useEffect(() => {
        const token = localStorage.getItem(environment.LOCAL_STORAGE.USER);
        const rawMenu = localStorage.getItem(environment.LOCAL_STORAGE.MENU);

        // Si no hay token, redirige a login
        if (!token) {
            localStorage.clear();
            router.replace('/auth/login');
            return;
        }

        // Si se requiere path y no hay menú cargado, redirige a unauthorized
        if (requiredPath) {
            if (!rawMenu) {
                router.replace('/unauthorized');
                return;
            }

            const menu = JSON.parse(rawMenu);
            const hasAccess = hasAccessToPath(menu, requiredPath);

            if (!hasAccess) {
                router.replace('/unauthorized');
                return;
            }
        }

        setIsChecking(false);
    }, [router, requiredPath]);

    if (isChecking) {
        return (
            <div className="p-0">
                <Skeleton width="100%" height="30rem" />
            </div>
        );
    }

    return <>{children}</>;
};

export default AuthGuard;