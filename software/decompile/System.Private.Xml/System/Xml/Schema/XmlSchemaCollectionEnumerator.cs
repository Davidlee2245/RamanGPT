using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000367 RID: 871
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class XmlSchemaCollectionEnumerator : IEnumerator
	{
		// Token: 0x0600236E RID: 9070 RVA: 0x00125466 File Offset: 0x00124066
		internal XmlSchemaCollectionEnumerator(Hashtable collection)
		{
			this._enumerator = collection.GetEnumerator();
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x0012547A File Offset: 0x0012407A
		void IEnumerator.Reset()
		{
			this._enumerator.Reset();
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x00125487 File Offset: 0x00124087
		bool IEnumerator.MoveNext()
		{
			return this._enumerator.MoveNext();
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x00125487 File Offset: 0x00124087
		public bool MoveNext()
		{
			return this._enumerator.MoveNext();
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x00125494 File Offset: 0x00124094
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x0012549C File Offset: 0x0012409C
		public XmlSchema Current
		{
			get
			{
				XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)this._enumerator.Value;
				if (xmlSchemaCollectionNode != null)
				{
					return xmlSchemaCollectionNode.Schema;
				}
				return null;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x001254C8 File Offset: 0x001240C8
		internal XmlSchemaCollectionNode CurrentNode
		{
			get
			{
				return (XmlSchemaCollectionNode)this._enumerator.Value;
			}
		}

		// Token: 0x0400138E RID: 5006
		private readonly IDictionaryEnumerator _enumerator;
	}
}
