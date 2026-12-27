using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Gym.Domain.Enums;

namespace Gym.Domain.Entities
{
    public abstract class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        // The person fills these in from "My profile"; the admin never has to.
        public DateOnly? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        public Address? Address { get; set; }

        // A deactivated trainer cannot sign in or be given new sessions.
        public bool IsActive { get; set; } = true;

    }
}
