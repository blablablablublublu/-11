using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КПЗЛаб11
{
    public interface ILayer
    {
        // ставить некст елемент в ланцюжкові
        void SetNext(ILayer layer);
        void Apply(Surface surface);
    }
}
