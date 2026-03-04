using WebApiPacientes.Models; // Importamos la carpeta Models
using System.Collections.Generic;
using System.Linq;

namespace WebApiPacientes.Services
{
    public class PacienteService
    {
        private readonly List<Paciente> _pacientes;

        public PacienteService()
        {
            // Lista con 3 pacientes precargados
            _pacientes = new List<Paciente>
            {
                new Paciente { Id = 1, NombreCompleto = "Juan Pérez", NumeroIdentidad = "0801199901234", FechaNacimiento = new DateTime(1990,1,1), Telefono = "98765432", Activo = true },
                new Paciente { Id = 2, NombreCompleto = "María López", NumeroIdentidad = "0801199505678", FechaNacimiento = new DateTime(1995,5,15), Telefono = "91234567", Activo = true },
                new Paciente { Id = 3, NombreCompleto = "Carlos Gómez", NumeroIdentidad = "0801199209876", FechaNacimiento = new DateTime(1992,7,20), Telefono = "99887766", Activo = true }
            };
        }

        // Listar todos los pacientes
        public List<Paciente> GetAll() => _pacientes;

        // Buscar paciente por Id
        public Paciente GetById(int id) => _pacientes.FirstOrDefault(p => p.Id == id);

        // Agregar paciente
        public void Add(Paciente paciente)
        {
            paciente.Id = _pacientes.Max(p => p.Id) + 1; // Asignamos Id automático
            _pacientes.Add(paciente);
        }

        // Actualizar paciente
        public void Update(Paciente paciente)
        {
            var existente = GetById(paciente.Id);
            if (existente != null)
            {
                existente.NombreCompleto = paciente.NombreCompleto;
                existente.NumeroIdentidad = paciente.NumeroIdentidad;
                existente.FechaNacimiento = paciente.FechaNacimiento;
                existente.Telefono = paciente.Telefono;
                existente.Activo = paciente.Activo;
            }
        }

        // Eliminar paciente
        public void Delete(int id)
        {
            var paciente = GetById(id);
            if (paciente != null)
            {
                _pacientes.Remove(paciente);
            }
        }
    }
}