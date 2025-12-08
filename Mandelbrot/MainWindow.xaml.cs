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
		PixelShaderEffect pixelShader;


		public MainWindow()
        {
            InitializeComponent();

			CanvasAnimatedControl control = this.animatedControl;

			var currentPath = Directory.GetCurrentDirectory();

			var shaderBytes = File.ReadAllBytes("C:\\Users\\mattia.fontana\\source\\repos\\Mandelbrot\\Mandelbrot\\Rendering\\Mandelbrot.bin");

			pixelShader = new PixelShaderEffect(shaderBytes);


		}

        private void CanvasControl_Unloaded(object sender, RoutedEventArgs e)
        {

		}

        private void CanvasAnimatedControl_CreateResources(Microsoft.Graphics.Canvas.UI.Xaml.CanvasAnimatedControl sender, Microsoft.Graphics.Canvas.UI.CanvasCreateResourcesEventArgs args)
        {
			CanvasAnimatedControl control = this.animatedControl;

			pixelShader.Properties["scale"] = 0.5f;
			pixelShader.Properties["translate"] = new Vector2(-0.5f, 0.0f);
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
		}
	}
}
