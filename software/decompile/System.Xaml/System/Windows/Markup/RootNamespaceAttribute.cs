using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200009D RID: 157
	[AttributeUsage(AttributeTargets.Assembly)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class RootNamespaceAttribute : Attribute
	{
		// Token: 0x06000706 RID: 1798 RVA: 0x00032542 File Offset: 0x00031342
		public RootNamespaceAttribute(string nameSpace)
		{
			this.Namespace = nameSpace;
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00032551 File Offset: 0x00031351
		public string Namespace { get; }
	}
}
