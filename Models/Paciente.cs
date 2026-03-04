using System;

namespace WebApiPacientes.Models
{
    public class Paciente
    {
        public int Id { get; set; }  // Identificador único del paciente
        public string NombreCompleto { get; set; } // Nombre completo del paciente
        public string NumeroIdentidad { get; set; } // Identidad (13 dígitos)
        public DateTime FechaNacimiento { get; set; } // Fecha de nacimiento
        public string Telefono { get; set; } // Teléfono (mínimo 8 dígitos)
        public bool Activo { get; set; } = true; // Si el paciente está activo o no
    }
}