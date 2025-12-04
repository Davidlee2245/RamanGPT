using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200009A RID: 154
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class NameScopePropertyAttribute : Attribute
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x000324AF File Offset: 0x000312AF
		public NameScopePropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000324BE File Offset: 0x000312BE
		public NameScopePropertyAttribute(string name, Type type)
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x000324D4 File Offset: 0x000312D4
		public string Name { get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x000324DC File Offset: 0x000312DC
		public Type Type { get; }
	}
}
