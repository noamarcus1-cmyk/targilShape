using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace targilShape
{
    internal class Rectangle: Shape
    {
        private double width;
        private double lenght;
        public double Width
        {
            get { return Width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Width must be non-negative");
                }
                Width = value;
            }
        }
        public double Lenght
        {
            get { return lenght; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Lenght must be non-negative");
                }
                lenght = value;
            }
        }
        
        public Rectangle(double w, double l) : base("Rectangle")
        {
            Width = w;
            Lenght = l;
        }

        public override double Area()
        {
            return Width * lenght;
        }
        public override double Perimeter()
        {
            return 2 * (Width + lenght);
        }
    }
}
