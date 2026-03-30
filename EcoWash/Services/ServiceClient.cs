using EcoWash.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// EXAMEN
namespace EcoWash.Services
{
    public class ServiceClient
    {
        #region Variables_Interfaz
        bool disposed;
        public ServiceClient()
        {
            disposed = false;
        }
        #endregion

        #region CRUD
        public async Task<List<Client>> Listar()
        {
            using (var _context = new EcoWashDbContext())
            {
                return await _context.Clientes
                    .AsNoTracking()
                    .Include(t => t.TiendaAsociada)
                    .OrderBy(u => u.Id)
                    .ToListAsync();
            }
        }
        public async Task<Client?> Listar(int id)
        {
            using (var _context = new EcoWashDbContext())
            {
                return await _context.Clientes
                .Include(t => t.TiendaAsociada)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
            }
        }
        public async Task<Client> Insertar(Client usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            try
            {
                using (var _context = new EcoWashDbContext())
                {
                    await _context.Clientes.AddAsync(usuario); // Agrega un nuevo objeto User al DbSet y lo inserta de forma asincrona
                    await _context.SaveChangesAsync(); // Ejecuta todas las operaciones pendientes en la base de datos
                    return usuario;
                }
            }
            catch (DbUpdateException ex)
            {
                var mensajeReal = ex.InnerException?.Message ?? ex.Message;

                // Esto sacará el error exacto de SQL en la consola de Visual Studio
                System.Diagnostics.Debug.WriteLine($"🚨 ERROR DE SQL: {mensajeReal}");
                throw new Exception($"Error en SQL: {mensajeReal}");
            }

        }
        public async Task<bool> Actualizar(Client usuario)
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            using (var _context = new EcoWashDbContext())
            {
                var existing = await _context.Clientes.FirstOrDefaultAsync(u => u.Id == usuario.Id);
                if (existing is null) return false;

                // Actualiza campos permitidos
                existing.FullName = usuario.FullName;
                existing.Address = usuario.Address;
                existing.Phone = usuario.Phone;
                existing.Saldo = usuario.Saldo;
                existing.TiendaId = usuario.TiendaId;

                await _context.SaveChangesAsync();
                return true;
            }
        }
        public async Task<bool> Borrar(int id)
        {
            using (var _context = new EcoWashDbContext())
            {
                var entity = await _context.Clientes.FirstOrDefaultAsync(u => u.Id == id);
                if (entity is null) return false;

                _context.Clientes.Remove(entity); // Marca el objeto entity para ser eliminado en el siguiente SaveChangesAsync()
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
        ~ServiceClient()
        {
            Dispose(false);
        }
        #endregion

    }
}
// EXAMEN