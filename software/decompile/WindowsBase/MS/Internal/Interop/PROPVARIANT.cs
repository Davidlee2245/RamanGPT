using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Interop
{
	// Token: 0x02000087 RID: 135
	[StructLayout(LayoutKind.Explicit)]
	internal class PROPVARIANT : IDisposable
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000361D8 File Offset: 0x000347D8
		public VarEnum VarType
		{
			get
			{
				return (VarEnum)this.vt;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000361E0 File Offset: 0x000347E0
		public string GetValue()
		{
			if (this.vt == 31)
			{
				return Marshal.PtrToStringUni(this.pointerVal);
			}
			return null;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000361F9 File Offset: 0x000347F9
		public void SetValue(bool f)
		{
			this.Clear();
			this.vt = 11;
			this.boolVal = (f ? -1 : 0);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00036217 File Offset: 0x00034817
		public void SetValue(string val)
		{
			this.Clear();
			this.vt = 31;
			this.pointerVal = Marshal.StringToCoTaskMemUni(val);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00036233 File Offset: 0x00034833
		public void Clear()
		{
			PROPVARIANT.NativeMethods.PropVariantClear(this);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0003623C File Offset: 0x0003483C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0003624C File Offset: 0x0003484C
		~PROPVARIANT()
		{
			this.Dispose(false);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0003627C File Offset: 0x0003487C
		private void Dispose(bool disposing)
		{
			this.Clear();
		}

		// Token: 0x040009BF RID: 2495
		[FieldOffset(0)]
		private ushort vt;

		// Token: 0x040009C0 RID: 2496
		[FieldOffset(8)]
		private IntPtr pointerVal;

		// Token: 0x040009C1 RID: 2497
		[FieldOffset(8)]
		private byte byteVal;

		// Token: 0x040009C2 RID: 2498
		[FieldOffset(8)]
		private long longVal;

		// Token: 0x040009C3 RID: 2499
		[FieldOffset(8)]
		private short boolVal;

		// Token: 0x020002E3 RID: 739
		private static class NativeMethods
		{
			// Token: 0x0600159F RID: 5535
			[DllImport("ole32.dll")]
			internal static extern int PropVariantClear(PROPVARIANT pvar);
		}
	}
}
