using System;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D2 RID: 466
	internal sealed class FunctionNode<T> : RopeNode<T>
	{
		// Token: 0x06000FA3 RID: 4003 RVA: 0x00046BB5 File Offset: 0x00044DB5
		public FunctionNode(int length, Func<Rope<T>> initializer)
		{
			this.length = length;
			this.initializer = initializer;
			this.isShared = true;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00046BD4 File Offset: 0x00044DD4
		internal override RopeNode<T> GetContentNode()
		{
			RopeNode<T> result;
			lock (this)
			{
				if (this.cachedResults == null)
				{
					if (this.initializer == null)
					{
						throw new InvalidOperationException("Trying to load this node recursively; or: a previous call to a rope initializer failed.");
					}
					Func<Rope<T>> func = this.initializer;
					this.initializer = null;
					Rope<T> rope = func();
					if (rope == null)
					{
						throw new InvalidOperationException("Rope initializer returned null.");
					}
					RopeNode<T> resultNode = rope.root;
					resultNode.Publish();
					if (resultNode.length != this.length)
					{
						throw new InvalidOperationException("Rope initializer returned rope with incorrect length.");
					}
					if (resultNode.height == 0 && resultNode.contents == null)
					{
						this.cachedResults = resultNode.GetContentNode();
					}
					else
					{
						this.cachedResults = resultNode;
					}
				}
				result = this.cachedResults;
			}
			return result;
		}

		// Token: 0x040006AF RID: 1711
		private Func<Rope<T>> initializer;

		// Token: 0x040006B0 RID: 1712
		private RopeNode<T> cachedResults;
	}
}
