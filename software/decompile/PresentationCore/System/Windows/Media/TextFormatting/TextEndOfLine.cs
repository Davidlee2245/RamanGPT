using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A4 RID: 676
	public class TextEndOfLine : TextRun
	{
		// Token: 0x06001D67 RID: 7527 RVA: 0x000E0BDD File Offset: 0x000DF1DD
		public TextEndOfLine(int length) : this(length, null)
		{
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000E0BE8 File Offset: 0x000DF1E8
		public TextEndOfLine(int length, TextRunProperties textRunProperties)
		{
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (textRunProperties != null && textRunProperties.Typeface == null)
			{
				throw new ArgumentNullException("textRunProperties.Typeface");
			}
			this._length = length;
			this._textRunProperties = textRunProperties;
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x000E0C38 File Offset: 0x000DF238
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return default(CharacterBufferReference);
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x000E0C4E File Offset: 0x000DF24E
		public sealed override int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000E0C56 File Offset: 0x000DF256
		public sealed override TextRunProperties Properties
		{
			get
			{
				return this._textRunProperties;
			}
		}

		// Token: 0x040013CB RID: 5067
		private int _length;

		// Token: 0x040013CC RID: 5068
		private TextRunProperties _textRunProperties;
	}
}
