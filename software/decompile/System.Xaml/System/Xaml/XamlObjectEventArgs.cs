using System;

namespace System.Xaml
{
	// Token: 0x0200000C RID: 12
	public class XamlObjectEventArgs : EventArgs
	{
		// Token: 0x0600003F RID: 63 RVA: 0x0001A463 File Offset: 0x00019263
		public XamlObjectEventArgs(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.Instance = instance;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0001A481 File Offset: 0x00019281
		internal XamlObjectEventArgs(object instance, Uri sourceBamlUri, int elementLineNumber, int elementLinePosition) : this(instance)
		{
			this.SourceBamlUri = sourceBamlUri;
			this.ElementLineNumber = elementLineNumber;
			this.ElementLinePosition = elementLinePosition;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0001A4A0 File Offset: 0x000192A0
		// (set) Token: 0x06000042 RID: 66 RVA: 0x0001A4A8 File Offset: 0x000192A8
		public object Instance { get; private set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0001A4B1 File Offset: 0x000192B1
		// (set) Token: 0x06000044 RID: 68 RVA: 0x0001A4B9 File Offset: 0x000192B9
		public Uri SourceBamlUri { get; private set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0001A4C2 File Offset: 0x000192C2
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0001A4CA File Offset: 0x000192CA
		public int ElementLineNumber { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0001A4D3 File Offset: 0x000192D3
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0001A4DB File Offset: 0x000192DB
		public int ElementLinePosition { get; private set; }
	}
}
