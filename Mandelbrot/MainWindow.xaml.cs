using Mandelbrot.Rendering;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Effects;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Mandelbrot
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
		private PixelShaderEffect pixelShader;

        private Vector2 actualPosition;

        private bool pointerHolded;

        private float zoom;

        private Point lastPoint;

        private readonly float defaultScale;

		public MainWindow()
        {
            InitializeComponent();

			CanvasAnimatedControl control = this.animatedControl;

			var currentPath = Directory.GetCurrentDirectory();

			var shaderBytes = File.ReadAllBytes("C:\\Users\\mattia.fontana\\source\\repos\\Mandelbrot\\Mandelbrot\\Rendering\\Mandelbrot.bin");

			pixelShader = new PixelShaderEffect(shaderBytes);

			actualPosition = new Vector2(-20.0f, -5.0f);

            pointerHolded = false;

            defaultScale = 0.02f;

            zoom = 1;
		}

        private void CanvasControl_Unloaded(object sender, RoutedEventArgs e)
        {

		}

        private void CanvasAnimatedControl_CreateResources(Microsoft.Graphics.Canvas.UI.Xaml.CanvasAnimatedControl sender, Microsoft.Graphics.Canvas.UI.CanvasCreateResourcesEventArgs args)
        {
			CanvasAnimatedControl control = this.animatedControl;

			pixelShader.Properties["scale"] = defaultScale / zoom;
			pixelShader.Properties["translate"] = actualPosition;
			pixelShader.Properties["maxIter"] = 200;
			pixelShader.Properties["hueShift"] = 0.5f;


		}

        private void CanvasAnimatedControl_Draw(Microsoft.Graphics.Canvas.UI.Xaml.ICanvasAnimatedControl sender, Microsoft.Graphics.Canvas.UI.Xaml.CanvasAnimatedDrawEventArgs args)
        {
			args.DrawingSession.Clear(Microsoft.UI.Colors.Black);

			args.DrawingSession.DrawImage(pixelShader);
		}

        private void CanvasAnimatedControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;

		}

        private void CanvasAnimatedControl_Loading(FrameworkElement sender, object args)
        {

		}

        private void animatedControl_Update(ICanvasAnimatedControl sender, CanvasAnimatedUpdateEventArgs args)
        {
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;

			pixelShader.Properties["translate"] = actualPosition;
			pixelShader.Properties["scale"] = defaultScale / zoom;

			pixelShader.Properties["maxIter"] = 200 + 100 * (int)Math.Log10(zoom * 2);
		}

        private void animatedControl_PointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;
			var wheelDelta = e.GetCurrentPoint((UIElement)sender).Properties.MouseWheelDelta;

            if (wheelDelta != 0)
            {
                float ticks = wheelDelta / 120;

                float zoomdelta = 1.1f;
                float oldzoom = zoom;

                if (ticks > 0)
                {
                    for (int i = 0; i < ticks; i++)
                    {
                        zoom *= zoomdelta;
                    }
                }
                else
                {
                    ticks = Math.Abs(ticks);
					for (int i = 0; i < ticks; i++)
					{
						zoom /= zoomdelta;
					}
				}

                float rapporto = zoom / oldzoom;
                // se rapporto > 1 lo zoom è aumentato
                float zoomDifference = zoom - oldzoom;
                // se zoomDifference > 0 lo zoom è aumentato

                Vector2 screen = control.ActualSize;
                float realScale = defaultScale / zoom;

                // Calcola il centro dello schermo in coordinate pixel
                Vector2 screenCenter = screen * 0.5f;

                // Calcola la posizione del centro in coordinate Mandelbrot prima e dopo lo zoom
                Vector2 centerBefore = actualPosition + screenCenter * (defaultScale / oldzoom);
                Vector2 centerAfter = actualPosition + screenCenter * realScale;

                // Aggiorna la posizione in modo che il centro rimanga fisso
                actualPosition += centerBefore - centerAfter;
            }

		}

        private void animatedControl_PointerPressed(object sender, PointerRoutedEventArgs e)
        {

            var p = e.GetCurrentPoint((UIElement)sender);

            if (p != null && p.Properties.IsLeftButtonPressed)
            {
                lastPoint = p.Position;
                pointerHolded = true;
			}



		}

        private void animatedControl_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;

			var p = e.GetCurrentPoint((UIElement)sender);

			if (pointerHolded)
            {
                var actualPoint = p.Position;

                if (actualPoint != lastPoint) 
                {
                    Vector2 lastPointVector = lastPoint.ToVector2();
                    Vector2 actualPointVector = actualPoint.ToVector2();
                    Vector2 windowVector = control.ActualSize;

					Vector2 transformRelativeToScreen = (lastPointVector - actualPointVector);

                    Vector2 transform = transformRelativeToScreen * defaultScale / zoom;

                    actualPosition = actualPosition + transform;

                    lastPoint = actualPoint;
                }
            }
		}

        private void animatedControl_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            pointerHolded = false;
		}

        private void animatedControl_PointerExited(object sender, PointerRoutedEventArgs e)
        {

		}
	}
}
