using System;
using System.Diagnostics;

namespace MS.Internal.Shaping
{
	// Token: 0x02000155 RID: 341
	internal class GlyphInfoList
	{
		// Token: 0x06001194 RID: 4500 RVA: 0x000B34A6 File Offset: 0x000B1AA6
		internal GlyphInfoList(int capacity, int leap, bool justify)
		{
			this._glyphs = new UshortList(capacity, leap);
			this._glyphFlags = new UshortList(capacity, leap);
			this._firstChars = new UshortList(capacity, leap);
			this._ligatureCounts = new UshortList(capacity, leap);
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x000B34E2 File Offset: 0x000B1AE2
		public int Length
		{
			get
			{
				return this._glyphs.Length;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x000B34EF File Offset: 0x000B1AEF
		internal int Offset
		{
			get
			{
				return this._glyphs.Offset;
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00087B63 File Offset: 0x00086163
		[Conditional("DEBUG")]
		internal void ValidateLength(int cch)
		{
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x000B34FC File Offset: 0x000B1AFC
		public void SetRange(int index, int length)
		{
			this._glyphs.SetRange(index, length);
			this._glyphFlags.SetRange(index, length);
			this._firstChars.SetRange(index, length);
			this._ligatureCounts.SetRange(index, length);
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x000B3532 File Offset: 0x000B1B32
		public void SetLength(int length)
		{
			this._glyphs.Length = length;
			this._glyphFlags.Length = length;
			this._firstChars.Length = length;
			this._ligatureCounts.Length = length;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x000B3564 File Offset: 0x000B1B64
		public void Insert(int index, int Count)
		{
			this._glyphs.Insert(index, Count);
			this._glyphFlags.Insert(index, Count);
			this._firstChars.Insert(index, Count);
			this._ligatureCounts.Insert(index, Count);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x000B359A File Offset: 0x000B1B9A
		public void Remove(int index, int Count)
		{
			this._glyphs.Remove(index, Count);
			this._glyphFlags.Remove(index, Count);
			this._firstChars.Remove(index, Count);
			this._ligatureCounts.Remove(index, Count);
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x000B35D0 File Offset: 0x000B1BD0
		public UshortList Glyphs
		{
			get
			{
				return this._glyphs;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x000B35D8 File Offset: 0x000B1BD8
		public UshortList GlyphFlags
		{
			get
			{
				return this._glyphFlags;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x000B35E0 File Offset: 0x000B1BE0
		public UshortList FirstChars
		{
			get
			{
				return this._firstChars;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x000B35E8 File Offset: 0x000B1BE8
		public UshortList LigatureCounts
		{
			get
			{
				return this._ligatureCounts;
			}
		}

		// Token: 0x04000C04 RID: 3076
		private UshortList _glyphs;

		// Token: 0x04000C05 RID: 3077
		private UshortList _glyphFlags;

		// Token: 0x04000C06 RID: 3078
		private UshortList _firstChars;

		// Token: 0x04000C07 RID: 3079
		private UshortList _ligatureCounts;
	}
}
