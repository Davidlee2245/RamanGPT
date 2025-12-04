using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000095 RID: 149
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface IXamlTypeResolver
	{
		// Token: 0x060006EA RID: 1770
		Type Resolve(string qualifiedTypeName);
	}
}
