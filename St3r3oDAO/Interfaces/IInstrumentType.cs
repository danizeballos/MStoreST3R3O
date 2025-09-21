using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using St3r3oDAO.Model;

namespace St3r3oDAO.Interfaces
{
    public interface IInstrumentType : IBaseInterface<InstrumentType>
    {
        InstrumentType Get(byte id);
    }
}
