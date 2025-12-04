using System;
using System.Collections.Generic;
using System.Text;
using dnlib.IO;
using dnlib.PE;
using dnlib.W32Resources;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B7 RID: 439
	public sealed class Win32ResourcesChunk : IReuseChunk, IChunk
	{
		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x0004B520 File Offset: 0x00049720
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x0004B528 File Offset: 0x00049728
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0004B530 File Offset: 0x00049730
		public Win32ResourcesChunk(Win32Resources win32Resources)
		{
			this.win32Resources = win32Resources;
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0004B5A8 File Offset: 0x000497A8
		public bool GetFileOffsetAndRvaOf(ResourceDirectoryEntry dirEntry, out FileOffset fileOffset, out RVA rva)
		{
			ResourceDirectory resourceDirectory = dirEntry as ResourceDirectory;
			if (resourceDirectory != null)
			{
				return this.GetFileOffsetAndRvaOf(resourceDirectory, out fileOffset, out rva);
			}
			ResourceData resourceData = dirEntry as ResourceData;
			if (resourceData != null)
			{
				return this.GetFileOffsetAndRvaOf(resourceData, out fileOffset, out rva);
			}
			fileOffset = (FileOffset)0U;
			rva = (RVA)0U;
			return false;
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0004B5E4 File Offset: 0x000497E4
		public FileOffset GetFileOffset(ResourceDirectoryEntry dirEntry)
		{
			FileOffset result;
			RVA rva;
			this.GetFileOffsetAndRvaOf(dirEntry, out result, out rva);
			return result;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0004B600 File Offset: 0x00049800
		public RVA GetRVA(ResourceDirectoryEntry dirEntry)
		{
			FileOffset fileOffset;
			RVA result;
			this.GetFileOffsetAndRvaOf(dirEntry, out fileOffset, out result);
			return result;
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0004B61C File Offset: 0x0004981C
		public bool GetFileOffsetAndRvaOf(ResourceDirectory dir, out FileOffset fileOffset, out RVA rva)
		{
			uint num;
			if (dir == null || !this.dirDict.TryGetValue(dir, out num))
			{
				fileOffset = (FileOffset)0U;
				rva = (RVA)0U;
				return false;
			}
			fileOffset = this.offset + num;
			rva = this.rva + num;
			return true;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0004B65C File Offset: 0x0004985C
		public FileOffset GetFileOffset(ResourceDirectory dir)
		{
			FileOffset result;
			RVA rva;
			this.GetFileOffsetAndRvaOf(dir, out result, out rva);
			return result;
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x0004B678 File Offset: 0x00049878
		public RVA GetRVA(ResourceDirectory dir)
		{
			FileOffset fileOffset;
			RVA result;
			this.GetFileOffsetAndRvaOf(dir, out fileOffset, out result);
			return result;
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0004B694 File Offset: 0x00049894
		public bool GetFileOffsetAndRvaOf(ResourceData dataHeader, out FileOffset fileOffset, out RVA rva)
		{
			uint num;
			if (dataHeader == null || !this.dataHeaderDict.TryGetValue(dataHeader, out num))
			{
				fileOffset = (FileOffset)0U;
				rva = (RVA)0U;
				return false;
			}
			fileOffset = this.offset + num;
			rva = this.rva + num;
			return true;
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0004B6D4 File Offset: 0x000498D4
		public FileOffset GetFileOffset(ResourceData dataHeader)
		{
			FileOffset result;
			RVA rva;
			this.GetFileOffsetAndRvaOf(dataHeader, out result, out rva);
			return result;
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0004B6F0 File Offset: 0x000498F0
		public RVA GetRVA(ResourceData dataHeader)
		{
			FileOffset fileOffset;
			RVA result;
			this.GetFileOffsetAndRvaOf(dataHeader, out fileOffset, out result);
			return result;
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0004B70C File Offset: 0x0004990C
		public bool GetFileOffsetAndRvaOf(string name, out FileOffset fileOffset, out RVA rva)
		{
			uint num;
			if (name == null || !this.stringsDict.TryGetValue(name, out num))
			{
				fileOffset = (FileOffset)0U;
				rva = (RVA)0U;
				return false;
			}
			fileOffset = this.offset + num;
			rva = this.rva + num;
			return true;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0004B74C File Offset: 0x0004994C
		public FileOffset GetFileOffset(string name)
		{
			FileOffset result;
			RVA rva;
			this.GetFileOffsetAndRvaOf(name, out result, out rva);
			return result;
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x0004B768 File Offset: 0x00049968
		public RVA GetRVA(string name)
		{
			FileOffset fileOffset;
			RVA result;
			this.GetFileOffsetAndRvaOf(name, out fileOffset, out result);
			return result;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0004B782 File Offset: 0x00049982
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			if (this.rva == (RVA)0U)
			{
				throw new InvalidOperationException();
			}
			return this.length <= origSize;
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0004B7A0 File Offset: 0x000499A0
		internal bool CheckValidOffset(FileOffset offset)
		{
			string text;
			Win32ResourcesChunk.GetMaxAlignment(offset, out text);
			return text == null;
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x0004B7BC File Offset: 0x000499BC
		private static uint GetMaxAlignment(FileOffset offset, out string error)
		{
			error = null;
			uint num = 1U;
			num = Math.Max(num, 4U);
			num = Math.Max(num, 4U);
			num = Math.Max(num, 2U);
			num = Math.Max(num, 4U);
			if ((offset & (FileOffset)(num - 1U)) != (FileOffset)0U)
			{
				error = string.Format("Win32 resources section isn't {0}-byte aligned", num);
			}
			else if (num > 8U)
			{
				error = "maxAlignment > DEFAULT_WIN32_RESOURCES_ALIGNMENT";
			}
			return num;
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0004B818 File Offset: 0x00049A18
		public void SetOffset(FileOffset offset, RVA rva)
		{
			bool flag = this.offset == (FileOffset)0U;
			this.offset = offset;
			this.rva = rva;
			if (this.win32Resources == null)
			{
				return;
			}
			if (!flag)
			{
				this.dirDict.Clear();
				this.dirList.Clear();
				this.dataHeaderDict.Clear();
				this.dataHeaderList.Clear();
				this.stringsDict.Clear();
				this.stringsList.Clear();
				this.dataDict.Clear();
				this.dataList.Clear();
			}
			this.FindDirectoryEntries();
			uint num = 0U;
			string text;
			Win32ResourcesChunk.GetMaxAlignment(offset, out text);
			if (text != null)
			{
				throw new ModuleWriterException(text);
			}
			foreach (ResourceDirectory resourceDirectory in this.dirList)
			{
				num = Utils.AlignUp(num, 4U);
				this.dirDict[resourceDirectory] = num;
				if (resourceDirectory != this.dirList[0])
				{
					this.AddString(resourceDirectory.Name);
				}
				num += (uint)(16 + (resourceDirectory.Directories.Count + resourceDirectory.Data.Count) * 8);
			}
			foreach (ResourceData resourceData in this.dataHeaderList)
			{
				num = Utils.AlignUp(num, 4U);
				this.dataHeaderDict[resourceData] = num;
				this.AddString(resourceData.Name);
				this.AddData(resourceData);
				num += 16U;
			}
			foreach (string text2 in this.stringsList)
			{
				num = Utils.AlignUp(num, 2U);
				this.stringsDict[text2] = num;
				num += (uint)(2 + text2.Length * 2);
			}
			foreach (ResourceData resourceData2 in this.dataList)
			{
				num = Utils.AlignUp(num, 4U);
				this.dataDict[resourceData2] = num;
				num += resourceData2.CreateReader().Length;
			}
			this.length = num;
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x0004BA8C File Offset: 0x00049C8C
		private void AddData(ResourceData data)
		{
			if (this.dataDict.ContainsKey(data))
			{
				return;
			}
			this.dataList.Add(data);
			this.dataDict.Add(data, 0U);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0004BAB8 File Offset: 0x00049CB8
		private void AddString(ResourceName name)
		{
			if (!name.HasName || this.stringsDict.ContainsKey(name.Name))
			{
				return;
			}
			this.stringsList.Add(name.Name);
			this.stringsDict.Add(name.Name, 0U);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0004BB08 File Offset: 0x00049D08
		private void FindDirectoryEntries()
		{
			this.FindDirectoryEntries(this.win32Resources.Root);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0004BB1C File Offset: 0x00049D1C
		private void FindDirectoryEntries(ResourceDirectory dir)
		{
			if (this.dirDict.ContainsKey(dir))
			{
				return;
			}
			this.dirList.Add(dir);
			this.dirDict[dir] = 0U;
			IList<ResourceDirectory> directories = dir.Directories;
			int count = directories.Count;
			for (int i = 0; i < count; i++)
			{
				this.FindDirectoryEntries(directories[i]);
			}
			IList<ResourceData> data = dir.Data;
			count = data.Count;
			for (int j = 0; j < count; j++)
			{
				ResourceData resourceData = data[j];
				if (!this.dataHeaderDict.ContainsKey(resourceData))
				{
					this.dataHeaderList.Add(resourceData);
					this.dataHeaderDict[resourceData] = 0U;
				}
			}
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0004BBCA File Offset: 0x00049DCA
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0004BBD2 File Offset: 0x00049DD2
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0004BBDC File Offset: 0x00049DDC
		public void WriteTo(DataWriter writer)
		{
			uint num = 0U;
			foreach (ResourceDirectory resourceDirectory in this.dirList)
			{
				uint num2 = Utils.AlignUp(num, 4U) - num;
				writer.WriteZeroes((int)num2);
				num += num2;
				if (this.dirDict[resourceDirectory] != num)
				{
					throw new ModuleWriterException("Invalid Win32 resource directory offset");
				}
				num += this.WriteTo(writer, resourceDirectory);
			}
			foreach (ResourceData resourceData in this.dataHeaderList)
			{
				uint num3 = Utils.AlignUp(num, 4U) - num;
				writer.WriteZeroes((int)num3);
				num += num3;
				if (this.dataHeaderDict[resourceData] != num)
				{
					throw new ModuleWriterException("Invalid Win32 resource data header offset");
				}
				num += this.WriteTo(writer, resourceData);
			}
			foreach (string text in this.stringsList)
			{
				uint num4 = Utils.AlignUp(num, 2U) - num;
				writer.WriteZeroes((int)num4);
				num += num4;
				if (this.stringsDict[text] != num)
				{
					throw new ModuleWriterException("Invalid Win32 resource string offset");
				}
				byte[] bytes = Encoding.Unicode.GetBytes(text);
				if (bytes.Length / 2 > 65535)
				{
					throw new ModuleWriterException("Win32 resource entry name is too long");
				}
				writer.WriteUInt16((ushort)(bytes.Length / 2));
				writer.WriteBytes(bytes);
				num += (uint)(2 + bytes.Length);
			}
			byte[] dataBuffer = new byte[8192];
			foreach (ResourceData resourceData2 in this.dataList)
			{
				uint num5 = Utils.AlignUp(num, 4U) - num;
				writer.WriteZeroes((int)num5);
				num += num5;
				if (this.dataDict[resourceData2] != num)
				{
					throw new ModuleWriterException("Invalid Win32 resource data offset");
				}
				DataReader dataReader = resourceData2.CreateReader();
				num += dataReader.BytesLeft;
				dataReader.CopyTo(writer, dataBuffer);
			}
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0004BE34 File Offset: 0x0004A034
		private uint WriteTo(DataWriter writer, ResourceDirectory dir)
		{
			writer.WriteUInt32(dir.Characteristics);
			writer.WriteUInt32(dir.TimeDateStamp);
			writer.WriteUInt16(dir.MajorVersion);
			writer.WriteUInt16(dir.MinorVersion);
			List<ResourceDirectoryEntry> list;
			List<ResourceDirectoryEntry> list2;
			Win32ResourcesChunk.GetNamedAndIds(dir, out list, out list2);
			if (list.Count > 65535 || list2.Count > 65535)
			{
				throw new ModuleWriterException("Too many named/id Win32 resource entries");
			}
			writer.WriteUInt16((ushort)list.Count);
			writer.WriteUInt16((ushort)list2.Count);
			list.Sort((ResourceDirectoryEntry a, ResourceDirectoryEntry b) => a.Name.Name.ToUpperInvariant().CompareTo(b.Name.Name.ToUpperInvariant()));
			list2.Sort((ResourceDirectoryEntry a, ResourceDirectoryEntry b) => a.Name.Id.CompareTo(b.Name.Id));
			foreach (ResourceDirectoryEntry resourceDirectoryEntry in list)
			{
				writer.WriteUInt32(2147483648U | this.stringsDict[resourceDirectoryEntry.Name.Name]);
				writer.WriteUInt32(this.GetDirectoryEntryOffset(resourceDirectoryEntry));
			}
			foreach (ResourceDirectoryEntry resourceDirectoryEntry2 in list2)
			{
				writer.WriteInt32(resourceDirectoryEntry2.Name.Id);
				writer.WriteUInt32(this.GetDirectoryEntryOffset(resourceDirectoryEntry2));
			}
			return (uint)(16 + (list.Count + list2.Count) * 8);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0004BFE0 File Offset: 0x0004A1E0
		private uint GetDirectoryEntryOffset(ResourceDirectoryEntry e)
		{
			if (e is ResourceData)
			{
				return this.dataHeaderDict[(ResourceData)e];
			}
			return 2147483648U | this.dirDict[(ResourceDirectory)e];
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0004C014 File Offset: 0x0004A214
		private static void GetNamedAndIds(ResourceDirectory dir, out List<ResourceDirectoryEntry> named, out List<ResourceDirectoryEntry> ids)
		{
			named = new List<ResourceDirectoryEntry>();
			ids = new List<ResourceDirectoryEntry>();
			IList<ResourceDirectory> directories = dir.Directories;
			int count = directories.Count;
			for (int i = 0; i < count; i++)
			{
				ResourceDirectory resourceDirectory = directories[i];
				if (resourceDirectory.Name.HasId)
				{
					ids.Add(resourceDirectory);
				}
				else
				{
					named.Add(resourceDirectory);
				}
			}
			IList<ResourceData> data = dir.Data;
			count = data.Count;
			for (int j = 0; j < count; j++)
			{
				ResourceData resourceData = data[j];
				if (resourceData.Name.HasId)
				{
					ids.Add(resourceData);
				}
				else
				{
					named.Add(resourceData);
				}
			}
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0004C0C8 File Offset: 0x0004A2C8
		private uint WriteTo(DataWriter writer, ResourceData dataHeader)
		{
			writer.WriteUInt32((uint)(this.rva + this.dataDict[dataHeader]));
			writer.WriteUInt32(dataHeader.CreateReader().Length);
			writer.WriteUInt32(dataHeader.CodePage);
			writer.WriteUInt32(dataHeader.Reserved);
			return 16U;
		}

		// Token: 0x04000869 RID: 2153
		private readonly Win32Resources win32Resources;

		// Token: 0x0400086A RID: 2154
		private FileOffset offset;

		// Token: 0x0400086B RID: 2155
		private RVA rva;

		// Token: 0x0400086C RID: 2156
		private uint length;

		// Token: 0x0400086D RID: 2157
		private readonly Dictionary<ResourceDirectory, uint> dirDict = new Dictionary<ResourceDirectory, uint>();

		// Token: 0x0400086E RID: 2158
		private readonly List<ResourceDirectory> dirList = new List<ResourceDirectory>();

		// Token: 0x0400086F RID: 2159
		private readonly Dictionary<ResourceData, uint> dataHeaderDict = new Dictionary<ResourceData, uint>();

		// Token: 0x04000870 RID: 2160
		private readonly List<ResourceData> dataHeaderList = new List<ResourceData>();

		// Token: 0x04000871 RID: 2161
		private readonly Dictionary<string, uint> stringsDict = new Dictionary<string, uint>(StringComparer.Ordinal);

		// Token: 0x04000872 RID: 2162
		private readonly List<string> stringsList = new List<string>();

		// Token: 0x04000873 RID: 2163
		private readonly Dictionary<ResourceData, uint> dataDict = new Dictionary<ResourceData, uint>();

		// Token: 0x04000874 RID: 2164
		private readonly List<ResourceData> dataList = new List<ResourceData>();

		// Token: 0x04000875 RID: 2165
		private const uint RESOURCE_DIR_ALIGNMENT = 4U;

		// Token: 0x04000876 RID: 2166
		private const uint RESOURCE_DATA_HEADER_ALIGNMENT = 4U;

		// Token: 0x04000877 RID: 2167
		private const uint RESOURCE_STRING_ALIGNMENT = 2U;

		// Token: 0x04000878 RID: 2168
		private const uint RESOURCE_DATA_ALIGNMENT = 4U;
	}
}
