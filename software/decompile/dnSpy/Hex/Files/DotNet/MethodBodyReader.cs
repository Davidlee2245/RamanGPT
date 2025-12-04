using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DA RID: 986
	internal sealed class MethodBodyReader
	{
		// Token: 0x060021B0 RID: 8624 RVA: 0x00088827 File Offset: 0x00086A27
		public MethodBodyReader(HexBufferFile file, IList<uint> tokens, HexPosition methodBodyPosition, HexPosition maxMethodBodyEndPosition)
		{
			this.file = file;
			this.tokens = tokens;
			this.methodBodyPosition = methodBodyPosition;
			this.maxMethodBodyEndPosition = maxMethodBodyEndPosition;
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0008884C File Offset: 0x00086A4C
		public MethodBodyInfo? Read()
		{
			this.currentPosition = this.methodBodyPosition;
			if (!this.ReadHeader())
			{
				return null;
			}
			HexSpan headerSpan = HexSpan.FromBounds(this.methodBodyPosition, this.currentPosition);
			HexSpan instructionsSpan = new HexSpan(this.currentPosition, (ulong)this.codeSize);
			this.currentPosition += this.codeSize;
			bool isSmallExceptionClauses;
			HexSpan exceptionsSpan = this.ReadExceptionHandlers(out isSmallExceptionClauses);
			return new MethodBodyInfo?(new MethodBodyInfo(this.tokens, headerSpan, instructionsSpan, exceptionsSpan, isSmallExceptionClauses ? MethodBodyInfoFlags.SmallExceptionClauses : MethodBodyInfoFlags.None));
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000888E0 File Offset: 0x00086AE0
		private byte ReadByte()
		{
			HexBuffer buffer = this.file.Buffer;
			HexPosition hexPosition = this.currentPosition;
			this.currentPosition = ++hexPosition;
			return buffer.ReadByte(hexPosition);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x00088911 File Offset: 0x00086B11
		private ushort ReadUInt16()
		{
			ushort result = this.file.Buffer.ReadUInt16(this.currentPosition);
			this.currentPosition += 2;
			return result;
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x00088940 File Offset: 0x00086B40
		private uint ReadUInt32()
		{
			uint result = this.file.Buffer.ReadUInt32(this.currentPosition);
			this.currentPosition += 4;
			return result;
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x00088970 File Offset: 0x00086B70
		private bool ReadHeader()
		{
			byte b = this.ReadByte();
			switch (b & 7)
			{
			case 2:
			case 6:
				this.flags = 2;
				this.maxStack = 8;
				this.codeSize = (uint)(b >> 2);
				this.localVarSigTok = 0U;
				this.headerSize = 1;
				goto IL_EB;
			case 3:
				this.flags = (ushort)((int)this.ReadByte() << 8 | (int)b);
				this.headerSize = (byte)(this.flags >> 12);
				this.maxStack = this.ReadUInt16();
				this.codeSize = this.ReadUInt32();
				this.localVarSigTok = this.ReadUInt32();
				this.currentPosition += -12 + (int)(this.headerSize * 4);
				if (this.headerSize < 3)
				{
					this.flags &= 65527;
				}
				this.headerSize *= 4;
				goto IL_EB;
			}
			return false;
			IL_EB:
			return !(this.currentPosition + this.codeSize > this.maxMethodBodyEndPosition);
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x00088A90 File Offset: 0x00086C90
		private HexSpan ReadExceptionHandlers(out bool isSmallExceptionClauses)
		{
			isSmallExceptionClauses = false;
			if ((this.flags & 8) == 0 || !this.file.Span.Contains(this.currentPosition))
			{
				return default(HexSpan);
			}
			this.currentPosition = this.file.AlignUp(this.currentPosition, 4U);
			byte b = this.ReadByte();
			if ((b & 63) != 1)
			{
				return default(HexSpan);
			}
			if ((b & 64) != 0)
			{
				isSmallExceptionClauses = false;
				return this.ReadFatExceptionHandlers();
			}
			isSmallExceptionClauses = true;
			return this.ReadSmallExceptionHandlers();
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x00088B18 File Offset: 0x00086D18
		private static ushort GetNumberOfExceptionHandlers(uint num)
		{
			return (ushort)num;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00088B1C File Offset: 0x00086D1C
		private HexSpan ReadFatExceptionHandlers()
		{
			this.currentPosition = --this.currentPosition;
			int num = (int)MethodBodyReader.GetNumberOfExceptionHandlers((this.ReadUInt32() >> 8) / 24U);
			return new HexSpan(this.currentPosition - 4, (ulong)((long)num * 24L + 4L));
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00088B6C File Offset: 0x00086D6C
		private HexSpan ReadSmallExceptionHandlers()
		{
			int num = (int)MethodBodyReader.GetNumberOfExceptionHandlers((uint)(this.ReadByte() / 12));
			return new HexSpan(this.currentPosition - 2, (ulong)((long)num * 12L + 4L));
		}

		// Token: 0x04000CFB RID: 3323
		private readonly HexBufferFile file;

		// Token: 0x04000CFC RID: 3324
		private readonly IList<uint> tokens;

		// Token: 0x04000CFD RID: 3325
		private readonly HexPosition methodBodyPosition;

		// Token: 0x04000CFE RID: 3326
		private readonly HexPosition maxMethodBodyEndPosition;

		// Token: 0x04000CFF RID: 3327
		private HexPosition currentPosition;

		// Token: 0x04000D00 RID: 3328
		private byte headerSize;

		// Token: 0x04000D01 RID: 3329
		private ushort flags;

		// Token: 0x04000D02 RID: 3330
		private ushort maxStack;

		// Token: 0x04000D03 RID: 3331
		private uint codeSize;

		// Token: 0x04000D04 RID: 3332
		private uint localVarSigTok;
	}
}
