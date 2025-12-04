using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002A5 RID: 677
	public class TextHidden : TextRun
	{
		// Token: 0x06001D6C RID: 7532 RVA: 0x000E0C5E File Offset: 0x000DF25E
		public TextHidden(int length)
		{
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			this._length = length;
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000E0C38 File Offset: 0x000DF238
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return default(CharacterBufferReference);
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x000E0C86 File Offset: 0x000DF286
		public sealed override int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x000884F9 File Offset: 0x00086AF9
		public sealed override TextRunProperties Properties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040013CD RID: 5069
		private int _length;
	}
}
