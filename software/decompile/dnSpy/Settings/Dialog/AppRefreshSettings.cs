using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001F4 RID: 500
	internal sealed class AppRefreshSettings : IAppRefreshSettings
	{
		// Token: 0x060010FB RID: 4347 RVA: 0x0004B246 File Offset: 0x00049446
		public void Add(Guid guid, object value = null)
		{
			this.dict[guid] = value;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0004B255 File Offset: 0x00049455
		public bool Has(Guid guid)
		{
			return this.dict.ContainsKey(guid);
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0004B264 File Offset: 0x00049464
		public object GetValue(Guid guid)
		{
			object value;
			this.dict.TryGetValue(guid, out value);
			return value;
		}

		// Token: 0x04000726 RID: 1830
		private readonly Dictionary<Guid, object> dict = new Dictionary<Guid, object>();
	}
}
