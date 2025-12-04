using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200060C RID: 1548
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlAnyElementAttribute : Attribute
	{
		// Token: 0x06003EB3 RID: 16051 RVA: 0x001A5E76 File Offset: 0x001A4A76
		public XmlAnyElementAttribute()
		{
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x001A5E85 File Offset: 0x001A4A85
		public XmlAnyElementAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x001A5E9B File Offset: 0x001A4A9B
		public XmlAnyElementAttribute(string name, string ns)
		{
			this._name = name;
			this._ns = ns;
			this._nsSpecified = true;
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x001A5EBF File Offset: 0x001A4ABF
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x001A5ED5 File Offset: 0x001A4AD5
		[Nullable(1)]
		public string Name
		{
			[NullableContext(1)]
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x001A5EDE File Offset: 0x001A4ADE
		// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x001A5EE6 File Offset: 0x001A4AE6
		public string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
				this._nsSpecified = true;
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x001A5EF6 File Offset: 0x001A4AF6
		// (set) Token: 0x06003EBB RID: 16059 RVA: 0x001A5EFE File Offset: 0x001A4AFE
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SR.XmlDisallowNegativeValues, "Order");
				}
				this._order = value;
			}
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x001A5F1B File Offset: 0x001A4B1B
		internal bool NamespaceSpecified
		{
			get
			{
				return this._nsSpecified;
			}
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x001A5F23 File Offset: 0x001A4B23
		internal bool GetNamespaceSpecified()
		{
			return this.NamespaceSpecified;
		}

		// Token: 0x04002238 RID: 8760
		private string _name;

		// Token: 0x04002239 RID: 8761
		private string _ns;

		// Token: 0x0400223A RID: 8762
		private int _order = -1;

		// Token: 0x0400223B RID: 8763
		private bool _nsSpecified;
	}
}
