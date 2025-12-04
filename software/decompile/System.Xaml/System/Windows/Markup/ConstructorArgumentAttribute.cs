using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000088 RID: 136
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
	public sealed class ConstructorArgumentAttribute : Attribute
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x0003225B File Offset: 0x0003105B
		public ConstructorArgumentAttribute(string argumentName)
		{
			this.ArgumentName = argumentName;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0003226A File Offset: 0x0003106A
		public string ArgumentName { get; }
	}
}
