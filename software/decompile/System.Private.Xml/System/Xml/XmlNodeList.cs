using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000268 RID: 616
	public abstract class XmlNodeList : IEnumerable, IDisposable
	{
		// Token: 0x06001B15 RID: 6933
		[NullableContext(2)]
		public abstract XmlNode Item(int index);

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001B16 RID: 6934
		public abstract int Count { get; }

		// Token: 0x06001B17 RID: 6935
		[NullableContext(1)]
		public abstract IEnumerator GetEnumerator();

		// Token: 0x1700087A RID: 2170
		[Nullable(2)]
		[IndexerName("ItemOf")]
		public virtual XmlNode this[int i]
		{
			[NullableContext(2)]
			get
			{
				return this.Item(i);
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000F0304 File Offset: 0x000EEF04
		void IDisposable.Dispose()
		{
			this.PrivateDisposeNodeList();
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected virtual void PrivateDisposeNodeList()
		{
		}
	}
}
