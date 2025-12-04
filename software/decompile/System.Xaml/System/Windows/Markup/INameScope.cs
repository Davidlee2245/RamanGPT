using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200008F RID: 143
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface INameScope
	{
		// Token: 0x060006E0 RID: 1760
		void RegisterName(string name, object scopedElement);

		// Token: 0x060006E1 RID: 1761
		void UnregisterName(string name);

		// Token: 0x060006E2 RID: 1762
		object FindName(string name);
	}
}
