import { useContext } from 'react';
import { ToastContext } from '../../contexts/toastcontext';

export const useToast = () => {
    const context = useContext(ToastContext);
    
    if (!context) {
        throw new Error('useAppToast must be used within a ToastProvider');
    }
    
    return context; 
};