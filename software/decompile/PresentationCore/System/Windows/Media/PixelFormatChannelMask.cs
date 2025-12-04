using System;
using System.Collections.Generic;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000697 RID: 1687
	public struct PixelFormatChannelMask
	{
		// Token: 0x0600431E RID: 17182 RVA: 0x0016A5C7 File Offset: 0x00168BC7
		internal PixelFormatChannelMask(byte[] mask)
		{
			this._mask = mask;
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x0600431F RID: 17183 RVA: 0x0016A5D0 File Offset: 0x00168BD0
		public IList<byte> Mask
		{
			get
			{
				if (this._mask == null)
				{
					return null;
				}
				return new PartialList<byte>((byte[])this._mask.Clone());
			}
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x0016A5F1 File Offset: 0x00168BF1
		public static bool operator ==(PixelFormatChannelMask left, PixelFormatChannelMask right)
		{
			return PixelFormatChannelMask.Equals(left, right);
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x0016A5FC File Offset: 0x00168BFC
		public static bool Equals(PixelFormatChannelMask left, PixelFormatChannelMask right)
		{
			int num = (left._mask != null) ? left._mask.Length : 0;
			int num2 = (right._mask != null) ? right._mask.Length : 0;
			if (num != num2)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				if (left._mask[i] != right._mask[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06004322 RID: 17186 RVA: 0x0016A658 File Offset: 0x00168C58
		public static bool operator !=(PixelFormatChannelMask left, PixelFormatChannelMask right)
		{
			return !(left == right);
		}

		// Token: 0x06004323 RID: 17187 RVA: 0x0016A664 File Offset: 0x00168C64
		public override bool Equals(object obj)
		{
			return obj is PixelFormatChannelMask && this == (PixelFormatChannelMask)obj;
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x0016A684 File Offset: 0x00168C84
		public override int GetHashCode()
		{
			int num = 0;
			if (this._mask != null)
			{
				int i = 0;
				int num2 = this._mask.Length;
				while (i < num2)
				{
					num += (int)this._mask[i] * 256 * i;
					i++;
				}
			}
			return num;
		}

		// Token: 0x04002A73 RID: 10867
		private byte[] _mask;
	}
}
