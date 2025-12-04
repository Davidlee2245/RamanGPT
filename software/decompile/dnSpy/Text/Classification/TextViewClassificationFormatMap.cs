using System;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001C3 RID: 451
	internal sealed class TextViewClassificationFormatMap : ViewClassificationFormatMap
	{
		// Token: 0x06000EE1 RID: 3809 RVA: 0x00043FF8 File Offset: 0x000421F8
		public TextViewClassificationFormatMap(ClassificationFormatMapService classificationFormatMapService, ITextView textView) : base(classificationFormatMapService, "Appearance/Category")
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			textView.Options.OptionChanged += base.Options_OptionChanged;
			base.Initialize();
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00044044 File Offset: 0x00042244
		protected override string GetAppearanceCategory()
		{
			return this.textView.Options.AppearanceCategory();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00044056 File Offset: 0x00042256
		protected override void DisposeCore()
		{
			this.textView.Options.OptionChanged -= base.Options_OptionChanged;
		}

		// Token: 0x04000687 RID: 1671
		private readonly ITextView textView;
	}
}
