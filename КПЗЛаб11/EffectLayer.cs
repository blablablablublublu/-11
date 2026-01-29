using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace КПЗЛаб11
{
    public class EffectLayer : ILayer
    {
        private ILayer _next;

        public void SetNext(ILayer layer) => _next = layer;

        public void Apply(Surface surface)
        {
            using (Graphics g = Graphics.FromImage(surface.Canvas))
            {
                //тільки рамка
                Pen borderPen = new Pen(Color.SaddleBrown, 20);
                g.DrawRectangle(borderPen, 0, 0, surface.Width, surface.Height);
            }

            _next?.Apply(surface);
        }
    }
}