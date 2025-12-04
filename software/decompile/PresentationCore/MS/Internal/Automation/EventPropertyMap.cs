using System;
using System.Collections;
using System.Windows;

namespace MS.Internal.Automation
{
	// Token: 0x020002F8 RID: 760
	internal class EventPropertyMap
	{
		// Token: 0x06001FE0 RID: 8160 RVA: 0x00084533 File Offset: 0x00082B33
		private EventPropertyMap()
		{
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000E88C8 File Offset: 0x000E6EC8
		internal static bool IsInterestingDP(DependencyProperty dp)
		{
			using (EventPropertyMap._propertyLock.ReadLock)
			{
				if (EventPropertyMap._propertyTable != null && EventPropertyMap._propertyTable.ContainsKey(dp))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000E8918 File Offset: 0x000E6F18
		internal static bool AddPropertyNotify(DependencyProperty[] properties)
		{
			if (properties == null)
			{
				return false;
			}
			bool result = false;
			using (EventPropertyMap._propertyLock.WriteLock)
			{
				if (EventPropertyMap._propertyTable == null)
				{
					EventPropertyMap._propertyTable = new Hashtable(20, 0.1f);
					result = true;
				}
				int count = EventPropertyMap._propertyTable.Count;
				foreach (DependencyProperty dependencyProperty in properties)
				{
					if (dependencyProperty != null)
					{
						int num = 0;
						if (EventPropertyMap._propertyTable.ContainsKey(dependencyProperty))
						{
							num = (int)EventPropertyMap._propertyTable[dependencyProperty];
						}
						num++;
						EventPropertyMap._propertyTable[dependencyProperty] = num;
					}
				}
			}
			return result;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000E89D0 File Offset: 0x000E6FD0
		internal static bool RemovePropertyNotify(DependencyProperty[] properties)
		{
			bool result = false;
			using (EventPropertyMap._propertyLock.WriteLock)
			{
				if (EventPropertyMap._propertyTable != null)
				{
					int count = EventPropertyMap._propertyTable.Count;
					foreach (DependencyProperty key in properties)
					{
						if (EventPropertyMap._propertyTable.ContainsKey(key))
						{
							int num = (int)EventPropertyMap._propertyTable[key];
							num--;
							if (num > 0)
							{
								EventPropertyMap._propertyTable[key] = num;
							}
							else
							{
								EventPropertyMap._propertyTable.Remove(key);
							}
						}
					}
					if (EventPropertyMap._propertyTable.Count == 0)
					{
						EventPropertyMap._propertyTable = null;
					}
				}
				result = (EventPropertyMap._propertyTable == null);
			}
			return result;
		}

		// Token: 0x04001547 RID: 5447
		private static ReaderWriterLockWrapper _propertyLock = new ReaderWriterLockWrapper();

		// Token: 0x04001548 RID: 5448
		private static Hashtable _propertyTable;
	}
}
