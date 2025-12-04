using System;
using System.IO;
using System.Runtime.InteropServices;
using MS.Internal.PresentationCore;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200035B RID: 859
	internal static class SerializationHelper
	{
		// Token: 0x06002435 RID: 9269 RVA: 0x001014DA File Offset: 0x000FFADA
		public static uint VarSize(uint Value)
		{
			if (Value < 128U)
			{
				return 1U;
			}
			if (Value < 16384U)
			{
				return 2U;
			}
			if (Value < 2097152U)
			{
				return 3U;
			}
			if (Value < 268435456U)
			{
				return 4U;
			}
			return 5U;
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00101508 File Offset: 0x000FFB08
		public static uint Encode(Stream strm, uint Value)
		{
			ulong num = 0UL;
			while (Value >= 128U)
			{
				strm.WriteByte((byte)(128U | (Value & 127U)));
				Value >>= 7;
				num += 1UL;
			}
			strm.WriteByte((byte)Value);
			return (uint)(num + 1UL);
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x0010154C File Offset: 0x000FFB4C
		public static uint EncodeLarge(Stream strm, ulong ulValue)
		{
			uint num = 0U;
			while (ulValue >= 128UL)
			{
				strm.WriteByte((byte)(128UL | (ulValue & 127UL)));
				ulValue >>= 7;
				num += 1U;
			}
			strm.WriteByte((byte)ulValue);
			return num + 1U;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00101590 File Offset: 0x000FFB90
		public static uint SignEncode(Stream strm, int Value)
		{
			ulong num;
			if (-2147483648 == Value)
			{
				num = 4294967297UL;
			}
			else
			{
				num = (ulong)((long)Math.Abs(Value));
				num <<= 1;
				if (Value < 0)
				{
					num |= 1UL;
				}
			}
			return SerializationHelper.EncodeLarge(strm, num);
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x001015D0 File Offset: 0x000FFBD0
		public static uint Decode(Stream strm, out uint dw)
		{
			int num = 0;
			uint num2 = 0U;
			dw = 0U;
			byte b;
			do
			{
				b = (byte)strm.ReadByte();
				num2 += 1U;
				dw += (uint)((uint)(b & 127) << num);
				num += 7;
			}
			while ((b & 128) > 0 && num < 29);
			return num2;
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x00101614 File Offset: 0x000FFC14
		public static uint DecodeLarge(Stream strm, out ulong ull)
		{
			int num = 0;
			uint num2 = 0U;
			ull = 0UL;
			byte b;
			do
			{
				b = (byte)strm.ReadByte();
				num2 += 1U;
				long num3 = (long)((ulong)(b & 127));
				ull |= (ulong)((ulong)num3 << num);
				num += 7;
			}
			while ((b & 128) > 0 && num < 57);
			return num2;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x00101660 File Offset: 0x000FFC60
		public static uint SignDecode(Stream strm, out int i)
		{
			i = 0;
			ulong num = 0UL;
			uint num2 = SerializationHelper.DecodeLarge(strm, out num);
			if (num2 > 0U)
			{
				bool flag = false;
				if ((num & 1UL) > 0UL)
				{
					flag = true;
				}
				num >>= 1;
				long num3 = (long)num;
				i = (int)(flag ? (-(int)num3) : num3);
			}
			return num2;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x0010169C File Offset: 0x000FFC9C
		public static VarEnum ConvertToVarEnum(Type type, bool throwOnError)
		{
			if (typeof(char) == type)
			{
				return VarEnum.VT_I1;
			}
			if (typeof(char[]) == type)
			{
				return (VarEnum)8208;
			}
			if (typeof(byte) == type)
			{
				return VarEnum.VT_UI1;
			}
			if (typeof(byte[]) == type)
			{
				return (VarEnum)8209;
			}
			if (typeof(short) == type)
			{
				return VarEnum.VT_I2;
			}
			if (typeof(short[]) == type)
			{
				return (VarEnum)8194;
			}
			if (typeof(ushort) == type)
			{
				return VarEnum.VT_UI2;
			}
			if (typeof(ushort[]) == type)
			{
				return (VarEnum)8210;
			}
			if (typeof(int) == type)
			{
				return VarEnum.VT_I4;
			}
			if (typeof(int[]) == type)
			{
				return (VarEnum)8195;
			}
			if (typeof(uint) == type)
			{
				return VarEnum.VT_UI4;
			}
			if (typeof(uint[]) == type)
			{
				return (VarEnum)8211;
			}
			if (typeof(long) == type)
			{
				return VarEnum.VT_I8;
			}
			if (typeof(long[]) == type)
			{
				return (VarEnum)8212;
			}
			if (typeof(ulong) == type)
			{
				return VarEnum.VT_UI8;
			}
			if (typeof(ulong[]) == type)
			{
				return (VarEnum)8213;
			}
			if (typeof(float) == type)
			{
				return VarEnum.VT_R4;
			}
			if (typeof(float[]) == type)
			{
				return (VarEnum)8196;
			}
			if (typeof(double) == type)
			{
				return VarEnum.VT_R8;
			}
			if (typeof(double[]) == type)
			{
				return (VarEnum)8197;
			}
			if (typeof(DateTime) == type)
			{
				return VarEnum.VT_DATE;
			}
			if (typeof(DateTime[]) == type)
			{
				return (VarEnum)8199;
			}
			if (typeof(bool) == type)
			{
				return VarEnum.VT_BOOL;
			}
			if (typeof(bool[]) == type)
			{
				return (VarEnum)8203;
			}
			if (typeof(string) == type)
			{
				return VarEnum.VT_BSTR;
			}
			if (typeof(decimal) == type)
			{
				return VarEnum.VT_DECIMAL;
			}
			if (typeof(decimal[]) == type)
			{
				return (VarEnum)8206;
			}
			if (throwOnError)
			{
				throw new ArgumentException(SR.Get("InvalidDataTypeForExtendedProperty"));
			}
			return VarEnum.VT_UNKNOWN;
		}
	}
}
