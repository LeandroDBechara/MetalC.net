using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.DTOs.Visits
{
    public class RegisterExitDto
    {
        public Guid? PersonId { get; set; }
        public string? Code { get; set; }
        public DateTime? ExitDate { get; set; }
    }
}
