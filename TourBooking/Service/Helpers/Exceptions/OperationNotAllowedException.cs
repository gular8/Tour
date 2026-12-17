using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Helpers.Exceptions
{
    internal class OperationNotAllowedException : Exception
    {
        public OperationNotAllowedException(string message) : base(message) { }
    }
}
