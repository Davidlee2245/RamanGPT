using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Xaml
{
	// Token: 0x02000008 RID: 8
	public static class AttachablePropertyServices
	{
		// Token: 0x0600002E RID: 46 RVA: 0x0001A1EC File Offset: 0x00018FEC
		public static int GetAttachedPropertyCount(object instance)
		{
			if (instance == null)
			{
				return 0;
			}
			IAttachedPropertyStore attachedPropertyStore = instance as IAttachedPropertyStore;
			if (attachedPropertyStore != null)
			{
				return attachedPropertyStore.PropertyCount;
			}
			return AttachablePropertyServices.attachedProperties.GetPropertyCount(instance);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0001A21C File Offset: 0x0001901C
		public static void CopyPropertiesTo(object instance, KeyValuePair<AttachableMemberIdentifier, object>[] array, int index)
		{
			if (instance == null)
			{
				return;
			}
			IAttachedPropertyStore attachedPropertyStore = instance as IAttachedPropertyStore;
			if (attachedPropertyStore != null)
			{
				attachedPropertyStore.CopyPropertiesTo(array, index);
				return;
			}
			AttachablePropertyServices.attachedProperties.CopyPropertiesTo(instance, array, index);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0001A250 File Offset: 0x00019050
		public static bool RemoveProperty(object instance, AttachableMemberIdentifier name)
		{
			if (instance == null)
			{
				return false;
			}
			IAttachedPropertyStore attachedPropertyStore = instance as IAttachedPropertyStore;
			if (attachedPropertyStore != null)
			{
				return attachedPropertyStore.RemoveProperty(name);
			}
			return AttachablePropertyServices.attachedProperties.RemoveProperty(instance, name);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0001A280 File Offset: 0x00019080
		public static void SetProperty(object instance, AttachableMemberIdentifier name, object value)
		{
			if (instance == null)
			{
				return;
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			IAttachedPropertyStore attachedPropertyStore = instance as IAttachedPropertyStore;
			if (attachedPropertyStore != null)
			{
				attachedPropertyStore.SetProperty(name, value);
				return;
			}
			AttachablePropertyServices.attachedProperties.SetProperty(instance, name, value);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0001A2C5 File Offset: 0x000190C5
		public static bool TryGetProperty(object instance, AttachableMemberIdentifier name, out object value)
		{
			return AttachablePropertyServices.TryGetProperty<object>(instance, name, out value);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0001A2D0 File Offset: 0x000190D0
		public static bool TryGetProperty<T>(object instance, AttachableMemberIdentifier name, out T value)
		{
			if (instance == null)
			{
				value = default(T);
				return false;
			}
			IAttachedPropertyStore attachedPropertyStore = instance as IAttachedPropertyStore;
			if (attachedPropertyStore == null)
			{
				return AttachablePropertyServices.attachedProperties.TryGetProperty<T>(instance, name, out value);
			}
			object obj;
			if (attachedPropertyStore.TryGetProperty(name, out obj) && obj is T)
			{
				value = (T)((object)obj);
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x04000152 RID: 338
		private static AttachablePropertyServices.DefaultAttachedPropertyStore attachedProperties = new AttachablePropertyServices.DefaultAttachedPropertyStore();

		// Token: 0x020000EB RID: 235
		private sealed class DefaultAttachedPropertyStore
		{
			// Token: 0x06000AF3 RID: 2803 RVA: 0x0003D3FC File Offset: 0x0003C1FC
			public void CopyPropertiesTo(object instance, KeyValuePair<AttachableMemberIdentifier, object>[] array, int index)
			{
				Dictionary<AttachableMemberIdentifier, object> dictionary;
				if (this.instanceStorage.IsValueCreated && this.instanceStorage.Value.TryGetValue(instance, out dictionary))
				{
					Dictionary<AttachableMemberIdentifier, object> obj = dictionary;
					lock (obj)
					{
						((ICollection<KeyValuePair<AttachableMemberIdentifier, object>>)dictionary).CopyTo(array, index);
					}
				}
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x0003D45C File Offset: 0x0003C25C
			public int GetPropertyCount(object instance)
			{
				Dictionary<AttachableMemberIdentifier, object> dictionary;
				if (this.instanceStorage.IsValueCreated && this.instanceStorage.Value.TryGetValue(instance, out dictionary))
				{
					Dictionary<AttachableMemberIdentifier, object> obj = dictionary;
					lock (obj)
					{
						return dictionary.Count;
					}
					return 0;
				}
				return 0;
			}

			// Token: 0x06000AF5 RID: 2805 RVA: 0x0003D4C0 File Offset: 0x0003C2C0
			public bool RemoveProperty(object instance, AttachableMemberIdentifier name)
			{
				Dictionary<AttachableMemberIdentifier, object> dictionary;
				if (this.instanceStorage.IsValueCreated && this.instanceStorage.Value.TryGetValue(instance, out dictionary))
				{
					Dictionary<AttachableMemberIdentifier, object> obj = dictionary;
					lock (obj)
					{
						return dictionary.Remove(name);
					}
					return false;
				}
				return false;
			}

			// Token: 0x06000AF6 RID: 2806 RVA: 0x0003D524 File Offset: 0x0003C324
			public void SetProperty(object instance, AttachableMemberIdentifier name, object value)
			{
				Dictionary<AttachableMemberIdentifier, object> dictionary;
				if (!this.instanceStorage.Value.TryGetValue(instance, out dictionary))
				{
					dictionary = new Dictionary<AttachableMemberIdentifier, object>();
					try
					{
						this.instanceStorage.Value.Add(instance, dictionary);
					}
					catch (ArgumentException)
					{
						if (!this.instanceStorage.Value.TryGetValue(this.instanceStorage, out dictionary))
						{
							throw new InvalidOperationException(SR.Get("DefaultAttachablePropertyStoreCannotAddInstance"));
						}
					}
				}
				Dictionary<AttachableMemberIdentifier, object> obj = dictionary;
				lock (obj)
				{
					dictionary[name] = value;
				}
			}

			// Token: 0x06000AF7 RID: 2807 RVA: 0x0003D5CC File Offset: 0x0003C3CC
			public bool TryGetProperty<T>(object instance, AttachableMemberIdentifier name, out T value)
			{
				Dictionary<AttachableMemberIdentifier, object> dictionary;
				if (this.instanceStorage.IsValueCreated && this.instanceStorage.Value.TryGetValue(instance, out dictionary))
				{
					Dictionary<AttachableMemberIdentifier, object> obj = dictionary;
					lock (obj)
					{
						object obj2;
						if (dictionary.TryGetValue(name, out obj2) && obj2 is T)
						{
							value = (T)((object)obj2);
							return true;
						}
					}
				}
				value = default(T);
				return false;
			}

			// Token: 0x040004FA RID: 1274
			private Lazy<ConditionalWeakTable<object, Dictionary<AttachableMemberIdentifier, object>>> instanceStorage = new Lazy<ConditionalWeakTable<object, Dictionary<AttachableMemberIdentifier, object>>>();
		}
	}
}
