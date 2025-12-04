using System;

namespace MS.Internal
{
	// Token: 0x020000BE RID: 190
	internal class Pair
	{
		// Token: 0x060003DD RID: 989 RVA: 0x0008EF8F File Offset: 0x0008D58F
		public Pair(object first, object second)
		{
			this._first = first;
			this._second = second;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0008EFA5 File Offset: 0x0008D5A5
		public object First
		{
			get
			{
				return this._first;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0008EFAD File Offset: 0x0008D5AD
		public object Second
		{
			get
			{
				return this._second;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0008EFB5 File Offset: 0x0008D5B5
		public override int GetHashCode()
		{
			return ((this._first == null) ? 0 : this._first.GetHashCode()) ^ ((this._second == null) ? 0 : this._second.GetHashCode());
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0008EFE4 File Offset: 0x0008D5E4
		public override bool Equals(object o)
		{
			Pair pair = o as Pair;
			if (pair == null || !((this._first != null) ? this._first.Equals(pair._first) : (pair._first == null)))
			{
				return false;
			}
			if (this._second == null)
			{
				return pair._second == null;
			}
			return this._second.Equals(pair._second);
		}

		// Token: 0x040004A7 RID: 1191
		private object _first;

		// Token: 0x040004A8 RID: 1192
		private object _second;
	}
}
