using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000AB RID: 171
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class XmlLangPropertyAttribute : Attribute
	{
		// Token: 0x06000753 RID: 1875 RVA: 0x00032FC8 File Offset: 0x00031DC8
		public XmlLangPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00032FD7 File Offset: 0x00031DD7
		public string Name { get; }
	}
}
