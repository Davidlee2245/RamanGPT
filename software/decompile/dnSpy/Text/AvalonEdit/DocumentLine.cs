using System;
using System.Diagnostics;
using System.Globalization;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001C9 RID: 457
	internal sealed class DocumentLine
	{
		// Token: 0x06000F02 RID: 3842 RVA: 0x00044617 File Offset: 0x00042817
		internal DocumentLine(TextDocument document)
		{
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0004461F File Offset: 0x0004281F
		[Conditional("DEBUG")]
		private void DebugVerifyAccess()
		{
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x00044621 File Offset: 0x00042821
		public bool IsDeleted
		{
			get
			{
				return this.isDeleted;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00044629 File Offset: 0x00042829
		public int LineNumber
		{
			get
			{
				if (this.IsDeleted)
				{
					throw new InvalidOperationException();
				}
				return DocumentLineTree.GetIndexFromNode(this) + 1;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00044641 File Offset: 0x00042841
		public int Offset
		{
			get
			{
				if (this.IsDeleted)
				{
					throw new InvalidOperationException();
				}
				return DocumentLineTree.GetOffsetFromNode(this);
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00044657 File Offset: 0x00042857
		public int Length
		{
			get
			{
				return this.totalLength - (int)this.delimiterLength;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x00044666 File Offset: 0x00042866
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x0004466E File Offset: 0x0004286E
		public int TotalLength
		{
			get
			{
				return this.totalLength;
			}
			internal set
			{
				this.totalLength = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00044677 File Offset: 0x00042877
		// (set) Token: 0x06000F0B RID: 3851 RVA: 0x0004467F File Offset: 0x0004287F
		public int DelimiterLength
		{
			get
			{
				return (int)this.delimiterLength;
			}
			internal set
			{
				this.delimiterLength = (byte)value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0004468C File Offset: 0x0004288C
		public DocumentLine NextLine
		{
			get
			{
				if (this.right != null)
				{
					return this.right.LeftMost;
				}
				DocumentLine node = this;
				DocumentLine oldNode;
				do
				{
					oldNode = node;
					node = node.parent;
				}
				while (node != null && node.right == oldNode);
				return node;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x000446C8 File Offset: 0x000428C8
		public DocumentLine PreviousLine
		{
			get
			{
				if (this.left != null)
				{
					return this.left.RightMost;
				}
				DocumentLine node = this;
				DocumentLine oldNode;
				do
				{
					oldNode = node;
					node = node.parent;
				}
				while (node != null && node.left == oldNode);
				return node;
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00044701 File Offset: 0x00042901
		public override string ToString()
		{
			if (this.IsDeleted)
			{
				return "[DocumentLine deleted]";
			}
			return string.Format(CultureInfo.InvariantCulture, "[DocumentLine Number={0} Offset={1} Length={2}]", this.LineNumber, this.Offset, this.Length);
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00044744 File Offset: 0x00042944
		internal void ResetLine()
		{
			this.totalLength = (int)(this.delimiterLength = 0);
			this.isDeleted = (this.color = false);
			this.left = (this.right = (this.parent = null));
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0004478A File Offset: 0x0004298A
		internal DocumentLine InitLineNode()
		{
			this.nodeTotalCount = 1;
			this.nodeTotalLength = this.TotalLength;
			return this;
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x000447A0 File Offset: 0x000429A0
		internal DocumentLine LeftMost
		{
			get
			{
				DocumentLine node = this;
				while (node.left != null)
				{
					node = node.left;
				}
				return node;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x000447C4 File Offset: 0x000429C4
		internal DocumentLine RightMost
		{
			get
			{
				DocumentLine node = this;
				while (node.right != null)
				{
					node = node.right;
				}
				return node;
			}
		}

		// Token: 0x04000690 RID: 1680
		internal bool isDeleted;

		// Token: 0x04000691 RID: 1681
		private int totalLength;

		// Token: 0x04000692 RID: 1682
		private byte delimiterLength;

		// Token: 0x04000693 RID: 1683
		internal DocumentLine left;

		// Token: 0x04000694 RID: 1684
		internal DocumentLine right;

		// Token: 0x04000695 RID: 1685
		internal DocumentLine parent;

		// Token: 0x04000696 RID: 1686
		internal bool color;

		// Token: 0x04000697 RID: 1687
		internal int nodeTotalCount;

		// Token: 0x04000698 RID: 1688
		internal int nodeTotalLength;
	}
}
