using Mandelbrot.Model;
using Mandelbrot.Model.Interface;
using System;
using System.Drawing;

namespace Mandelbrot.Rendering
{
	public class FractalRaster
	{
		Pixel[,] pixel;
		ColorGradient colorGradient;

		public FractalRaster(int width, int height)
		{
			pixel = new Pixel[width, height];

			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					pixel[x, y] = new Pixel();
				}
			}

            colorGradient = new ColorGradient(new[]
			{
				new ColorStop(Color.Black, 0.0),
				new ColorStop(Color.Blue, 0.25),
				new ColorStop(Color.Cyan, 0.25),
				new ColorStop(Color.Yellow, 0.75),
				new ColorStop(Color.White, 1.0),
			});
		}

		public Pixel GetPixel(int x, int y)
		{
			return pixel[x, y];
		}

		public void SetPixel(int x, int y, Pixel value)
		{
            ArgumentNullException.ThrowIfNull(value);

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
					double chordX = (double)(x - Width / 2) / 300;
					double chordY = (double)(y - Height / 2) / 300;

					pixel[x, y].SetFrom(fractal.GetColor(chordX, chordY, colorGradient));
				}
			}
		}
	}
}
