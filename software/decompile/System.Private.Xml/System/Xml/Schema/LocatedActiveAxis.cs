using System;

namespace System.Xml.Schema
{
	// Token: 0x020002BC RID: 700
	internal class LocatedActiveAxis : ActiveAxis
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x0010874A File Offset: 0x0010734A
		internal int Column
		{
			get
			{
				return this._column;
			}
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00108752 File Offset: 0x00107352
		internal LocatedActiveAxis(Asttree astfield, KeySequence ks, int column) : base(astfield)
		{
			this.Ks = ks;
			this._column = column;
			this.isMatched = false;
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00108770 File Offset: 0x00107370
		internal void Reactivate(KeySequence ks)
		{
			base.Reactivate();
			this.Ks = ks;
		}

		// Token: 0x04000FD5 RID: 4053
		private readonly int _column;

		// Token: 0x04000FD6 RID: 4054
		internal bool isMatched;

		// Token: 0x04000FD7 RID: 4055
		internal KeySequence Ks;
	}
}
