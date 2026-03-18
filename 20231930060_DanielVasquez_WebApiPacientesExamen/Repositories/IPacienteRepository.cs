using WebApiPacientesExamen.Entities;

namespace WebApiPacientesExamen.Repositories
{
    public interface IPacienteRepository
    {
        Task<IEnumerable<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Paciente paciente);
        Task ActualizarAsync(Paciente paciente);
        Task EliminarAsync(Paciente paciente);
    }
}