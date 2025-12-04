using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B2 RID: 1458
	internal sealed class SerializedPath
	{
		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x000BAE9F File Offset: 0x000B909F
		public List<NodePathName> Names { get; }

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000BAEA7 File Offset: 0x000B90A7
		private SerializedPath()
		{
			this.Names = new List<NodePathName>();
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x000BAEBC File Offset: 0x000B90BC
		public static SerializedPath Load(ISettingsSection pathSection)
		{
			SerializedPath path = new SerializedPath();
			foreach (ISettingsSection sect in pathSection.SectionsWithName("Name"))
			{
				path.Names.Add(NodePathNameSerializer.Load(sect));
			}
			return path;
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x000BAF00 File Offset: 0x000B9100
		public void Save(ISettingsSection section)
		{
			foreach (NodePathName name in this.Names)
			{
				NodePathNameSerializer.Save(section.CreateSection("Name"), name);
			}
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000BAF60 File Offset: 0x000B9160
		public static SerializedPath Create(DocumentTreeNodeData node)
		{
			SerializedPath path = new SerializedPath();
			while (node != null && node.TreeNode.Parent != null)
			{
				path.Names.Add(node.NodePathName);
				node = (node.TreeNode.Parent.Data as DocumentTreeNodeData);
			}
			path.Names.Reverse();
			return path;
		}

		// Token: 0x06002DC5 RID: 11717 RVA: 0x000BAFB9 File Offset: 0x000B91B9
		public IEnumerable<object> FindNode(FindNodeContext ctx, ITreeNode root)
		{
			ITreeNode node = root;
			using (List<NodePathName>.Enumerator enumerator = this.Names.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SerializedPath.<>c__DisplayClass8_0 CS$<>8__locals1 = new SerializedPath.<>c__DisplayClass8_0();
					CS$<>8__locals1.name = enumerator.Current;
					node.EnsureChildrenLoaded();
					yield return null;
					DocumentTreeNodeData tmp = node.DataChildren.OfType<DocumentTreeNodeData>().FirstOrDefault((DocumentTreeNodeData a) => a.NodePathName.Equals(CS$<>8__locals1.name));
					if (tmp == null)
					{
						yield break;
					}
					node = tmp.TreeNode;
					CS$<>8__locals1 = null;
				}
			}
			List<NodePathName>.Enumerator enumerator = default(List<NodePathName>.Enumerator);
			ctx.Node = ((node == root) ? null : (node.Data as DocumentTreeNodeData));
			yield break;
			yield break;
		}

		// Token: 0x040011B3 RID: 4531
		private const string NAME_SECTION = "Name";
	}
}
