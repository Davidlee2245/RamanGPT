using System;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000045 RID: 69
	[FriendAccessAllowed]
	internal abstract class DefaultValueFactory
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000388 RID: 904
		internal abstract object DefaultValue { get; }

		// Token: 0x06000389 RID: 905
		internal abstract object CreateDefaultValue(DependencyObject owner, DependencyProperty property);
	}
}
