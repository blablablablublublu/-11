using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace КПЗЛаб11
{
    public class BackgroundLayer : ILayer
    {
        private ILayer _next;

        public void SetNext(ILayer layer) => _next = layer;

        public void Apply(Surface surface)
        {
            //замальовує фон
            using (Graphics g = Graphics.FromImage(surface.Canvas))
            {
                g.Clear(Color.LightSkyBlue);
            }

            // далі по ланцюжку
            _next?.Apply(surface);
        }
    }
}
