# Sistema de Gestión de Empleados – Cidenet S.A.S.

## Descripción General

Este proyecto es una aplicación web desarrollada en **ASP.NET Core MVC** que permite a Cidenet S.A.S. registrar, consultar, editar y eliminar empleados, cumpliendo estrictamente las reglas de negocio definidas en la prueba técnica.

El sistema reemplaza el manejo manual en hojas de cálculo por una solución estructurada, escalable y mantenible, permitiendo además la reutilización de la información en otros procesos de Talento Humano.

---

##  Arquitectura

La aplicación está desarrollada siguiendo principios de **Clean Architecture**, con separación clara de responsabilidades:

Presentation (MVC)
│
├── Controllers
├── Views
│
Application
│
├── DTOs
├── Exepciones
├── Helpers
├── Interfaces
├── Servicios
│
Domain
│
├── Entidades
├── Enums
│
Infrastructure
│
├── Migraciones
├── Persistence (DbContext)
├── Repositorios
│
Tests
│
├── Servicios



### Beneficios de esta arquitectura

- Bajo acoplamiento
- Alta mantenibilidad
- Facilidad para pruebas unitarias
- Escalabilidad futura
- Separación clara entre lógica de negocio y acceso a datos

---

## Tecnologías Utilizadas

- **.NET 8**
- **ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Server**
- **Bootstrap** (UI)
- **C# 12**

---

##  Funcionalidades Implementadas

- Registro de empleados con validaciones de negocio
- Generación automática y única de correo electrónico
- Listado de empleados
- Filtros dinámicos por múltiples campos
- Paginación (10 registros por página)
- Edición de empleados con regeneración de correo si aplica
- Eliminación de empleados con confirmación
- Manejo de excepciones
- Interfaz web amigable

---

##  Requisitos del Sistema

### Para ejecución local

- .NET SDK 8.0 o superior
- SQL Server 
- Visual Studio 2022  o VS Code
- Git


---

## Instalación y Ejecución Local

### 1. Clonar el repositorio

```bash
git clone https://github.com/Estivenp-dev/Cidenet-employee-mangment.git
cd repositorio

2. Configurar la cadena de conexión
Editar el archivo appsettings.json:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CidenetDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

3. Aplicar migraciones de base de datos
Desde la Consola del Administrador de Paquetes en Visual Studio:
-Update-Database

O desde la terminal:
-dotnet ef database update

Esto creará automáticamente la base de datos y las tablas necesarias.

4. Ejecutar la aplicación
dotnet run

---

## Pruebas Unitarias

El proyecto incluye pruebas unitarias enfocadas en la capa Application, donde reside la lógica de negocio principal del sistema.

Las pruebas fueron implementadas siguiendo buenas prácticas, aislando la lógica del acceso a datos mediante el uso de mocks, sin depender de infraestructura externa.

# Objetivo de las pruebas
Validar las reglas de negocio críticas del proceso de creación de empleados, garantizando la integridad de la información y el correcto funcionamiento ante escenarios válidos e inválidos.

# Casos de prueba cubiertos
No permite registrar un empleado con tipo y número de identificación duplicados.

Genera automáticamente un correo electrónico único cuando el correo base ya existe.

Permite la creación exitosa de un empleado cuando se cumplen todas las validaciones.

Tecnologías utilizadas en pruebas
xUnit como framework de pruebas.

Moq para la simulación de dependencias (repositorios).

FluentAssertions y aserciones nativas de xUnit.

Ejecución de las pruebas
Las pruebas pueden ejecutarse desde la raíz del proyecto con el siguiente comando:

dotnet test
O directamente desde Visual Studio utilizando el Explorador de pruebas.

## Notas Finales
Este proyecto fue desarrollado priorizando:

Código limpio y mantenible

Cumplimiento estricto de reglas de negocio

Buenas prácticas de arquitectura

Separación de responsabilidades

Facilidad de pruebas y extensibilidad

Autor
Estiven Parra
Prueba Técnica – Cidenet S.A.S.
Desarrollador de Software