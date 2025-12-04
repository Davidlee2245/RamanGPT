using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000659 RID: 1625
	[NullableContext(2)]
	[Nullable(0)]
	public class UnreferencedObjectEventArgs : EventArgs
	{
		// Token: 0x060043DB RID: 17371 RVA: 0x001D87A2 File Offset: 0x001D73A2
		public UnreferencedObjectEventArgs(object o, string id)
		{
			this._o = o;
			this._id = id;
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060043DC RID: 17372 RVA: 0x001D87B8 File Offset: 0x001D73B8
		public object UnreferencedObject
		{
			get
			{
				return this._o;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060043DD RID: 17373 RVA: 0x001D87C0 File Offset: 0x001D73C0
		public string UnreferencedId
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x040023B3 RID: 9139
		private readonly object _o;

		// Token: 0x040023B4 RID: 9140
		private readonly string _id;
	}
}
