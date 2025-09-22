# 🖥️ ts-security-front - Frontend de TsSecurity

**TsSecurity** es una solución modular y escalable para la gestión de seguridad, roles, permisos, usuarios y recursos en aplicaciones empresariales.  
Este repositorio corresponde al **frontend** de la plataforma, desarrollado con **React**, consumiendo las APIs del backend de TsSecurity.

---

## 🎯 Objetivo

Proporcionar una **interfaz web moderna** para la administración centralizada de autenticación, autorización y accesos dentro de una organización.

---

## 🧱 Arquitectura

El sistema está construido sobre **React** con organización modular por funcionalidades.  
Cada módulo se encuentra dentro de `app/modules`, siguiendo un enfoque **feature-based architecture** para escalar fácilmente.

### ✅ Tecnologías utilizadas

- **React 18** (UI dinámica)  
- **TypeScript 5** (tipado fuerte)  
- **PrimeReact + PrimeFlex + PrimeIcons** (componentes de UI)  
- **Next.js 14** (Framework de React con SSR/SSG)  
- **TanStack React Query** (caché y manejo de estado del servidor)  
- **Axios** (cliente HTTP para APIs)  
- **React Hook Form + Yup** (formularios y validaciones)  
- **Chart.js** (gráficas para dashboards)  
- **Sass** (estilos)  
- **ESLint + Prettier** (estándares de código)

---

## 📦 Funcionalidades principales

| Módulo | Descripción |
|--------|-------------|
| **Login & Auth** | Autenticación y persistencia de sesión (JWT). |
| **Empresas** | Gestión de empresas registradas. |
| **Aplicaciones** | Administración de aplicaciones y versiones. |
| **Usuarios** | CRUD de usuarios y asignación de roles. |
| **Roles** | Creación y edición de perfiles de acceso. |
| **Permisos** | Asignación de acciones a roles por recurso. |
| **Recursos** | Definición de menús, pantallas y módulos. |
| **Acciones** | Operaciones disponibles (crear, editar, eliminar, etc.). |
| **Asignación Rol-Usuario** | Gestión de relaciones usuario ↔ rol. |
| **Dashboard** | Estadísticas y métricas con gráficas. |
| **Exportar/Importar** | Manejo masivo de configuraciones vía Excel. |

---

## 🔐 Seguridad

- **Autenticación con JWT** emitido por el backend  
- **Autorización dinámica**: menús y acciones según el rol  
- **Protección de rutas** con guards en el frontend  
- **Almacenamiento seguro** en `LocalStorage` y `SessionStorage`  
- **Expiración de sesión** controlada por backend

---

## 📐 Estructura de carpetas

```bash
app/
 ├─ auth/                         # Módulo de autenticación
 ├─ modules/                      # Funcionalidades principales
 │   ├─ acciones/                 # Gestión de acciones
 │   ├─ aplicaciones/             # Administración de aplicaciones
 │   ├─ asignacion-rol-usuario/   # Asignación de roles a usuarios
 │   ├─ dashboards/               # Métricas y estadísticas
 │   ├─ empresas/                 # Gestión de empresas
 │   ├─ exportar-importar/        # Importación y exportación
 │   ├─ permisos/                 # Permisos por rol
 │   ├─ recursos/                 # Menús y recursos
 │   ├─ roles/                    # Gestión de roles
 │   └─ usuarios/                 # Administración de usuarios
 ├─ guards/                       # Protecciones de rutas
 ├─ shared/                       # Componentes y utilidades compartidas
 ├─ layout/                       # Layout principal
 ├─ styles/                       # Estilos globales
 └─ types/                        # Tipos y definiciones TS
```

---

## ⚙️ Variables de entorno

El proyecto requiere definir variables en **`.env.local`** para entorno local y en **`.env.production`** para despliegue.

### 📌 `.env.local`
```env
NEXT_PUBLIC_API_BASE_URL=https://localhost:7127

# Local Storage
NEXT_PUBLIC_LOCAL_STORAGE_USER=tssecurity_user
NEXT_PUBLIC_LOCAL_STORAGE_MENU=tssecurity_menu
NEXT_PUBLIC_LOCAL_STORAGE_EMPRESA=tssecurity_empresa

# Session Storage
NEXT_PUBLIC_SESSION_STORAGE_EMAIL=tssecurity_email
```

### 📌 `.env.production`
```env
NEXT_PUBLIC_API_BASE_URL=https://www.ts-secu.somee.com

# Local Storage
NEXT_PUBLIC_LOCAL_STORAGE_USER=tssecurity_user
NEXT_PUBLIC_LOCAL_STORAGE_MENU=tssecurity_menu
NEXT_PUBLIC_LOCAL_STORAGE_EMPRESA=tssecurity_empresa

# Session Storage
NEXT_PUBLIC_SESSION_STORAGE_EMAIL=tssecurity_email
```

> 🔒 **Nota:** el archivo `.env.local` está en `.gitignore` y **no se debe subir** al repositorio.  
> Se recomienda incluir un `.env.example` con los **nombres** de variables (sin credenciales) para el equipo.

---

## 🚀 Instalación y ejecución

### 1️⃣ Clonar el repositorio
```bash
git clone https://github.com/tu-empresa/ts-security-front.git
cd ts-security-front
```

### 2️⃣ Instalar dependencias
```bash
npm install
```

### 3️⃣ Ejecutar en modo desarrollo
```bash
npm run dev
```
Aplicación disponible en 👉 http://localhost:3000

### 4️⃣ Construir para producción
```bash
npm run build
npm run start
```

---

## 📜 Scripts útiles

| Script           | Descripción                           |
|------------------|---------------------------------------|
| `npm run dev`    | Levanta el servidor en desarrollo.    |
| `npm run build`  | Compila el proyecto para producción.  |
| `npm run start`  | Inicia la app ya compilada.           |
| `npm run lint`   | Ejecuta ESLint para validar código.   |
| `npm run format` | Formatea el código con Prettier.      |

---

## 📝 Notas

- El frontend consume las APIs del backend **TsSecurity**.  
- Para producción, asegúrate de configurar `NEXT_PUBLIC_API_BASE_URL` en `.env.production`.  
- Se recomienda levantar **backend y frontend en paralelo** para probar el flujo completo.

