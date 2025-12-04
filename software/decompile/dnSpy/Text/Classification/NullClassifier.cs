using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BC RID: 444
	internal sealed class NullClassifier : IClassifier
	{
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000EB9 RID: 3769 RVA: 0x000422D7 File Offset: 0x000404D7
		// (remove) Token: 0x06000EBA RID: 3770 RVA: 0x000422D9 File Offset: 0x000404D9
		public event EventHandler<ClassificationChangedEventArgs> ClassificationChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000422DB File Offset: 0x000404DB
		public IList<ClassificationSpan> GetClassificationSpans(SnapshotSpan span)
		{
			return Array.Empty<ClassificationSpan>();
		}

		// Token: 0x04000536 RID: 1334
		public static readonly IClassifier Instance = new NullClassifier();
	}
}
