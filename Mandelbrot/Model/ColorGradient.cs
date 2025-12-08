using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mandelbrot.Model
{
    public class ColorGradient
    {
        List<ColorStop> colorStops;

        public ColorGradient(IEnumerable<ColorStop> colors) 
        {
            if (colors == null) {
                throw new ArgumentNullException(nameof(colors));
            }

            if (!colors.Any())
            {
                throw new ArgumentException("At least two color stops are required.", nameof(colors));
            }

            if (colors.Count() < 2)
            {
                throw new ArgumentException("At least two color stops are required.", nameof(colors));
            }

            if (!colors.Any(e => e.Position == 0.0f))
            {
                throw new ArgumentException("A color stop at position 0.0 is required.", nameof(colors));
            }

			if (!colors.Any(e => e.Position == 1.0f))
			{
				throw new ArgumentException("A color stop at position 1.0 is required.", nameof(colors));
			}

            this.colorStops = colors.OrderBy(e => e.Position).ToList();
		}

        public Color GetColor(double p)
        {
            Color result;

            if (p <= 0.0f)
            {
                result = this.colorStops[0].StopColor;
            }
            else if (p >= 1.0f)
            {
				result = this.colorStops.Last().StopColor;
            }
            else
            {
				ColorStop? firstGreter = this.colorStops.FirstOrDefault(e => e.Position >= p);
                ColorStop? lastLower = this.colorStops.FindLast(e => e.Position <= p);

                if (firstGreter == null || lastLower == null)
                {
                    throw new InvalidOperationException("Color stops not found for the given position.");
                }

                Color calculated = LerpColor(firstGreter, lastLower, p);
                result = calculated;
            }

            return result;
		}

        private Color LerpColor(ColorStop firstGreter, ColorStop lastLower, double p)
        {
            if (firstGreter.Position == p)
            {
                return firstGreter.StopColor;
            }
            else if (lastLower.Position == p)
            {
                return lastLower.StopColor;
            }
            else
            {
                double range = firstGreter.Position - lastLower.Position;
                double relativeP = (p - lastLower.Position) / range;
                byte r = (byte)(lastLower.StopColor.R + (firstGreter.StopColor.R - lastLower.StopColor.R) * relativeP);
                byte g = (byte)(lastLower.StopColor.G + (firstGreter.StopColor.G - lastLower.StopColor.G) * relativeP);
                byte b = (byte)(lastLower.StopColor.B + (firstGreter.StopColor.B - lastLower.StopColor.B) * relativeP);
                return Color.FromArgb(r,g,b);
            }
        }
    }
}
