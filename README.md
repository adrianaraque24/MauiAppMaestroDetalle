# MauiApp Maestro - Detalle (Vehículos y Mantenimientos)

Una aplicación móvil desarrollada con **.NET MAUI** que implementa el patrón de diseño Maestro-Detalle utilizando una base de datos local **SQLite**.

## Descripción

Esta aplicación permite gestionar una lista de **Vehículos** (Maestro) y llevar un registro de sus **Mantenimientos** (Detalle). Los datos se almacenan localmente en el dispositivo utilizando SQLite, lo que permite el funcionamiento offline.

## Características

- Interfaz de usuario multiplataforma construida con **XAML** y **C#**.
- Navegación fluida implementando el patrón Maestro-Detalle.
- Base de datos local **SQLite** para persistencia de datos.
- Operaciones CRUD (Crear, Leer, Actualizar, Borrar) para Vehículos y Mantenimientos.

## Capturas de Pantalla (Windows y Android)

Las capturas estan organizadas por plataforma y por operacion CRUD.

### 🖥️ Windows Machine

**Vehiculos - Leer**
| |
| :---: |
| <img src="./Screenshots/Cap3.png" width="250"/> |

**Vehiculos - Crear**
| |
| :---: |
| <img src="./Screenshots/Cap1.png" width="250"/> |

**Vehiculos - Actualizar**
| |
| :---: |
| <img src="./Screenshots/Cap2.png" width="250"/> |

**Vehiculos - Borrar**
| |
| :---: |
| <img src="./Screenshots/Cap4.png" width="250"/> |

**Mantenimientos - Leer**
| |
| :---: |
| <img src="./Screenshots/Cap6.png" width="250"/> |

**Mantenimientos - Crear**
| |
| :---: |
| <img src="./Screenshots/Cap5.png" width="250"/> |

**Mantenimientos - Actualizar**
| |
| :---: |
| <img src="./Screenshots/Cap7.png" width="250"/> |

**Mantenimientos - Borrar**
| |
| :---: |
| <img src="./Screenshots/Cap8.png" width="250"/> |

### 🤖 Android (Emulador)

**Vehiculos - Leer**
| | |
| :---: | :---: |
| <img src="./Screenshots/Cap10.png" width="250"/> | <img src="./Screenshots/Cap12.png" width="250"/> |

**Vehiculos - Crear**
| |
| :---: |
| <img src="./Screenshots/Cap9.png" width="250"/> |

**Vehiculos - Actualizar**
| |
| :---: |
| <img src="./Screenshots/Cap11.png" width="250"/> |

**Vehiculos - Borrar**
| |
| :---: |
| <img src="./Screenshots/Cap13.png" width="250"/> |

**Mantenimientos - Leer**
| |
| :---: |
| <img src="./Screenshots/Cap15.png" width="250"/> |

**Mantenimientos - Crear**
| |
| :---: |
| <img src="./Screenshots/Cap14.png" width="250"/> |

**Mantenimientos - Actualizar**
| |
| :---: |
| <img src="./Screenshots/Cap16.png" width="250"/> |

**Mantenimientos - Borrar**
| |
| :---: |
| <img src="./Screenshots/Cap17.png" width="250"/> |

## 🛠️ Tecnologías Utilizadas

- [.NET MAUI (.NET 9.0)](https://dotnet.microsoft.com/en-us/apps/maui)
- SQLite (sqlite-net-pcl)
- C# & XAML

## 🚀 Requisitos Previos

Para compilar y ejecutar este proyecto necesitas tener instalado:

- [Visual Studio 2022](https://visualstudio.microsoft.com/) o Visual Studio Code.
- Carga de trabajo de desarrollo de **.NET MAUI**.
- Emulador de Android, simulador de iOS o un dispositivo físico configurado para desarrollo.

## ⚙️ Cómo ejecutar el proyecto

1. Clona este repositorio:
   ```bash
   git clone https://github.com/TuUsuario/TuRepositorio.git
   ```
2. Abre la solución `MauiAppMaestroDetalle.sln` en tu entorno de desarrollo.
3. El administrador de paquetes debería restaurar los paquetes de NuGet automáticamente.
4. Selecciona tu plataforma de destino en el menú de ejecución (por ejemplo, *Android Emulator* o *Windows Machine*).
5. Presiona `F5` o haz clic en el botón de Ejecutar.

## Ejemplos de Consultas SQL Utilizadas

Creación de Tablas con Relación:
```sql
CREATE TABLE IF NOT EXISTS Vehiculos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Marca TEXT NOT NULL,
    Modelo TEXT NOT NULL,
    Anio INTEGER NOT NULL 
);

CREATE TABLE IF NOT EXISTS Mantenimientos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    VehiculoId INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Tipo TEXT NOT NULL,
    Costo REAL NOT NULL,
    FOREIGN KEY(VehiculoId) REFERENCES Vehiculos(Id) ON DELETE CASCADE
);
```

Inserción de un Vehículo:
```sql
INSERT INTO Vehiculos (Marca, Modelo, Anio) VALUES (@Marca, @Modelo, @Anio);
```

Consulta Maestra (Todos los Vehículos):
```sql
SELECT * FROM Vehiculos;
```

Consulta Detalle (Mantenimientos por VehículoId):
```sql
SELECT * FROM Mantenimientos WHERE VehiculoId = @VehiculoId ORDER BY Fecha DESC;
```
