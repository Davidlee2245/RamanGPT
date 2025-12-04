using System;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200004D RID: 77
	[FriendAccessAllowed]
	internal class NamedObject
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x0003147D File Offset: 0x0002FA7D
		public NamedObject(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException(name);
			}
			this._name = name;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0003149B File Offset: 0x0002FA9B
		public override string ToString()
		{
			if (this._name[0] != '{')
			{
				this._name = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", this._name);
			}
			return this._name;
		}

		// Token: 0x0400089A RID: 2202
		private string _name;
	}
}
