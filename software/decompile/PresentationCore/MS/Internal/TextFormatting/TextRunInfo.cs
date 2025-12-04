using System;
using System.Globalization;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200020D RID: 525
	internal sealed class TextRunInfo
	{
		// Token: 0x06001963 RID: 6499 RVA: 0x000D1220 File Offset: 0x000CF820
		internal TextRunInfo(CharacterBufferRange charBufferRange, int textRunLength, int offsetToFirstCp, TextRun textRun, Plsrun lsRunType, ushort charFlags, CultureInfo digitCulture, bool contextualSubstitution, bool symbolTypeface, TextModifierScope modifierScope)
		{
			this._charBufferRange = charBufferRange;
			this._textRunLength = textRunLength;
			this._offsetToFirstCp = offsetToFirstCp;
			this._textRun = textRun;
			this._plsrun = lsRunType;
			this._charFlags = charFlags;
			this._digitCulture = digitCulture;
			this._runFlags = 0;
			this._modifierScope = modifierScope;
			if (contextualSubstitution)
			{
				this._runFlags |= 1;
			}
			if (symbolTypeface)
			{
				this._runFlags |= 2;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001964 RID: 6500 RVA: 0x000D129D File Offset: 0x000CF89D
		internal TextRun TextRun
		{
			get
			{
				return this._textRun;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x000D12A8 File Offset: 0x000CF8A8
		internal TextRunProperties Properties
		{
			get
			{
				if (this._properties == null)
				{
					if (this._modifierScope != null)
					{
						this._properties = this._modifierScope.ModifyProperties(this._textRun.Properties);
					}
					else
					{
						this._properties = this._textRun.Properties;
					}
				}
				return this._properties;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001966 RID: 6502 RVA: 0x000D12FA File Offset: 0x000CF8FA
		internal CharacterBuffer CharacterBuffer
		{
			get
			{
				return this._charBufferRange.CharacterBuffer;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x000D1307 File Offset: 0x000CF907
		internal int OffsetToFirstChar
		{
			get
			{
				return this._charBufferRange.OffsetToFirstChar;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x000D1314 File Offset: 0x000CF914
		internal int OffsetToFirstCp
		{
			get
			{
				return this._offsetToFirstCp;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x000D131C File Offset: 0x000CF91C
		// (set) Token: 0x0600196A RID: 6506 RVA: 0x000D1329 File Offset: 0x000CF929
		internal int StringLength
		{
			get
			{
				return this._charBufferRange.Length;
			}
			set
			{
				this._charBufferRange = new CharacterBufferRange(this._charBufferRange.CharacterBufferReference, value);
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x000D1342 File Offset: 0x000CF942
		// (set) Token: 0x0600196C RID: 6508 RVA: 0x000D134A File Offset: 0x000CF94A
		internal int Length
		{
			get
			{
				return this._textRunLength;
			}
			set
			{
				this._textRunLength = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000D1353 File Offset: 0x000CF953
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x000D135B File Offset: 0x000CF95B
		internal ushort CharacterAttributeFlags
		{
			get
			{
				return this._charFlags;
			}
			set
			{
				this._charFlags = value;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x000D1364 File Offset: 0x000CF964
		internal CultureInfo DigitCulture
		{
			get
			{
				return this._digitCulture;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x000D136C File Offset: 0x000CF96C
		internal bool ContextualSubstitution
		{
			get
			{
				return (this._runFlags & 1) > 0;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x000D1379 File Offset: 0x000CF979
		internal bool IsSymbol
		{
			get
			{
				return (this._runFlags & 2) > 0;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x000D1386 File Offset: 0x000CF986
		internal Plsrun Plsrun
		{
			get
			{
				return this._plsrun;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x000D138E File Offset: 0x000CF98E
		internal bool IsEndOfLine
		{
			get
			{
				return this._textRun is TextEndOfLine;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x000D139E File Offset: 0x000CF99E
		internal TextModifierScope TextModifierScope
		{
			get
			{
				return this._modifierScope;
			}
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x000D13A8 File Offset: 0x000CF9A8
		internal int GetRoughWidth(double realToIdeal)
		{
			TextRunProperties properties = this._textRun.Properties;
			if (properties != null)
			{
				return (int)Math.Round(properties.FontRenderingEmSize * 0.75 * (double)this._textRunLength * realToIdeal);
			}
			return 0;
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x000D13E6 File Offset: 0x000CF9E6
		internal static Plsrun GetRunType(TextRun textRun)
		{
			if (textRun is ITextSymbols || textRun is TextShapeableSymbols)
			{
				return Plsrun.Text;
			}
			if (textRun is TextEmbeddedObject)
			{
				return Plsrun.InlineObject;
			}
			if (textRun is TextEndOfParagraph)
			{
				return Plsrun.ParaBreak;
			}
			if (textRun is TextEndOfLine)
			{
				return Plsrun.LineBreak;
			}
			return Plsrun.Hidden;
		}

		// Token: 0x04000FA4 RID: 4004
		private CharacterBufferRange _charBufferRange;

		// Token: 0x04000FA5 RID: 4005
		private int _textRunLength;

		// Token: 0x04000FA6 RID: 4006
		private int _offsetToFirstCp;

		// Token: 0x04000FA7 RID: 4007
		private TextRun _textRun;

		// Token: 0x04000FA8 RID: 4008
		private Plsrun _plsrun;

		// Token: 0x04000FA9 RID: 4009
		private CultureInfo _digitCulture;

		// Token: 0x04000FAA RID: 4010
		private ushort _charFlags;

		// Token: 0x04000FAB RID: 4011
		private ushort _runFlags;

		// Token: 0x04000FAC RID: 4012
		private TextModifierScope _modifierScope;

		// Token: 0x04000FAD RID: 4013
		private TextRunProperties _properties;

		// Token: 0x020002AD RID: 685
		[Flags]
		private enum RunFlags
		{
			// Token: 0x040013EB RID: 5099
			ContextualSubstitution = 1,
			// Token: 0x040013EC RID: 5100
			IsSymbol = 2
		}
	}
}
