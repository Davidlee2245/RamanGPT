using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Threading;
using dnSpy.Contracts.Scripting;
using Microsoft.VisualStudio.Composition;

namespace dnSpy.Scripting
{
	// Token: 0x02000236 RID: 566
	[Export]
	[Export(typeof(IServiceLocator))]
	internal sealed class ServiceLocator : IServiceLocator
	{
		// Token: 0x060012D1 RID: 4817 RVA: 0x00053D17 File Offset: 0x00051F17
		public T Resolve<T>() where T : class
		{
			if (this.exportProvider == null)
			{
				throw new InvalidOperationException();
			}
			return this.dispatcher.UI(() => this.exportProvider.GetExportedValue<T>());
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00053D3E File Offset: 0x00051F3E
		public T TryResolve<T>() where T : class
		{
			if (this.exportProvider == null)
			{
				throw new InvalidOperationException();
			}
			return this.dispatcher.UI(delegate()
			{
				Lazy<T, IDictionary<string, object>> res = this.exportProvider.GetExports<T, IDictionary<string, object>>(null).SingleOrDefault<Lazy<T, IDictionary<string, object>>>();
				if (res == null)
				{
					return default(T);
				}
				return res.Value;
			});
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00053D65 File Offset: 0x00051F65
		public void SetExportProvider(Dispatcher dispatcher, ExportProvider exportProvider)
		{
			this.dispatcher = dispatcher;
			if (this.exportProvider != null)
			{
				throw new InvalidOperationException();
			}
			if (exportProvider == null)
			{
				throw new ArgumentNullException("exportProvider");
			}
			this.exportProvider = exportProvider;
		}

		// Token: 0x040007FD RID: 2045
		private Dispatcher dispatcher;

		// Token: 0x040007FE RID: 2046
		private ExportProvider exportProvider;
	}
}
