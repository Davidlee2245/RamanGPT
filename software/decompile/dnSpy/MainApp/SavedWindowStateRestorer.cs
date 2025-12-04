using System;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using dnSpy.Contracts.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x020002B8 RID: 696
	internal sealed class SavedWindowStateRestorer
	{
		// Token: 0x0600181A RID: 6170 RVA: 0x0006004C File Offset: 0x0005E24C
		public SavedWindowStateRestorer(MetroWindow window, SavedWindowState settings, Rect defaultWindowLocation)
		{
			this.window = window;
			this.settings = settings;
			this.defaultWindowLocation = defaultWindowLocation;
			window.SourceInitialized += this.Window_SourceInitialized;
			window.ContentRendered += this.Window_ContentRendered;
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x00060098 File Offset: 0x0005E298
		private void Window_ContentRendered(object sender, EventArgs e)
		{
			this.window.ContentRendered -= this.Window_ContentRendered;
			if (!this.settings.IsFullScreen)
			{
				WindowUtils.SetState(this.window, this.settings.WindowState);
			}
			this.window.IsFullScreen = this.settings.IsFullScreen;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x000600F8 File Offset: 0x0005E2F8
		private void Window_SourceInitialized(object sender, EventArgs e)
		{
			this.window.SourceInitialized -= this.Window_SourceInitialized;
			if (this.settings.Bounds == Rect.Empty)
			{
				this.window.Height = this.defaultWindowLocation.Height;
				this.window.Width = this.defaultWindowLocation.Width;
				return;
			}
			Rect rect = this.GetSavedWindowSettings() ?? this.defaultWindowLocation;
			this.window.Top = rect.Top;
			this.window.Left = rect.Left;
			this.window.Height = rect.Height;
			this.window.Width = rect.Width;
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000601D0 File Offset: 0x0005E3D0
		private Rect? GetSavedWindowSettings()
		{
			Rect savedBounds = this.settings.Bounds;
			if (savedBounds == Rect.Empty)
			{
				return null;
			}
			foreach (Screen screen in Screen.AllScreens)
			{
				Rectangle rect = new Rectangle((int)savedBounds.X, (int)savedBounds.Y, (int)savedBounds.Width, (int)savedBounds.Height);
				rect.Intersect(screen.Bounds);
				if (rect.Height >= 50 && rect.Width >= 50)
				{
					return new Rect?(new Rect(Rect.Transform(savedBounds, PresentationSource.FromVisual(this.window).CompositionTarget.TransformFromDevice).TopLeft, savedBounds.Size));
				}
			}
			return null;
		}

		// Token: 0x04000917 RID: 2327
		private readonly MetroWindow window;

		// Token: 0x04000918 RID: 2328
		private readonly SavedWindowState settings;

		// Token: 0x04000919 RID: 2329
		private readonly Rect defaultWindowLocation;
	}
}
