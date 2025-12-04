using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000505 RID: 1285
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlILIndex
	{
		// Token: 0x06003276 RID: 12918 RVA: 0x00170C26 File Offset: 0x0016F826
		internal XmlILIndex()
		{
			this._table = new Dictionary<string, XmlQueryNodeSequence>();
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x00170C3C File Offset: 0x0016F83C
		public void Add(string key, XPathNavigator navigator)
		{
			XmlQueryNodeSequence xmlQueryNodeSequence;
			if (!this._table.TryGetValue(key, out xmlQueryNodeSequence))
			{
				xmlQueryNodeSequence = new XmlQueryNodeSequence();
				xmlQueryNodeSequence.AddClone(navigator);
				this._table.Add(key, xmlQueryNodeSequence);
				return;
			}
			if (!navigator.IsSamePosition(xmlQueryNodeSequence[xmlQueryNodeSequence.Count - 1]))
			{
				xmlQueryNodeSequence.AddClone(navigator);
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x00170C94 File Offset: 0x0016F894
		public XmlQueryNodeSequence Lookup(string key)
		{
			XmlQueryNodeSequence result;
			if (!this._table.TryGetValue(key, out result))
			{
				result = new XmlQueryNodeSequence();
			}
			return result;
		}

		// Token: 0x04001CB5 RID: 7349
		private readonly Dictionary<string, XmlQueryNodeSequence> _table;
	}
}
