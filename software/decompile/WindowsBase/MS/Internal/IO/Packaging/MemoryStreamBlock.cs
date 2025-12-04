using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D4 RID: 212
	internal class MemoryStreamBlock : IComparable<MemoryStreamBlock>
	{
		// Token: 0x060006B8 RID: 1720 RVA: 0x0003D427 File Offset: 0x0003BA27
		internal MemoryStreamBlock(MemoryStream stream, long offset)
		{
			this._stream = stream;
			this._offset = offset;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0003D43D File Offset: 0x0003BA3D
		internal MemoryStream Stream
		{
			get
			{
				return this._stream;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0003D445 File Offset: 0x0003BA45
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0003D44D File Offset: 0x0003BA4D
		internal long Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				this._offset = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0003D456 File Offset: 0x0003BA56
		internal long EndOffset
		{
			get
			{
				return checked(this._offset + ((this._stream == null) ? 0L : this._stream.Length));
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0003D478 File Offset: 0x0003BA78
		int IComparable<MemoryStreamBlock>.CompareTo(MemoryStreamBlock other)
		{
			if (other == null)
			{
				return 1;
			}
			if (this._offset == other.Offset)
			{
				return 0;
			}
			if (this._offset > other.Offset)
			{
				if (this._offset < other.EndOffset)
				{
					return 0;
				}
				return 1;
			}
			else
			{
				if (other.Offset < this.EndOffset)
				{
					return 0;
				}
				return -1;
			}
		}

		// Token: 0x04000CD3 RID: 3283
		private MemoryStream _stream;

		// Token: 0x04000CD4 RID: 3284
		private long _offset;
	}
}
