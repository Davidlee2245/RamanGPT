using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004EF RID: 1263
	internal sealed class HexViewClassificationFormatMap : ViewClassificationFormatMap
	{
		// Token: 0x0600290C RID: 10508 RVA: 0x000A9F90 File Offset: 0x000A8190
		public HexViewClassificationFormatMap(ClassificationFormatMapService classificationFormatMapService, HexView hexView) : base(classificationFormatMapService, "Appearance/Category")
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			hexView.Options.OptionChanged += base.Options_OptionChanged;
			base.Initialize();
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x000A9FDC File Offset: 0x000A81DC
		protected override string GetAppearanceCategory()
		{
			return this.hexView.Options.AppearanceCategory();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x000A9FEE File Offset: 0x000A81EE
		protected override void DisposeCore()
		{
			this.hexView.Options.OptionChanged -= base.Options_OptionChanged;
		}

		// Token: 0x04000FC8 RID: 4040
		private readonly HexView hexView;
	}
}
