'use client';
import { LoginResponse } from '@/app/auth/interfaces/auth.interface';
import { environment } from '@/app/shared/configs/config';
import React, { createContext, useContext, useEffect, useState } from 'react';

interface UserContextType {
    usuario: LoginResponse | null;
    setUsuario: (usuario: LoginResponse | null) => void;
}

export const UserContext = createContext<UserContextType>({
    usuario: null,
    setUsuario: () => {}
});

export const UserProvider = ({ children }: { children: React.ReactNode }) => {
    const [usuario, setUsuario] = useState<LoginResponse | null>(null);
    
    useEffect(() => {
        const storedUsuario = localStorage.getItem(environment.LOCAL_STORAGE.USER);
        if (storedUsuario) {
            try {
                const parsedUsuario = JSON.parse(storedUsuario);
                setUsuario(parsedUsuario);
            } catch (error) {
                console.error('Error al parsear usuario del localStorage:', error);
            }
        }
    }, []);

    return <UserContext.Provider value={{ usuario, setUsuario }}>{children}</UserContext.Provider>;
};

export const useUser = () => useContext(UserContext);
