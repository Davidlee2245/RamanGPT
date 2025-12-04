using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000394 RID: 916
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemaObjectEnumerator : IEnumerator
	{
		// Token: 0x060024D6 RID: 9430 RVA: 0x001273CE File Offset: 0x00125FCE
		internal XmlSchemaObjectEnumerator(IEnumerator enumerator)
		{
			this._enumerator = enumerator;
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x001273DD File Offset: 0x00125FDD
		public void Reset()
		{
			this._enumerator.Reset();
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x001273EA File Offset: 0x00125FEA
		public bool MoveNext()
		{
			return this._enumerator.MoveNext();
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x001273F7 File Offset: 0x00125FF7
		public XmlSchemaObject Current
		{
			get
			{
				return (XmlSchemaObject)this._enumerator.Current;
			}
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x001273DD File Offset: 0x00125FDD
		void IEnumerator.Reset()
		{
			this._enumerator.Reset();
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x001273EA File Offset: 0x00125FEA
		bool IEnumerator.MoveNext()
		{
			return this._enumerator.MoveNext();
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x00127409 File Offset: 0x00126009
		object IEnumerator.Current
		{
			get
			{
				return this._enumerator.Current;
			}
		}

		// Token: 0x0400141C RID: 5148
		private readonly IEnumerator _enumerator;
	}
}
