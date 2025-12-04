using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001C2 RID: 450
	public sealed class ResourceWriter
	{
		// Token: 0x06001857 RID: 6231 RVA: 0x0004D0B1 File Offset: 0x0004B2B1
		private ResourceWriter(ModuleDef module, Stream stream, ResourceElementSet resources)
		{
			this.module = module;
			this.typeCreator = new ResourceDataFactory(module);
			this.writer = new BinaryWriter(stream);
			this.resources = resources;
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0004D0EA File Offset: 0x0004B2EA
		public static void Write(ModuleDef module, Stream stream, ResourceElementSet resources)
		{
			new ResourceWriter(module, stream, resources).Write();
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0004D0FC File Offset: 0x0004B2FC
		private void Write()
		{
			this.InitializeUserTypes();
			this.writer.Write(3203386062U);
			this.writer.Write(1);
			this.WriteReaderType();
			this.writer.Write(2);
			this.writer.Write(this.resources.Count);
			this.writer.Write(this.typeCreator.Count);
			foreach (UserResourceType userResourceType in this.typeCreator.GetSortedTypes())
			{
				this.writer.Write(userResourceType.Name);
			}
			int num = 8 - ((int)this.writer.BaseStream.Position & 7);
			if (num != 8)
			{
				for (int i = 0; i < num; i++)
				{
					this.writer.Write(88);
				}
			}
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
			MemoryStream memoryStream2 = new MemoryStream();
			BinaryWriter binaryWriter2 = new BinaryWriter(memoryStream2);
			int[] array = new int[this.resources.Count];
			int[] array2 = new int[this.resources.Count];
			BinaryFormatter formatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.File | StreamingContextStates.Persistence));
			int num2 = 0;
			foreach (ResourceElement resourceElement in this.resources.ResourceElements)
			{
				array2[num2] = (int)binaryWriter.BaseStream.Position;
				array[num2] = (int)ResourceWriter.Hash(resourceElement.Name);
				num2++;
				binaryWriter.Write(resourceElement.Name);
				binaryWriter.Write((int)binaryWriter2.BaseStream.Position);
				this.WriteData(binaryWriter2, resourceElement, formatter);
			}
			Array.Sort<int, int>(array, array2);
			foreach (int value in array)
			{
				this.writer.Write(value);
			}
			foreach (int value2 in array2)
			{
				this.writer.Write(value2);
			}
			this.writer.Write((int)this.writer.BaseStream.Position + (int)memoryStream.Length + 4);
			this.writer.Write(memoryStream.ToArray());
			this.writer.Write(memoryStream2.ToArray());
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0004D38C File Offset: 0x0004B58C
		private void WriteData(BinaryWriter writer, ResourceElement info, IFormatter formatter)
		{
			ResourceTypeCode resourceType = this.GetResourceType(info.ResourceData);
			ResourceWriter.WriteUInt32(writer, (uint)resourceType);
			info.ResourceData.WriteData(writer, formatter);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0004D3BA File Offset: 0x0004B5BA
		private static void WriteUInt32(BinaryWriter writer, uint value)
		{
			while (value >= 128U)
			{
				writer.Write((byte)(value | 128U));
				value >>= 7;
			}
			writer.Write((byte)value);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0004D3E4 File Offset: 0x0004B5E4
		private ResourceTypeCode GetResourceType(IResourceData data)
		{
			if (data is BuiltInResourceData)
			{
				return data.Code;
			}
			UserResourceData key = (UserResourceData)data;
			return this.dataToNewType[key].Code;
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0004D418 File Offset: 0x0004B618
		private static uint Hash(string key)
		{
			uint num = 5381U;
			foreach (char c in key)
			{
				num = ((num << 5) + num ^ (uint)c);
			}
			return num;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0004D450 File Offset: 0x0004B650
		private void InitializeUserTypes()
		{
			foreach (ResourceElement resourceElement in this.resources.ResourceElements)
			{
				UserResourceData userResourceData = resourceElement.ResourceData as UserResourceData;
				if (userResourceData != null)
				{
					UserResourceType value = this.typeCreator.CreateUserResourceType(userResourceData.TypeName);
					this.dataToNewType[userResourceData] = value;
				}
			}
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0004D4C8 File Offset: 0x0004B6C8
		private void WriteReaderType()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			string mscorlibFullname = this.GetMscorlibFullname();
			binaryWriter.Write("System.Resources.ResourceReader, " + mscorlibFullname);
			binaryWriter.Write("System.Resources.RuntimeResourceSet");
			this.writer.Write((int)memoryStream.Position);
			this.writer.Write(memoryStream.ToArray());
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0004D526 File Offset: 0x0004B726
		private string GetMscorlibFullname()
		{
			if (this.module.CorLibTypes.AssemblyRef.Name == "mscorlib")
			{
				return this.module.CorLibTypes.AssemblyRef.FullName;
			}
			return "mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
		}

		// Token: 0x0400089D RID: 2205
		private ModuleDef module;

		// Token: 0x0400089E RID: 2206
		private BinaryWriter writer;

		// Token: 0x0400089F RID: 2207
		private ResourceElementSet resources;

		// Token: 0x040008A0 RID: 2208
		private ResourceDataFactory typeCreator;

		// Token: 0x040008A1 RID: 2209
		private Dictionary<UserResourceData, UserResourceType> dataToNewType = new Dictionary<UserResourceData, UserResourceType>();
	}
}
