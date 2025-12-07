using Mandelbrot.Rendering;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Effects;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.UI.Xaml;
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
		private FractalRenderer fractalRenderer;

		private CanvasBitmap bitmap;


		public MainWindow()
        {
            InitializeComponent();

			CanvasAnimatedControl control = this.animatedControl;

			fractalRenderer = new FractalRenderer((int)control.ActualWidth, (int)control.ActualHeight, 4);


		}

        private void CanvasControl_Unloaded(object sender, RoutedEventArgs e)
        {

		}

        private void CanvasAnimatedControl_CreateResources(Microsoft.Graphics.Canvas.UI.Xaml.CanvasAnimatedControl sender, Microsoft.Graphics.Canvas.UI.CanvasCreateResourcesEventArgs args)
        {
			fractalRenderer.BuildBuffer();

			bitmap = CanvasBitmap.CreateFromBytes(sender.Device, fractalRenderer.Buffer,
				fractalRenderer.PixelWidth, fractalRenderer.PixelHeight, Windows.Graphics.DirectX.DirectXPixelFormat.B8G8R8A8UIntNormalized);
		}

        private void CanvasAnimatedControl_Draw(Microsoft.Graphics.Canvas.UI.Xaml.ICanvasAnimatedControl sender, Microsoft.Graphics.Canvas.UI.Xaml.CanvasAnimatedDrawEventArgs args)
        {

			CanvasCommandList cl = new CanvasCommandList(sender); 
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;


			args.DrawingSession.Clear(Microsoft.UI.Colors.Black);

			Rect destination = new Rect(0, 0, fractalRenderer.PixelWidth, fractalRenderer.PixelHeight);
			args.DrawingSession.DrawImage(bitmap, destination);
		}

        private void CanvasAnimatedControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
			CanvasAnimatedControl control = (CanvasAnimatedControl)sender;

			fractalRenderer.SetPixelDimensions((int)control.ActualWidth, (int)control.ActualHeight);
		}

        private void CanvasAnimatedControl_Loading(FrameworkElement sender, object args)
        {

		}

        private void animatedControl_Update(ICanvasAnimatedControl sender, CanvasAnimatedUpdateEventArgs args)
        {


			// Here you would normally update the fractalRenderer.Buffer with new pixel data
			fractalRenderer.Update();

			bitmap.SetPixelBytes(fractalRenderer.Buffer);

		}
	}
}
