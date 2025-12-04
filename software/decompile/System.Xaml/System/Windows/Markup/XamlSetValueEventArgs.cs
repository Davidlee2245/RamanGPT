using System;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x020000AA RID: 170
	public class XamlSetValueEventArgs : EventArgs
	{
		// Token: 0x0600074D RID: 1869 RVA: 0x00032F91 File Offset: 0x00031D91
		public XamlSetValueEventArgs(XamlMember member, object value)
		{
			this.Value = value;
			this.Member = member;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00032FA7 File Offset: 0x00031DA7
		public XamlMember Member { get; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00032FAF File Offset: 0x00031DAF
		public object Value { get; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00032FB7 File Offset: 0x00031DB7
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00032FBF File Offset: 0x00031DBF
		public bool Handled { get; set; }

		// Token: 0x06000752 RID: 1874 RVA: 0x0002A836 File Offset: 0x00029636
		public virtual void CallBase()
		{
		}
	}
}
