namespace ObliSem4Desktop.DTO.Users;

// Cuerpo de PATCH api/users/{id}/block (solo Admin)
public class UserBlockDto
{
    public bool IsBlocked { get; set; }
}
