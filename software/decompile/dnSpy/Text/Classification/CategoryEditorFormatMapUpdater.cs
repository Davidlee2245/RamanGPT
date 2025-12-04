using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Themes;
using dnSpy.Settings.AppearanceCategory;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AA RID: 426
	internal sealed class CategoryEditorFormatMapUpdater
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x00040B60 File Offset: 0x0003ED60
		public CategoryEditorFormatMapUpdater(IThemeService themeService, ITextAppearanceCategory textAppearanceCategory, IEditorFormatDefinitionService editorFormatDefinitionService, IEditorFormatMap editorFormatMap)
		{
			if (themeService == null)
			{
				throw new ArgumentNullException("themeService");
			}
			this.themeService = themeService;
			if (textAppearanceCategory == null)
			{
				throw new ArgumentNullException("textAppearanceCategory");
			}
			this.textAppearanceCategory = textAppearanceCategory;
			if (editorFormatDefinitionService == null)
			{
				throw new ArgumentNullException("editorFormatDefinitionService");
			}
			this.editorFormatDefinitionService = editorFormatDefinitionService;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			themeService.ThemeChangedHighPriority += this.ThemeService_ThemeChangedHighPriority;
			textAppearanceCategory.SettingsChanged += this.TextAppearanceCategory_SettingsChanged;
			this.InitializeAll();
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00040BF6 File Offset: 0x0003EDF6
		private void TextAppearanceCategory_SettingsChanged(object sender, EventArgs e)
		{
			this.InitializeAll();
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00040BFE File Offset: 0x0003EDFE
		private void ThemeService_ThemeChangedHighPriority(object sender, ThemeChangedEventArgs e)
		{
			this.InitializeAll();
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00040C08 File Offset: 0x0003EE08
		private void InitializeAll()
		{
			bool callBeginEndUpdate = !this.editorFormatMap.IsInBatchUpdate;
			if (callBeginEndUpdate)
			{
				this.editorFormatMap.BeginBatchUpdate();
			}
			ITheme theme = this.themeService.Theme;
			ResourceDictionary textProps = this.textAppearanceCategory.CreateResourceDictionary(theme);
			Brush winbg = (textProps["TextView Background"] as Brush) ?? SystemColors.WindowBrush;
			ResourceDictionary winbgRes = this.editorFormatMap.GetProperties("TextView Background");
			if (winbgRes["Background"] != winbg)
			{
				winbgRes["Background"] = winbg;
				this.editorFormatMap.SetProperties("TextView Background", winbgRes);
			}
			foreach (ValueTuple<IEditorFormatMetadata, EditorFormatDefinition> valueTuple in this.GetEditorFormatDefinitions())
			{
				string key = valueTuple.Item1.Name;
				ResourceDictionary props = valueTuple.Item2.CreateThemeResourceDictionary(theme);
				this.editorFormatMap.SetProperties(key, props);
			}
			ResourceDictionary ptDict = this.CreatePlainTextDictionary(textProps);
			this.editorFormatMap.SetProperties("Plain Text", ptDict);
			if (callBeginEndUpdate)
			{
				this.editorFormatMap.EndBatchUpdate();
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00040D34 File Offset: 0x0003EF34
		private ResourceDictionary CreatePlainTextDictionary(ResourceDictionary textProps)
		{
			return ClassificationFontUtils.CreateResourceDictionary(textProps, CategoryEditorFormatMapUpdater.plainTextPropertiesToCopy);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00040D41 File Offset: 0x0003EF41
		[return: TupleElementNames(new string[]
		{
			"metadata",
			"def"
		})]
		private IEnumerable<ValueTuple<IEditorFormatMetadata, EditorFormatDefinition>> GetEditorFormatDefinitions()
		{
			foreach (Lazy<EditorFormatDefinition, IEditorFormatMetadata> lazy in this.editorFormatDefinitionService.EditorFormatDefinitions)
			{
				yield return new ValueTuple<IEditorFormatMetadata, EditorFormatDefinition>(lazy.Metadata, lazy.Value);
			}
			Lazy<EditorFormatDefinition, IEditorFormatMetadata>[] array = null;
			yield break;
		}

		// Token: 0x0400050C RID: 1292
		private readonly IThemeService themeService;

		// Token: 0x0400050D RID: 1293
		private readonly ITextAppearanceCategory textAppearanceCategory;

		// Token: 0x0400050E RID: 1294
		private readonly IEditorFormatDefinitionService editorFormatDefinitionService;

		// Token: 0x0400050F RID: 1295
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000510 RID: 1296
		private static readonly string[] plainTextPropertiesToCopy = new string[]
		{
			"Foreground",
			"ForegroundColor",
			"CultureInfo",
			"FontHintingSize",
			"FontRenderingSize",
			"ForegroundOpacity",
			"IsBold",
			"IsItalic",
			"TextDecorations",
			"TextEffects",
			"Typeface"
		};
	}
}
