using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VisitEntity
    {
        public Guid Id { get; private set; }
        public Guid PersonId { get; private set; }
        public DateTime EntryTime { get; private set; }
        public DateTime? ExitTime { get; private set; }
        public PersonEntity? Person { get; private set; }

        public bool IsActive => ExitTime == null;
        public TimeSpan? Duration => ExitTime.HasValue ? ExitTime - EntryTime : null;


        public VisitEntity(Guid personId, DateTime? entryTime = null)
        {
            if (PersonId == Guid.Empty)
            {
                throw new ArgumentException("PersonId cannot be empty.", nameof(personId));
            }
            Id = Guid.NewGuid();
            PersonId = personId;
            EntryTime = entryTime ?? DateTime.UtcNow;
            ExitTime = null;
        }
        public void RegisterExit(DateTime? exitTime = null)
        {
           var exit = exitTime ?? DateTime.UtcNow;
            if (ExitTime.HasValue)
            {
                throw new InvalidOperationException("Exit time has already been registered.");
            }
            if (exit < EntryTime)
            {
                throw new InvalidOperationException("Exit time cannot be earlier than entry time.");
            }
            ExitTime = exit;
        }
    }
}
