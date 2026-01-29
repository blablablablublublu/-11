using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace КПЗЛаб11
{
    public class PaintLayer : ILayer
    {
        private ILayer _next;

        public void SetNext(ILayer layer) => _next = layer;

        public void Apply(Surface surface)
        {
            using (Graphics g = Graphics.FromImage(surface.Canvas))
            {
                // сонце
                g.FillEllipse(Brushes.Yellow, 50, 50, 100, 100);

                //земля
                g.FillRectangle(Brushes.ForestGreen, 0, surface.Height - 40, surface.Width, 40);
            }

            _next?.Apply(surface);
        }
    }
}