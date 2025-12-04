using System;
using System.Collections;
using System.Collections.Generic;
using dnSpy.Contracts.TreeView;
using ICSharpCode.TreeView;

namespace dnSpy.TreeView
{
	// Token: 0x02000009 RID: 9
	internal sealed class SharpTreeNodeChildrenList : IList<ITreeNode>, ICollection<ITreeNode>, IEnumerable<ITreeNode>, IEnumerable
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000025F4 File Offset: 0x000007F4
		public DsSharpTreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000025FC File Offset: 0x000007FC
		public SharpTreeNodeChildrenList(TreeNodeImpl owner)
		{
			this.node = new DsSharpTreeNode(owner);
		}

		// Token: 0x17000011 RID: 17
		public ITreeNode this[int index]
		{
			get
			{
				return ((DsSharpTreeNode)this.node.Children[index]).TreeNodeImpl;
			}
			set
			{
				this.node.Children[index] = this.GetAndVerifyTreeNodeImpl(value).Node;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000264C File Offset: 0x0000084C
		public int Count
		{
			get
			{
				return this.node.Children.Count;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000265E File Offset: 0x0000085E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002661 File Offset: 0x00000861
		public void Add(ITreeNode item)
		{
			this.node.Children.Add(this.GetAndVerifyTreeNodeImpl(item).Node);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000267F File Offset: 0x0000087F
		public void Clear()
		{
			if (this.node.Children.Count != 0)
			{
				this.node.Children.Clear();
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000026A3 File Offset: 0x000008A3
		public bool Contains(ITreeNode item)
		{
			return item != null && this.node.Children.Contains(this.GetAndVerifyTreeNodeImpl(item).Node);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000026C8 File Offset: 0x000008C8
		public void CopyTo(ITreeNode[] array, int arrayIndex)
		{
			if (arrayIndex < 0 || arrayIndex + this.node.Children.Count > array.Length)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < this.node.Children.Count; i++)
			{
				array[i + arrayIndex] = ((DsSharpTreeNode)this.node.Children[i]).TreeNodeImpl;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002731 File Offset: 0x00000931
		public IEnumerator<ITreeNode> GetEnumerator()
		{
			foreach (SharpTreeNode sharpTreeNode in this.node.Children)
			{
				DsSharpTreeNode i = (DsSharpTreeNode)sharpTreeNode;
				yield return i.TreeNodeImpl;
			}
			IEnumerator<SharpTreeNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002740 File Offset: 0x00000940
		public int IndexOf(ITreeNode item)
		{
			for (int i = 0; i < this.node.Children.Count; i++)
			{
				if (((DsSharpTreeNode)this.node.Children[i]).TreeNodeImpl == item)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000278C File Offset: 0x0000098C
		private TreeNodeImpl GetAndVerifyTreeNodeImpl(ITreeNode treeNode)
		{
			if (treeNode == null)
			{
				throw new ArgumentNullException("treeNode");
			}
			TreeNodeImpl impl = treeNode as TreeNodeImpl;
			if (impl == null)
			{
				throw new InvalidOperationException("ITreeNode is not our impl class. Only insert nodes in the correct owner tree");
			}
			if (impl.TreeView != this.node.TreeNodeImpl.TreeView)
			{
				throw new InvalidOperationException(string.Format("Tried add a tree node from TreeView({0}) to TreeView({1}). Only insert nodes in the correct tree view", impl.TreeView.Guid, this.node.TreeNodeImpl.TreeView.Guid));
			}
			return impl;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000280F File Offset: 0x00000A0F
		public void Insert(int index, ITreeNode item)
		{
			this.node.Children.Insert(index, this.GetAndVerifyTreeNodeImpl(item).Node);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002830 File Offset: 0x00000A30
		public bool Remove(ITreeNode item)
		{
			if (item == null)
			{
				return false;
			}
			DsSharpTreeNode removedNode = this.GetAndVerifyTreeNodeImpl(item).Node;
			bool flag = this.node.Children.Remove(removedNode);
			if (flag)
			{
				this.node.TreeNodeImpl.TreeView.OnRemoved(removedNode.TreeNodeImpl.Data);
			}
			return flag;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002884 File Offset: 0x00000A84
		public void RemoveAt(int index)
		{
			DsSharpTreeNode removedNode = (DsSharpTreeNode)this.node.Children[index];
			this.node.Children.RemoveAt(index);
			this.node.TreeNodeImpl.TreeView.OnRemoved(removedNode.TreeNodeImpl.Data);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000028D9 File Offset: 0x00000AD9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000009 RID: 9
		private readonly DsSharpTreeNode node;
	}
}
