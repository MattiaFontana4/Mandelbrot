using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Model
{
    public class ColorStop
    {
        private Color stopColor;
        private double position;

        public ColorStop(Color stopColor, double pos) 
        {
            if (pos < 0.0f || pos > 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(pos), "Position must be between 0 and 1 inclusive.");
            }

            this.stopColor = stopColor;
            this.position = pos;
        }

        public Color StopColor { get { return stopColor; } }
        public double Position { get { return position; } }

        public Pixel ToPixel() 
        {
            Pixel pixel = new Pixel(StopColor.R, StopColor.G, StopColor.B);
            return pixel;
        }
    }
}
