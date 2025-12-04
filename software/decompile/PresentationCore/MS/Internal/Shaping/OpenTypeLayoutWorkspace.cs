using System;
using System.IO;

namespace MS.Internal.Shaping
{
	// Token: 0x02000178 RID: 376
	internal class OpenTypeLayoutWorkspace
	{
		// Token: 0x060012DF RID: 4831 RVA: 0x000B7F68 File Offset: 0x000B6568
		internal OpenTypeLayoutWorkspace()
		{
			this._bytesPerLookup = 0;
			this._lookupUsageFlags = null;
			this._cachePointers = null;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal OpenTypeLayoutResult Init(IOpenTypeFont font, OpenTypeTags tableTag, uint scriptTag, uint langSysTag)
		{
			return OpenTypeLayoutResult.Success;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x000B7F88 File Offset: 0x000B6588
		public void InitLookupUsageFlags(int lookupCount, int featureCount)
		{
			this._bytesPerLookup = featureCount + 2 + 7 >> 3;
			int num = lookupCount * this._bytesPerLookup;
			if (this._lookupUsageFlags == null || this._lookupUsageFlags.Length < num)
			{
				this._lookupUsageFlags = new byte[num];
			}
			Array.Clear(this._lookupUsageFlags, 0, num);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x000B7FD7 File Offset: 0x000B65D7
		public bool IsAggregatedFlagSet(int lookupIndex)
		{
			return (this._lookupUsageFlags[lookupIndex * this._bytesPerLookup] & 1) > 0;
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x000B7FF0 File Offset: 0x000B65F0
		public bool IsFeatureFlagSet(int lookupIndex, int featureIndex)
		{
			int num = featureIndex + 2;
			int num2 = lookupIndex * this._bytesPerLookup + (num >> 3);
			byte b = (byte)(1 << num % 8);
			return (this._lookupUsageFlags[num2] & b) > 0;
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000B8025 File Offset: 0x000B6625
		public bool IsRequiredFeatureFlagSet(int lookupIndex)
		{
			return (this._lookupUsageFlags[lookupIndex * this._bytesPerLookup] & 2) > 0;
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x000B803C File Offset: 0x000B663C
		public void SetFeatureFlag(int lookupIndex, int featureIndex)
		{
			int num = lookupIndex * this._bytesPerLookup;
			int num2 = featureIndex + 2;
			int num3 = num + (num2 >> 3);
			byte b = (byte)(1 << num2 % 8);
			if (num3 >= this._lookupUsageFlags.Length)
			{
				throw new FileFormatException();
			}
			byte[] lookupUsageFlags = this._lookupUsageFlags;
			int num4 = num3;
			lookupUsageFlags[num4] |= b;
			byte[] lookupUsageFlags2 = this._lookupUsageFlags;
			int num5 = num;
			lookupUsageFlags2[num5] |= 1;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000B809C File Offset: 0x000B669C
		public void SetRequiredFeatureFlag(int lookupIndex)
		{
			int num = lookupIndex * this._bytesPerLookup;
			if (num >= this._lookupUsageFlags.Length)
			{
				throw new FileFormatException();
			}
			byte[] lookupUsageFlags = this._lookupUsageFlags;
			int num2 = num;
			lookupUsageFlags[num2] |= 3;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x000B80D5 File Offset: 0x000B66D5
		public void AllocateCachePointers(int glyphRunLength)
		{
			if (this._cachePointers != null && this._cachePointers.Length >= glyphRunLength)
			{
				return;
			}
			this._cachePointers = new ushort[glyphRunLength];
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x000B80F8 File Offset: 0x000B66F8
		public void UpdateCachePointers(int oldLength, int newLength, int firstGlyphChanged, int afterLastGlyphChanged)
		{
			if (oldLength != newLength)
			{
				int num = afterLastGlyphChanged - (newLength - oldLength);
				if (this._cachePointers.Length < newLength)
				{
					ushort[] array = new ushort[newLength];
					Array.Copy(this._cachePointers, array, firstGlyphChanged);
					Array.Copy(this._cachePointers, num, array, afterLastGlyphChanged, oldLength - num);
					this._cachePointers = array;
					return;
				}
				Array.Copy(this._cachePointers, num, this._cachePointers, afterLastGlyphChanged, oldLength - num);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x000B8160 File Offset: 0x000B6760
		public ushort[] CachePointers
		{
			get
			{
				return this._cachePointers;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x000B8168 File Offset: 0x000B6768
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x000B8170 File Offset: 0x000B6770
		public byte[] TableCacheData
		{
			get
			{
				return this._tableCache;
			}
			set
			{
				this._tableCache = value;
			}
		}

		// Token: 0x04000CBC RID: 3260
		private const byte AggregatedFlagMask = 1;

		// Token: 0x04000CBD RID: 3261
		private const byte RequiredFeatureFlagMask = 2;

		// Token: 0x04000CBE RID: 3262
		private const int FeatureFlagsStartBit = 2;

		// Token: 0x04000CBF RID: 3263
		private int _bytesPerLookup;

		// Token: 0x04000CC0 RID: 3264
		private byte[] _lookupUsageFlags;

		// Token: 0x04000CC1 RID: 3265
		private ushort[] _cachePointers;

		// Token: 0x04000CC2 RID: 3266
		private byte[] _tableCache;
	}
}
