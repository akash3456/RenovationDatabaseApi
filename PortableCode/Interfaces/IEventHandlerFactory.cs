using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortableCode.Interfaces
{
    public interface IEventHandlerFactory
    {
        IEventHandler GetEventHandler(string eventName);
    }
}
