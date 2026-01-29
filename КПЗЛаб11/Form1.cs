using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace КПЗЛаб11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // шоб додавали назву шару в текстовий список
        private void btnAddBackground_Click(object sender, EventArgs e) => lbChain.Items.Add("Фон");
        private void btnAddPaint_Click(object sender, EventArgs e) => lbChain.Items.Add("Малюнок");
        private void btnAddEffect_Click(object sender, EventArgs e) => lbChain.Items.Add("Ефект");
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (lbChain.Items.Count == 0) return;

            // + поверхня
            Surface surface = new Surface(pbCanvas.Width, pbCanvas.Height);

            // 1. + реальні об'єкти шарів на основі списку в лістбоксі
            List<ILayer> layers = new List<ILayer>();
            foreach (var item in lbChain.Items)
            {
                if (item.ToString() == "Фон") layers.Add(new BackgroundLayer());
                if (item.ToString() == "Малюнок") layers.Add(new PaintLayer());
                if (item.ToString() == "Ефект") layers.Add(new EffectLayer());
            }

            // 2. ЗВ'ЯЗУЄМ ЛАНЦЮЖОК
            // праходімся по списку і кожному шару ставим наступний
            for (int i = 0; i < layers.Count - 1; i++)
            {
                layers[i].SetNext(layers[i + 1]);
            }

            // 3. ЗАПУСКАЄМ ПЕРШИЙ ШАР
            // Він виконає свою роботу і викличе некстовий
            layers[0].Apply(surface);
            pbCanvas.Image = surface.Canvas;
        }

        // Очистити все
        private void btnReset_Click(object sender, EventArgs e)
        {
            lbChain.Items.Clear();
            pbCanvas.Image = null;
        }
    }
}
