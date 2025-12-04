using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.AppearanceCategory;
using dnSpy.Contracts.Themes;
using dnSpy.Properties;

namespace dnSpy.Output
{
	// Token: 0x02000253 RID: 595
	internal static class TextAppearanceCategoryDefinitions
	{
		// Token: 0x020009CB RID: 2507
		[Export(typeof(TextAppearanceCategoryDefinition))]
		private sealed class OutputWindowTextAppearanceCategoryDefinition : TextAppearanceCategoryDefinition
		{
			// Token: 0x170010F5 RID: 4341
			// (get) Token: 0x06004021 RID: 16417 RVA: 0x000F0670 File Offset: 0x000EE870
			public override bool IsUserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170010F6 RID: 4342
			// (get) Token: 0x06004022 RID: 16418 RVA: 0x000F0673 File Offset: 0x000EE873
			public override string DisplayName
			{
				get
				{
					return dnSpy_Resources.OutputWindowSettings;
				}
			}

			// Token: 0x170010F7 RID: 4343
			// (get) Token: 0x06004023 RID: 16419 RVA: 0x000F067A File Offset: 0x000EE87A
			public override string Category
			{
				get
				{
					return "OutputWindow";
				}
			}

			// Token: 0x170010F8 RID: 4344
			// (get) Token: 0x06004024 RID: 16420 RVA: 0x000F0681 File Offset: 0x000EE881
			public override ColorType ColorType
			{
				get
				{
					return ColorType.OutputWindowText;
				}
			}
		}
	}
}
