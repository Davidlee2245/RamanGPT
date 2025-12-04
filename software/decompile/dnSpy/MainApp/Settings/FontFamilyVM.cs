using System;
using System.Windows.Media;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C7 RID: 711
	internal sealed class FontFamilyVM : ViewModelBase
	{
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x00060C32 File Offset: 0x0005EE32
		public FontFamily FontFamily { get; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x00060C3A File Offset: 0x0005EE3A
		public bool IsMonospaced { get; }

		// Token: 0x0600185F RID: 6239 RVA: 0x00060C42 File Offset: 0x0005EE42
		public FontFamilyVM(FontFamily ff)
		{
			this.FontFamily = ff;
			this.IsMonospaced = FontUtilities.IsMonospacedFont(ff);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x00060C60 File Offset: 0x0005EE60
		public override bool Equals(object obj)
		{
			FontFamilyVM other = obj as FontFamilyVM;
			return other != null && this.FontFamily.Equals(other.FontFamily);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x00060C8A File Offset: 0x0005EE8A
		public override int GetHashCode()
		{
			return this.FontFamily.GetHashCode();
		}
	}
}
