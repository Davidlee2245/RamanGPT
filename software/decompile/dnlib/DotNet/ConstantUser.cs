using System;

namespace dnlib.DotNet
{
	// Token: 0x02000064 RID: 100
	public class ConstantUser : Constant
	{
		// Token: 0x06000486 RID: 1158 RVA: 0x0000C027 File Offset: 0x0000A227
		public ConstantUser()
		{
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000C02F File Offset: 0x0000A22F
		public ConstantUser(object value)
		{
			this.type = ConstantUser.GetElementType(value);
			this.value = value;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000C04A File Offset: 0x0000A24A
		public ConstantUser(object value, ElementType type)
		{
			this.type = type;
			this.value = value;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000C060 File Offset: 0x0000A260
		private static ElementType GetElementType(object value)
		{
			if (value == null)
			{
				return ElementType.Class;
			}
			switch (System.Type.GetTypeCode(value.GetType()))
			{
			case TypeCode.Boolean:
				return ElementType.Boolean;
			case TypeCode.Char:
				return ElementType.Char;
			case TypeCode.SByte:
				return ElementType.I1;
			case TypeCode.Byte:
				return ElementType.U1;
			case TypeCode.Int16:
				return ElementType.I2;
			case TypeCode.UInt16:
				return ElementType.U2;
			case TypeCode.Int32:
				return ElementType.I4;
			case TypeCode.UInt32:
				return ElementType.U4;
			case TypeCode.Int64:
				return ElementType.I8;
			case TypeCode.UInt64:
				return ElementType.U8;
			case TypeCode.Single:
				return ElementType.R4;
			case TypeCode.Double:
				return ElementType.R8;
			case TypeCode.String:
				return ElementType.String;
			}
			return ElementType.Void;
		}
	}
}
