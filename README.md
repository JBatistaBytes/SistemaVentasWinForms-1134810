# Sistema de Ventas WinForms

Sistema de gestión de ventas desarrollado como proyecto final para la asignatura **Laboratorio de Desarrollo de Software II**.

Este proyecto fue realizado utilizando **C# Windows Forms** y **SQL Server**, aplicando una arquitectura por capas para separar la presentación, la lógica de negocio, el acceso a datos y las entidades del sistema.

---

## Información del proyecto

- **Asignatura:** Laboratorio de Desarrollo de Software II
- **Tipo de proyecto:** Proyecto final
- **Estudiante:** Jean Batista
- **ID:** 1134810
- **Tecnología principal:** C# Windows Forms
- **Base de datos:** SQL Server
- **Arquitectura:** Modelo por capas
- **Operaciones:** Asíncronas con `async/await`

---

## Resumen del sistema

El sistema permite administrar las operaciones principales de un negocio comercial, incluyendo la gestión de usuarios, roles, clientes, proveedores, categorías, artículos, ingresos y ventas.

También cuenta con funcionalidades como inicio de sesión, control de acceso según el rol del usuario, recuperación de contraseña por correo electrónico, manejo de estados activo/inactivo, registro de compras e ingresos, registro de ventas, control de stock y anulación de documentos.

El objetivo principal del sistema es ofrecer una solución sencilla, organizada y funcional para controlar los procesos básicos de ventas e inventario en una empresa.

---

## Módulos principales

### Usuarios

Permite administrar los usuarios que tendrán acceso al sistema.

Funciones principales:

- Registrar usuarios.
- Actualizar información de usuarios.
- Activar y desactivar usuarios.
- Eliminar usuarios.
- Asignar roles.
- Validar correo electrónico.
- Controlar el acceso al sistema mediante login.

---

### Roles

Permite visualizar y administrar los roles utilizados dentro del sistema.

Roles principales:

- Administrador
- Vendedor
- Almacén

Cada rol define los permisos y accesos que tendrá el usuario dentro del sistema.

---

### Clientes

Permite registrar y administrar los clientes del negocio.

Funciones principales:

- Registrar clientes.
- Actualizar datos personales.
- Buscar clientes.
- Eliminar clientes.
- Validar documentos como cédula, RNC o pasaporte.

---

### Proveedores

Permite registrar y administrar los proveedores relacionados con los artículos o productos del negocio.

Funciones principales:

- Registrar proveedores.
- Actualizar información.
- Buscar proveedores.
- Eliminar proveedores.
- Validar datos de contacto y documentos.

---

### Categorías

Permite organizar los artículos por categorías.

Funciones principales:

- Crear categorías.
- Editar categorías.
- Activar y desactivar categorías.
- Eliminar categorías.
- Buscar categorías registradas.

---

### Artículos

Permite gestionar los productos disponibles en el sistema.

Funciones principales:

- Registrar artículos.
- Actualizar artículos.
- Asignar categorías.
- Definir precio de venta.
- Controlar stock.
- Activar y desactivar artículos.
- Generar códigos de barra.
- Buscar artículos por nombre o código.

---

### Ingresos

Permite registrar entradas de productos al inventario.

Funciones principales:

- Registrar ingresos de mercancía.
- Seleccionar proveedor.
- Agregar artículos al detalle del ingreso.
- Calcular subtotal, impuesto y total.
- Actualizar el stock de artículos.
- Anular ingresos.

---

### Ventas

Permite registrar las ventas realizadas a los clientes.

Funciones principales:

- Registrar ventas.
- Seleccionar cliente.
- Agregar artículos al detalle de venta.
- Calcular subtotal, impuesto, descuento y total.
- Descontar stock automáticamente.
- Anular ventas.
- Consultar detalles de ventas realizadas.

---

### Recuperación de contraseña

El sistema incluye un módulo para recuperar la contraseña mediante correo electrónico.

Funciones principales:

- Validar el correo del usuario.
- Generar código de recuperación.
- Enviar código por correo electrónico.
- Validar el código ingresado.
- Restablecer la contraseña.

---

## Arquitectura del sistema

El proyecto está organizado en capas para mejorar el orden, mantenimiento y escalabilidad del sistema.

```text
Sistema
│
├── Sistema.Entidad
│   └── Clases que representan las entidades del sistema.
│
├── Sistema.Datos
│   └── Clases encargadas de la conexión y comunicación con SQL Server.
│
├── Sistema.Negocios
│   └── Clases que contienen la lógica de negocio y validaciones.
│
└── Sistema.Presentacion
    └── Formularios Windows Forms e interfaz gráfica del usuario.
