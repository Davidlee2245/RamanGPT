using System;

namespace MS.Internal.Shaping
{
	// Token: 0x020001B1 RID: 433
	internal class UnsafeUshortArray : UshortBuffer
	{
		// Token: 0x06001451 RID: 5201 RVA: 0x000BD36E File Offset: 0x000BB96E
		internal UnsafeUshortArray(CheckedUShortPointer array, int arrayLength)
		{
			this._array = array.Probe(0, arrayLength);
			this._arrayLength.Value = arrayLength;
		}

		// Token: 0x17000338 RID: 824
		public unsafe override ushort this[int index]
		{
			get
			{
				Invariant.Assert(index >= 0 && index < this._arrayLength.Value);
				return this._array[index];
			}
			set
			{
				Invariant.Assert(index >= 0 && index < this._arrayLength.Value);
				this._array[index] = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x000BD3E2 File Offset: 0x000BB9E2
		public override int Length
		{
			get
			{
				return this._arrayLength.Value;
			}
		}

		// Token: 0x04000DC1 RID: 3521
		private unsafe ushort* _array;

		// Token: 0x04000DC2 RID: 3522
		private SecurityCriticalDataForSet<int> _arrayLength;
	}
}
