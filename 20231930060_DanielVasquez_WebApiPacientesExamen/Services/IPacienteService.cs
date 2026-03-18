using WebApiPacientesExamen.Entities;

namespace WebApiPacientesExamen.Services
{
    public interface IPacienteService
    {
        Task<IEnumerable<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task<string> AgregarAsync(Paciente paciente);
        Task<string> ActualizarAsync(int id, Paciente paciente);
        Task<string> EliminarAsync(int id);
    }
}