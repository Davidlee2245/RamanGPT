using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020002B3 RID: 691
	public class TextEndOfSegment : TextRun
	{
		// Token: 0x06001DB0 RID: 7600 RVA: 0x000E171D File Offset: 0x000DFD1D
		public TextEndOfSegment(int length)
		{
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			this._length = length;
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x000E0C38 File Offset: 0x000DF238
		public sealed override CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return default(CharacterBufferReference);
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000E1745 File Offset: 0x000DFD45
		public sealed override int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x000884F9 File Offset: 0x00086AF9
		public sealed override TextRunProperties Properties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040013FF RID: 5119
		private int _length;
	}
}
