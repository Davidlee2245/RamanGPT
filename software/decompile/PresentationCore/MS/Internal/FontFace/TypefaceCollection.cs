using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using MS.Internal.PresentationCore;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontFace
{
	// Token: 0x02000145 RID: 325
	internal struct TypefaceCollection : ICollection<Typeface>, IEnumerable<Typeface>, IEnumerable
	{
		// Token: 0x06001121 RID: 4385 RVA: 0x000B204B File Offset: 0x000B064B
		public TypefaceCollection(FontFamily fontFamily, FontFamily family)
		{
			this._fontFamily = fontFamily;
			this._family = family;
			this._familyTypefaceCollection = null;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x000B2062 File Offset: 0x000B0662
		public TypefaceCollection(FontFamily fontFamily, FamilyTypefaceCollection familyTypefaceCollection)
		{
			this._fontFamily = fontFamily;
			this._familyTypefaceCollection = familyTypefaceCollection;
			this._family = null;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Add(Typeface item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00087AF7 File Offset: 0x000860F7
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x000B207C File Offset: 0x000B067C
		public bool Contains(Typeface item)
		{
			using (IEnumerator<Typeface> enumerator = this.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Equals(item))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x000B20CC File Offset: 0x000B06CC
		public void CopyTo(Typeface[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"));
			}
			if (arrayIndex < 0 || arrayIndex >= array.Length || arrayIndex + this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			foreach (Typeface typeface in this)
			{
				array[arrayIndex++] = typeface;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x000B2160 File Offset: 0x000B0760
		public int Count
		{
			get
			{
				if (this._family != null)
				{
					return checked((int)this._family.Count);
				}
				return this._familyTypefaceCollection.Count;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00087B3A File Offset: 0x0008613A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00087AF7 File Offset: 0x000860F7
		public bool Remove(Typeface item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x000B2182 File Offset: 0x000B0782
		public IEnumerator<Typeface> GetEnumerator()
		{
			return new TypefaceCollection.Enumerator(this);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x000B2182 File Offset: 0x000B0782
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new TypefaceCollection.Enumerator(this);
		}

		// Token: 0x04000BAA RID: 2986
		private FontFamily _fontFamily;

		// Token: 0x04000BAB RID: 2987
		private FontFamily _family;

		// Token: 0x04000BAC RID: 2988
		private FamilyTypefaceCollection _familyTypefaceCollection;

		// Token: 0x020002C9 RID: 713
		private struct Enumerator : IEnumerator<Typeface>, IEnumerator, IDisposable
		{
			// Token: 0x06001E67 RID: 7783 RVA: 0x000E4388 File Offset: 0x000E2988
			public Enumerator(TypefaceCollection typefaceCollection)
			{
				this._typefaceCollection = typefaceCollection;
				if (typefaceCollection._family != null)
				{
					this._familyEnumerator = ((IEnumerable<Font>)typefaceCollection._family).GetEnumerator();
					this._familyTypefaceEnumerator = null;
					return;
				}
				this._familyTypefaceEnumerator = ((IEnumerable<FamilyTypeface>)typefaceCollection._familyTypefaceCollection).GetEnumerator();
				this._familyEnumerator = null;
			}

			// Token: 0x17000605 RID: 1541
			// (get) Token: 0x06001E68 RID: 7784 RVA: 0x000E43D8 File Offset: 0x000E29D8
			public Typeface Current
			{
				get
				{
					if (this._typefaceCollection._family != null)
					{
						Font font = this._familyEnumerator.Current;
						return new Typeface(this._typefaceCollection._fontFamily, new FontStyle((int)font.Style), new FontWeight((int)font.Weight), new FontStretch((int)font.Stretch));
					}
					FamilyTypeface familyTypeface = this._familyTypefaceEnumerator.Current;
					return new Typeface(this._typefaceCollection._fontFamily, familyTypeface.Style, familyTypeface.Weight, familyTypeface.Stretch);
				}
			}

			// Token: 0x06001E69 RID: 7785 RVA: 0x00087B63 File Offset: 0x00086163
			public void Dispose()
			{
			}

			// Token: 0x17000606 RID: 1542
			// (get) Token: 0x06001E6A RID: 7786 RVA: 0x000E445E File Offset: 0x000E2A5E
			object IEnumerator.Current
			{
				get
				{
					return ((IEnumerator<Typeface>)this).Current;
				}
			}

			// Token: 0x06001E6B RID: 7787 RVA: 0x000E4470 File Offset: 0x000E2A70
			public bool MoveNext()
			{
				if (this._familyEnumerator != null)
				{
					return this._familyEnumerator.MoveNext();
				}
				return this._familyTypefaceEnumerator.MoveNext();
			}

			// Token: 0x06001E6C RID: 7788 RVA: 0x000E4494 File Offset: 0x000E2A94
			public void Reset()
			{
				if (this._typefaceCollection._family != null)
				{
					this._familyEnumerator = ((IEnumerable<Font>)this._typefaceCollection._family).GetEnumerator();
					this._familyTypefaceEnumerator = null;
					return;
				}
				this._familyTypefaceEnumerator = ((IEnumerable<FamilyTypeface>)this._typefaceCollection._familyTypefaceCollection).GetEnumerator();
				this._familyEnumerator = null;
			}

			// Token: 0x040014A3 RID: 5283
			private IEnumerator<Font> _familyEnumerator;

			// Token: 0x040014A4 RID: 5284
			private IEnumerator<FamilyTypeface> _familyTypefaceEnumerator;

			// Token: 0x040014A5 RID: 5285
			private TypefaceCollection _typefaceCollection;
		}
	}
}
