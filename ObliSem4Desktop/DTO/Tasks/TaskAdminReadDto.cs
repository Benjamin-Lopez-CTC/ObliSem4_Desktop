using System;

namespace ObliSem4Desktop.DTO.Tasks;

public class TaskAdminReadDto : TaskReadDto
{
        public string CreatorEmail { get; set; } = string.Empty;
}
