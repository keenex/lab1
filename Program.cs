using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle();
            rect.Height = 2;
            rect.Width = 3;
            rect.Show();
            Console.WriteLine($"\n Perimetr: {rect.Perimetr()}");
        }

        class Rectangle
        {
            private int height;
            private int width;

            public int Height
            {
                get { return height; }
                set { if (value > 0) height = value; }
            }
            public int Width
            {
                get { return width; }
                set { if (value > 0) width = value; }
            }

            public int Perimetr()
            {
                int perimetr = (Height * 2) + (Width * 2);
                return perimetr;
            }

            public void Show()
            {
                Console.WriteLine($"Height: {Height};\nWidth: {Width}");
            }

        }
    } 
}
