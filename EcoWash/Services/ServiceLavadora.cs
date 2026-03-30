using EcoWash.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EcoWash.Services
{
    internal class ServiceLavadora : IDisposable
    {
        #region Variables_Interfaz
        bool disposed;
        public ServiceLavadora()
        {
            disposed = false;
        }
        #endregion


        #region CRUD
        // METODOS CRUD

        // LISTAR
        public async Task<List<Lavadora>> Listar()
        {
            using (var _context = new EcoWashDbContext())
            {
                return await _context.Lavadoras
                    .Include(t => t.TiendaAsociada)
                    .AsNoTracking()
                    .OrderBy(u => u.Id)
                    .ToListAsync();
            }
        }

        // LISTAR ID
        public async Task<Lavadora?> Listar(int id)
        {
            using (var _context = new EcoWashDbContext())
            {
                return await _context.Lavadoras
                    .Include(t => t.TiendaAsociada)
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
            }
        }

        // INSERTAR
        public async Task<Lavadora> Insertar(Lavadora lavadora)
        {
            if (lavadora == null) throw new ArgumentNullException(nameof(lavadora));

            using (var _context = new EcoWashDbContext())
            {
                await _context.Lavadoras.AddAsync(lavadora); // Agrega un nuevo objeto User al DbSet y lo inserta de forma asincrona
                await _context.SaveChangesAsync(); // Ejecuta todas las operaciones pendientes en la base de datos
                return lavadora;
            }
        }

        // ACTUALIZAR
        public async Task<bool> Actualizar(Lavadora lavadora)
        {
            if (lavadora == null) throw new ArgumentNullException(nameof(lavadora));

            using (var _context = new EcoWashDbContext())
            {
                var existing = await _context.Lavadoras.FirstOrDefaultAsync(l => l.Id == lavadora.Id);
                if (existing is null) return false;

                // Actualiza campos permitidos
                existing.Tipo = lavadora.Tipo;
                existing.IsOccupied = lavadora.IsOccupied;
                existing.TiendaId = lavadora.TiendaId;


                await _context.SaveChangesAsync();
                return true;
            }
        }

        // BORRAR
        public async Task<bool> Borrar(int id)
        {
            using (var _context = new EcoWashDbContext())
            {
                var entity = await _context.Lavadoras.FirstOrDefaultAsync(l => l.Id == id);
                if (entity is null) return false;

                _context.Lavadoras.Remove(entity); // Marca el objeto entity para ser eliminado en el siguiente SaveChangesAsync()
                await _context.SaveChangesAsync();
                return true;
            }
        }
        #endregion


        #region LiberacionRecursos
        // MÉTODOS DE LIBERACIÓN DE RECURSOS ----------

        // Método público de IDisposable
        public void Dispose()
        {
            Dispose(true); // Método que libera los recursos cuando terminas de usar la clase
            GC.SuppressFinalize(this); // Evita llamar al finalizador dos veces
        }

        // Método protegido: libera los recursos
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                //Liberar recursos no manejados como ficheros, conexiones a bd, etc.
            }

            disposed = true;
        }

        // Finalizador (por si se olvida llamar a Dispose), tambien conocido como Destructor
        ~ServiceLavadora()
        {
            Dispose(false);
        }
        #endregion
    }
}
