using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppMaestroDetalle
{
    public class Mantenimientos
    {
        private string connectionString;
        private SqliteConnection connection;
        public Mantenimientos()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "vehiculos.db");
            connectionString = $"Data Source={dbPath}";
            connection = new SqliteConnection(connectionString);
            connection.Open();

            // Crear la tabla de mantenimientos si no existe
            connection.Execute(@"CREATE TABLE IF NOT EXISTS Mantenimientos (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                VehiculoId INTEGER NOT NULL,
                                Fecha TEXT NOT NULL,
                                Tipo TEXT NOT NULL,
                                Costo REAL NOT NULL,
                                FOREIGN KEY(VehiculoId) REFERENCES Vehiculos(Id) ON DELETE CASCADE)");
        }

        // Create
        public Mantenimiento Crear(int vehiculoId, string fecha, string tipo, double costo)
        {
            var nuevo = new Mantenimiento
            {
                VehiculoId = vehiculoId,
                Fecha = fecha,
                Tipo = tipo,
                Costo = costo
            };

            var recordsAfected = connection.Execute("INSERT INTO Mantenimientos (VehiculoId, Fecha, Tipo, Costo) VALUES (@VehiculoId, @Fecha, @Tipo, @Costo)", nuevo);

            if (recordsAfected == 0)
            {
                throw new Exception("No se pudo insertar el mantenimiento en la base de datos.");
            }
            else
            {
                var lastId = connection.QuerySingle<int>("SELECT last_insert_rowid()");
                nuevo.Id = lastId;
                return nuevo;
            }
        }

        // Read By VehiculoId
        public List<Mantenimiento> ReadByVehiculoId(int vehiculoId)
        {
            var data = connection.Query<Mantenimiento>("SELECT * FROM Mantenimientos WHERE VehiculoId = @VehiculoId ORDER BY Fecha DESC", new { VehiculoId = vehiculoId }).ToList();
            return data;
        }

        // Read By Id
        public Mantenimiento ReadByID(int id)
        {
            var data = connection.Query<Mantenimiento>("SELECT * FROM Mantenimientos WHERE Id = @Id", new { Id = id }).ToList();
            return data.FirstOrDefault();
        }

        // Update
        public void Update(int id, string fecha, string tipo, double costo)
        {
            var recordsAfected = connection.Execute("UPDATE Mantenimientos SET Fecha = @Fecha, Tipo = @Tipo, Costo = @Costo WHERE Id = @Id", new { Id = id, Fecha = fecha, Tipo = tipo, Costo = costo });
            if (recordsAfected == 0)
            {
                throw new Exception("No se pudo actualizar el mantenimiento en la base de datos.");
            }
        }

        // Delete
        public void Delete(int id)
        {
            var recordsAfected = connection.Execute("DELETE FROM Mantenimientos WHERE Id = @Id", new { Id = id });
            if (recordsAfected == 0)
            {
                throw new Exception("No se pudo eliminar el mantenimiento de la base de datos.");
            }
        }
    }
}
