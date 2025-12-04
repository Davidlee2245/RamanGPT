using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x02000344 RID: 836
	internal class SchemaNamespaceManager : XmlNamespaceManager
	{
		// Token: 0x060021E4 RID: 8676 RVA: 0x0011FDFF File Offset: 0x0011E9FF
		public SchemaNamespaceManager(XmlSchemaObject node)
		{
			this._node = node;
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x0011FE10 File Offset: 0x0011EA10
		public override string LookupNamespace(string prefix)
		{
			if (prefix == "xml")
			{
				return "http://www.w3.org/XML/1998/namespace";
			}
			for (XmlSchemaObject xmlSchemaObject = this._node; xmlSchemaObject != null; xmlSchemaObject = xmlSchemaObject.Parent)
			{
				Dictionary<string, string> namespaces = xmlSchemaObject.Namespaces.Namespaces;
				string result;
				if (namespaces != null && namespaces.Count > 0 && namespaces.TryGetValue(prefix, out result))
				{
					return result;
				}
			}
			if (prefix.Length != 0)
			{
				return null;
			}
			return string.Empty;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x0011FE78 File Offset: 0x0011EA78
		public override string LookupPrefix(string ns)
		{
			if (ns == "http://www.w3.org/XML/1998/namespace")
			{
				return "xml";
			}
			for (XmlSchemaObject xmlSchemaObject = this._node; xmlSchemaObject != null; xmlSchemaObject = xmlSchemaObject.Parent)
			{
				Dictionary<string, string> namespaces = xmlSchemaObject.Namespaces.Namespaces;
				if (namespaces != null && namespaces.Count > 0)
				{
					foreach (KeyValuePair<string, string> keyValuePair in namespaces)
					{
						if (keyValuePair.Value.Equals(ns))
						{
							return keyValuePair.Key;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x040012AF RID: 4783
		private readonly XmlSchemaObject _node;
	}
}
