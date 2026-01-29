using System;
using System.Drawing;

namespace КПЗЛаб11
{
    public class Surface
    {
        private int _width;
        private int _height;

        // об'єкт на яком малює
        public Bitmap Canvas { get; private set; }

        public int Width => _width;
        public int Height => _height;

        public Surface(int width, int height)
        {
            _width = width;
            _height = height;

            // + порожнє зображення
            Canvas = new Bitmap(_width, _height);
        }
        // може відповідати за очищення або фіналізацію
        public void Draw()
        {
            //єслі оновити щось перед виводом, 
            // або просто вивести повідомлення в консоль чи лог
            Console.WriteLine($"Surface of size {_width}x{_height} is ready for rendering.");
        }

        // доп метод для очищення поверхні
        public void Clear()
        {
            using (Graphics g = Graphics.FromImage(Canvas))
            {
                g.Clear(Color.Transparent);
            }
        }
    }
}
