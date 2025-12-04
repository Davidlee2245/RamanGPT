using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004F2 RID: 1266
	internal sealed class HexViewEditorFormatMap : ViewEditorFormatMap
	{
		// Token: 0x06002912 RID: 10514 RVA: 0x000AA05C File Offset: 0x000A825C
		public HexViewEditorFormatMap(HexView hexView, EditorFormatMapService editorFormatMapService) : base(editorFormatMapService, "Appearance/Category")
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			hexView.Options.OptionChanged += base.Options_OptionChanged;
			base.Initialize();
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000AA0A8 File Offset: 0x000A82A8
		protected override string GetAppearanceCategory()
		{
			return this.hexView.Options.AppearanceCategory();
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000AA0BA File Offset: 0x000A82BA
		protected override void DisposeCore()
		{
			this.hexView.Options.OptionChanged -= base.Options_OptionChanged;
		}

		// Token: 0x04000FCB RID: 4043
		private readonly HexView hexView;
	}
}
