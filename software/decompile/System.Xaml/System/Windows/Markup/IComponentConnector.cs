using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200008E RID: 142
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface IComponentConnector
	{
		// Token: 0x060006DE RID: 1758
		void Connect(int connectionId, object target);

		// Token: 0x060006DF RID: 1759
		void InitializeComponent();
	}
}
