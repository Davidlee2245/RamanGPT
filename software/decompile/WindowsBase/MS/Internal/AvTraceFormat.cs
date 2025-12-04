using System;
using System.Globalization;

namespace MS.Internal
{
	// Token: 0x0200003F RID: 63
	internal class AvTraceFormat : AvTraceDetails
	{
		// Token: 0x0600035F RID: 863 RVA: 0x0002FEF0 File Offset: 0x0002E4F0
		public AvTraceFormat(AvTraceDetails details, object[] args) : base(details.Id, details.Labels)
		{
			this._message = string.Format(CultureInfo.InvariantCulture, details.Labels[0], args);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0002FF1D File Offset: 0x0002E51D
		public override string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x04000867 RID: 2151
		private string _message;
	}
}
