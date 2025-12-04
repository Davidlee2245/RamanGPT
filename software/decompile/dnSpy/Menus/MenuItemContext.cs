using System;
using System.Collections.Generic;
using dnSpy.Contracts.Menus;

namespace dnSpy.Menus
{
	// Token: 0x0200026A RID: 618
	internal sealed class MenuItemContext : IMenuItemContext
	{
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x000592D0 File Offset: 0x000574D0
		// (set) Token: 0x06001662 RID: 5730 RVA: 0x000592D8 File Offset: 0x000574D8
		public bool IsDisposed { get; private set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x000592E1 File Offset: 0x000574E1
		public bool OpenedFromKeyboard { get; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001664 RID: 5732 RVA: 0x000592E9 File Offset: 0x000574E9
		public Guid MenuGuid { get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x000592F1 File Offset: 0x000574F1
		public GuidObject CreatorObject
		{
			get
			{
				return this.guidObjects[0];
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x000592FF File Offset: 0x000574FF
		public IEnumerable<GuidObject> GuidObjects
		{
			get
			{
				return this.guidObjects;
			}
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00059308 File Offset: 0x00057508
		public MenuItemContext(Guid menuGuid, bool openedFromKeyboard, GuidObject creatorObject, IEnumerable<GuidObject> guidObjects)
		{
			this.MenuGuid = menuGuid;
			this.OpenedFromKeyboard = openedFromKeyboard;
			this.guidObjects = new List<GuidObject>();
			this.guidObjects.Add(creatorObject);
			if (guidObjects != null)
			{
				this.guidObjects.AddRange(guidObjects);
			}
			this.state = new Dictionary<object, object>();
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0005935C File Offset: 0x0005755C
		public T GetOrCreateState<T>(object key, Func<T> createState) where T : class
		{
			object o;
			if (this.state.TryGetValue(key, out o))
			{
				return o as T;
			}
			T value = createState();
			this.state[key] = value;
			return value;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000593A4 File Offset: 0x000575A4
		public T Find<T>()
		{
			foreach (GuidObject o in this.GuidObjects)
			{
				if (o.Object is T)
				{
					return (T)((object)o.Object);
				}
			}
			return default(T);
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x0600166A RID: 5738 RVA: 0x00059414 File Offset: 0x00057614
		// (remove) Token: 0x0600166B RID: 5739 RVA: 0x0005944C File Offset: 0x0005764C
		public event EventHandler OnDisposed;

		// Token: 0x0600166C RID: 5740 RVA: 0x00059484 File Offset: 0x00057684
		public void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			this.IsDisposed = true;
			EventHandler onDisposed = this.OnDisposed;
			if (onDisposed != null)
			{
				onDisposed(this, EventArgs.Empty);
			}
			this.OnDisposed = null;
			this.guidObjects.Clear();
			this.guidObjects.Add(new GuidObject(Guid.Empty, MenuItemContext.disposedObject));
			this.state.Clear();
		}

		// Token: 0x0400084A RID: 2122
		private readonly List<GuidObject> guidObjects;

		// Token: 0x0400084B RID: 2123
		private readonly Dictionary<object, object> state;

		// Token: 0x0400084D RID: 2125
		private static readonly object disposedObject = new object();
	}
}
