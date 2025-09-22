const isDev = process.env.NODE_ENV === 'development';
console.log("⚠️ ", process.env.NODE_ENV)

if (!process.env.NEXT_PUBLIC_API_BASE_URL) {
    console.warn("⚠️ Falta definir NEXT_PUBLIC_API_BASE_URL en tu archivo .env");
}

export const environment = {
    API_BASE_URL: isDev ? 'https://localhost:7127' : process.env.NEXT_PUBLIC_API_BASE_URL ?? '',
    LOCAL_STORAGE: {
        USER: process.env.NEXT_PUBLIC_LOCAL_STORAGE_USER ?? 'tssecurity_user',
        MENU: process.env.NEXT_PUBLIC_LOCAL_STORAGE_MENU ?? 'tssecurity_menu',
        EMPRESA: process.env.NEXT_PUBLIC_LOCAL_STORAGE_EMPRESA ?? 'tssecurity_empresa'
    },
    SESSION_STORAGE: {
        EMAIL: process.env.NEXT_PUBLIC_SESSION_STORAGE_EMAIL ?? 'tssecurity_email'
    }
};
