using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.MVVM;
using dnSpy.Properties;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E0 RID: 1248
	internal sealed class HexPositionVM : NumberDataFieldVM<HexPosition, HexPosition>
	{
		// Token: 0x06002863 RID: 10339 RVA: 0x000A87F7 File Offset: 0x000A69F7
		public HexPositionVM(Action<DataFieldVM> onUpdated, bool? useDecimal = null) : this(0, onUpdated, useDecimal)
		{
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x000A8807 File Offset: 0x000A6A07
		public HexPositionVM(HexPosition value, Action<DataFieldVM> onUpdated, bool? useDecimal = null) : base(onUpdated, HexPosition.Zero, HexPosition.MaxEndPosition, useDecimal)
		{
			base.SetValueFromConstructor(value);
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x000A8822 File Offset: 0x000A6A22
		protected override string OnNewValue(HexPosition value)
		{
			if (!this.IsValid(value))
			{
				return dnSpy_Resources.InvalidValue;
			}
			return value.ToString();
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x000A8840 File Offset: 0x000A6A40
		protected override string ConvertToValue(out HexPosition value)
		{
			if (!HexPosition.TryParse(base.StringValue, out value))
			{
				return dnSpy_Resources.InvalidValue;
			}
			if (!this.IsValid(value))
			{
				return string.Format(dnSpy_Resources.ValueMustBeWithinRange, base.Min, base.Max);
			}
			return null;
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x000A8894 File Offset: 0x000A6A94
		private bool IsValid(HexPosition position)
		{
			if (base.Min <= base.Max)
			{
				return base.Min <= position && position <= base.Max;
			}
			return (position >= base.Min && position < HexPosition.MaxEndPosition) || position <= base.Max;
		}
	}
}
