using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200062E RID: 1582
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaEnumerator : IEnumerator<XmlSchema>, IEnumerator, IDisposable
	{
		// Token: 0x060040A4 RID: 16548 RVA: 0x001B3467 File Offset: 0x001B2067
		public XmlSchemaEnumerator(XmlSchemas list)
		{
			this._list = list;
			this._idx = -1;
			this._end = list.Count - 1;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x00070D8A File Offset: 0x0006F98A
		public void Dispose()
		{
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x001B348B File Offset: 0x001B208B
		public bool MoveNext()
		{
			if (this._idx >= this._end)
			{
				return false;
			}
			this._idx++;
			return true;
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x001B34AC File Offset: 0x001B20AC
		public XmlSchema Current
		{
			get
			{
				return this._list[this._idx];
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x060040A8 RID: 16552 RVA: 0x001B34AC File Offset: 0x001B20AC
		object IEnumerator.Current
		{
			get
			{
				return this._list[this._idx];
			}
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x001B34BF File Offset: 0x001B20BF
		void IEnumerator.Reset()
		{
			this._idx = -1;
		}

		// Token: 0x040022C5 RID: 8901
		private readonly XmlSchemas _list;

		// Token: 0x040022C6 RID: 8902
		private int _idx;

		// Token: 0x040022C7 RID: 8903
		private readonly int _end;
	}
}
