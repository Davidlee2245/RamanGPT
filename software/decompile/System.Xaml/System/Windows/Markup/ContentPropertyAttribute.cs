using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000089 RID: 137
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class ContentPropertyAttribute : Attribute
	{
		// Token: 0x060006CC RID: 1740 RVA: 0x00032117 File Offset: 0x00030F17
		public ContentPropertyAttribute()
		{
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00032272 File Offset: 0x00031072
		public ContentPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00032281 File Offset: 0x00031081
		public string Name { get; }
	}
}
