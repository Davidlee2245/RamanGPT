using System;
using System.Collections;
using System.Collections.Generic;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CA RID: 458
	internal sealed class DocumentLineTree : IList<DocumentLine>, ICollection<DocumentLine>, IEnumerable<DocumentLine>, IEnumerable
	{
		// Token: 0x06000F13 RID: 3859 RVA: 0x000447E8 File Offset: 0x000429E8
		public DocumentLineTree(TextDocument document)
		{
			this.document = document;
			DocumentLine emptyLine = new DocumentLine(document);
			this.root = emptyLine.InitLineNode();
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00044818 File Offset: 0x00042A18
		internal static void UpdateAfterChildrenChange(DocumentLine node)
		{
			int totalCount = 1;
			int totalLength = node.TotalLength;
			if (node.left != null)
			{
				totalCount += node.left.nodeTotalCount;
				totalLength += node.left.nodeTotalLength;
			}
			if (node.right != null)
			{
				totalCount += node.right.nodeTotalCount;
				totalLength += node.right.nodeTotalLength;
			}
			if (totalCount != node.nodeTotalCount || totalLength != node.nodeTotalLength)
			{
				node.nodeTotalCount = totalCount;
				node.nodeTotalLength = totalLength;
				if (node.parent != null)
				{
					DocumentLineTree.UpdateAfterChildrenChange(node.parent);
				}
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000448A9 File Offset: 0x00042AA9
		private static void UpdateAfterRotateLeft(DocumentLine node)
		{
			DocumentLineTree.UpdateAfterChildrenChange(node);
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000448B1 File Offset: 0x00042AB1
		private static void UpdateAfterRotateRight(DocumentLine node)
		{
			DocumentLineTree.UpdateAfterChildrenChange(node);
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000448BC File Offset: 0x00042ABC
		public void RebuildTree(List<DocumentLine> documentLines)
		{
			DocumentLine[] nodes = new DocumentLine[documentLines.Count];
			for (int i = 0; i < documentLines.Count; i++)
			{
				DocumentLine node = documentLines[i].InitLineNode();
				nodes[i] = node;
			}
			int height = DocumentLineTree.GetTreeHeight(nodes.Length);
			this.root = this.BuildTree(nodes, 0, nodes.Length, height);
			this.root.color = false;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0004491E File Offset: 0x00042B1E
		internal static int GetTreeHeight(int size)
		{
			if (size == 0)
			{
				return 0;
			}
			return DocumentLineTree.GetTreeHeight(size / 2) + 1;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x00044930 File Offset: 0x00042B30
		private DocumentLine BuildTree(DocumentLine[] nodes, int start, int end, int subtreeHeight)
		{
			if (start == end)
			{
				return null;
			}
			int middle = (start + end) / 2;
			DocumentLine node = nodes[middle];
			node.left = this.BuildTree(nodes, start, middle, subtreeHeight - 1);
			node.right = this.BuildTree(nodes, middle + 1, end, subtreeHeight - 1);
			if (node.left != null)
			{
				node.left.parent = node;
			}
			if (node.right != null)
			{
				node.right.parent = node;
			}
			if (subtreeHeight == 1)
			{
				node.color = true;
			}
			DocumentLineTree.UpdateAfterChildrenChange(node);
			return node;
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x000449B0 File Offset: 0x00042BB0
		private DocumentLine GetNodeByIndex(int index)
		{
			DocumentLine node = this.root;
			for (;;)
			{
				if (node.left != null && index < node.left.nodeTotalCount)
				{
					node = node.left;
				}
				else
				{
					if (node.left != null)
					{
						index -= node.left.nodeTotalCount;
					}
					if (index == 0)
					{
						break;
					}
					index--;
					node = node.right;
				}
			}
			return node;
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x00044A0C File Offset: 0x00042C0C
		internal static int GetIndexFromNode(DocumentLine node)
		{
			int index = (node.left != null) ? node.left.nodeTotalCount : 0;
			while (node.parent != null)
			{
				if (node == node.parent.right)
				{
					if (node.parent.left != null)
					{
						index += node.parent.left.nodeTotalCount;
					}
					index++;
				}
				node = node.parent;
			}
			return index;
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00044A78 File Offset: 0x00042C78
		private DocumentLine GetNodeByOffset(int offset)
		{
			if (offset == this.root.nodeTotalLength)
			{
				return this.root.RightMost;
			}
			DocumentLine node = this.root;
			for (;;)
			{
				if (node.left != null && offset < node.left.nodeTotalLength)
				{
					node = node.left;
				}
				else
				{
					if (node.left != null)
					{
						offset -= node.left.nodeTotalLength;
					}
					offset -= node.TotalLength;
					if (offset < 0)
					{
						break;
					}
					node = node.right;
				}
			}
			return node;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00044AF4 File Offset: 0x00042CF4
		internal static int GetOffsetFromNode(DocumentLine node)
		{
			int offset = (node.left != null) ? node.left.nodeTotalLength : 0;
			while (node.parent != null)
			{
				if (node == node.parent.right)
				{
					if (node.parent.left != null)
					{
						offset += node.parent.left.nodeTotalLength;
					}
					offset += node.parent.TotalLength;
				}
				node = node.parent;
			}
			return offset;
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00044B67 File Offset: 0x00042D67
		public DocumentLine GetByNumber(int number)
		{
			return this.GetNodeByIndex(number - 1);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00044B72 File Offset: 0x00042D72
		public DocumentLine GetByOffset(int offset)
		{
			return this.GetNodeByOffset(offset);
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x00044B7B File Offset: 0x00042D7B
		public int LineCount
		{
			get
			{
				return this.root.nodeTotalCount;
			}
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x00044B88 File Offset: 0x00042D88
		public void RemoveLine(DocumentLine line)
		{
			this.RemoveNode(line);
			line.isDeleted = true;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00044B98 File Offset: 0x00042D98
		public DocumentLine InsertLineAfter(DocumentLine line, int totalLength)
		{
			DocumentLine newLine = new DocumentLine(this.document);
			newLine.TotalLength = totalLength;
			this.InsertAfter(line, newLine);
			return newLine;
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00044BC4 File Offset: 0x00042DC4
		private void InsertAfter(DocumentLine node, DocumentLine newLine)
		{
			DocumentLine newNode = newLine.InitLineNode();
			if (node.right == null)
			{
				this.InsertAsRight(node, newNode);
				return;
			}
			this.InsertAsLeft(node.right.LeftMost, newNode);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00044BFB File Offset: 0x00042DFB
		private void InsertAsLeft(DocumentLine parentNode, DocumentLine newNode)
		{
			parentNode.left = newNode;
			newNode.parent = parentNode;
			newNode.color = true;
			DocumentLineTree.UpdateAfterChildrenChange(parentNode);
			this.FixTreeOnInsert(newNode);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00044C1F File Offset: 0x00042E1F
		private void InsertAsRight(DocumentLine parentNode, DocumentLine newNode)
		{
			parentNode.right = newNode;
			newNode.parent = parentNode;
			newNode.color = true;
			DocumentLineTree.UpdateAfterChildrenChange(parentNode);
			this.FixTreeOnInsert(newNode);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00044C44 File Offset: 0x00042E44
		private void FixTreeOnInsert(DocumentLine node)
		{
			DocumentLine parentNode = node.parent;
			if (parentNode == null)
			{
				node.color = false;
				return;
			}
			if (!parentNode.color)
			{
				return;
			}
			DocumentLine grandparentNode = parentNode.parent;
			DocumentLine uncleNode = DocumentLineTree.Sibling(parentNode);
			if (uncleNode != null && uncleNode.color)
			{
				parentNode.color = false;
				uncleNode.color = false;
				grandparentNode.color = true;
				this.FixTreeOnInsert(grandparentNode);
				return;
			}
			if (node == parentNode.right && parentNode == grandparentNode.left)
			{
				this.RotateLeft(parentNode);
				node = node.left;
			}
			else if (node == parentNode.left && parentNode == grandparentNode.right)
			{
				this.RotateRight(parentNode);
				node = node.right;
			}
			parentNode = node.parent;
			grandparentNode = parentNode.parent;
			parentNode.color = false;
			grandparentNode.color = true;
			if (node == parentNode.left && parentNode == grandparentNode.left)
			{
				this.RotateRight(grandparentNode);
				return;
			}
			this.RotateLeft(grandparentNode);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00044D24 File Offset: 0x00042F24
		private void RemoveNode(DocumentLine removedNode)
		{
			if (removedNode.left != null && removedNode.right != null)
			{
				DocumentLine leftMost = removedNode.right.LeftMost;
				this.RemoveNode(leftMost);
				this.ReplaceNode(removedNode, leftMost);
				leftMost.left = removedNode.left;
				if (leftMost.left != null)
				{
					leftMost.left.parent = leftMost;
				}
				leftMost.right = removedNode.right;
				if (leftMost.right != null)
				{
					leftMost.right.parent = leftMost;
				}
				leftMost.color = removedNode.color;
				DocumentLineTree.UpdateAfterChildrenChange(leftMost);
				if (leftMost.parent != null)
				{
					DocumentLineTree.UpdateAfterChildrenChange(leftMost.parent);
				}
				return;
			}
			DocumentLine parentNode = removedNode.parent;
			DocumentLine childNode = removedNode.left ?? removedNode.right;
			this.ReplaceNode(removedNode, childNode);
			if (parentNode != null)
			{
				DocumentLineTree.UpdateAfterChildrenChange(parentNode);
			}
			if (!removedNode.color)
			{
				if (childNode != null && childNode.color)
				{
					childNode.color = false;
					return;
				}
				this.FixTreeOnDelete(childNode, parentNode);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00044E14 File Offset: 0x00043014
		private void FixTreeOnDelete(DocumentLine node, DocumentLine parentNode)
		{
			if (parentNode == null)
			{
				return;
			}
			DocumentLine sibling = DocumentLineTree.Sibling(node, parentNode);
			if (sibling.color)
			{
				parentNode.color = true;
				sibling.color = false;
				if (node == parentNode.left)
				{
					this.RotateLeft(parentNode);
				}
				else
				{
					this.RotateRight(parentNode);
				}
				sibling = DocumentLineTree.Sibling(node, parentNode);
			}
			if (!parentNode.color && !sibling.color && !DocumentLineTree.GetColor(sibling.left) && !DocumentLineTree.GetColor(sibling.right))
			{
				sibling.color = true;
				this.FixTreeOnDelete(parentNode, parentNode.parent);
				return;
			}
			if (parentNode.color && !sibling.color && !DocumentLineTree.GetColor(sibling.left) && !DocumentLineTree.GetColor(sibling.right))
			{
				sibling.color = true;
				parentNode.color = false;
				return;
			}
			if (node == parentNode.left && !sibling.color && DocumentLineTree.GetColor(sibling.left) && !DocumentLineTree.GetColor(sibling.right))
			{
				sibling.color = true;
				sibling.left.color = false;
				this.RotateRight(sibling);
			}
			else if (node == parentNode.right && !sibling.color && DocumentLineTree.GetColor(sibling.right) && !DocumentLineTree.GetColor(sibling.left))
			{
				sibling.color = true;
				sibling.right.color = false;
				this.RotateLeft(sibling);
			}
			sibling = DocumentLineTree.Sibling(node, parentNode);
			sibling.color = parentNode.color;
			parentNode.color = false;
			if (node == parentNode.left)
			{
				if (sibling.right != null)
				{
					sibling.right.color = false;
				}
				this.RotateLeft(parentNode);
				return;
			}
			if (sibling.left != null)
			{
				sibling.left.color = false;
			}
			this.RotateRight(parentNode);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00044FC4 File Offset: 0x000431C4
		private void ReplaceNode(DocumentLine replacedNode, DocumentLine newNode)
		{
			if (replacedNode.parent == null)
			{
				this.root = newNode;
			}
			else if (replacedNode.parent.left == replacedNode)
			{
				replacedNode.parent.left = newNode;
			}
			else
			{
				replacedNode.parent.right = newNode;
			}
			if (newNode != null)
			{
				newNode.parent = replacedNode.parent;
			}
			replacedNode.parent = null;
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00045020 File Offset: 0x00043220
		private void RotateLeft(DocumentLine p)
		{
			DocumentLine q = p.right;
			this.ReplaceNode(p, q);
			p.right = q.left;
			if (p.right != null)
			{
				p.right.parent = p;
			}
			q.left = p;
			p.parent = q;
			DocumentLineTree.UpdateAfterRotateLeft(p);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00045070 File Offset: 0x00043270
		private void RotateRight(DocumentLine p)
		{
			DocumentLine q = p.left;
			this.ReplaceNode(p, q);
			p.left = q.right;
			if (p.left != null)
			{
				p.left.parent = p;
			}
			q.right = p;
			p.parent = q;
			DocumentLineTree.UpdateAfterRotateRight(p);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000450C0 File Offset: 0x000432C0
		private static DocumentLine Sibling(DocumentLine node)
		{
			if (node == node.parent.left)
			{
				return node.parent.right;
			}
			return node.parent.left;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000450E7 File Offset: 0x000432E7
		private static DocumentLine Sibling(DocumentLine node, DocumentLine parentNode)
		{
			if (node == parentNode.left)
			{
				return parentNode.right;
			}
			return parentNode.left;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x000450FF File Offset: 0x000432FF
		private static bool GetColor(DocumentLine node)
		{
			return node != null && node.color;
		}

		// Token: 0x170003A8 RID: 936
		DocumentLine IList<DocumentLine>.this[int index]
		{
			get
			{
				this.document.VerifyAccess();
				return this.GetByNumber(1 + index);
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00045129 File Offset: 0x00043329
		int ICollection<DocumentLine>.Count
		{
			get
			{
				this.document.VerifyAccess();
				return this.LineCount;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0004513C File Offset: 0x0004333C
		bool ICollection<DocumentLine>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00045140 File Offset: 0x00043340
		int IList<DocumentLine>.IndexOf(DocumentLine item)
		{
			this.document.VerifyAccess();
			if (item == null || item.IsDeleted)
			{
				return -1;
			}
			int index = item.LineNumber - 1;
			if (index < this.LineCount && this.GetNodeByIndex(index) == item)
			{
				return index;
			}
			return -1;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00045184 File Offset: 0x00043384
		void IList<DocumentLine>.Insert(int index, DocumentLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0004518B File Offset: 0x0004338B
		void IList<DocumentLine>.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00045192 File Offset: 0x00043392
		void ICollection<DocumentLine>.Add(DocumentLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00045199 File Offset: 0x00043399
		void ICollection<DocumentLine>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x000451A0 File Offset: 0x000433A0
		bool ICollection<DocumentLine>.Contains(DocumentLine item)
		{
			return ((IList<DocumentLine>)this).IndexOf(item) >= 0;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x000451B0 File Offset: 0x000433B0
		void ICollection<DocumentLine>.CopyTo(DocumentLine[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Length < this.LineCount)
			{
				throw new ArgumentException("The array is too small", "array");
			}
			if (arrayIndex < 0 || arrayIndex + this.LineCount > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, "Value must be between 0 and " + (array.Length - this.LineCount).ToString());
			}
			foreach (DocumentLine ls in this)
			{
				array[arrayIndex++] = ls;
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00045264 File Offset: 0x00043464
		bool ICollection<DocumentLine>.Remove(DocumentLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0004526B File Offset: 0x0004346B
		public IEnumerator<DocumentLine> GetEnumerator()
		{
			this.document.VerifyAccess();
			return this.Enumerate();
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0004527E File Offset: 0x0004347E
		private IEnumerator<DocumentLine> Enumerate()
		{
			this.document.VerifyAccess();
			for (DocumentLine line = this.root.LeftMost; line != null; line = line.NextLine)
			{
				yield return line;
			}
			yield break;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0004528D File Offset: 0x0004348D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000699 RID: 1689
		private readonly TextDocument document;

		// Token: 0x0400069A RID: 1690
		private DocumentLine root;

		// Token: 0x0400069B RID: 1691
		internal const bool RED = true;

		// Token: 0x0400069C RID: 1692
		internal const bool BLACK = false;
	}
}
