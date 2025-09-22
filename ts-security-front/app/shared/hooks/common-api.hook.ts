import { useQuery } from '@tanstack/react-query';
import { CommonApiService } from '../services/api/common-api.service';

export const useSelectItemEmpresas = (enabled = false) => {
    return useQuery({
        queryKey: ['keySelectItemEmpresa'],
        queryFn: () => CommonApiService.getEmpresas(),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useAplicacionesByEmpresa = (idEmpresa:number,enabled = false) => {
    return useQuery({
        queryKey: ['keyAplicacionesByEmpresa', idEmpresa],
        queryFn: () => CommonApiService.getAplicacionesByEmpresa(idEmpresa),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useRolesByEmpresa = (idEmpresa:number,enabled = false) => {
    return useQuery({
        queryKey: ['keyRolesByEmpresa'],
        queryFn: () => CommonApiService.getRolesByEmpresa(idEmpresa),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useUsuariosByEmpresa = (idEmpresa:number,enabled = false) => {
    return useQuery({
        queryKey: ['keyUsuariosByEmpresa'],
        queryFn: () => CommonApiService.getUsuariosByEmpresa(idEmpresa),
        staleTime: 0,
        retry: 1,
        enabled
    });
};