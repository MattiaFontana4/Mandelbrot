using Mandelbrot.Model.Interface;
using Microsoft.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Rendering
{
    public class FractalRenderer
    {
        private int pixelWidth;
        private int pixelHeight;
        private readonly int pixelFormatDim;

        FractalRaster raster;

		public int PixelWidth { get { return pixelWidth; } }
		public int PixelHeight { get { return pixelHeight; } }

        private byte[] data;
        public byte[] Buffer { get { return data; } private set => data = value; }

        private IFractal fractal;

        public FractalRenderer(int pixelWidth, int pixelHeight, int pixelFormatDim)
        {
            this.pixelWidth = pixelWidth;
            this.pixelHeight = pixelHeight;
            this.pixelFormatDim = pixelFormatDim;
            this.fractal = new Model.Mandelbrot();
		}

        public void SetPixelDimensions(int actualWidth, int actualHeight)
        {
            pixelWidth = actualWidth;
            pixelHeight = actualHeight;
			raster = new FractalRaster(this.pixelWidth, this.pixelHeight);
		}

        public void BuildBuffer() 
        {
			raster.Apply(fractal);
			this.Buffer = raster.ToByteArray();
		}

        private byte[] GetEmptyBuffer() 
        {
            byte[] emptyBuffer = new byte[GetBufferDim()];

            return emptyBuffer;
        }

        private int GetPixelCount() 
        {
			int totalPixelsCount = this.pixelWidth * this.pixelHeight;

            return totalPixelsCount;
		}

        private int GetBufferDim() 
        {
            int bufferDim = GetPixelCount() * this.pixelFormatDim;

            return bufferDim;
        }

        FractalRaster.PixelOperation pixelOp = (x, y) => new Model.Pixel((byte)(x % 256), (byte)(y % 256), 128);

		public void Update() 
		{
			raster.Apply(fractal);
			data = raster.ToByteArray();
        }
    }
}
