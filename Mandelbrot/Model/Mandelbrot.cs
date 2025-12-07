using Mandelbrot.Model.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Model
{
    public class Mandelbrot : IFractal
    {
        public Mandelbrot()
        {
        }

        private int maxIterations = 500;
        public int MaxIterations { get => maxIterations; set => maxIterations = value; }

        public string Name => "Mandelbrot";

        public (double minX, double maxX, double minY, double maxY) GetDefaultViewPort()
        {
            throw new NotImplementedException();
        }

        public Pixel GetPixel(double x, double y)
        {
            var calculated = ComputeMandelbrot(x, y);

			var scape = calculated.Item2;
			var ratio = calculated.Item1;

			Pixel result = null;

			if (ratio < 1.0)
            {

                byte red = (byte)(Math.Abs(scape * ratio) * 255 * 20);

				result = new Pixel
				{
					R = red,
					G = 255,
					B = red,
					A = 100
				};
			}
            else
            {
				result = new Pixel
				{
					R = 0,
					G = 0,
					B = 0,
					A = 255
				};
			}


            return result;

        }

        private (double,double) ComputeMandelbrot(double real, double imag)
        {
            var c = new Complex(real, imag);

            Complex z = Complex.Zero;

            int iterations = 0;
            while (iterations < maxIterations && z.Magnitude <= 2.0)
            {
                z = z * z + c;
                iterations++;
            }

            double escape = z.Magnitude - 2.0;
            double ratio = (double)iterations / maxIterations;

			return (ratio, escape);
        }
    }
}
