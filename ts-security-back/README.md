# 🛡️ TsSecurity - Sistema de Seguridad y Gestión de Accesos

**TsSecurity** es una solución modular y escalable para la gestión de seguridad, roles, permisos, usuarios y recursos en aplicaciones empresariales. Diseñado con una arquitectura limpia y moderna, permite controlar el acceso a recursos, importar/exportar configuraciones y auditar actividades de forma eficiente.

---

## 🎯 Objetivo

Proporcionar un sistema centralizado de autenticación, autorización y administración de accesos que pueda integrarse fácilmente con cualquier aplicación o plataforma dentro de una organización.

---

## 🧱 Arquitectura

El sistema sigue un patrón de **Clean Architecture** con capas bien definidas:


### ✅ Tecnologías utilizadas
- **.NET 8** (APIs REST/ Controllers)
- **Entity Framework Core** (Persistencia)
- **Mapster** (Mapeo de objetos)
- **FluentValidation** (Validación de modelos)
- **JWT** (Autenticación)
- **ClosedXML / Excel Services** (Importación/Exportación)
- **CQRS ligero** (sin MediatR para operaciones simples)

---

## 📦 Funcionalidades principales

| Módulo | Descripción |
|-------|-------------|
| **Empresa** | Gestión de empresas registradas en el sistema. |
| **Aplicación** | Administración de aplicaciones y sus versiones. |
| **Recurso** | Definición de menús, módulos y pantallas del sistema. |
| **Acción** | Operaciones permitidas (crear, editar, eliminar, etc.). |
| **Rol** | Perfiles de usuario con permisos asociados. |
| **Usuario** | Gestión de usuarios, autenticación y MFA. |
| **Permiso** | Asignación de acciones a roles por recurso. |
| **Importación** | Carga masiva de configuraciones mediante Excel. |
| **Exportación** | Generación de plantillas Excel con toda la configuración. |
| **Dashboard** | Métricas de uso, usuarios activos, porcentaje de uso por aplicación. |
| **Seguridad** | Login, recuperación de contraseña, menús dinámicos, acciones por ruta. |

---

## 🔐 Seguridad

- **Autenticación**: JWT con tokens firmados.
- **Autorización**: Menús y acciones dinámicas por rol.
- **Recuperación de contraseña**: Enlace temporal con código de 6 dígitos.
- **Restricción por fechas**: Bloqueo de acceso por rangos de fecha.
- **MFA (Multi-Factor Authentication)**: Soporte para autenticación en dos pasos.

---

## 📥 Importación / 📤 Exportación

### 📤 Exportar
- Genera una plantilla Excel con:
  - Recursos y subrecursos
  - Acciones por recurso
  - Usuarios y roles asignados
  - Matriz de permisos (rol vs. recurso-acción)

### 📥 Importar
- Carga masiva desde Excel:
  - Recursos y jerarquías
  - Acciones
  - Usuarios y asignación de roles
  - Permisos por rol
- Validación en tiempo real y reporte de errores por hoja.

---

## 📐 Estructura de carpetas

---

## ✅ Principios aplicados

- **Sin MediatR innecesario**: Llamadas directas a servicios.
- **Sin AutoMapper**: Uso de **Mapster** con configuración mínima.
- **Controladores delgados**: Sin lógica de negocio.
- **Respuestas estandarizadas**: `Response<T>` con `succeeded`, `data`, `message`.
- **Validaciones robustas**: Con `FluentValidation`.
- **CQRS ligero**: Separación clara entre consultas y comandos, sin sobrecarga.

---

## 🧪 Pruebas

- **Unit Testing**: Falta implementar (recomendado: xUnit + Moq).
- **Integration Testing**: Falta implementar.

---

## 🚀 Cómo empezar

1. Clona el repositorio:
   ```bash
   git clone https://github.com/tu-empresa/TsSecurity.git
