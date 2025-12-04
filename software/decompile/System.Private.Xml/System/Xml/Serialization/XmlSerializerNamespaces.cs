using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Extensions;

namespace System.Xml.Serialization
{
	// Token: 0x0200064D RID: 1613
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSerializerNamespaces
	{
		// Token: 0x0600438B RID: 17291 RVA: 0x000700C8 File Offset: 0x0006ECC8
		public XmlSerializerNamespaces()
		{
		}

		// Token: 0x0600438C RID: 17292 RVA: 0x001D82F1 File Offset: 0x001D6EF1
		public XmlSerializerNamespaces(XmlSerializerNamespaces namespaces)
		{
			this._namespaces = new Dictionary<string, string>(namespaces.Namespaces);
		}

		// Token: 0x0600438D RID: 17293 RVA: 0x001D830C File Offset: 0x001D6F0C
		public XmlSerializerNamespaces(XmlQualifiedName[] namespaces)
		{
			foreach (XmlQualifiedName xmlQualifiedName in namespaces)
			{
				this.Add(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			}
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x001D8343 File Offset: 0x001D6F43
		public void Add(string prefix, [Nullable(2)] string ns)
		{
			if (prefix != null && prefix.Length > 0)
			{
				XmlConvert.VerifyNCName(prefix);
			}
			if (ns != null && ns.Length > 0)
			{
				ExtensionMethods.ToUri(ns);
			}
			this.AddInternal(prefix, ns);
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x001D8373 File Offset: 0x001D6F73
		internal void AddInternal(string prefix, string ns)
		{
			this.Namespaces[prefix] = ns;
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x001D8382 File Offset: 0x001D6F82
		public XmlQualifiedName[] ToArray()
		{
			if (this.NamespaceList == null)
			{
				return Array.Empty<XmlQualifiedName>();
			}
			return (XmlQualifiedName[])this.NamespaceList.ToArray(typeof(XmlQualifiedName));
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06004391 RID: 17297 RVA: 0x001D83AC File Offset: 0x001D6FAC
		public int Count
		{
			get
			{
				return this.Namespaces.Count;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x001D83BC File Offset: 0x001D6FBC
		[Nullable(2)]
		internal ArrayList NamespaceList
		{
			get
			{
				if (this._namespaces == null || this._namespaces.Count == 0)
				{
					return null;
				}
				ArrayList arrayList = new ArrayList();
				foreach (string text in this.Namespaces.Keys)
				{
					arrayList.Add(new XmlQualifiedName(text, this.Namespaces[text]));
				}
				return arrayList;
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06004393 RID: 17299 RVA: 0x001D8444 File Offset: 0x001D7044
		// (set) Token: 0x06004394 RID: 17300 RVA: 0x001D845F File Offset: 0x001D705F
		[Nullable(new byte[]
		{
			1,
			1,
			2
		})]
		internal Dictionary<string, string> Namespaces
		{
			get
			{
				if (this._namespaces == null)
				{
					this._namespaces = new Dictionary<string, string>();
				}
				return this._namespaces;
			}
			[param: AllowNull]
			set
			{
				this._namespaces = value;
			}
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x001D8468 File Offset: 0x001D7068
		internal string LookupPrefix(string ns)
		{
			if (string.IsNullOrEmpty(ns))
			{
				return null;
			}
			if (this._namespaces == null || this._namespaces.Count == 0)
			{
				return null;
			}
			foreach (string text in this._namespaces.Keys)
			{
				if (!string.IsNullOrEmpty(text) && this._namespaces[text] == ns)
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x0400239A RID: 9114
		private Dictionary<string, string> _namespaces;
	}
}
