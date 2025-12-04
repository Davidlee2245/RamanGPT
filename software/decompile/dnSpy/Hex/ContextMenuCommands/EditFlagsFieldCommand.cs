using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004CB RID: 1227
	internal sealed class EditFlagsFieldCommand : EditFieldCommandTargetMenuItemBase
	{
		// Token: 0x060027E2 RID: 10210 RVA: 0x000A6496 File Offset: 0x000A4696
		public EditFlagsFieldCommand(Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory, FlagInfo flagInfo, bool isFlag) : base(hexBufferFileServiceFactory)
		{
			if (flagInfo.IsEnumName)
			{
				throw new ArgumentOutOfRangeException("flagInfo");
			}
			this.flagInfo = flagInfo;
			this.isFlag = isFlag;
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x000A64C4 File Offset: 0x000A46C4
		public override bool IsChecked(EditFieldCommandContext context)
		{
			FlagsData flagsData = (FlagsData)context.Field;
			HexBuffer buffer = flagsData.Span.Buffer;
			HexPosition pos = flagsData.Span.Span.Start;
			ulong num = flagsData.Span.Length.ToUInt64();
			ulong num2 = num - 1UL;
			if (num2 <= 3UL)
			{
				switch ((uint)num2)
				{
				case 0U:
					return ((ulong)buffer.ReadByte(pos) & this.flagInfo.Mask) == this.flagInfo.Value;
				case 1U:
					return ((ulong)buffer.ReadUInt16(pos) & this.flagInfo.Mask) == this.flagInfo.Value;
				case 2U:
					return false;
				case 3U:
					return ((ulong)buffer.ReadUInt32(pos) & this.flagInfo.Mask) == this.flagInfo.Value;
				}
			}
			if (num == 8UL)
			{
				return (buffer.ReadUInt64(pos) & this.flagInfo.Mask) == this.flagInfo.Value;
			}
			return false;
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x000A65D0 File Offset: 0x000A47D0
		public override void Execute(EditFieldCommandContext context)
		{
			FlagsData flagsData = (FlagsData)context.Field;
			HexBuffer buffer = flagsData.Span.Buffer;
			HexPosition pos = flagsData.Span.Span.Start;
			if (this.isFlag)
			{
				ulong num = flagsData.Span.Length.ToUInt64();
				ulong num2 = num - 1UL;
				if (num2 <= 3UL)
				{
					switch ((uint)num2)
					{
					case 0U:
						if (((ulong)buffer.ReadByte(pos) & this.flagInfo.Mask) != 0UL)
						{
							buffer.Replace(pos, (byte)((ulong)buffer.ReadByte(pos) & ~this.flagInfo.Mask));
							return;
						}
						buffer.Replace(pos, (byte)(((ulong)buffer.ReadByte(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					case 1U:
						if (((ulong)buffer.ReadUInt16(pos) & this.flagInfo.Mask) != 0UL)
						{
							buffer.Replace(pos, (ushort)((ulong)buffer.ReadUInt16(pos) & ~this.flagInfo.Mask));
							return;
						}
						buffer.Replace(pos, (ushort)(((ulong)buffer.ReadUInt16(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					case 2U:
						return;
					case 3U:
						if (((ulong)buffer.ReadUInt32(pos) & this.flagInfo.Mask) != 0UL)
						{
							buffer.Replace(pos, (uint)((ulong)buffer.ReadUInt32(pos) & ~this.flagInfo.Mask));
							return;
						}
						buffer.Replace(pos, (uint)(((ulong)buffer.ReadUInt32(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					}
				}
				if (num != 8UL)
				{
					return;
				}
				if ((buffer.ReadUInt64(pos) & this.flagInfo.Mask) != 0UL)
				{
					buffer.Replace(pos, buffer.ReadUInt64(pos) & ~this.flagInfo.Mask);
					return;
				}
				buffer.Replace(pos, (buffer.ReadUInt64(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value);
				return;
			}
			else
			{
				ulong num = flagsData.Span.Length.ToUInt64();
				ulong num3 = num - 1UL;
				if (num3 <= 3UL)
				{
					switch ((uint)num3)
					{
					case 0U:
						buffer.Replace(pos, (byte)(((ulong)buffer.ReadByte(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					case 1U:
						buffer.Replace(pos, (ushort)(((ulong)buffer.ReadUInt16(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					case 2U:
						return;
					case 3U:
						buffer.Replace(pos, (uint)(((ulong)buffer.ReadUInt32(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value));
						return;
					}
				}
				if (num != 8UL)
				{
					return;
				}
				buffer.Replace(pos, (buffer.ReadUInt64(pos) & ~this.flagInfo.Mask) | this.flagInfo.Value);
			}
		}

		// Token: 0x04000F56 RID: 3926
		private readonly FlagInfo flagInfo;

		// Token: 0x04000F57 RID: 3927
		private readonly bool isFlag;
	}
}
