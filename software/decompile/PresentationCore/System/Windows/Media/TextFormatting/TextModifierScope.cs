using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000215 RID: 533
	internal sealed class TextModifierScope
	{
		// Token: 0x060019FB RID: 6651 RVA: 0x000D554A File Offset: 0x000D3B4A
		internal TextModifierScope(TextModifierScope parentScope, TextModifier modifier, int cp)
		{
			this._parentScope = parentScope;
			this._modifier = modifier;
			this._cp = cp;
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x000D5567 File Offset: 0x000D3B67
		public TextModifierScope ParentScope
		{
			get
			{
				return this._parentScope;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x000D556F File Offset: 0x000D3B6F
		public TextModifier TextModifier
		{
			get
			{
				return this._modifier;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x000D5577 File Offset: 0x000D3B77
		public int TextSourceCharacterIndex
		{
			get
			{
				return this._cp;
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x000D5580 File Offset: 0x000D3B80
		internal TextRunProperties ModifyProperties(TextRunProperties properties)
		{
			for (TextModifierScope textModifierScope = this; textModifierScope != null; textModifierScope = textModifierScope._parentScope)
			{
				properties = textModifierScope._modifier.ModifyProperties(properties);
			}
			return properties;
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x000D55AC File Offset: 0x000D3BAC
		internal TextModifierScope CloneStack()
		{
			TextModifierScope textModifierScope = new TextModifierScope(null, this._modifier, this._cp);
			TextModifierScope textModifierScope2 = textModifierScope;
			for (TextModifierScope parentScope = this._parentScope; parentScope != null; parentScope = parentScope._parentScope)
			{
				textModifierScope2._parentScope = new TextModifierScope(null, parentScope._modifier, parentScope._cp);
				textModifierScope2 = textModifierScope2._parentScope;
			}
			return textModifierScope;
		}

		// Token: 0x04000FF5 RID: 4085
		private TextModifierScope _parentScope;

		// Token: 0x04000FF6 RID: 4086
		private TextModifier _modifier;

		// Token: 0x04000FF7 RID: 4087
		private int _cp;
	}
}
