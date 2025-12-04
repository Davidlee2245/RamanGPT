using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200017B RID: 379
	internal class Feature
	{
		// Token: 0x060012F6 RID: 4854 RVA: 0x000B8289 File Offset: 0x000B6889
		public Feature(ushort startIndex, ushort length, uint tag, uint parameter)
		{
			this._startIndex = startIndex;
			this._length = length;
			this._tag = tag;
			this._parameter = parameter;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x000B82AE File Offset: 0x000B68AE
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x000B82B6 File Offset: 0x000B68B6
		public uint Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x000B82BF File Offset: 0x000B68BF
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x000B82C7 File Offset: 0x000B68C7
		public uint Parameter
		{
			get
			{
				return this._parameter;
			}
			set
			{
				this._parameter = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x000B82D0 File Offset: 0x000B68D0
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x000B82D8 File Offset: 0x000B68D8
		public ushort StartIndex
		{
			get
			{
				return this._startIndex;
			}
			set
			{
				this._startIndex = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x000B82E1 File Offset: 0x000B68E1
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x000B82E9 File Offset: 0x000B68E9
		public ushort Length
		{
			get
			{
				return this._length;
			}
			set
			{
				this._length = value;
			}
		}

		// Token: 0x04000CCE RID: 3278
		private ushort _startIndex;

		// Token: 0x04000CCF RID: 3279
		private ushort _length;

		// Token: 0x04000CD0 RID: 3280
		private uint _tag;

		// Token: 0x04000CD1 RID: 3281
		private uint _parameter;
	}
}
