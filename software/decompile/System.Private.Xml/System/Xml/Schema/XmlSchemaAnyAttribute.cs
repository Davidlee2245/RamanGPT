using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035F RID: 863
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaAnyAttribute : XmlSchemaAnnotated
	{
		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x001249DB File Offset: 0x001235DB
		// (set) Token: 0x060022FE RID: 8958 RVA: 0x001249F8 File Offset: 0x001235F8
		[XmlAttribute("namespace")]
		public string Namespace
		{
			get
			{
				string result;
				if ((result = this._ns) == null)
				{
					NamespaceList namespaceList = this.NamespaceList;
					if (namespaceList == null)
					{
						return null;
					}
					result = namespaceList.ToString();
				}
				return result;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x060022FF RID: 8959 RVA: 0x00124A01 File Offset: 0x00123601
		// (set) Token: 0x06002300 RID: 8960 RVA: 0x00124A09 File Offset: 0x00123609
		[XmlAttribute("processContents")]
		[DefaultValue(XmlSchemaContentProcessing.None)]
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

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x00124A12 File Offset: 0x00123612
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this._namespaceList;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x00124A1A File Offset: 0x0012361A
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

		// Token: 0x06002303 RID: 8963 RVA: 0x00124A2C File Offset: 0x0012362C
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this._ns != null)
			{
				this._namespaceList = new NamespaceList(this._ns, targetNamespace);
				return;
			}
			this._namespaceList = new NamespaceList();
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x00124A54 File Offset: 0x00123654
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this._ns != null)
			{
				this._namespaceList = new NamespaceListV1Compat(this._ns, targetNamespace);
				return;
			}
			this._namespaceList = new NamespaceList();
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x00124A7C File Offset: 0x0012367C
		internal bool Allows(XmlQualifiedName qname)
		{
			return this._namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x00124A8F File Offset: 0x0012368F
		internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super)
		{
			return NamespaceList.IsSubset(sub.NamespaceList, super.NamespaceList);
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x00124AA4 File Offset: 0x001236A4
		internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Intersection(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					_namespaceList = namespaceList,
					ProcessContents = o1.ProcessContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x00124AF0 File Offset: 0x001236F0
		internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Union(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					_namespaceList = namespaceList,
					_processContents = o1._processContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x0400136A RID: 4970
		private string _ns;

		// Token: 0x0400136B RID: 4971
		private XmlSchemaContentProcessing _processContents;

		// Token: 0x0400136C RID: 4972
		private NamespaceList _namespaceList;
	}
}
