using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AD RID: 429
	[Export(typeof(IClassificationFormatMapService))]
	internal sealed class ClassificationFormatMapServiceImpl : ClassificationFormatMapService, IClassificationFormatMapService
	{
		// Token: 0x06000E80 RID: 3712 RVA: 0x0004147D File Offset: 0x0003F67D
		[ImportingConstructor]
		private ClassificationFormatMapServiceImpl(IThemeService themeService, IEditorFormatMapService editorFormatMapService, IEditorFormatDefinitionService editorFormatDefinitionService, IClassificationTypeRegistryService classificationTypeRegistryService) : base(themeService, editorFormatMapService, editorFormatDefinitionService, classificationTypeRegistryService)
		{
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0004148C File Offset: 0x0003F68C
		public IClassificationFormatMap GetClassificationFormatMap(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<ViewClassificationFormatMap>(typeof(ViewClassificationFormatMap), () => this.CreateViewClassificationFormatMap(textView));
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x000414E6 File Offset: 0x0003F6E6
		private ViewClassificationFormatMap CreateViewClassificationFormatMap(ITextView textView)
		{
			textView.Closed += ClassificationFormatMapServiceImpl.TextView_Closed;
			return new TextViewClassificationFormatMap(this, textView);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00041504 File Offset: 0x0003F704
		private static void TextView_Closed(object sender, EventArgs e)
		{
			ITextView textView = (ITextView)sender;
			textView.Closed -= ClassificationFormatMapServiceImpl.TextView_Closed;
			ViewClassificationFormatMap map = (ViewClassificationFormatMap)textView.Properties[typeof(ViewClassificationFormatMap)];
			textView.Properties.RemoveProperty(typeof(ViewClassificationFormatMap));
			map.Dispose();
		}
	}
}
