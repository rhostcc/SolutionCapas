using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class User
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Passwd { get; set; }
        public bool Active { get; set; }
    }
}
