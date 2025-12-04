using System;
using System.Windows;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B7 RID: 439
	internal static class EditorFormatDefinitionExtensions
	{
		// Token: 0x06000EAA RID: 3754 RVA: 0x00041FC4 File Offset: 0x000401C4
		public static ResourceDictionary CreateThemeResourceDictionary(this EditorFormatDefinition def, ITheme theme)
		{
			IThemeFormatDefinition themeDef = def as IThemeFormatDefinition;
			if (themeDef != null)
			{
				return themeDef.CreateResourceDictionary(theme);
			}
			return def.CreateResourceDictionary();
		}
	}
}
