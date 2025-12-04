using System;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x02000404 RID: 1028
	public class AccessKeyEventArgs : EventArgs
	{
		// Token: 0x06002B86 RID: 11142 RVA: 0x0011BAEC File Offset: 0x0011A0EC
		internal AccessKeyEventArgs(string key, bool isMultiple, bool userInitiated)
		{
			this._key = key;
			this._isMultiple = isMultiple;
			this._userInitiated = new SecurityCriticalDataForSet<bool>(userInitiated);
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x0011BB0E File Offset: 0x0011A10E
		internal void ClearUserInitiated()
		{
			this._userInitiated.Value = false;
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x0011BB1C File Offset: 0x0011A11C
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x0011BB24 File Offset: 0x0011A124
		public bool IsMultiple
		{
			get
			{
				return this._isMultiple;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x0011BB2C File Offset: 0x0011A12C
		internal bool UserInitiated
		{
			get
			{
				return this._userInitiated.Value;
			}
		}

		// Token: 0x04001DD5 RID: 7637
		private string _key;

		// Token: 0x04001DD6 RID: 7638
		private bool _isMultiple;

		// Token: 0x04001DD7 RID: 7639
		private SecurityCriticalDataForSet<bool> _userInitiated;
	}
}
