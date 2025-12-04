using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035E RID: 862
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaAny : XmlSchemaParticle
	{
		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x0012483C File Offset: 0x0012343C
		// (set) Token: 0x060022F2 RID: 8946 RVA: 0x00124844 File Offset: 0x00123444
		[XmlAttribute("namespace")]
		public string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x0012484D File Offset: 0x0012344D
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x00124855 File Offset: 0x00123455
		[DefaultValue(XmlSchemaContentProcessing.None)]
		[XmlAttribute("processContents")]
		public XmlSchemaContentProcessing ProcessContents
		{
			get
			{
				return this._processContents;
			}
			set
			{
				this._processContents = value;
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x0012485E File Offset: 0x0012345E
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this._namespaceList;
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x060022F6 RID: 8950 RVA: 0x00124866 File Offset: 0x00123466
		[Nullable(1)]
		[XmlIgnore]
		internal string ResolvedNamespace
		{
			get
			{
				if (this._ns == null || this._ns.Length == 0)
				{
					return "##any";
				}
				return this._ns;
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x00124889 File Offset: 0x00123489
		[XmlIgnore]
		internal XmlSchemaContentProcessing ProcessContentsCorrect
		{
			get
			{
				if (this._processContents != XmlSchemaContentProcessing.None)
				{
					return this._processContents;
				}
				return XmlSchemaContentProcessing.Strict;
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x0012489C File Offset: 0x0012349C
		[Nullable(1)]
		internal override string NameString
		{
			get
			{
				switch (this._namespaceList.Type)
				{
				case NamespaceList.ListType.Any:
					return "##any:*";
				case NamespaceList.ListType.Other:
					return "##other:*";
				case NamespaceList.ListType.Set:
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 1;
					foreach (object obj in this._namespaceList.Enumerate)
					{
						string str = (string)obj;
						stringBuilder.Append(str + ":*");
						if (num < this._namespaceList.Enumerate.Count)
						{
							stringBuilder.Append(' ');
						}
						num++;
					}
					return stringBuilder.ToString();
				}
				default:
					return string.Empty;
				}
			}
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00124970 File Offset: 0x00123570
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this._ns != null)
			{
				this._namespaceList = new NamespaceList(this._ns, targetNamespace);
				return;
			}
			this._namespaceList = new NamespaceList();
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x00124998 File Offset: 0x00123598
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this._ns != null)
			{
				this._namespaceList = new NamespaceListV1Compat(this._ns, targetNamespace);
				return;
			}
			this._namespaceList = new NamespaceList();
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x001249C0 File Offset: 0x001235C0
		internal bool Allows(XmlQualifiedName qname)
		{
			return this._namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x04001367 RID: 4967
		private string _ns;

		// Token: 0x04001368 RID: 4968
		private XmlSchemaContentProcessing _processContents;

		// Token: 0x04001369 RID: 4969
		private NamespaceList _namespaceList;
	}
}
