using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINEXT.Services
{
    public static class ParameterHub
    {
        public static ParameterManager Current { get; private set; }
        public static void Init(ParameterManager pm) => Current = pm;
    }
}
