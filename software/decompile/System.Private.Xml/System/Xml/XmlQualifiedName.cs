using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000108 RID: 264
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlQualifiedName
	{
		// Token: 0x06000C74 RID: 3188 RVA: 0x0009F0E8 File Offset: 0x0009DCE8
		public XmlQualifiedName() : this(string.Empty, string.Empty)
		{
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0009F0FA File Offset: 0x0009DCFA
		[NullableContext(2)]
		public XmlQualifiedName(string name) : this(name, string.Empty)
		{
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0009F108 File Offset: 0x0009DD08
		[NullableContext(2)]
		public XmlQualifiedName(string name, string ns)
		{
			this._ns = (ns ?? string.Empty);
			this._name = (name ?? string.Empty);
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0009F130 File Offset: 0x0009DD30
		public string Namespace
		{
			get
			{
				return this._ns;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x0009F138 File Offset: 0x0009DD38
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0009F140 File Offset: 0x0009DD40
		public override int GetHashCode()
		{
			if (this._hash == 0)
			{
				this._hash = this.Name.GetHashCode();
			}
			return this._hash;
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0009F161 File Offset: 0x0009DD61
		public bool IsEmpty
		{
			get
			{
				return this.Name.Length == 0 && this.Namespace.Length == 0;
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0009F180 File Offset: 0x0009DD80
		public override string ToString()
		{
			if (this.Namespace.Length != 0)
			{
				return this.Namespace + ":" + this.Name;
			}
			return this.Name;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0009F1AC File Offset: 0x0009DDAC
		[NullableContext(2)]
		public override bool Equals(object other)
		{
			if (this == other)
			{
				return true;
			}
			XmlQualifiedName xmlQualifiedName = other as XmlQualifiedName;
			return xmlQualifiedName != null && this.Name == xmlQualifiedName.Name && this.Namespace == xmlQualifiedName.Namespace;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0009F1F7 File Offset: 0x0009DDF7
		[NullableContext(2)]
		public static bool operator ==(XmlQualifiedName a, XmlQualifiedName b)
		{
			return a == b || (a != null && b != null && a.Name == b.Name && a.Namespace == b.Namespace);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0009F22D File Offset: 0x0009DE2D
		[NullableContext(2)]
		public static bool operator !=(XmlQualifiedName a, XmlQualifiedName b)
		{
			return !(a == b);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0009F239 File Offset: 0x0009DE39
		public static string ToString(string name, string ns)
		{
			if (ns != null && ns.Length != 0)
			{
				return ns + ":" + name;
			}
			return name;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0009F254 File Offset: 0x0009DE54
		internal void Init(string name, string ns)
		{
			this._name = (name ?? string.Empty);
			this._ns = (ns ?? string.Empty);
			this._hash = 0;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0009F27D File Offset: 0x0009DE7D
		internal void SetNamespace(string ns)
		{
			this._ns = (ns ?? string.Empty);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0009F28F File Offset: 0x0009DE8F
		internal void Verify()
		{
			XmlConvert.VerifyNCName(this._name);
			if (this._ns.Length != 0)
			{
				XmlConvert.ToUri(this._ns);
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0009F2B6 File Offset: 0x0009DEB6
		internal void Atomize(XmlNameTable nameTable)
		{
			this._name = nameTable.Add(this._name);
			this._ns = nameTable.Add(this._ns);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0009F2DC File Offset: 0x0009DEDC
		internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix)
		{
			string name;
			ValidateNames.ParseQNameThrow(s, out prefix, out name);
			string text = nsmgr.LookupNamespace(prefix);
			if (text == null)
			{
				if (prefix.Length != 0)
				{
					throw new XmlException(SR.Xml_UnknownNs, prefix);
				}
				text = string.Empty;
			}
			return new XmlQualifiedName(name, text);
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0009F321 File Offset: 0x0009DF21
		internal XmlQualifiedName Clone()
		{
			return (XmlQualifiedName)base.MemberwiseClone();
		}

		// Token: 0x0400050C RID: 1292
		private string _name;

		// Token: 0x0400050D RID: 1293
		private string _ns;

		// Token: 0x0400050E RID: 1294
		private int _hash;

		// Token: 0x0400050F RID: 1295
		public static readonly XmlQualifiedName Empty = new XmlQualifiedName(string.Empty);
	}
}
