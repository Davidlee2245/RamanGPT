using System;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E1 RID: 1249
	internal sealed class Integer64VM : DataFieldVM<ulong>
	{
		// Token: 0x06002868 RID: 10344 RVA: 0x000A88FA File Offset: 0x000A6AFA
		public Integer64VM(Action<DataFieldVM> onUpdated) : this(0UL, onUpdated)
		{
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x000A8905 File Offset: 0x000A6B05
		public Integer64VM(ulong value, Action<DataFieldVM> onUpdated) : base(onUpdated)
		{
			base.SetValueFromConstructor(value);
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x000A8918 File Offset: 0x000A6B18
		protected override string OnNewValue(ulong value)
		{
			return SimpleTypeConverter.ToString(value, 0UL, ulong.MaxValue, null);
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x000A8938 File Offset: 0x000A6B38
		protected override string ConvertToValue(out ulong value)
		{
			string error;
			long v = SimpleTypeConverter.ParseInt64(base.StringValue, long.MinValue, long.MaxValue, out error);
			if (error == null)
			{
				value = (ulong)v;
				return null;
			}
			value = SimpleTypeConverter.ParseUInt64(base.StringValue, 0UL, ulong.MaxValue, out error);
			return error;
		}
	}
}
