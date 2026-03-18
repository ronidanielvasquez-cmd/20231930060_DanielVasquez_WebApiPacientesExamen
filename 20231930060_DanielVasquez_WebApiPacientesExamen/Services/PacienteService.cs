using WebApiPacientesExamen.Entities;
using WebApiPacientesExamen.Repositories;

namespace WebApiPacientesExamen.Services
{
    public class PacienteService : IPacienteService
    {
        private readonly IPacienteRepository _repository;

        public PacienteService(IPacienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Paciente>> ObtenerTodosAsync()
        {
            return await _repository.ObtenerTodosAsync();
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<string> AgregarAsync(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                return "El nombre completo es obligatorio.";

            if (paciente.NumeroIdentidad.Length != 13)
                return "El número de identidad debe tener 13 caracteres.";

            if (paciente.Telefono.Length < 8)
                return "El teléfono debe tener al menos 8 dígitos.";

            if (paciente.FechaNacimiento > DateTime.Now)
                return "La fecha de nacimiento no puede ser mayor a la fecha actual.";

            paciente.Activo = true;

            await _repository.AgregarAsync(paciente);
            return "Paciente agregado correctamente.";
        }

        public async Task<string> ActualizarAsync(int id, Paciente paciente)
        {
            var pacienteExistente = await _repository.ObtenerPorIdAsync(id);

            if (pacienteExistente == null)
                return "Paciente no encontrado.";

            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                return "El nombre completo es obligatorio.";

            if (paciente.NumeroIdentidad.Length != 13)
                return "El número de identidad debe tener 13 caracteres.";

            if (paciente.Telefono.Length < 8)
                return "El teléfono debe tener al menos 8 dígitos.";

            if (paciente.FechaNacimiento > DateTime.Now)
                return "La fecha de nacimiento no puede ser mayor a la fecha actual.";

            pacienteExistente.NombreCompleto = paciente.NombreCompleto;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
            pacienteExistente.Activo = paciente.Activo;

            await _repository.ActualizarAsync(pacienteExistente);
            return "Paciente actualizado correctamente.";
        }

        public async Task<string> EliminarAsync(int id)
        {
            var pacienteExistente = await _repository.ObtenerPorIdAsync(id);

            if (pacienteExistente == null)
                return "Paciente no encontrado.";

            await _repository.EliminarAsync(pacienteExistente);
            return "Paciente eliminado correctamente.";
        }
    }
}