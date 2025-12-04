using System;
using System.Collections;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000BB RID: 187
	internal class GenericEnumerator : IEnumerator
	{
		// Token: 0x060003CD RID: 973 RVA: 0x00084533 File Offset: 0x00082B33
		private GenericEnumerator()
		{
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0008EBDC File Offset: 0x0008D1DC
		internal GenericEnumerator(IList array, GenericEnumerator.GetGenerationIDDelegate getGenerationID)
		{
			this._array = array;
			this._count = this._array.Count;
			this._position = -1;
			this._getGenerationID = getGenerationID;
			this._originalGenerationID = this._getGenerationID();
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0008EC1B File Offset: 0x0008D21B
		private void VerifyCurrent()
		{
			if (-1 == this._position || this._position >= this._count)
			{
				throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0008EC44 File Offset: 0x0008D244
		object IEnumerator.Current
		{
			get
			{
				this.VerifyCurrent();
				return this._current;
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0008EC54 File Offset: 0x0008D254
		public bool MoveNext()
		{
			if (this._getGenerationID() != this._originalGenerationID)
			{
				throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
			}
			this._position++;
			if (this._position >= this._count)
			{
				this._position = this._count;
				return false;
			}
			this._current = this._array[this._position];
			return true;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0008ECC6 File Offset: 0x0008D2C6
		public void Reset()
		{
			if (this._getGenerationID() != this._originalGenerationID)
			{
				throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
			}
			this._position = -1;
		}

		// Token: 0x0400048F RID: 1167
		private IList _array;

		// Token: 0x04000490 RID: 1168
		private object _current;

		// Token: 0x04000491 RID: 1169
		private int _count;

		// Token: 0x04000492 RID: 1170
		private int _position;

		// Token: 0x04000493 RID: 1171
		private int _originalGenerationID;

		// Token: 0x04000494 RID: 1172
		private GenericEnumerator.GetGenerationIDDelegate _getGenerationID;

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x060003D4 RID: 980
		internal delegate int GetGenerationIDDelegate();
	}
}
