using Mandelbrot.Model;
using Mandelbrot.Model.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Rendering
{
    public class FractalRaster
    {
        Pixel[,] pixel;

        public FractalRaster(int width, int height)
        {
            pixel = new Pixel[width, height];
        }

        public Pixel GetPixel(int x, int y)
        {
            return pixel[x, y];
        }

        public void SetPixel(int x, int y, Pixel value)
        {
            if (value is null)
                throw new ArgumentNullException(nameof(value));

            pixel[x, y] = value;
        }

        public int Width
        {
            get { return pixel.GetLength(0); }
        }

        public int Height
        {
            get { return pixel.GetLength(1); }
        }

        public byte[] ToByteArray()
        {
            byte[] buffer = new byte[Width * Height * 4];
            int index = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Pixel p = pixel[x, y];
                    buffer[index++] = p.B;
                    buffer[index++] = p.G;
                    buffer[index++] = p.R;
                    buffer[index++] = p.A;
                }
            }
            return buffer;
        }

        public delegate Pixel PixelOperation(int x, int y);
		public void Apply(IFractal fractal)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    //double chordX = (double)x / (Width - 1) * (fractal.GetDefaultViewPort().maxX - fractal.GetDefaultViewPort().minX) + fractal.GetDefaultViewPort().minX;
                    double chordX = (double)(x - Width/2) / 300;
					double chordY = (double)(y - Height/2) / 300;

					pixel[x, y] = fractal.GetPixel(chordX, chordY);
                }
            }
        }
    }
}
