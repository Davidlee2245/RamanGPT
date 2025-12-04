using System;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp
{
	// Token: 0x020002B7 RID: 695
	internal sealed class SavedWindowState
	{
		// Token: 0x06001816 RID: 6166 RVA: 0x0005FF24 File Offset: 0x0005E124
		public SavedWindowState()
		{
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0005FF2C File Offset: 0x0005E12C
		public SavedWindowState(MetroWindow window)
		{
			this.Bounds = window.RestoreBounds;
			PresentationSource source = PresentationSource.FromVisual(window);
			if (source != null)
			{
				Rect t = this.Bounds;
				this.Bounds = new Rect(Rect.Transform(this.Bounds, source.CompositionTarget.TransformToDevice).TopLeft, this.Bounds.Size);
			}
			this.IsFullScreen = window.IsFullScreen;
			this.WindowState = window.WindowState;
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x0005FFA8 File Offset: 0x0005E1A8
		public SavedWindowState Write(ISettingsSection section)
		{
			section.Attribute<Rect>("Bounds", this.Bounds);
			section.Attribute<bool>("IsFullScreen", this.IsFullScreen);
			section.Attribute<WindowState>("WindowState", this.WindowState);
			return this;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x0005FFE0 File Offset: 0x0005E1E0
		public SavedWindowState Read(ISettingsSection section)
		{
			this.Bounds = (section.Attribute<Rect?>("Bounds") ?? Rect.Empty);
			this.IsFullScreen = section.Attribute<bool?>("IsFullScreen").GetValueOrDefault();
			this.WindowState = section.Attribute<WindowState?>("WindowState").GetValueOrDefault();
			return this;
		}

		// Token: 0x04000914 RID: 2324
		public Rect Bounds;

		// Token: 0x04000915 RID: 2325
		public bool IsFullScreen;

		// Token: 0x04000916 RID: 2326
		public WindowState WindowState;
	}
}
