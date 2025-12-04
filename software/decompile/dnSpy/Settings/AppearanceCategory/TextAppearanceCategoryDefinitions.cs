using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.AppearanceCategory;
using dnSpy.Contracts.Themes;
using dnSpy.Properties;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x0200020E RID: 526
	internal static class TextAppearanceCategoryDefinitions
	{
		// Token: 0x020009AC RID: 2476
		[Export(typeof(TextAppearanceCategoryDefinition))]
		private sealed class TextEditorTextAppearanceCategoryDefinition : TextAppearanceCategoryDefinition
		{
			// Token: 0x170010E1 RID: 4321
			// (get) Token: 0x06003FAE RID: 16302 RVA: 0x000EFBF7 File Offset: 0x000EDDF7
			public override bool IsUserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170010E2 RID: 4322
			// (get) Token: 0x06003FAF RID: 16303 RVA: 0x000EFBFA File Offset: 0x000EDDFA
			public override string DisplayName
			{
				get
				{
					return dnSpy_Resources.TextEditor;
				}
			}

			// Token: 0x170010E3 RID: 4323
			// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x000EFC01 File Offset: 0x000EDE01
			public override string Category
			{
				get
				{
					return "text";
				}
			}

			// Token: 0x170010E4 RID: 4324
			// (get) Token: 0x06003FB1 RID: 16305 RVA: 0x000EFC08 File Offset: 0x000EDE08
			public override ColorType ColorType
			{
				get
				{
					return ColorType.Text;
				}
			}
		}

		// Token: 0x020009AD RID: 2477
		[Export(typeof(TextAppearanceCategoryDefinition))]
		private sealed class HexEditorTextAppearanceCategoryDefinition : TextAppearanceCategoryDefinition
		{
			// Token: 0x170010E5 RID: 4325
			// (get) Token: 0x06003FB3 RID: 16307 RVA: 0x000EFC17 File Offset: 0x000EDE17
			public override bool IsUserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170010E6 RID: 4326
			// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x000EFC1A File Offset: 0x000EDE1A
			public override string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_HexEditor;
				}
			}

			// Token: 0x170010E7 RID: 4327
			// (get) Token: 0x06003FB5 RID: 16309 RVA: 0x000EFC21 File Offset: 0x000EDE21
			public override string Category
			{
				get
				{
					return "HexEditor";
				}
			}

			// Token: 0x170010E8 RID: 4328
			// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x000EFC28 File Offset: 0x000EDE28
			public override ColorType ColorType
			{
				get
				{
					return ColorType.HexText;
				}
			}
		}

		// Token: 0x020009AE RID: 2478
		[Export(typeof(TextAppearanceCategoryDefinition))]
		private sealed class UITextAppearanceCategoryDefinition : TextAppearanceCategoryDefinition
		{
			// Token: 0x170010E9 RID: 4329
			// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x000EFC37 File Offset: 0x000EDE37
			public override bool IsUserVisible
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170010EA RID: 4330
			// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x000EFC3A File Offset: 0x000EDE3A
			public override string DisplayName
			{
				get
				{
					return null;
				}
			}

			// Token: 0x170010EB RID: 4331
			// (get) Token: 0x06003FBA RID: 16314 RVA: 0x000EFC3D File Offset: 0x000EDE3D
			public override string Category
			{
				get
				{
					return "UIMisc";
				}
			}

			// Token: 0x170010EC RID: 4332
			// (get) Token: 0x06003FBB RID: 16315 RVA: 0x000EFC44 File Offset: 0x000EDE44
			public override ColorType ColorType
			{
				get
				{
					return ColorType.Text;
				}
			}
		}
	}
}
