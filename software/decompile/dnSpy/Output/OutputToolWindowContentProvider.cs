using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Output
{
	// Token: 0x0200024F RID: 591
	[Export(typeof(IToolWindowContentProvider))]
	internal sealed class OutputToolWindowContentProvider : IToolWindowContentProvider
	{
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x00058A08 File Offset: 0x00056C08
		public OutputToolWindowContent OutputToolWindowContent
		{
			get
			{
				OutputToolWindowContent result;
				if ((result = this.outputToolWindowContent) == null)
				{
					result = (this.outputToolWindowContent = new OutputToolWindowContent(this.outputContent));
				}
				return result;
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00058A33 File Offset: 0x00056C33
		[ImportingConstructor]
		private OutputToolWindowContentProvider(Lazy<IOutputContent> outputContent)
		{
			this.outputContent = outputContent;
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x00058A42 File Offset: 0x00056C42
		public IEnumerable<ToolWindowContentInfo> ContentInfos
		{
			get
			{
				yield return new ToolWindowContentInfo(OutputToolWindowContent.THE_GUID, AppToolWindowLocation.DefaultHorizontal, AppToolWindowConstants.DEFAULT_CONTENT_ORDER_BOTTOM_OUTPUT, false);
				yield break;
			}
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x00058A4B File Offset: 0x00056C4B
		public ToolWindowContent GetOrCreate(Guid guid)
		{
			if (!(guid == OutputToolWindowContent.THE_GUID))
			{
				return null;
			}
			return this.OutputToolWindowContent;
		}

		// Token: 0x0400082D RID: 2093
		private readonly Lazy<IOutputContent> outputContent;

		// Token: 0x0400082E RID: 2094
		private OutputToolWindowContent outputToolWindowContent;
	}
}
