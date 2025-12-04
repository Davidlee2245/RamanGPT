using System;
using System.IO;
using System.Runtime.Serialization;
using dnlib.IO;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001B9 RID: 441
	public sealed class BuiltInResourceData : IResourceData, IFileSection
	{
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x0004C1B6 File Offset: 0x0004A3B6
		public object Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0004C1BE File Offset: 0x0004A3BE
		public ResourceTypeCode Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x0004C1C6 File Offset: 0x0004A3C6
		// (set) Token: 0x06001812 RID: 6162 RVA: 0x0004C1CE File Offset: 0x0004A3CE
		public FileOffset StartOffset { get; set; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x0004C1D7 File Offset: 0x0004A3D7
		// (set) Token: 0x06001814 RID: 6164 RVA: 0x0004C1DF File Offset: 0x0004A3DF
		public FileOffset EndOffset { get; set; }

		// Token: 0x06001815 RID: 6165 RVA: 0x0004C1E8 File Offset: 0x0004A3E8
		public BuiltInResourceData(ResourceTypeCode code, object data)
		{
			this.code = code;
			this.data = data;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0004C200 File Offset: 0x0004A400
		public void WriteData(BinaryWriter writer, IFormatter formatter)
		{
			switch (this.code)
			{
			case ResourceTypeCode.Null:
				return;
			case ResourceTypeCode.String:
				writer.Write((string)this.data);
				return;
			case ResourceTypeCode.Boolean:
				writer.Write((bool)this.data);
				return;
			case ResourceTypeCode.Char:
				writer.Write((ushort)((char)this.data));
				return;
			case ResourceTypeCode.Byte:
				writer.Write((byte)this.data);
				return;
			case ResourceTypeCode.SByte:
				writer.Write((sbyte)this.data);
				return;
			case ResourceTypeCode.Int16:
				writer.Write((short)this.data);
				return;
			case ResourceTypeCode.UInt16:
				writer.Write((ushort)this.data);
				return;
			case ResourceTypeCode.Int32:
				writer.Write((int)this.data);
				return;
			case ResourceTypeCode.UInt32:
				writer.Write((uint)this.data);
				return;
			case ResourceTypeCode.Int64:
				writer.Write((long)this.data);
				return;
			case ResourceTypeCode.UInt64:
				writer.Write((ulong)this.data);
				return;
			case ResourceTypeCode.Single:
				writer.Write((float)this.data);
				return;
			case ResourceTypeCode.Double:
				writer.Write((double)this.data);
				return;
			case ResourceTypeCode.Decimal:
				writer.Write((decimal)this.data);
				return;
			case ResourceTypeCode.DateTime:
				writer.Write(((DateTime)this.data).ToBinary());
				return;
			case ResourceTypeCode.TimeSpan:
				writer.Write(((TimeSpan)this.data).Ticks);
				return;
			case ResourceTypeCode.ByteArray:
			case ResourceTypeCode.Stream:
			{
				byte[] array = (byte[])this.data;
				writer.Write(array.Length);
				writer.Write(array);
				return;
			}
			}
			throw new InvalidOperationException("Unknown resource type code");
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0004C400 File Offset: 0x0004A600
		public override string ToString()
		{
			switch (this.code)
			{
			case ResourceTypeCode.Null:
				return "null";
			case ResourceTypeCode.String:
			case ResourceTypeCode.Boolean:
			case ResourceTypeCode.Char:
			case ResourceTypeCode.Byte:
			case ResourceTypeCode.SByte:
			case ResourceTypeCode.Int16:
			case ResourceTypeCode.UInt16:
			case ResourceTypeCode.Int32:
			case ResourceTypeCode.UInt32:
			case ResourceTypeCode.Int64:
			case ResourceTypeCode.UInt64:
			case ResourceTypeCode.Single:
			case ResourceTypeCode.Double:
			case ResourceTypeCode.Decimal:
			case ResourceTypeCode.DateTime:
			case ResourceTypeCode.TimeSpan:
				return string.Format("{0}: '{1}'", this.code, this.data);
			case ResourceTypeCode.ByteArray:
			case ResourceTypeCode.Stream:
			{
				byte[] array = this.data as byte[];
				if (array != null)
				{
					return string.Format("{0}: Length: {1}", this.code, array.Length);
				}
				return string.Format("{0}: '{1}'", this.code, this.data);
			}
			}
			return string.Format("{0}: '{1}'", this.code, this.data);
		}

		// Token: 0x04000879 RID: 2169
		private readonly ResourceTypeCode code;

		// Token: 0x0400087A RID: 2170
		private readonly object data;
	}
}
