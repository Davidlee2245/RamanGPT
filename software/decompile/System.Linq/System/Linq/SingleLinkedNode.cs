using System;

namespace System.Linq
{
	// Token: 0x02000063 RID: 99
	internal sealed class SingleLinkedNode<TSource>
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0001716E File Offset: 0x0001616E
		public SingleLinkedNode(TSource item)
		{
			this.Item = item;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001717D File Offset: 0x0001617D
		private SingleLinkedNode(SingleLinkedNode<TSource> linked, TSource item)
		{
			this.Linked = linked;
			this.Item = item;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00017193 File Offset: 0x00016193
		public TSource Item { get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001719B File Offset: 0x0001619B
		public SingleLinkedNode<TSource> Linked { get; }

		// Token: 0x060003C8 RID: 968 RVA: 0x000171A3 File Offset: 0x000161A3
		public SingleLinkedNode<TSource> Add(TSource item)
		{
			return new SingleLinkedNode<TSource>(this, item);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000171AC File Offset: 0x000161AC
		public SingleLinkedNode<TSource> GetNode(int index)
		{
			SingleLinkedNode<TSource> singleLinkedNode = this;
			while (index > 0)
			{
				singleLinkedNode = singleLinkedNode.Linked;
				index--;
			}
			return singleLinkedNode;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000171D0 File Offset: 0x000161D0
		public TSource[] ToArray(int count)
		{
			TSource[] array = new TSource[count];
			int num = count;
			for (SingleLinkedNode<TSource> singleLinkedNode = this; singleLinkedNode != null; singleLinkedNode = singleLinkedNode.Linked)
			{
				num--;
				array[num] = singleLinkedNode.Item;
			}
			return array;
		}
	}
}
