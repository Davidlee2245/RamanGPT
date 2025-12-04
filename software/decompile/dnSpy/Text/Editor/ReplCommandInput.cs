using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000142 RID: 322
	internal sealed class ReplCommandInput : IReplCommandInput
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00031A2D File Offset: 0x0002FC2D
		public string Input { get; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00031A35 File Offset: 0x0002FC35
		public List<SpanAndClassificationType> ColorInfos { get; } = new List<SpanAndClassificationType>();

		// Token: 0x06000A9C RID: 2716 RVA: 0x00031A3D File Offset: 0x0002FC3D
		public ReplCommandInput(string input)
		{
			this.Input = input;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00031A57 File Offset: 0x0002FC57
		public void AddClassification(int offset, int length, IClassificationType classificationType)
		{
			this.ColorInfos.Add(new SpanAndClassificationType(offset, length, classificationType));
		}
	}
}
