# Sistema de Gestión de Inventario y Ventas

Este es un sistema completo de gestión de inventario y ventas desarrollado en C# utilizando Windows Forms y SQL Server. El sistema está diseñado para administrar eficientemente los procesos comerciales de una pequeña o mediana empresa, incluyendo la gestión de productos, proveedores, clientes, compras y ventas.

## 📋 Características Principales

### 🔐 Seguridad y Acceso
*   **Login de Usuarios**: Sistema de autenticación seguro.
*   **Gestión de Roles**: Control de acceso basado en roles (Administrador, Vendedor, Almacenero).
*   **Gestión de Usuarios**: Administración de cuentas de usuario con diferentes niveles de acceso.

### 📦 Gestión de Inventario
*   **Categorías**: Clasificación de productos por categorías.
*   **Artículos**: Gestión detallada de productos (código, nombre, descripción, imagen, stock).
*   **Presentaciones**: Manejo de diferentes presentaciones de productos.

### 👥 Socios de Negocio
*   **Proveedores**: Registro y gestión de información de proveedores.
*   **Clientes**: Base de datos de clientes para seguimiento de ventas.

### 💰 Transacciones
*   **Ingresos (Compras)**: Registro de compras a proveedores, actualizando automáticamente el stock.
*   **Ventas**: Punto de venta para registrar salidas de productos, generando comprobantes.

### 📊 Reportes
*   Generación de reportes para análisis de datos (ventas, inventario, etc.).

## 🛠️ Tecnologías Utilizadas

*   **Lenguaje**: C#
*   **Framework**: .NET Framework
*   **Tipo de Aplicación**: Windows Forms (Escritorio)
*   **Base de Datos**: Microsoft SQL Server
*   **Arquitectura**: N-Capas (Capas)
    *   **Sistema.Presentacion**: Interfaz de usuario.
    *   **Sistema.Negocio**: Lógica de negocio.
    *   **Sistema.Datos**: Acceso a datos.
    *   **Sistema.Entidad**: Definición de objetos de dominio.

## 🚀 Instalación y Configuración

### Requisitos Previos
*   Visual Studio 2019 o superior.
*   Microsoft SQL Server.

### Pasos para Ejecutar
1.  **Clonar el Repositorio**:
    ```bash
    git clone https://github.com/frankcoste/Sistema-de-gestion-de-inventario-y-ventas.git
    ```
2.  **Base de Datos**:
    *   Asegúrate de tener una instancia de SQL Server corriendo.
    *   Configura la cadena de conexión en el archivo `App.config` dentro del proyecto `Sistema.Presentacion` (y `Sistema.Datos` si aplica) para que apunte a tu instancia local.
    *   *(Nota: Si hay scripts de base de datos disponibles en el repositorio, ejecútalos para crear la estructura de tablas y procedimientos almacenados).*

3.  **Compilar y Ejecutar**:
    *   Abre el archivo `Sistema.sln` con Visual Studio.
    *   Compila la solución (Build -> Build Solution).
    *   Ejecuta el proyecto `Sistema.Presentacion` como proyecto de inicio.

## 🤝 Contribución

Las contribuciones son bienvenidas. Por favor, abre un issue primero para discutir qué te gustaría cambiar.

## 📄 Licencia

[MIT](https://choosealicense.com/licenses/mit/)
