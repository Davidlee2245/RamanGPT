using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000A3 RID: 163
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class UidPropertyAttribute : Attribute
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x00032A7A File Offset: 0x0003187A
		public UidPropertyAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00032A89 File Offset: 0x00031889
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x040003A9 RID: 937
		private string _name;
	}
}
