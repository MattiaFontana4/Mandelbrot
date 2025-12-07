using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Model.Interface
{
    public interface IFractal
    {
        public string Name { get; }

		public Pixel GetPixel(double x, double y);

        public (double minX, double maxX, double minY, double maxY) GetDefaultViewPort();

        public int MaxIterations { get; set; }
	}
}
