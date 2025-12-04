using System;
using System.Collections;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200005D RID: 93
	[FriendAccessAllowed]
	internal struct WeakReferenceListEnumerator : IEnumerator
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x00032374 File Offset: 0x00030974
		public WeakReferenceListEnumerator(ArrayList List)
		{
			this._i = 0;
			this._List = List;
			this._StrongReference = null;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0003238B File Offset: 0x0003098B
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00032393 File Offset: 0x00030993
		public object Current
		{
			get
			{
				if (this._StrongReference == null)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
				}
				return this._StrongReference;
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000323B4 File Offset: 0x000309B4
		public bool MoveNext()
		{
			object obj = null;
			while (this._i < this._List.Count)
			{
				ArrayList list = this._List;
				int i = this._i;
				this._i = i + 1;
				obj = ((WeakReference)list[i]).Target;
				if (obj != null)
				{
					break;
				}
			}
			this._StrongReference = obj;
			return obj != null;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0003240D File Offset: 0x00030A0D
		public void Reset()
		{
			this._i = 0;
			this._StrongReference = null;
		}

		// Token: 0x040008B4 RID: 2228
		private int _i;

		// Token: 0x040008B5 RID: 2229
		private ArrayList _List;

		// Token: 0x040008B6 RID: 2230
		private object _StrongReference;
	}
}
