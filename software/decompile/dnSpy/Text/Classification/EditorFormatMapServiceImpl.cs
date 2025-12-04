using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Themes;
using dnSpy.Settings.AppearanceCategory;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BB RID: 443
	[Export(typeof(IEditorFormatMapService))]
	internal sealed class EditorFormatMapServiceImpl : EditorFormatMapService, IEditorFormatMapService
	{
		// Token: 0x06000EB5 RID: 3765 RVA: 0x000421F6 File Offset: 0x000403F6
		[ImportingConstructor]
		public EditorFormatMapServiceImpl(IThemeService themeService, ITextAppearanceCategoryService textAppearanceCategoryService, IEditorFormatDefinitionService editorFormatDefinitionService) : base(themeService, textAppearanceCategoryService, editorFormatDefinitionService)
		{
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00042204 File Offset: 0x00040404
		public IEditorFormatMap GetEditorFormatMap(ITextView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			return view.Properties.GetOrCreateSingletonProperty<ViewEditorFormatMap>(typeof(ViewEditorFormatMap), () => this.CreateViewEditorFormatMap(view));
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0004225E File Offset: 0x0004045E
		private ViewEditorFormatMap CreateViewEditorFormatMap(ITextView textView)
		{
			textView.Closed += this.TextView_Closed;
			return new TextViewEditorFormatMap(textView, this);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0004227C File Offset: 0x0004047C
		private void TextView_Closed(object sender, EventArgs e)
		{
			ITextView textView = (ITextView)sender;
			textView.Closed -= this.TextView_Closed;
			ViewEditorFormatMap map = (ViewEditorFormatMap)textView.Properties[typeof(ViewEditorFormatMap)];
			textView.Properties.RemoveProperty(typeof(ViewEditorFormatMap));
			map.Dispose();
		}
	}
}
