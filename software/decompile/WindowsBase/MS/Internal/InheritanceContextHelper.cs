using System;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200004C RID: 76
	internal static class InheritanceContextHelper
	{
		// Token: 0x060003CE RID: 974 RVA: 0x00031417 File Offset: 0x0002FA17
		[FriendAccessAllowed]
		internal static void ProvideContextForObject(DependencyObject context, DependencyObject newValue)
		{
			if (context != null)
			{
				context.ProvideSelfAsInheritanceContext(newValue, null);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00031425 File Offset: 0x0002FA25
		[FriendAccessAllowed]
		internal static void RemoveContextFromObject(DependencyObject context, DependencyObject oldValue)
		{
			if (context != null && oldValue.InheritanceContext == context)
			{
				context.RemoveSelfAsInheritanceContext(oldValue, null);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0003143C File Offset: 0x0002FA3C
		[FriendAccessAllowed]
		internal static void AddInheritanceContext(DependencyObject newInheritanceContext, DependencyObject value, ref bool hasMultipleInheritanceContexts, ref DependencyObject inheritanceContext)
		{
			if (newInheritanceContext != inheritanceContext && !hasMultipleInheritanceContexts)
			{
				if (inheritanceContext == null || newInheritanceContext == null)
				{
					inheritanceContext = newInheritanceContext;
				}
				else
				{
					hasMultipleInheritanceContexts = true;
					inheritanceContext = null;
				}
				value.OnInheritanceContextChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00031464 File Offset: 0x0002FA64
		[FriendAccessAllowed]
		internal static void RemoveInheritanceContext(DependencyObject oldInheritanceContext, DependencyObject value, ref bool hasMultipleInheritanceContexts, ref DependencyObject inheritanceContext)
		{
			if (oldInheritanceContext == inheritanceContext && !hasMultipleInheritanceContexts)
			{
				inheritanceContext = null;
				value.OnInheritanceContextChanged(EventArgs.Empty);
			}
		}
	}
}
