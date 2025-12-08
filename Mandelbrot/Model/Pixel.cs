using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Model
{
    public class Pixel
    {
        private byte r; 
        private byte g;
        private byte b; 
        private byte a;

        public Pixel() : this(0, 0, 0) { }

        public Pixel(byte r, byte g, byte b) : this(r, g, b, 255) { }

        public Pixel(byte r, byte g, byte b, byte a) 
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public byte R { get { return r; } set { r = value; } }
        public byte G { get { return g; } set { g = value; } }
        public byte B { get { return b; } set { b = value; } }
        public byte A { get { return a; } set { a = value; } }

        public void SetFrom(Color color)
        {
            this.r = color.R;
            this.g = color.G;
            this.b = color.B;
            this.a = color.A;
		}

        public byte[] GetBytes()
        {
            return new byte[] { r, g, b, a };
        }
    }
}
