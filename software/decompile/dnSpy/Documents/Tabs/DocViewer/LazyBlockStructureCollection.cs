using System;
using dnSpy.Contracts.Decompiler;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062E RID: 1582
	internal sealed class LazyBlockStructureCollection
	{
		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x000C35B7 File Offset: 0x000C17B7
		public BlockStructureCollection Collection
		{
			get
			{
				if (this.coll == null)
				{
					this.coll = new BlockStructureCollection(this.ranges);
					this.ranges = null;
				}
				return this.coll;
			}
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000C35DF File Offset: 0x000C17DF
		private LazyBlockStructureCollection()
		{
			this.coll = BlockStructureCollection.Empty;
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x000C35F2 File Offset: 0x000C17F2
		public LazyBlockStructureCollection(CodeBracesRange[] ranges)
		{
			if (ranges == null)
			{
				throw new ArgumentNullException("ranges");
			}
			this.ranges = ranges;
		}

		// Token: 0x04001280 RID: 4736
		public static readonly LazyBlockStructureCollection Empty = new LazyBlockStructureCollection();

		// Token: 0x04001281 RID: 4737
		private BlockStructureCollection coll;

		// Token: 0x04001282 RID: 4738
		private CodeBracesRange[] ranges;
	}
}
