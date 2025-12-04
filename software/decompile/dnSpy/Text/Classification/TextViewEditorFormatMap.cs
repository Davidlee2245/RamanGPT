using System;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C7 RID: 455
	internal sealed class TextViewEditorFormatMap : ViewEditorFormatMap
	{
		// Token: 0x06000EF8 RID: 3832 RVA: 0x00044314 File Offset: 0x00042514
		public TextViewEditorFormatMap(ITextView textView, EditorFormatMapService editorFormatMapService) : base(editorFormatMapService, "Appearance/Category")
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			textView.Options.OptionChanged += base.Options_OptionChanged;
			base.Initialize();
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00044360 File Offset: 0x00042560
		protected override string GetAppearanceCategory()
		{
			return this.textView.Options.AppearanceCategory();
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00044372 File Offset: 0x00042572
		protected override void DisposeCore()
		{
			this.textView.Options.OptionChanged -= base.Options_OptionChanged;
		}

		// Token: 0x0400068F RID: 1679
		private readonly ITextView textView;
	}
}
