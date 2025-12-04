using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200036C RID: 876
	internal class TransformDescriptor
	{
		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x00102D37 File Offset: 0x00101337
		// (set) Token: 0x06002472 RID: 9330 RVA: 0x00102D3F File Offset: 0x0010133F
		public KnownTagCache.KnownTagIndex Tag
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

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x00102D48 File Offset: 0x00101348
		// (set) Token: 0x06002474 RID: 9332 RVA: 0x00102D50 File Offset: 0x00101350
		public uint Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002475 RID: 9333 RVA: 0x00102D59 File Offset: 0x00101359
		public double[] Transform
		{
			get
			{
				return this._transform;
			}
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x00102D64 File Offset: 0x00101364
		public bool Compare(TransformDescriptor that)
		{
			if (that.Tag != this.Tag)
			{
				return false;
			}
			if (that.Size == this._size)
			{
				int num = 0;
				while ((long)num < (long)((ulong)this._size))
				{
					if (!DoubleUtil.AreClose(that.Transform[num], this._transform[num]))
					{
						return false;
					}
					num++;
				}
				return true;
			}
			return false;
		}

		// Token: 0x04001773 RID: 6003
		private double[] _transform = new double[6];

		// Token: 0x04001774 RID: 6004
		private uint _size;

		// Token: 0x04001775 RID: 6005
		private KnownTagCache.KnownTagIndex _tag;
	}
}
