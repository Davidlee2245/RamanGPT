using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200008C RID: 140
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class DependsOnAttribute : Attribute
	{
		// Token: 0x060006D9 RID: 1753 RVA: 0x00032426 File Offset: 0x00031226
		public DependsOnAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x000322A0 File Offset: 0x000310A0
		public override object TypeId
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00032435 File Offset: 0x00031235
		public string Name { get; }
	}
}
