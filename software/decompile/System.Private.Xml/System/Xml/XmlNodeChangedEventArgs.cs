using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000266 RID: 614
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlNodeChangedEventArgs : EventArgs
	{
		// Token: 0x06001B0A RID: 6922 RVA: 0x000F0296 File Offset: 0x000EEE96
		public XmlNodeChangedEventArgs(XmlNode node, XmlNode oldParent, XmlNode newParent, string oldValue, string newValue, XmlNodeChangedAction action)
		{
			this._node = node;
			this._oldParent = oldParent;
			this._newParent = newParent;
			this._action = action;
			this._oldValue = oldValue;
			this._newValue = newValue;
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x000F02CB File Offset: 0x000EEECB
		public XmlNodeChangedAction Action
		{
			get
			{
				return this._action;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000F02D3 File Offset: 0x000EEED3
		public XmlNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000F02DB File Offset: 0x000EEEDB
		public XmlNode OldParent
		{
			get
			{
				return this._oldParent;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x000F02E3 File Offset: 0x000EEEE3
		public XmlNode NewParent
		{
			get
			{
				return this._newParent;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000F02EB File Offset: 0x000EEEEB
		public string OldValue
		{
			get
			{
				return this._oldValue;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000F02F3 File Offset: 0x000EEEF3
		public string NewValue
		{
			get
			{
				return this._newValue;
			}
		}

		// Token: 0x04000DC5 RID: 3525
		private readonly XmlNodeChangedAction _action;

		// Token: 0x04000DC6 RID: 3526
		private readonly XmlNode _node;

		// Token: 0x04000DC7 RID: 3527
		private readonly XmlNode _oldParent;

		// Token: 0x04000DC8 RID: 3528
		private readonly XmlNode _newParent;

		// Token: 0x04000DC9 RID: 3529
		private readonly string _oldValue;

		// Token: 0x04000DCA RID: 3530
		private readonly string _newValue;
	}
}
