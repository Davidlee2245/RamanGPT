using System;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000426 RID: 1062
	public sealed class DataFormat
	{
		// Token: 0x06002DC9 RID: 11721 RVA: 0x001258E0 File Offset: 0x00123EE0
		public DataFormat(string name, int id)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name == string.Empty)
			{
				throw new ArgumentException(SR.Get("DataObject_EmptyFormatNotAllowed"));
			}
			this._name = name;
			this._id = id;
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x0012592C File Offset: 0x00123F2C
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x00125934 File Offset: 0x00123F34
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x04001E85 RID: 7813
		private readonly string _name;

		// Token: 0x04001E86 RID: 7814
		private readonly int _id;
	}
}
