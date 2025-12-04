using System;

namespace System.Windows.Markup
{
	// Token: 0x02000087 RID: 135
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class UsableDuringInitializationAttribute : Attribute
	{
		// Token: 0x060006C8 RID: 1736 RVA: 0x00032244 File Offset: 0x00031044
		public UsableDuringInitializationAttribute(bool usable)
		{
			this._usable = usable;
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00032253 File Offset: 0x00031053
		public bool Usable
		{
			get
			{
				return this._usable;
			}
		}

		// Token: 0x04000394 RID: 916
		private bool _usable;
	}
}
