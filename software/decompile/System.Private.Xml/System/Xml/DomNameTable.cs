using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000249 RID: 585
	internal class DomNameTable
	{
		// Token: 0x060018A9 RID: 6313 RVA: 0x000E74E5 File Offset: 0x000E60E5
		public DomNameTable(XmlDocument document)
		{
			this._ownerDocument = document;
			this._nameTable = document.NameTable;
			this._entries = new XmlName[64];
			this._mask = 63;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000E7518 File Offset: 0x000E6118
		public XmlName GetName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo)
		{
			if (prefix == null)
			{
				prefix = string.Empty;
			}
			if (ns == null)
			{
				ns = string.Empty;
			}
			int hashCode = XmlName.GetHashCode(localName);
			for (XmlName xmlName = this._entries[hashCode & this._mask]; xmlName != null; xmlName = xmlName.next)
			{
				if (xmlName.HashCode == hashCode && (xmlName.LocalName == localName || xmlName.LocalName.Equals(localName)) && (xmlName.Prefix == prefix || xmlName.Prefix.Equals(prefix)) && (xmlName.NamespaceURI == ns || xmlName.NamespaceURI.Equals(ns)) && xmlName.Equals(schemaInfo))
				{
					return xmlName;
				}
			}
			return null;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000E75B8 File Offset: 0x000E61B8
		public XmlName AddName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo)
		{
			if (prefix == null)
			{
				prefix = string.Empty;
			}
			if (ns == null)
			{
				ns = string.Empty;
			}
			int hashCode = XmlName.GetHashCode(localName);
			for (XmlName xmlName = this._entries[hashCode & this._mask]; xmlName != null; xmlName = xmlName.next)
			{
				if (xmlName.HashCode == hashCode && (xmlName.LocalName == localName || xmlName.LocalName.Equals(localName)) && (xmlName.Prefix == prefix || xmlName.Prefix.Equals(prefix)) && (xmlName.NamespaceURI == ns || xmlName.NamespaceURI.Equals(ns)) && xmlName.Equals(schemaInfo))
				{
					return xmlName;
				}
			}
			prefix = this._nameTable.Add(prefix);
			localName = this._nameTable.Add(localName);
			ns = this._nameTable.Add(ns);
			int num = hashCode & this._mask;
			XmlName xmlName2 = XmlName.Create(prefix, localName, ns, hashCode, this._ownerDocument, this._entries[num], schemaInfo);
			this._entries[num] = xmlName2;
			int count = this._count;
			this._count = count + 1;
			if (count == this._mask)
			{
				this.Grow();
			}
			return xmlName2;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000E76D0 File Offset: 0x000E62D0
		private void Grow()
		{
			int num = this._mask * 2 + 1;
			XmlName[] entries = this._entries;
			XmlName[] array = new XmlName[num + 1];
			foreach (XmlName xmlName in entries)
			{
				while (xmlName != null)
				{
					int num2 = xmlName.HashCode & num;
					XmlName next = xmlName.next;
					xmlName.next = array[num2];
					array[num2] = xmlName;
					xmlName = next;
				}
			}
			this._entries = array;
			this._mask = num;
		}

		// Token: 0x04000D37 RID: 3383
		private XmlName[] _entries;

		// Token: 0x04000D38 RID: 3384
		private int _count;

		// Token: 0x04000D39 RID: 3385
		private int _mask;

		// Token: 0x04000D3A RID: 3386
		private readonly XmlDocument _ownerDocument;

		// Token: 0x04000D3B RID: 3387
		private readonly XmlNameTable _nameTable;
	}
}
