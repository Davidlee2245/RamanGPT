using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace MS.Win32
{
	// Token: 0x02000005 RID: 5
	internal static class HandleCollector
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00022E84 File Offset: 0x00021484
		internal static IntPtr Add(IntPtr handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Add();
			return handle;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00022E84 File Offset: 0x00021484
		internal static SafeHandle Add(SafeHandle handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Add();
			return handle;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00022E95 File Offset: 0x00021495
		internal static void Add(int type)
		{
			HandleCollector.handleTypes[type - 1].Add();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00022EA8 File Offset: 0x000214A8
		internal static int RegisterType(string typeName, int expense, int initialThreshold)
		{
			object obj = HandleCollector.handleMutex;
			int result;
			lock (obj)
			{
				if (HandleCollector.handleTypeCount == 0 || HandleCollector.handleTypeCount == HandleCollector.handleTypes.Length)
				{
					HandleCollector.HandleType[] destinationArray = new HandleCollector.HandleType[HandleCollector.handleTypeCount + 10];
					if (HandleCollector.handleTypes != null)
					{
						Array.Copy(HandleCollector.handleTypes, 0, destinationArray, 0, HandleCollector.handleTypeCount);
					}
					HandleCollector.handleTypes = destinationArray;
				}
				HandleCollector.handleTypes[HandleCollector.handleTypeCount++] = new HandleCollector.HandleType(typeName, expense, initialThreshold);
				result = HandleCollector.handleTypeCount;
			}
			return result;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00022F48 File Offset: 0x00021548
		internal static IntPtr Remove(IntPtr handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Remove();
			return handle;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00022F48 File Offset: 0x00021548
		internal static SafeHandle Remove(SafeHandle handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Remove();
			return handle;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00022F59 File Offset: 0x00021559
		internal static void Remove(int type)
		{
			HandleCollector.handleTypes[type - 1].Remove();
		}

		// Token: 0x0400002C RID: 44
		private static HandleCollector.HandleType[] handleTypes;

		// Token: 0x0400002D RID: 45
		private static int handleTypeCount = 0;

		// Token: 0x0400002E RID: 46
		private static object handleMutex = new object();

		// Token: 0x020001BD RID: 445
		private class HandleType
		{
			// Token: 0x06001143 RID: 4419 RVA: 0x0005E218 File Offset: 0x0005C818
			internal HandleType(string name, int expense, int initialThreshHold)
			{
				this.name = name;
				this.initialThreshHold = initialThreshHold;
				this.threshHold = initialThreshHold;
				this.deltaPercent = 100 - expense;
			}

			// Token: 0x06001144 RID: 4420 RVA: 0x0005E240 File Offset: 0x0005C840
			internal void Add()
			{
				bool flag = false;
				lock (this)
				{
					this.handleCount++;
					flag = this.NeedCollection();
					if (!flag)
					{
						return;
					}
				}
				if (flag)
				{
					GC.Collect();
					Thread.Sleep((100 - this.deltaPercent) / 4);
				}
			}

			// Token: 0x06001145 RID: 4421 RVA: 0x0005E2AC File Offset: 0x0005C8AC
			internal bool NeedCollection()
			{
				if (this.handleCount > this.threshHold)
				{
					this.threshHold = this.handleCount + this.handleCount * this.deltaPercent / 100;
					return true;
				}
				int num = 100 * this.threshHold / (100 + this.deltaPercent);
				if (num >= this.initialThreshHold && this.handleCount < (int)((float)num * 0.9f))
				{
					this.threshHold = num;
				}
				return false;
			}

			// Token: 0x06001146 RID: 4422 RVA: 0x0005E31C File Offset: 0x0005C91C
			internal void Remove()
			{
				lock (this)
				{
					this.handleCount--;
					this.handleCount = Math.Max(0, this.handleCount);
				}
			}

			// Token: 0x040013F5 RID: 5109
			internal readonly string name;

			// Token: 0x040013F6 RID: 5110
			private int initialThreshHold;

			// Token: 0x040013F7 RID: 5111
			private int threshHold;

			// Token: 0x040013F8 RID: 5112
			private int handleCount;

			// Token: 0x040013F9 RID: 5113
			private readonly int deltaPercent;
		}
	}
}
