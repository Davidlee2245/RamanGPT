using System;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.XPath
{
	// Token: 0x0200057B RID: 1403
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class XPathItem
	{
		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060039B6 RID: 14774
		public abstract bool IsNode { get; }

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x060039B7 RID: 14775
		[Nullable(2)]
		public abstract XmlSchemaType XmlType { [NullableContext(2)] get; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x060039B8 RID: 14776
		public abstract string Value { get; }

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x060039B9 RID: 14777
		public abstract object TypedValue { get; }

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x060039BA RID: 14778
		public abstract Type ValueType { get; }

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x060039BB RID: 14779
		public abstract bool ValueAsBoolean { get; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060039BC RID: 14780
		public abstract DateTime ValueAsDateTime { get; }

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060039BD RID: 14781
		public abstract double ValueAsDouble { get; }

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060039BE RID: 14782
		public abstract int ValueAsInt { get; }

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060039BF RID: 14783
		public abstract long ValueAsLong { get; }

		// Token: 0x060039C0 RID: 14784 RVA: 0x0018F457 File Offset: 0x0018E057
		public virtual object ValueAs(Type returnType)
		{
			return this.ValueAs(returnType, null);
		}

		// Token: 0x060039C1 RID: 14785
		public abstract object ValueAs(Type returnType, [Nullable(2)] IXmlNamespaceResolver nsResolver);
	}
}
