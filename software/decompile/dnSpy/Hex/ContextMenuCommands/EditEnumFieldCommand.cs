using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.ContextMenuCommands
{
	// Token: 0x020004CC RID: 1228
	internal sealed class EditEnumFieldCommand : EditFieldCommandTargetMenuItemBase
	{
		// Token: 0x060027E5 RID: 10213 RVA: 0x000A68BC File Offset: 0x000A4ABC
		public EditEnumFieldCommand(Lazy<HexBufferFileServiceFactory> hexBufferFileServiceFactory, EnumFieldInfo enumFieldInfo) : base(hexBufferFileServiceFactory)
		{
			this.enumFieldInfo = enumFieldInfo;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000A68CC File Offset: 0x000A4ACC
		public override bool IsChecked(EditFieldCommandContext context)
		{
			EnumData enumData = (EnumData)context.Field;
			HexBuffer buffer = enumData.Span.Buffer;
			HexPosition pos = enumData.Span.Span.Start;
			ulong num = enumData.Span.Length.ToUInt64();
			ulong num2 = num - 1UL;
			if (num2 <= 3UL)
			{
				switch ((uint)num2)
				{
				case 0U:
					return (ulong)buffer.ReadByte(pos) == this.enumFieldInfo.Value;
				case 1U:
					return (ulong)buffer.ReadUInt16(pos) == this.enumFieldInfo.Value;
				case 2U:
					return false;
				case 3U:
					return (ulong)buffer.ReadUInt32(pos) == this.enumFieldInfo.Value;
				}
			}
			if (num == 8UL)
			{
				return buffer.ReadUInt64(pos) == this.enumFieldInfo.Value;
			}
			return false;
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x000A69A8 File Offset: 0x000A4BA8
		public override void Execute(EditFieldCommandContext context)
		{
			EnumData enumData = (EnumData)context.Field;
			HexBuffer buffer = enumData.Span.Buffer;
			HexPosition pos = enumData.Span.Span.Start;
			ulong num = enumData.Span.Length.ToUInt64();
			ulong num2 = num - 1UL;
			if (num2 <= 3UL)
			{
				switch ((uint)num2)
				{
				case 0U:
					buffer.Replace(pos, (byte)this.enumFieldInfo.Value);
					return;
				case 1U:
					buffer.Replace(pos, (ushort)this.enumFieldInfo.Value);
					return;
				case 2U:
					return;
				case 3U:
					buffer.Replace(pos, (uint)this.enumFieldInfo.Value);
					return;
				}
			}
			if (num != 8UL)
			{
				return;
			}
			buffer.Replace(pos, this.enumFieldInfo.Value);
		}

		// Token: 0x04000F58 RID: 3928
		private readonly EnumFieldInfo enumFieldInfo;
	}
}
