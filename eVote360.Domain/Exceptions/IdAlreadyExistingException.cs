using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Exceptions
{
    public class IdAlreadyExistingException : Exception
    {
        public IdAlreadyExistingException() : base() { }
        public IdAlreadyExistingException(string message) : base(message) { }
    }
}
