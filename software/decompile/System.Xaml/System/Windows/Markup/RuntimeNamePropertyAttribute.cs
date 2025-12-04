using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000B4 RID: 180
	[AttributeUsage(AttributeTargets.Class)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class RuntimeNamePropertyAttribute : Attribute
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x0003354C File Offset: 0x0003234C
		public RuntimeNamePropertyAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0003355B File Offset: 0x0003235B
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x040003C9 RID: 969
		private string _name;
	}
}
