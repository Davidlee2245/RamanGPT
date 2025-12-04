using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Threading;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000664 RID: 1636
	internal sealed class GACFileFinder
	{
		// Token: 0x06003182 RID: 12674 RVA: 0x000C79F3 File Offset: 0x000C5BF3
		public GACFileFinder(IGACFileReceiver target, Dispatcher dispatcher, CancellationToken cancellationToken)
		{
			this.target = target;
			this.dispatcher = dispatcher;
			this.cancellationToken = cancellationToken;
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x000C7A26 File Offset: 0x000C5C26
		private void ExecuteInThread(Action callback)
		{
			this.dispatcher.BeginInvoke(DispatcherPriority.Background, callback);
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x000C7A38 File Offset: 0x000C5C38
		public void Find()
		{
			foreach (GacFileInfo info in GacInfo.GetAssemblies(4))
			{
				this.cancellationToken.ThrowIfCancellationRequested();
				this.Add(info);
			}
			foreach (GacFileInfo info2 in GacInfo.GetAssemblies(2))
			{
				this.cancellationToken.ThrowIfCancellationRequested();
				this.Add(info2);
			}
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x000C7AD8 File Offset: 0x000C5CD8
		private void Add(GacFileInfo info)
		{
			object obj = this.lockObj;
			bool start;
			lock (obj)
			{
				this.infos.Add(info);
				start = (this.infos.Count == 1);
			}
			if (start)
			{
				this.ExecuteInThread(new Action(this.Dequeue));
			}
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x000C7B44 File Offset: 0x000C5D44
		private void Dequeue()
		{
			object obj = this.lockObj;
			List<GacFileInfo> tmp;
			lock (obj)
			{
				tmp = new List<GacFileInfo>(this.infos);
				this.infos.Clear();
			}
			this.target.AddFiles(tmp);
		}

		// Token: 0x040012FC RID: 4860
		private readonly IGACFileReceiver target;

		// Token: 0x040012FD RID: 4861
		private readonly Dispatcher dispatcher;

		// Token: 0x040012FE RID: 4862
		private readonly CancellationToken cancellationToken;

		// Token: 0x040012FF RID: 4863
		private readonly List<GacFileInfo> infos = new List<GacFileInfo>();

		// Token: 0x04001300 RID: 4864
		private readonly object lockObj = new object();
	}
}
