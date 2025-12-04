using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200019C RID: 412
	internal class ShaperBuffers
	{
		// Token: 0x060013B7 RID: 5047 RVA: 0x000BB688 File Offset: 0x000B9C88
		public ShaperBuffers(ushort charCount, ushort glyphCount)
		{
			this._glyphInfoList = new GlyphInfoList((int)((glyphCount > charCount) ? glyphCount : charCount), 16, false);
			this._charMap = new UshortList((int)charCount, 16);
			this._layoutWorkspace = new OpenTypeLayoutWorkspace();
			this._charMap.SetRange(0, (int)charCount);
			if (glyphCount > 0)
			{
				this._glyphInfoList.SetRange(0, (int)glyphCount);
			}
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x000BB6E8 File Offset: 0x000B9CE8
		~ShaperBuffers()
		{
			this._glyphInfoList = null;
			this._charMap = null;
			this._layoutWorkspace = null;
			this._textFeatures = null;
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x000BB72C File Offset: 0x000B9D2C
		public UshortList CharMap
		{
			get
			{
				return this._charMap;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x000BB734 File Offset: 0x000B9D34
		// (set) Token: 0x060013BB RID: 5051 RVA: 0x000BB73C File Offset: 0x000B9D3C
		public GlyphInfoList GlyphInfoList
		{
			get
			{
				return this._glyphInfoList;
			}
			set
			{
				this._glyphInfoList = value;
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x000BB748 File Offset: 0x000B9D48
		public bool Initialize(ushort charCount, ushort glyphCount)
		{
			if (charCount <= 0)
			{
				return false;
			}
			if (this._charMap.Length > 0)
			{
				this._charMap.Remove(0, this._charMap.Length);
			}
			this._charMap.Insert(0, (int)charCount);
			if (this._glyphInfoList.Length > 0)
			{
				this._glyphInfoList.Remove(0, this._glyphInfoList.Length);
			}
			if (glyphCount > 0)
			{
				this._glyphInfoList.Insert(0, (int)glyphCount);
			}
			return true;
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x000BB7C4 File Offset: 0x000B9DC4
		public bool InitializeFeatureList(ushort size, ushort keep)
		{
			if (this._textFeatures == null)
			{
				this._textFeatures = new ShaperFeaturesList();
				if (this._textFeatures == null)
				{
					return false;
				}
				this._textFeatures.Initialize(size);
			}
			else
			{
				this._textFeatures.Resize(size, keep);
			}
			return true;
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x000BB801 File Offset: 0x000B9E01
		public OpenTypeLayoutWorkspace LayoutWorkspace
		{
			get
			{
				return this._layoutWorkspace;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x000BB809 File Offset: 0x000B9E09
		public ShaperFeaturesList TextFeatures
		{
			get
			{
				return this._textFeatures;
			}
		}

		// Token: 0x04000D80 RID: 3456
		private UshortList _charMap;

		// Token: 0x04000D81 RID: 3457
		private GlyphInfoList _glyphInfoList;

		// Token: 0x04000D82 RID: 3458
		private OpenTypeLayoutWorkspace _layoutWorkspace;

		// Token: 0x04000D83 RID: 3459
		private ShaperFeaturesList _textFeatures;
	}
}
