using Mandelbrot.Model.Interface;
using System;
using System.Collections.Generic;
using System.Drawing;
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

        private int maxIterations = 5;
        public int MaxIterations { get => maxIterations; set => maxIterations = value; }

        public string Name => "Mandelbrot";

        public (double minX, double maxX, double minY, double maxY) GetDefaultViewPort()
        {
            throw new NotImplementedException();
        }

        public Color GetColor(double x, double y, ColorGradient g)
        {
			var ratio = ComputeMandelbrot(x, y);

            Color result = g.GetColor(ratio);

			return result;
        }

        private double ComputeMandelbrot(double real, double imag)
        {
            var c = new Complex(real, imag);

            Complex z = Complex.Zero;

            int iterations = 0;
            while (iterations < maxIterations && z.Magnitude <= 2.0)
            {
                z = z * z + c;
                iterations++;
            }

            double ratio = (double)iterations / maxIterations;

			return ratio;
        }
    }
}
