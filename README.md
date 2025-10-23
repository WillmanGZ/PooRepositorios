# 🧩 Gestión de Clientes

Aplicación de consola desarrollada en **C#** que demuestra el uso de **Programación Orientada a Objetos (POO)** y el **patrón de diseño Repositorio**.  
El sistema permite realizar operaciones CRUD completas sobre una lista de clientes, utilizando una **base de datos lógica estática**, un **repositorio**, y un **servicio intermedio** que gestiona la lógica de negocio.

---

## 🧠 Conceptos aplicados
- Programación Orientada a Objetos (POO)
- Patrón Repositorio
- Lógica de negocio separada
- Base de datos lógica simulada
- CRUD completo

---

## 🧱 Estructura del proyecto
PooRepositorios/
│
├── Models/
│ ├── Persona.cs
│ └── Cliente.cs
│
├── Data/
│ └── Database.cs
│
├── Repositories/
│ ├── IClienteRepositorio.cs
│ └── ClienteRepositorio.cs
│
├── Services/
│ └── ClienteServicio.cs
│
└── Program.cs

---

## ⚙️ Funcionalidades
- Listar clientes
- Crear cliente
- Actualizar cliente
- Eliminar cliente
- Buscar cliente por ID

Cada opción se gestiona desde un menú en consola intuitivo.

---

## 🚀 Ejecución
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/WillmanGZ/PooRepositorios.git
   ```
2. Abrir el proyecto en Visual Studio, VS Code o Rider.
3. Compilar y ejecutar:
   ```bash
   dotnet run
   ```

---

## 📄 Licencia
Este proyecto es de uso libre con fines educativos.
