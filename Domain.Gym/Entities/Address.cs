using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
    public class Address
    {
        public int BuildingNumber { get; set; }
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
    }
}
