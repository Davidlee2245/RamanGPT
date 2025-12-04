using System;
using System.Collections.Generic;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001AF RID: 431
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Browsable(false)]
	public class ServiceProviders : IServiceProvider
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x0005BFA8 File Offset: 0x0005A5A8
		public object GetService(Type serviceType)
		{
			if (this._objDict.ContainsKey(serviceType))
			{
				return this._objDict[serviceType];
			}
			return null;
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0005BFC8 File Offset: 0x0005A5C8
		public void AddService(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (!this._objDict.ContainsKey(serviceType))
			{
				this._objDict.Add(serviceType, service);
				return;
			}
			if (this._objDict[serviceType] != service)
			{
				throw new ArgumentException(SR.Get("ServiceTypeAlreadyAdded"), "serviceType");
			}
		}

		// Token: 0x040013B4 RID: 5044
		private Dictionary<Type, object> _objDict = new Dictionary<Type, object>();
	}
}
