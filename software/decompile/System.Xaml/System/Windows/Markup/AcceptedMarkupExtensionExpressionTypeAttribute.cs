using System;

namespace System.Windows.Markup
{
	// Token: 0x02000084 RID: 132
	[Obsolete("This is not used by the XAML parser. Please look at XamlSetMarkupExtensionAttribute.")]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	public class AcceptedMarkupExtensionExpressionTypeAttribute : Attribute
	{
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x000320F7 File Offset: 0x00030EF7
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x000320FF File Offset: 0x00030EFF
		public Type Type { get; set; }

		// Token: 0x060006BD RID: 1725 RVA: 0x00032108 File Offset: 0x00030F08
		public AcceptedMarkupExtensionExpressionTypeAttribute(Type type)
		{
			this.Type = type;
		}
	}
}
