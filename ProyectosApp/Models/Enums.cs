namespace ProyectosApp.Models
{
    public enum EstadoProyecto
    {
        Planificado,
        EnProgreso,
        Completado,
        Cancelado
    }

    public enum EstadoTarea
    {
        Pendiente,
        EnProgreso,
        Completada,
        Cancelada
    }

    public enum PrioridadTarea
    {
        Baja,
        Media,
        Alta,
        Urgente
    }
}
