using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Controls;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000442 RID: 1090
	internal static class HexPopupHelper
	{
		// Token: 0x06002491 RID: 9361 RVA: 0x00099D38 File Offset: 0x00097F38
		public static Size GetMaxSize(WpfHexView wpfHexView)
		{
			Screen screen = new Screen(wpfHexView.VisualElement);
			Size size = HexPopupHelper.TransformFromDevice(wpfHexView, (screen.IsValid ? screen.DisplayRect : SystemParameters.WorkArea).Size);
			return new Size(size.Width * 0.8, size.Height * 0.8);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x00099DA0 File Offset: 0x00097FA0
		public static void SetScaleTransform(WpfHexView wpfHexView, FrameworkElement popupElement)
		{
			if (wpfHexView == null)
			{
				return;
			}
			MetroWindow metroWindow = Window.GetWindow(wpfHexView.VisualElement) as MetroWindow;
			if (metroWindow == null)
			{
				return;
			}
			metroWindow.SetScaleTransform(popupElement, wpfHexView.ZoomLevel / 100.0);
			Size maxSize = HexPopupHelper.GetMaxSize(wpfHexView);
			popupElement.MaxWidth = maxSize.Width;
			popupElement.MaxHeight = maxSize.Height;
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x00099E00 File Offset: 0x00098000
		public static Size TransformFromDevice(WpfHexView wpfHexView, Size size)
		{
			double zoomMultiplier = (wpfHexView.ZoomLevel == 0.0) ? 1.0 : (100.0 / wpfHexView.ZoomLevel);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfHexView.VisualElement);
			Point wpfRect = ((presentationSource != null) ? presentationSource.CompositionTarget.TransformFromDevice : Matrix.Identity).Transform(new Point(size.Width, size.Height));
			double width = wpfRect.X * zoomMultiplier;
			double height = wpfRect.Y * zoomMultiplier;
			return new Size(width, height);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x00099E90 File Offset: 0x00098090
		public static Size TransformToDevice(WpfHexView wpfHexView, Size size)
		{
			double zoomMultiplier = (wpfHexView.ZoomLevel == 0.0) ? 1.0 : (wpfHexView.ZoomLevel / 100.0);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfHexView.VisualElement);
			Point wpfRect = ((presentationSource != null) ? presentationSource.CompositionTarget.TransformToDevice : Matrix.Identity).Transform(new Point(size.Width, size.Height));
			double width = wpfRect.X * zoomMultiplier;
			double height = wpfRect.Y * zoomMultiplier;
			return new Size(width, height);
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x00099F20 File Offset: 0x00098120
		public static Rect TransformFromDevice(WpfHexView wpfHexView, Rect rect)
		{
			double zoomMultiplier = (wpfHexView.ZoomLevel == 0.0) ? 1.0 : (100.0 / wpfHexView.ZoomLevel);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfHexView.VisualElement);
			Matrix transformFromDevice = (presentationSource != null) ? presentationSource.CompositionTarget.TransformFromDevice : Matrix.Identity;
			Point viewPoint = wpfHexView.VisualElement.PointToScreen(new Point(0.0, 0.0));
			Rect fixedRect = new Rect((rect.Left - viewPoint.X) * zoomMultiplier, (rect.Top - viewPoint.Y) * zoomMultiplier, rect.Width * zoomMultiplier, rect.Height * zoomMultiplier);
			Point point = transformFromDevice.Transform(fixedRect.TopLeft);
			Point bottomRight = transformFromDevice.Transform(fixedRect.BottomRight);
			return new Rect(point, bottomRight);
		}

		// Token: 0x04000E39 RID: 3641
		private const double maxHeightMultiplier = 0.8;

		// Token: 0x04000E3A RID: 3642
		private const double maxWidthMultiplier = 0.8;
	}
}
