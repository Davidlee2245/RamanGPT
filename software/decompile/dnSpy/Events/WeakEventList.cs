using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace dnSpy.Events
{
	// Token: 0x020004FD RID: 1277
	internal sealed class WeakEventList<TEventArgs> where TEventArgs : EventArgs
	{
		// Token: 0x06002940 RID: 10560 RVA: 0x000AA857 File Offset: 0x000A8A57
		public WeakEventList()
		{
			this.handlers = new List<WeakEventList<TEventArgs>.Info>();
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000AA86A File Offset: 0x000A8A6A
		public void Add(EventHandler<TEventArgs> h)
		{
			if (h == null)
			{
				throw new ArgumentNullException("h");
			}
			this.handlers.Add(WeakEventList<TEventArgs>.Info.Create(h));
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000AA88C File Offset: 0x000A8A8C
		public void Remove(EventHandler<TEventArgs> h)
		{
			if (h == null)
			{
				throw new ArgumentNullException("h");
			}
			for (int i = 0; i < this.handlers.Count; i++)
			{
				if (this.handlers[i].Equals(h))
				{
					this.handlers.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000AA8E0 File Offset: 0x000A8AE0
		public void Raise(object sender, TEventArgs e)
		{
			if (this.handlers.Count == 0)
			{
				return;
			}
			List<WeakEventList<TEventArgs>.Info> newList = new List<WeakEventList<TEventArgs>.Info>(this.handlers.Count);
			foreach (WeakEventList<TEventArgs>.Info info in this.handlers)
			{
				if (info.IsAlive)
				{
					newList.Add(info);
				}
			}
			if (newList.Count != this.handlers.Count)
			{
				this.handlers.Clear();
				this.handlers.AddRange(newList);
			}
			foreach (WeakEventList<TEventArgs>.Info info2 in newList)
			{
				info2.Execute(sender, e);
			}
		}

		// Token: 0x04000FE3 RID: 4067
		private readonly List<WeakEventList<TEventArgs>.Info> handlers;

		// Token: 0x02000AE5 RID: 2789
		private abstract class Info
		{
			// Token: 0x1700120E RID: 4622
			// (get) Token: 0x06004556 RID: 17750
			public abstract bool IsAlive { get; }

			// Token: 0x06004557 RID: 17751
			public abstract void Execute(object source, TEventArgs e);

			// Token: 0x06004558 RID: 17752
			public abstract bool Equals(EventHandler<TEventArgs> h);

			// Token: 0x06004559 RID: 17753 RVA: 0x00101829 File Offset: 0x000FFA29
			public static WeakEventList<TEventArgs>.Info Create(EventHandler<TEventArgs> h)
			{
				if (h.Target == null)
				{
					return new WeakEventList<TEventArgs>.HardRefInfo(h);
				}
				if (h.Target.GetType().IsDefined(typeof(CompilerGeneratedAttribute), false))
				{
					return new WeakEventList<TEventArgs>.HardRefInfo(h);
				}
				return new WeakEventList<TEventArgs>.InstanceInfo(h);
			}
		}

		// Token: 0x02000AE6 RID: 2790
		private sealed class HardRefInfo : WeakEventList<TEventArgs>.Info
		{
			// Token: 0x1700120F RID: 4623
			// (get) Token: 0x0600455B RID: 17755 RVA: 0x0010186C File Offset: 0x000FFA6C
			public override bool IsAlive
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600455C RID: 17756 RVA: 0x0010186F File Offset: 0x000FFA6F
			public override void Execute(object source, TEventArgs e)
			{
				this.handler(source, e);
			}

			// Token: 0x0600455D RID: 17757 RVA: 0x0010187E File Offset: 0x000FFA7E
			public override bool Equals(EventHandler<TEventArgs> h)
			{
				return this.handler == h;
			}

			// Token: 0x0600455E RID: 17758 RVA: 0x0010188C File Offset: 0x000FFA8C
			public HardRefInfo(EventHandler<TEventArgs> handler)
			{
				this.handler = handler;
			}

			// Token: 0x04001F0C RID: 7948
			private readonly EventHandler<TEventArgs> handler;
		}

		// Token: 0x02000AE7 RID: 2791
		private sealed class InstanceInfo : WeakEventList<TEventArgs>.Info
		{
			// Token: 0x17001210 RID: 4624
			// (get) Token: 0x0600455F RID: 17759 RVA: 0x0010189B File Offset: 0x000FFA9B
			public override bool IsAlive
			{
				get
				{
					return this.target.Target != null;
				}
			}

			// Token: 0x06004560 RID: 17760 RVA: 0x001018AC File Offset: 0x000FFAAC
			public override void Execute(object source, TEventArgs e)
			{
				object self = this.target.Target;
				if (self != null)
				{
					this.methodInfo.Invoke(self, new object[]
					{
						source,
						e
					});
				}
			}

			// Token: 0x06004561 RID: 17761 RVA: 0x001018E8 File Offset: 0x000FFAE8
			public override bool Equals(EventHandler<TEventArgs> h)
			{
				return h.Target == this.target.Target && h.Method == this.methodInfo;
			}

			// Token: 0x06004562 RID: 17762 RVA: 0x00101910 File Offset: 0x000FFB10
			public InstanceInfo(EventHandler<TEventArgs> handler)
			{
				this.target = new WeakReference(handler.Target);
				this.methodInfo = handler.Method;
			}

			// Token: 0x04001F0D RID: 7949
			private readonly WeakReference target;

			// Token: 0x04001F0E RID: 7950
			private readonly MethodInfo methodInfo;
		}
	}
}
