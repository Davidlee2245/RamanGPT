using System;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002AF RID: 687
	public static class Extensions
	{
		// Token: 0x06002008 RID: 8200 RVA: 0x000622A4 File Offset: 0x000604A4
		public static OpCode ToOpCode(this Code code)
		{
			int num = (int)(code >> 8);
			int num2 = (int)((byte)code);
			if (num == 0)
			{
				return OpCodes.OneByteOpCodes[num2];
			}
			if (num == 254)
			{
				return OpCodes.TwoByteOpCodes[num2];
			}
			if (code == Code.UNKNOWN1)
			{
				return OpCodes.UNKNOWN1;
			}
			if (code == Code.UNKNOWN2)
			{
				return OpCodes.UNKNOWN2;
			}
			return null;
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000622F0 File Offset: 0x000604F0
		public static OpCode GetOpCode(this Instruction self)
		{
			return ((self != null) ? self.OpCode : null) ?? OpCodes.UNKNOWN1;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x00062307 File Offset: 0x00060507
		public static object GetOperand(this Instruction self)
		{
			if (self == null)
			{
				return null;
			}
			return self.Operand;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x00062314 File Offset: 0x00060514
		public static uint GetOffset(this Instruction self)
		{
			if (self == null)
			{
				return 0U;
			}
			return self.Offset;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x00062321 File Offset: 0x00060521
		public static SequencePoint GetSequencePoint(this Instruction self)
		{
			if (self == null)
			{
				return null;
			}
			return self.SequencePoint;
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00062330 File Offset: 0x00060530
		public static IMDTokenProvider ResolveToken(this IInstructionOperandResolver self, uint token)
		{
			return self.ResolveToken(token, default(GenericParamContext));
		}
	}
}
