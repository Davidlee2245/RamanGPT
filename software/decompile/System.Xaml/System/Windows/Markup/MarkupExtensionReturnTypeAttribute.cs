using System;

namespace System.Windows.Markup
{
	// Token: 0x02000098 RID: 152
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class MarkupExtensionReturnTypeAttribute : Attribute
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x0003247A File Offset: 0x0003127A
		public MarkupExtensionReturnTypeAttribute(Type returnType)
		{
			this.ReturnType = returnType;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00032489 File Offset: 0x00031289
		[Obsolete("The expressionType argument is not used by the XAML parser. To specify the expected return type, use MarkupExtensionReturnTypeAttribute(Type). To specify custom handling for expression types, use XamlSetMarkupExtensionAttribute.")]
		public MarkupExtensionReturnTypeAttribute(Type returnType, Type expressionType)
		{
			this.ReturnType = returnType;
			this.ExpressionType = expressionType;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00032117 File Offset: 0x00030F17
		public MarkupExtensionReturnTypeAttribute()
		{
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0003249F File Offset: 0x0003129F
		public Type ReturnType { get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x000324A7 File Offset: 0x000312A7
		[Obsolete("This is not used by the XAML parser. Please look at XamlSetMarkupExtensionAttribute.")]
		public Type ExpressionType { get; }
	}
}
