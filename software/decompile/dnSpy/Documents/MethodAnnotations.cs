using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Threading;
using dnlib.DotNet;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents
{
	// Token: 0x0200050F RID: 1295
	[Export(typeof(IMethodAnnotations))]
	internal sealed class MethodAnnotations : IMethodAnnotations
	{
		// Token: 0x060029C6 RID: 10694 RVA: 0x000AD571 File Offset: 0x000AB771
		private MethodAnnotations()
		{
			MethodAnnotations.AddTimerWait(this);
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x000AD598 File Offset: 0x000AB798
		private static void AddTimerWait(MethodAnnotations ma)
		{
			Timer timer = null;
			WeakReference weakSelf = new WeakReference(ma);
			timer = new Timer(delegate(object a)
			{
				timer.Dispose();
				MethodAnnotations self = weakSelf.Target as MethodAnnotations;
				if (self != null)
				{
					self.ClearGarbageCollectedItems();
					MethodAnnotations.AddTimerWait(self);
				}
			}, null, -1, -1);
			timer.Change(300000, -1);
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000AD5E8 File Offset: 0x000AB7E8
		public bool IsBodyModified(MethodDef method)
		{
			object obj = this.lockObj;
			bool modified;
			lock (obj)
			{
				this.infos.TryGetValue(new MethodAnnotations.Key(method), out modified);
			}
			return modified;
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x000AD638 File Offset: 0x000AB838
		public void SetBodyModified(MethodDef method, bool isModified)
		{
			MethodAnnotations.Key key = new MethodAnnotations.Key(method);
			object obj = this.lockObj;
			lock (obj)
			{
				if (isModified)
				{
					this.infos[key] = isModified;
				}
				else
				{
					this.infos.Remove(key);
				}
			}
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x000AD69C File Offset: 0x000AB89C
		private void ClearGarbageCollectedItems()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				foreach (KeyValuePair<MethodAnnotations.Key, bool> kv in new List<KeyValuePair<MethodAnnotations.Key, bool>>(this.infos))
				{
					if (kv.Key.method.Target == null)
					{
						this.infos.Remove(kv.Key);
					}
				}
			}
		}

		// Token: 0x04001023 RID: 4131
		private const int DELETE_GCD_ITEMS_EVERY_MS = 300000;

		// Token: 0x04001024 RID: 4132
		private readonly object lockObj = new object();

		// Token: 0x04001025 RID: 4133
		private readonly Dictionary<MethodAnnotations.Key, bool> infos = new Dictionary<MethodAnnotations.Key, bool>();

		// Token: 0x02000AF7 RID: 2807
		private readonly struct Key : IEquatable<MethodAnnotations.Key>
		{
			// Token: 0x0600459D RID: 17821 RVA: 0x00102509 File Offset: 0x00100709
			public Key(MethodDef method)
			{
				this.method = new WeakReference(method);
				this.hc = method.GetHashCode();
			}

			// Token: 0x0600459E RID: 17822 RVA: 0x00102524 File Offset: 0x00100724
			public bool Equals(MethodAnnotations.Key other)
			{
				object i = this.method.Target;
				object om = other.method.Target;
				return i != null && om != null && i == om;
			}

			// Token: 0x0600459F RID: 17823 RVA: 0x00102555 File Offset: 0x00100755
			public override bool Equals(object obj)
			{
				return obj is MethodAnnotations.Key && this.Equals((MethodAnnotations.Key)obj);
			}

			// Token: 0x060045A0 RID: 17824 RVA: 0x0010256D File Offset: 0x0010076D
			public override int GetHashCode()
			{
				return this.hc;
			}

			// Token: 0x060045A1 RID: 17825 RVA: 0x00102575 File Offset: 0x00100775
			public override string ToString()
			{
				object target = this.method.Target;
				if (target == null)
				{
					return null;
				}
				return target.ToString();
			}

			// Token: 0x04001F4E RID: 8014
			public readonly WeakReference method;

			// Token: 0x04001F4F RID: 8015
			private readonly int hc;
		}
	}
}
