using System;
using System.Windows.Markup;
using System.Xaml;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000D8 RID: 216
	internal static class ContextServices
	{
		// Token: 0x060009A4 RID: 2468 RVA: 0x0003AA2C File Offset: 0x0003982C
		public static object GetTargetProperty(ObjectWriterContext xamlContext)
		{
			IProvideValueTarget provideValueTarget = xamlContext.ParentProperty as IProvideValueTarget;
			if (provideValueTarget != null)
			{
				return provideValueTarget.TargetProperty;
			}
			XamlMember parentProperty = xamlContext.ParentProperty;
			if (parentProperty == null)
			{
				return null;
			}
			if (parentProperty.IsAttachable)
			{
				return parentProperty.Setter;
			}
			return parentProperty.UnderlyingMember;
		}
	}
}
