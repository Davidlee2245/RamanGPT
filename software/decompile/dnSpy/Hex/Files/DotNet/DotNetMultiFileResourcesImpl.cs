using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C8 RID: 968
	internal sealed class DotNetMultiFileResourcesImpl : DotNetMultiFileResources
	{
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000850FD File Offset: 0x000832FD
		public override DotNetMultiFileResourceHeaderData Header { get; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x00085105 File Offset: 0x00083305
		public override HexPosition DataSectionPosition { get; }

		// Token: 0x0600214A RID: 8522 RVA: 0x00085110 File Offset: 0x00083310
		private DotNetMultiFileResourcesImpl(HexBufferFile file, Bit7String? resourceTypeSpan, Bit7String? resourceSetTypeSpan, HexPosition versionPosition, HexSpan paddingSpan, Bit7String[] typeNames, int numResources, HexPosition dataSectionPosition, HexPosition nameSectionPosition) : base(file)
		{
			this.DataSectionPosition = dataSectionPosition;
			HexBufferSpan headerSpan = new HexBufferSpan(file.Buffer, HexSpan.FromBounds(file.Span.Start, nameSectionPosition));
			this.Header = new DotNetMultiFileResourceHeaderDataImpl(headerSpan, resourceTypeSpan, resourceSetTypeSpan, versionPosition, paddingSpan, typeNames, numResources);
			DotNetMultiFileResourcesImpl.ResourceInfo[] resourceInfos;
			this.dataArray = this.CreateDataArray(typeNames, numResources, paddingSpan.End, dataSectionPosition, nameSectionPosition, out resourceInfos);
			List<BufferFileOptions> files = new List<BufferFileOptions>(resourceInfos.Length);
			foreach (DotNetMultiFileResourcesImpl.ResourceInfo info in resourceInfos)
			{
				DotNetMultiFileResourcesImpl.ResData data = info.ResData;
				if (data != null && !data.NestedFileData.IsEmpty && this.IsNestedFile(data.TypeCode))
				{
					string filteredName = NameUtils.FilterName(Encoding.Unicode.GetString(base.File.Buffer.ReadBytes(info.UnicodeName.StringSpan)));
					string[] tags = (data.TypeCode >= ResourceTypeCode.UserTypes) ? DotNetMultiFileResourcesImpl.tagsSerialized : DotNetMultiFileResourcesImpl.tagsNonSerialized;
					files.Add(new BufferFileOptions(data.NestedFileData, filteredName, string.Empty, tags));
				}
			}
			if (files.Count > 0)
			{
				base.File.CreateFiles(files.ToArray());
			}
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x0008525D File Offset: 0x0008345D
		private bool IsNestedFile(ResourceTypeCode code)
		{
			return code > ResourceTypeCode.TimeSpan && (code - ResourceTypeCode.ByteArray <= 1 || code >= ResourceTypeCode.UserTypes);
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x0008527C File Offset: 0x0008347C
		private DotNetMultiFileResourcesImpl.Data[] CreateDataArray(Bit7String[] typeNames, int numResources, HexPosition nameHashesPosition, HexPosition dataSectionPosition, HexPosition nameSectionPosition, out DotNetMultiFileResourcesImpl.ResourceInfo[] resourceInfos)
		{
			List<DotNetMultiFileResourcesImpl.Data> list = new List<DotNetMultiFileResourcesImpl.Data>();
			List<DotNetMultiFileResourcesImpl.ResourceInfo> elems = new List<DotNetMultiFileResourcesImpl.ResourceInfo>();
			HexBuffer buffer = base.File.Buffer;
			HexPosition namePosition = nameHashesPosition + (ulong)((long)numResources * 4L);
			int i = 0;
			while (i < numResources)
			{
				HexPosition stringPos = nameSectionPosition + buffer.ReadUInt32(namePosition);
				Bit7String? bit7String = DotNetMultiFileResourcesImpl.ReadBit7String(base.File.Buffer, ref stringPos, base.File.Span.End);
				if (bit7String != null && !(stringPos + 4 > base.File.Span.End))
				{
					int offs = buffer.ReadInt32(stringPos);
					if (offs >= 0 || !((uint)(-(uint)offs) > dataSectionPosition))
					{
						HexPosition dataPos = dataSectionPosition + offs;
						if (!(dataPos > base.File.Span.End))
						{
							elems.Add(new DotNetMultiFileResourcesImpl.ResourceInfo(i, bit7String.Value, dataPos));
						}
					}
				}
				i++;
				namePosition += 4;
			}
			elems.Sort((DotNetMultiFileResourcesImpl.ResourceInfo a, DotNetMultiFileResourcesImpl.ResourceInfo b) => a.DataStart.CompareTo(b.DataStart));
			for (int j = 0; j < elems.Count; j++)
			{
				DotNetMultiFileResourcesImpl.ResourceInfo elem = elems[j];
				HexPosition endPos = (j == elems.Count - 1) ? base.File.Span.End : elems[j + 1].DataStart;
				DotNetMultiFileResourcesImpl.ResData resData = this.ReadData(typeNames, elem.DataStart, endPos);
				if (resData != null && !(resData.DataSpan.End > endPos))
				{
					elem.SetData(resData);
				}
			}
			foreach (DotNetMultiFileResourcesImpl.ResourceInfo elem2 in elems)
			{
				list.Add(new DotNetMultiFileResourcesImpl.UnicodeNameAndOffsetData(elem2, elem2.UnicodeName));
				if (elem2.ResData != null)
				{
					list.Add(new DotNetMultiFileResourcesImpl.ResourceInfoData(elem2, elem2.ResData.FullSpan));
				}
			}
			list.Sort(DotNetMultiFileResourcesImpl.DataSorter.Instance);
			resourceInfos = elems.ToArray();
			return list.ToArray();
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000854E8 File Offset: 0x000836E8
		private DotNetMultiFileResourcesImpl.ResData ReadData(Bit7String[] typeNames, HexPosition position, HexPosition endPosition)
		{
			HexPosition start = position;
			int? codeTmp = DotNetMultiFileResourcesImpl.Read7BitEncodedInt32(base.File.Buffer, ref position);
			if (codeTmp == null)
			{
				return null;
			}
			HexSpan codeSpan = HexSpan.FromBounds(start, position);
			uint code = (uint)codeTmp.Value;
			ResourceTypeCode typeCode = (ResourceTypeCode)code;
			switch (typeCode)
			{
			case ResourceTypeCode.Null:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 0U);
			case ResourceTypeCode.String:
			{
				HexPosition stringPos = position;
				Bit7String? bit7String = DotNetMultiFileResourcesImpl.ReadBit7String(base.File.Buffer, ref stringPos, endPosition);
				if (bit7String == null)
				{
					return null;
				}
				return new DotNetMultiFileResourcesImpl.StringResData(typeCode, codeSpan, bit7String.Value.FullSpan, bit7String.Value);
			}
			case ResourceTypeCode.Boolean:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 1U);
			case ResourceTypeCode.Char:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 2U);
			case ResourceTypeCode.Byte:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 1U);
			case ResourceTypeCode.SByte:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 1U);
			case ResourceTypeCode.Int16:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 2U);
			case ResourceTypeCode.UInt16:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 2U);
			case ResourceTypeCode.Int32:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 4U);
			case ResourceTypeCode.UInt32:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 4U);
			case ResourceTypeCode.Int64:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 8U);
			case ResourceTypeCode.UInt64:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 8U);
			case ResourceTypeCode.Single:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 4U);
			case ResourceTypeCode.Double:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 8U);
			case ResourceTypeCode.Decimal:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 16U);
			case ResourceTypeCode.DateTime:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 8U);
			case ResourceTypeCode.TimeSpan:
				return new DotNetMultiFileResourcesImpl.SimpleResData(typeCode, codeSpan, position, 8U);
			case ResourceTypeCode.ByteArray:
			case ResourceTypeCode.Stream:
			{
				uint length = base.File.Buffer.ReadUInt32(position);
				if (position + length + 4UL > endPosition)
				{
					return null;
				}
				return new DotNetMultiFileResourcesImpl.ArrayResData(typeCode, codeSpan, new HexSpan(position, (ulong)length + 4UL), new HexSpan(position + 4, (ulong)length));
			}
			}
			int userTypeIndex = (int)(code - 64U);
			if (userTypeIndex >= typeNames.Length)
			{
				return null;
			}
			Bit7String userType = typeNames[userTypeIndex];
			return new DotNetMultiFileResourcesImpl.TypeResData(typeCode, codeSpan, HexSpan.FromBounds(position, endPosition), userType);
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0008573C File Offset: 0x0008393C
		public static DotNetMultiFileResourcesImpl TryRead(HexBufferFile file)
		{
			DotNetMultiFileResourcesImpl result;
			try
			{
				result = DotNetMultiFileResourcesImpl.TryReadCore(file);
			}
			catch (OutOfMemoryException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x00085768 File Offset: 0x00083968
		private static DotNetMultiFileResourcesImpl TryReadCore(HexBufferFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (file.Span.Length < 28)
			{
				return null;
			}
			HexBuffer buffer = file.Buffer;
			HexPosition pos = file.Span.Start;
			if (buffer.ReadUInt32(pos) != 3203386062U)
			{
				return null;
			}
			int resMgrHeaderVersion = buffer.ReadInt32(pos + 4);
			int headerSize = buffer.ReadInt32(pos + 8);
			if (resMgrHeaderVersion < 0 || headerSize < 0)
			{
				return null;
			}
			pos += 12;
			Bit7String? resourceTypeSpan = null;
			Bit7String? resourceSetTypeSpan = null;
			if (resMgrHeaderVersion > 1)
			{
				pos += headerSize;
			}
			else
			{
				resourceTypeSpan = DotNetMultiFileResourcesImpl.ReadBit7String(buffer, ref pos, file.Span.End);
				resourceSetTypeSpan = DotNetMultiFileResourcesImpl.ReadBit7String(buffer, ref pos, file.Span.End);
				if (resourceTypeSpan == null || resourceSetTypeSpan == null)
				{
					return null;
				}
				if (!Regex.IsMatch(Encoding.UTF8.GetString(buffer.ReadBytes(resourceTypeSpan.Value.StringSpan)), "^System\\.Resources\\.ResourceReader,\\s*mscorlib,"))
				{
					return null;
				}
			}
			HexPosition versionPosition = pos;
			if (pos + 12 > file.Span.End)
			{
				return null;
			}
			if (buffer.ReadUInt32(pos) != 2U)
			{
				return null;
			}
			int numResources = buffer.ReadInt32(pos + 4);
			int numTypes = buffer.ReadInt32(pos + 8);
			if (numResources < 0 || numTypes < 0)
			{
				return null;
			}
			pos += 12;
			Bit7String[] typeNames = new Bit7String[numTypes];
			for (int i = 0; i < typeNames.Length; i++)
			{
				Bit7String? info = DotNetMultiFileResourcesImpl.ReadBit7String(buffer, ref pos, file.Span.End);
				if (info == null)
				{
					return null;
				}
				typeNames[i] = info.Value;
			}
			HexPosition start = pos;
			pos = file.AlignUp(pos, 8U);
			HexSpan paddingSpan = HexSpan.FromBounds(start, pos);
			if (pos + (ulong)((long)numResources * 8L) + 4 > file.Span.End)
			{
				return null;
			}
			pos += (ulong)((long)numResources * 8L);
			int dataSectionOffset = buffer.ReadInt32(pos);
			pos += 4;
			if (dataSectionOffset < 0 || dataSectionOffset < pos - file.Span.Start)
			{
				return null;
			}
			if (dataSectionOffset > file.Span.Length)
			{
				return null;
			}
			HexPosition dataSectionPosition = file.Span.Start + dataSectionOffset;
			HexPosition nameSectionPosition = pos;
			return new DotNetMultiFileResourcesImpl(file, resourceTypeSpan, resourceSetTypeSpan, versionPosition, paddingSpan, typeNames, numResources, dataSectionPosition, nameSectionPosition);
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x00085A54 File Offset: 0x00083C54
		private static Bit7String? ReadBit7String(HexBuffer buffer, ref HexPosition position, HexPosition fileEnd)
		{
			HexPosition start = position;
			int? len = DotNetMultiFileResourcesImpl.Read7BitEncodedInt32(buffer, ref position);
			if (len == null)
			{
				return null;
			}
			HexSpan lengthSpan = HexSpan.FromBounds(start, position);
			HexPosition stringEnd = lengthSpan.End + len.Value;
			if (stringEnd > fileEnd)
			{
				return null;
			}
			position = stringEnd;
			return new Bit7String?(new Bit7String(lengthSpan, HexSpan.FromBounds(lengthSpan.End, stringEnd)));
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x00085AE0 File Offset: 0x00083CE0
		private static int? Read7BitEncodedInt32(HexBuffer buffer, ref HexPosition position)
		{
			uint val = 0U;
			int bits = 0;
			for (int i = 0; i < 5; i++)
			{
				HexPosition hexPosition = position;
				position = ++hexPosition;
				byte b = buffer.ReadByte(hexPosition);
				val |= (uint)((uint)(b & 127) << bits);
				if ((b & 128) == 0)
				{
					return new int?((int)val);
				}
				bits += 7;
			}
			return null;
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x00085B48 File Offset: 0x00083D48
		public override ComplexData GetStructure(HexPosition position)
		{
			if (!base.File.Span.Contains(position))
			{
				return null;
			}
			if (this.Header.Span.Span.Contains(position))
			{
				return this.Header;
			}
			DotNetMultiFileResourcesImpl.Data data = this.GetData(position);
			if (data != null)
			{
				return this.GetStructure(data);
			}
			return null;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x00085BA8 File Offset: 0x00083DA8
		private ComplexData GetStructure(DotNetMultiFileResourcesImpl.Data data)
		{
			DotNetMultiFileResourcesImpl.DataKind kind = data.Kind;
			if (kind == DotNetMultiFileResourcesImpl.DataKind.UnicodeNameAndOffset)
			{
				DotNetMultiFileResourcesImpl.UnicodeNameAndOffsetData tdata = (DotNetMultiFileResourcesImpl.UnicodeNameAndOffsetData)data;
				return new MultiResourceUnicodeNameAndOffsetData(this, base.File.Buffer, tdata.Bit7String.LengthSpan, tdata.Bit7String.StringSpan);
			}
			if (kind != DotNetMultiFileResourcesImpl.DataKind.ResourceInfo)
			{
				throw new InvalidOperationException();
			}
			DotNetMultiFileResourcesImpl.ResourceInfo info = ((DotNetMultiFileResourcesImpl.ResourceInfoData)data).Owner;
			DotNetMultiFileResourcesImpl.ResData resData = info.ResData;
			if (resData == null)
			{
				return null;
			}
			HexBufferSpan span = new HexBufferSpan(base.File.Buffer, resData.FullSpan);
			string resName = Encoding.Unicode.GetString(base.File.Buffer.ReadBytes(info.UnicodeName.StringSpan));
			string typeName = null;
			DotNetMultiFileResourcesImpl.TypeResData typeData = resData as DotNetMultiFileResourcesImpl.TypeResData;
			if (typeData != null)
			{
				typeName = Encoding.UTF8.GetString(base.File.Buffer.ReadBytes(typeData.Utf8TypeName.StringSpan));
			}
			MultiResourceInfo resInfo = new MultiResourceInfo(resName, resData.TypeCode, typeName);
			ResourceTypeCode typeCode = resData.TypeCode;
			if (typeCode == ResourceTypeCode.String)
			{
				DotNetMultiFileResourcesImpl.StringResData sdata = (DotNetMultiFileResourcesImpl.StringResData)resData;
				return new MultiResourceStringDataHeaderData(this, resInfo, span, sdata.Utf8StringValue.LengthSpan, sdata.Utf8StringValue.StringSpan);
			}
			if (typeCode - ResourceTypeCode.ByteArray > 1)
			{
				return new MultiResourceSimplDataHeaderData(this, resInfo, span, resData.DataSpan.Start);
			}
			return new MultiResourceArrayDataHeaderData(this, resInfo, span, resData.DataSpan.Start);
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x00085D2C File Offset: 0x00083F2C
		private DotNetMultiFileResourcesImpl.Data GetData(HexPosition position)
		{
			DotNetMultiFileResourcesImpl.Data[] array = this.dataArray;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				DotNetMultiFileResourcesImpl.Data info = array[index];
				if (position < info.Span.Start)
				{
					hi = index - 1;
				}
				else
				{
					if (!(position >= info.Span.End))
					{
						return array[index];
					}
					lo = index + 1;
				}
			}
			return null;
		}

		// Token: 0x04000CB3 RID: 3251
		private readonly DotNetMultiFileResourcesImpl.Data[] dataArray;

		// Token: 0x04000CB4 RID: 3252
		private static readonly string[] tagsNonSerialized = new string[]
		{
			PredefinedBufferFileTags.DotNetMultiFileResource
		};

		// Token: 0x04000CB5 RID: 3253
		private static readonly string[] tagsSerialized = new string[]
		{
			PredefinedBufferFileTags.DotNetMultiFileResource,
			PredefinedBufferFileTags.SerializedData
		};

		// Token: 0x02000A60 RID: 2656
		private enum DataKind
		{
			// Token: 0x04001D44 RID: 7492
			UnicodeNameAndOffset,
			// Token: 0x04001D45 RID: 7493
			ResourceInfo
		}

		// Token: 0x02000A61 RID: 2657
		private abstract class Data
		{
			// Token: 0x1700118B RID: 4491
			// (get) Token: 0x06004313 RID: 17171 RVA: 0x000FA520 File Offset: 0x000F8720
			public DotNetMultiFileResourcesImpl.DataKind Kind { get; }

			// Token: 0x1700118C RID: 4492
			// (get) Token: 0x06004314 RID: 17172 RVA: 0x000FA528 File Offset: 0x000F8728
			public HexSpan Span { get; }

			// Token: 0x06004315 RID: 17173 RVA: 0x000FA530 File Offset: 0x000F8730
			protected Data(DotNetMultiFileResourcesImpl.DataKind kind, HexSpan span)
			{
				this.Kind = kind;
				this.Span = span;
			}
		}

		// Token: 0x02000A62 RID: 2658
		private sealed class UnicodeNameAndOffsetData : DotNetMultiFileResourcesImpl.Data
		{
			// Token: 0x1700118D RID: 4493
			// (get) Token: 0x06004316 RID: 17174 RVA: 0x000FA546 File Offset: 0x000F8746
			public DotNetMultiFileResourcesImpl.ResourceInfo Owner { get; }

			// Token: 0x1700118E RID: 4494
			// (get) Token: 0x06004317 RID: 17175 RVA: 0x000FA54E File Offset: 0x000F874E
			public Bit7String Bit7String { get; }

			// Token: 0x06004318 RID: 17176 RVA: 0x000FA558 File Offset: 0x000F8758
			public UnicodeNameAndOffsetData(DotNetMultiFileResourcesImpl.ResourceInfo owner, Bit7String bit7String) : base(DotNetMultiFileResourcesImpl.DataKind.UnicodeNameAndOffset, HexSpan.FromBounds(bit7String.FullSpan.Start, bit7String.FullSpan.End + 4))
			{
				this.Owner = owner;
				this.Bit7String = bit7String;
			}
		}

		// Token: 0x02000A63 RID: 2659
		private sealed class ResourceInfoData : DotNetMultiFileResourcesImpl.Data
		{
			// Token: 0x1700118F RID: 4495
			// (get) Token: 0x06004319 RID: 17177 RVA: 0x000FA5A8 File Offset: 0x000F87A8
			public DotNetMultiFileResourcesImpl.ResourceInfo Owner { get; }

			// Token: 0x0600431A RID: 17178 RVA: 0x000FA5B0 File Offset: 0x000F87B0
			public ResourceInfoData(DotNetMultiFileResourcesImpl.ResourceInfo owner, HexSpan span) : base(DotNetMultiFileResourcesImpl.DataKind.ResourceInfo, span)
			{
				this.Owner = owner;
			}
		}

		// Token: 0x02000A64 RID: 2660
		private sealed class DataSorter : IComparer<DotNetMultiFileResourcesImpl.Data>
		{
			// Token: 0x0600431B RID: 17179 RVA: 0x000FA5C4 File Offset: 0x000F87C4
			public int Compare([AllowNull] DotNetMultiFileResourcesImpl.Data x, [AllowNull] DotNetMultiFileResourcesImpl.Data y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				int c = x.Span.Start.CompareTo(y.Span.Start);
				if (c != 0)
				{
					return c;
				}
				return x.Span.Length.CompareTo(y.Span.Length);
			}

			// Token: 0x04001D4B RID: 7499
			public static readonly DotNetMultiFileResourcesImpl.DataSorter Instance = new DotNetMultiFileResourcesImpl.DataSorter();
		}

		// Token: 0x02000A65 RID: 2661
		private sealed class ResourceInfo
		{
			// Token: 0x17001190 RID: 4496
			// (get) Token: 0x0600431E RID: 17182 RVA: 0x000FA643 File Offset: 0x000F8843
			public int Index { get; }

			// Token: 0x17001191 RID: 4497
			// (get) Token: 0x0600431F RID: 17183 RVA: 0x000FA64C File Offset: 0x000F884C
			public HexSpan UnicodeNameAndOffsetSpan
			{
				get
				{
					return HexSpan.FromBounds(this.UnicodeName.FullSpan.Start, this.UnicodeName.FullSpan.End + 4);
				}
			}

			// Token: 0x17001192 RID: 4498
			// (get) Token: 0x06004320 RID: 17184 RVA: 0x000FA695 File Offset: 0x000F8895
			public Bit7String UnicodeName { get; }

			// Token: 0x17001193 RID: 4499
			// (get) Token: 0x06004321 RID: 17185 RVA: 0x000FA69D File Offset: 0x000F889D
			public HexPosition DataStart { get; }

			// Token: 0x17001194 RID: 4500
			// (get) Token: 0x06004322 RID: 17186 RVA: 0x000FA6A5 File Offset: 0x000F88A5
			public DotNetMultiFileResourcesImpl.ResData ResData
			{
				get
				{
					return this.resData;
				}
			}

			// Token: 0x06004323 RID: 17187 RVA: 0x000FA6AD File Offset: 0x000F88AD
			public void SetData(DotNetMultiFileResourcesImpl.ResData newData)
			{
				this.resData = newData;
			}

			// Token: 0x06004324 RID: 17188 RVA: 0x000FA6B6 File Offset: 0x000F88B6
			public ResourceInfo(int index, Bit7String unicodeName, HexPosition dataPos)
			{
				this.Index = index;
				this.UnicodeName = unicodeName;
				this.DataStart = dataPos;
			}

			// Token: 0x04001D4F RID: 7503
			private DotNetMultiFileResourcesImpl.ResData resData;
		}

		// Token: 0x02000A66 RID: 2662
		private abstract class ResData
		{
			// Token: 0x17001195 RID: 4501
			// (get) Token: 0x06004325 RID: 17189 RVA: 0x000FA6D4 File Offset: 0x000F88D4
			public HexSpan FullSpan
			{
				get
				{
					return HexSpan.FromBounds(this.CodeSpan.Start, this.DataSpan.End);
				}
			}

			// Token: 0x17001196 RID: 4502
			// (get) Token: 0x06004326 RID: 17190 RVA: 0x000FA702 File Offset: 0x000F8902
			public HexSpan CodeSpan { get; }

			// Token: 0x17001197 RID: 4503
			// (get) Token: 0x06004327 RID: 17191 RVA: 0x000FA70A File Offset: 0x000F890A
			public HexSpan DataSpan { get; }

			// Token: 0x17001198 RID: 4504
			// (get) Token: 0x06004328 RID: 17192 RVA: 0x000FA712 File Offset: 0x000F8912
			public HexSpan NestedFileData { get; }

			// Token: 0x17001199 RID: 4505
			// (get) Token: 0x06004329 RID: 17193 RVA: 0x000FA71A File Offset: 0x000F891A
			public ResourceTypeCode TypeCode { get; }

			// Token: 0x0600432A RID: 17194 RVA: 0x000FA722 File Offset: 0x000F8922
			protected ResData(ResourceTypeCode typeCode, HexSpan codeSpan, HexSpan dataSpan, HexSpan nestedFileData)
			{
				this.CodeSpan = codeSpan;
				this.DataSpan = dataSpan;
				this.TypeCode = typeCode;
				this.NestedFileData = nestedFileData;
			}
		}

		// Token: 0x02000A67 RID: 2663
		private sealed class SimpleResData : DotNetMultiFileResourcesImpl.ResData
		{
			// Token: 0x0600432B RID: 17195 RVA: 0x000FA747 File Offset: 0x000F8947
			public SimpleResData(ResourceTypeCode typeCode, HexSpan codeSpan, HexPosition position, uint length) : base(typeCode, codeSpan, new HexSpan(position, (ulong)length), new HexSpan(position, (ulong)length))
			{
			}
		}

		// Token: 0x02000A68 RID: 2664
		private sealed class StringResData : DotNetMultiFileResourcesImpl.ResData
		{
			// Token: 0x1700119A RID: 4506
			// (get) Token: 0x0600432C RID: 17196 RVA: 0x000FA763 File Offset: 0x000F8963
			public Bit7String Utf8StringValue { get; }

			// Token: 0x0600432D RID: 17197 RVA: 0x000FA76B File Offset: 0x000F896B
			public StringResData(ResourceTypeCode typeCode, HexSpan codeSpan, HexSpan dataSpan, Bit7String utf8StringValue) : base(typeCode, codeSpan, dataSpan, utf8StringValue.StringSpan)
			{
				this.Utf8StringValue = utf8StringValue;
			}
		}

		// Token: 0x02000A69 RID: 2665
		private sealed class ArrayResData : DotNetMultiFileResourcesImpl.ResData
		{
			// Token: 0x0600432E RID: 17198 RVA: 0x000FA785 File Offset: 0x000F8985
			public ArrayResData(ResourceTypeCode typeCode, HexSpan codeSpan, HexSpan dataSpan, HexSpan nestedFileData) : base(typeCode, codeSpan, dataSpan, nestedFileData)
			{
			}
		}

		// Token: 0x02000A6A RID: 2666
		private sealed class TypeResData : DotNetMultiFileResourcesImpl.ResData
		{
			// Token: 0x1700119B RID: 4507
			// (get) Token: 0x0600432F RID: 17199 RVA: 0x000FA792 File Offset: 0x000F8992
			public Bit7String Utf8TypeName { get; }

			// Token: 0x06004330 RID: 17200 RVA: 0x000FA79A File Offset: 0x000F899A
			public TypeResData(ResourceTypeCode typeCode, HexSpan codeSpan, HexSpan dataSpan, Bit7String utf8TypeName) : base(typeCode, codeSpan, dataSpan, dataSpan)
			{
				this.Utf8TypeName = utf8TypeName;
			}
		}
	}
}
