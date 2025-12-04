using System;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Controls;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000138 RID: 312
	internal static class PopupHelper
	{
		// Token: 0x060009FB RID: 2555 RVA: 0x0002DEA0 File Offset: 0x0002C0A0
		public static Size GetMaxSize(IWpfTextView wpfTextView)
		{
			Screen screen = new Screen(wpfTextView.VisualElement);
			Size size = PopupHelper.TransformFromDevice(wpfTextView, (screen.IsValid ? screen.DisplayRect : SystemParameters.WorkArea).Size);
			return new Size(size.Width * 0.8, size.Height * 0.8);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0002DF08 File Offset: 0x0002C108
		public static void SetScaleTransform(IWpfTextView wpfTextView, FrameworkElement popupElement)
		{
			if (wpfTextView == null)
			{
				return;
			}
			MetroWindow metroWindow = Window.GetWindow(wpfTextView.VisualElement) as MetroWindow;
			if (metroWindow == null)
			{
				return;
			}
			metroWindow.SetScaleTransform(popupElement, wpfTextView.ZoomLevel / 100.0);
			Size maxSize = PopupHelper.GetMaxSize(wpfTextView);
			popupElement.MaxWidth = maxSize.Width;
			popupElement.MaxHeight = maxSize.Height;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002DF68 File Offset: 0x0002C168
		public static Size TransformFromDevice(IWpfTextView wpfTextView, Size size)
		{
			double zoomMultiplier = (wpfTextView.ZoomLevel == 0.0) ? 1.0 : (100.0 / wpfTextView.ZoomLevel);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfTextView.VisualElement);
			Point wpfRect = ((presentationSource != null) ? presentationSource.CompositionTarget.TransformFromDevice : Matrix.Identity).Transform(new Point(size.Width, size.Height));
			double width = wpfRect.X * zoomMultiplier;
			double height = wpfRect.Y * zoomMultiplier;
			return new Size(width, height);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0002DFF8 File Offset: 0x0002C1F8
		public static Size TransformToDevice(IWpfTextView wpfTextView, Size size)
		{
			double zoomMultiplier = (wpfTextView.ZoomLevel == 0.0) ? 1.0 : (wpfTextView.ZoomLevel / 100.0);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfTextView.VisualElement);
			Point wpfRect = ((presentationSource != null) ? presentationSource.CompositionTarget.TransformToDevice : Matrix.Identity).Transform(new Point(size.Width, size.Height));
			double width = wpfRect.X * zoomMultiplier;
			double height = wpfRect.Y * zoomMultiplier;
			return new Size(width, height);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0002E088 File Offset: 0x0002C288
		public static Rect TransformFromDevice(IWpfTextView wpfTextView, Rect rect)
		{
			double zoomMultiplier = (wpfTextView.ZoomLevel == 0.0) ? 1.0 : (100.0 / wpfTextView.ZoomLevel);
			PresentationSource presentationSource = PresentationSource.FromVisual(wpfTextView.VisualElement);
			Matrix transformFromDevice = (presentationSource != null) ? presentationSource.CompositionTarget.TransformFromDevice : Matrix.Identity;
			Point viewPoint = wpfTextView.VisualElement.PointToScreen(new Point(0.0, 0.0));
			Rect fixedRect = new Rect((rect.Left - viewPoint.X) * zoomMultiplier, (rect.Top - viewPoint.Y) * zoomMultiplier, rect.Width * zoomMultiplier, rect.Height * zoomMultiplier);
			Point point = transformFromDevice.Transform(fixedRect.TopLeft);
			Point bottomRight = transformFromDevice.Transform(fixedRect.BottomRight);
			return new Rect(point, bottomRight);
		}

		// Token: 0x04000359 RID: 857
		private const double maxHeightMultiplier = 0.8;

		// Token: 0x0400035A RID: 858
		private const double maxWidthMultiplier = 0.8;
	}
}
