using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200008D RID: 141
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class DictionaryKeyPropertyAttribute : Attribute
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x0003243D File Offset: 0x0003123D
		public DictionaryKeyPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0003244C File Offset: 0x0003124C
		public string Name { get; }
	}
}
