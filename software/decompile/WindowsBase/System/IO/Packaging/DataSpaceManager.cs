using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using MS.Internal.IO.Packaging;
using MS.Internal.IO.Packaging.CompoundFile;
using MS.Internal.WindowsBase;

namespace System.IO.Packaging
{
	// Token: 0x02000110 RID: 272
	internal class DataSpaceManager
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x00043618 File Offset: 0x00041C18
		static DataSpaceManager()
		{
			DataSpaceManager._transformLookupTable[RightsManagementEncryptionTransform.ClassTransformIdentifier] = "System.IO.Packaging.RightsManagementEncryptionTransform";
			DataSpaceManager._transformLookupTable[CompressionTransform.ClassTransformIdentifier] = "System.IO.Packaging.CompressionTransform";
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0004368C File Offset: 0x00041C8C
		internal DataSpaceManager(StorageRoot containerInstance)
		{
			this._associatedStorage = containerInstance;
			StorageInfo storageInfo = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
			this._dataSpaceMap = new SortedList();
			this._mapTableHeaderPreservation = Array.Empty<byte>();
			this._dataSpaceDefinitions = new Hashtable(ContainerUtilities.StringCaseInsensitiveComparer);
			this._transformDefinitions = new Hashtable(ContainerUtilities.StringCaseInsensitiveComparer);
			this._transformedStreams = new ArrayList();
			if (storageInfo.Exists)
			{
				this.ReadDataSpaceMap();
				this.ReadDataSpaceDefinitions();
				this.ReadTransformDefinitions();
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00043710 File Offset: 0x00041D10
		internal int Count
		{
			get
			{
				this.CheckDisposedStatus();
				return this._dataSpaceMap.Count;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00043724 File Offset: 0x00041D24
		private bool DirtyFlag
		{
			get
			{
				if (this._dirtyFlag)
				{
					return true;
				}
				foreach (object obj in this._transformDefinitions.Keys)
				{
					string transformLabel = (string)obj;
					if (((DataSpaceManager.DirtyStateTrackingStream)this.GetTransformInstanceOf(transformLabel).transformPrimaryStream).DirtyFlag)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x000437A4 File Offset: 0x00041DA4
		public void Dispose()
		{
			this.CheckDisposedStatus();
			foreach (object obj in this._transformedStreams)
			{
				StreamWithDictionary streamWithDictionary = (StreamWithDictionary)obj;
				if (!streamWithDictionary.Disposed)
				{
					streamWithDictionary.Flush();
				}
			}
			this._transformedStreams.Clear();
			foreach (object obj2 in this._transformDefinitions.Values)
			{
				IDataTransform transformReference = ((DataSpaceManager.TransformInstance)obj2).transformReference;
				if (transformReference != null && transformReference is IDisposable)
				{
					((IDisposable)transformReference).Dispose();
				}
			}
			if (FileAccess.Read != this._associatedStorage.OpenAccess && this.DirtyFlag)
			{
				this.WriteDataSpaceMap();
				this.WriteDataSpaceDefinitions();
				this.WriteTransformDefinitions();
			}
			this._dataSpaceMap = null;
			this._dataSpaceDefinitions = null;
			this._transformDefinitions = null;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x000438B4 File Offset: 0x00041EB4
		internal void RemoveContainerFromDataSpaceMap(CompoundFileReference target)
		{
			this.CheckDisposedStatus();
			if (this._dataSpaceMap.Contains(target))
			{
				this._dataSpaceMap.Remove(target);
				this._dirtyFlag = true;
			}
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000438DD File Offset: 0x00041EDD
		internal void CheckDisposedStatus()
		{
			this._associatedStorage.CheckRootDisposedStatus();
			if (this._dataSpaceMap == null)
			{
				throw new ObjectDisposedException(null, SR.Get("DataSpaceManagerDisposed"));
			}
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00043904 File Offset: 0x00041F04
		internal void DefineDataSpace(string[] transformStack, string newDataSpaceLabel)
		{
			this.CheckDisposedStatus();
			if (transformStack == null || transformStack.Length == 0)
			{
				throw new ArgumentException(SR.Get("TransformStackValid"));
			}
			ContainerUtilities.CheckStringAgainstNullAndEmpty(newDataSpaceLabel, "newDataSpaceLabel");
			ContainerUtilities.CheckStringAgainstReservedName(newDataSpaceLabel, "newDataSpaceLabel");
			if (this.DataSpaceIsDefined(newDataSpaceLabel))
			{
				throw new ArgumentException(SR.Get("DataSpaceLabelInUse"));
			}
			foreach (string text in transformStack)
			{
				ContainerUtilities.CheckStringAgainstNullAndEmpty(text, "Transform label");
				if (!this.TransformLabelIsDefined(text))
				{
					throw new ArgumentException(SR.Get("TransformLabelUndefined"));
				}
			}
			this.SetDataSpaceDefinition(newDataSpaceLabel, new DataSpaceManager.DataSpaceDefinition(new ArrayList(transformStack), null));
			this._dirtyFlag = true;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x000439AF File Offset: 0x00041FAF
		internal bool DataSpaceIsDefined(string dataSpaceLabel)
		{
			ContainerUtilities.CheckStringAgainstNullAndEmpty(dataSpaceLabel, "dataSpaceLabel");
			return this._dataSpaceDefinitions.Contains(dataSpaceLabel);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x000439C8 File Offset: 0x00041FC8
		private void SetDataSpaceDefinition(string dataSpaceLabel, DataSpaceManager.DataSpaceDefinition definition)
		{
			this._dataSpaceDefinitions[dataSpaceLabel] = definition;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x000439DC File Offset: 0x00041FDC
		private DataSpaceManager.DataSpaceDefinition GetDataSpaceDefinition(string dataSpaceLabel)
		{
			return (DataSpaceManager.DataSpaceDefinition)this._dataSpaceDefinitions[dataSpaceLabel];
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000439EF File Offset: 0x00041FEF
		internal string DataSpaceOf(CompoundFileReference target)
		{
			if (this._dataSpaceMap.Contains(target))
			{
				return (string)this._dataSpaceMap[target];
			}
			return null;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00043A14 File Offset: 0x00042014
		internal List<IDataTransform> GetTransformsForStreamInfo(StreamInfo streamInfo)
		{
			string text = this.DataSpaceOf(streamInfo.StreamReference);
			if (text == null)
			{
				return new List<IDataTransform>(0);
			}
			ArrayList transformStack = this.GetDataSpaceDefinition(text).TransformStack;
			List<IDataTransform> list = new List<IDataTransform>(transformStack.Count);
			for (int i = 0; i < transformStack.Count; i++)
			{
				list.Add(this.GetTransformFromName(transformStack[i] as string));
			}
			return list;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00043A84 File Offset: 0x00042084
		internal string DefineDataSpace(string[] transformStack)
		{
			this.CheckDisposedStatus();
			long num = DateTime.Now.ToFileTime();
			string text = num.ToString(CultureInfo.InvariantCulture);
			while (this.DataSpaceIsDefined(text))
			{
				num += 1L;
				text = num.ToString(CultureInfo.InvariantCulture);
			}
			this.DefineDataSpace(transformStack, text);
			return text;
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00043AD8 File Offset: 0x000420D8
		private IDataTransform InstantiateDataTransformObject(int transformClassType, string transformClassName, TransformEnvironment transformEnvironment)
		{
			if (transformClassType != 1)
			{
				throw new NotSupportedException(SR.Get("TransformTypeUnsupported"));
			}
			object obj;
			if (((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(transformClassName, RightsManagementEncryptionTransform.ClassTransformIdentifier))
			{
				obj = new RightsManagementEncryptionTransform(transformEnvironment);
			}
			else
			{
				if (!((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(transformClassName, CompressionTransform.ClassTransformIdentifier))
				{
					throw new ArgumentException(SR.Get("TransformLabelUndefined"));
				}
				obj = new CompressionTransform(transformEnvironment);
			}
			if (obj == null)
			{
				return null;
			}
			if (!(obj is IDataTransform))
			{
				throw new ArgumentException(SR.Get("TransformObjectImplementIDataTransform"));
			}
			return (IDataTransform)obj;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00043B64 File Offset: 0x00042164
		internal bool TransformLabelIsDefined(string transformLabel)
		{
			return this._transformDefinitions.Contains(transformLabel);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00043B72 File Offset: 0x00042172
		private void SetTransformDefinition(string transformLabel, DataSpaceManager.TransformInstance definition)
		{
			this._transformDefinitions[transformLabel] = definition;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00043B81 File Offset: 0x00042181
		private DataSpaceManager.TransformInstance GetTransformInstanceOf(string transformLabel)
		{
			return this._transformDefinitions[transformLabel] as DataSpaceManager.TransformInstance;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00043B94 File Offset: 0x00042194
		internal Stream GetPrimaryInstanceStreamOf(string transformLabel)
		{
			DataSpaceManager.TransformInstance transformInstanceOf = this.GetTransformInstanceOf(transformLabel);
			if (transformInstanceOf.transformPrimaryStream == null)
			{
				if (this._associatedStorage.OpenAccess == FileAccess.Read)
				{
					transformInstanceOf.transformPrimaryStream = new DataSpaceManager.DirtyStateTrackingStream(new MemoryStream(new byte[0], false));
				}
				else
				{
					transformInstanceOf.transformPrimaryStream = new DataSpaceManager.DirtyStateTrackingStream(new MemoryStream());
				}
			}
			return transformInstanceOf.transformPrimaryStream;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00043BF0 File Offset: 0x000421F0
		internal StorageInfo GetInstanceDataStorageOf(string transformLabel)
		{
			DataSpaceManager.TransformInstance transformInstanceOf = this.GetTransformInstanceOf(transformLabel);
			if (transformInstanceOf.transformStorage == null)
			{
				StorageInfo storageInfo = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
				if (!storageInfo.Exists)
				{
					storageInfo.Create();
				}
				StorageInfo storageInfo2 = new StorageInfo(storageInfo, "TransformInfo");
				if (!storageInfo2.Exists)
				{
					storageInfo2.Create();
				}
				transformInstanceOf.transformStorage = new StorageInfo(storageInfo2, transformLabel);
			}
			return transformInstanceOf.transformStorage;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00043C5C File Offset: 0x0004225C
		internal IDataTransform GetTransformFromName(string transformLabel)
		{
			DataSpaceManager.TransformInstance transformInstance = this._transformDefinitions[transformLabel] as DataSpaceManager.TransformInstance;
			if (transformInstance == null)
			{
				return null;
			}
			IDataTransform dataTransform = transformInstance.transformReference;
			if (dataTransform == null)
			{
				TransformEnvironment transformEnvironment = new TransformEnvironment(this, transformLabel);
				dataTransform = this.InstantiateDataTransformObject(transformInstance.ClassType, transformInstance.typeName, transformEnvironment);
				transformInstance.transformReference = dataTransform;
			}
			return dataTransform;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00043CB0 File Offset: 0x000422B0
		internal void DefineTransform(string transformClassName, string newTransformLabel)
		{
			this.CheckDisposedStatus();
			ContainerUtilities.CheckStringAgainstNullAndEmpty(transformClassName, "Transform identifier name");
			ContainerUtilities.CheckStringAgainstNullAndEmpty(newTransformLabel, "Transform label");
			ContainerUtilities.CheckStringAgainstReservedName(newTransformLabel, "Transform label");
			if (this.TransformLabelIsDefined(newTransformLabel))
			{
				throw new ArgumentException(SR.Get("TransformLabelInUse"));
			}
			TransformEnvironment transformEnvironment = new TransformEnvironment(this, newTransformLabel);
			DataSpaceManager.TransformInstance transformInstance = new DataSpaceManager.TransformInstance(1, transformClassName, null, transformEnvironment);
			this.SetTransformDefinition(newTransformLabel, transformInstance);
			IDataTransform dataTransform = this.InstantiateDataTransformObject(1, transformClassName, transformEnvironment);
			transformInstance.transformReference = dataTransform;
			if (!dataTransform.IsReady)
			{
				this.CallTransformInitializers(new TransformInitializationEventArgs(dataTransform, null, null, newTransformLabel));
			}
			this._dirtyFlag = true;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00043D48 File Offset: 0x00042348
		internal string DefineTransform(string transformClassName)
		{
			this.CheckDisposedStatus();
			long num = DateTime.Now.ToFileTime();
			string text = num.ToString(CultureInfo.InvariantCulture);
			while (this.TransformLabelIsDefined(text))
			{
				num += 1L;
				text = num.ToString(CultureInfo.InvariantCulture);
			}
			this.DefineTransform(transformClassName, text);
			return text;
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060008F9 RID: 2297 RVA: 0x00043D9C File Offset: 0x0004239C
		// (remove) Token: 0x060008FA RID: 2298 RVA: 0x00043DD4 File Offset: 0x000423D4
		internal event DataSpaceManager.TransformInitializeEventHandler OnTransformInitialization;

		// Token: 0x060008FB RID: 2299 RVA: 0x00043E09 File Offset: 0x00042409
		internal void CallTransformInitializers(TransformInitializationEventArgs initArguments)
		{
			if (this.OnTransformInitialization != null)
			{
				this.OnTransformInitialization(this, initArguments);
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00043E20 File Offset: 0x00042420
		private void ReadDataSpaceMap()
		{
			StorageInfo storageInfo = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
			StreamInfo streamInfo = new StreamInfo(storageInfo, "DataSpaceMap");
			if (storageInfo.StreamExists("DataSpaceMap"))
			{
				this.ReadDataSpaceVersionInformation(storageInfo);
				this.ThrowIfIncorrectReaderVersion();
				using (Stream stream = streamInfo.GetStream(FileMode.Open))
				{
					using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.Unicode))
					{
						int num = binaryReader.ReadInt32();
						int num2 = binaryReader.ReadInt32();
						if (num < 8 || num2 < 0)
						{
							throw new FileFormatException(SR.Get("CorruptedData"));
						}
						int num3 = num - 8;
						if (0 < num3)
						{
							if (num3 > 8192)
							{
								throw new FileFormatException(SR.Get("CorruptedData"));
							}
							this._mapTableHeaderPreservation = binaryReader.ReadBytes(num3);
							if (this._mapTableHeaderPreservation.Length != num3)
							{
								throw new FileFormatException(SR.Get("CorruptedData"));
							}
						}
						this._dataSpaceMap.Capacity = num2;
						for (int i = 0; i < num2; i++)
						{
							int num4 = binaryReader.ReadInt32();
							if (num4 < 0)
							{
								throw new FileFormatException(SR.Get("CorruptedData"));
							}
							int num5 = 4;
							int num6;
							CompoundFileReference key = CompoundFileReference.Load(binaryReader, out num6);
							checked
							{
								num5 += num6;
								string value = ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(binaryReader, out num6);
								num5 += num6;
								this._dataSpaceMap[key] = value;
								if (num4 != num5)
								{
									throw new IOException(SR.Get("DataSpaceMapEntryInvalid"));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00043FB8 File Offset: 0x000425B8
		private void WriteDataSpaceMap()
		{
			this.ThrowIfIncorrectUpdaterVersion();
			StorageInfo storageInfo = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
			StreamInfo streamInfo = new StreamInfo(storageInfo, "DataSpaceMap");
			checked
			{
				if (0 < this._dataSpaceMap.Count)
				{
					StreamInfo streamInfo2;
					if (storageInfo.StreamExists("Version"))
					{
						streamInfo2 = storageInfo.GetStreamInfo("Version");
					}
					else
					{
						streamInfo2 = storageInfo.CreateStream("Version");
					}
					Stream stream = streamInfo2.GetStream();
					this._fileFormatVersion.SaveToStream(stream);
					stream.Close();
					using (Stream stream2 = streamInfo.GetStream(FileMode.Create))
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(stream2, Encoding.Unicode))
						{
							binaryWriter.Write(8 + this._mapTableHeaderPreservation.Length);
							binaryWriter.Write(this._dataSpaceMap.Count);
							binaryWriter.Write(this._mapTableHeaderPreservation);
							using (IEnumerator enumerator = this._dataSpaceMap.Keys.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									CompoundFileReference compoundFileReference = (CompoundFileReference)obj;
									string outputString = (string)this._dataSpaceMap[compoundFileReference];
									int num = CompoundFileReference.Save(compoundFileReference, null);
									num += ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(null, outputString);
									num += 4;
									binaryWriter.Write(num);
									CompoundFileReference.Save(compoundFileReference, binaryWriter);
									ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(binaryWriter, outputString);
								}
								return;
							}
						}
					}
				}
				if (storageInfo.StreamExists("DataSpaceMap"))
				{
					storageInfo.DeleteStream("DataSpaceMap");
				}
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0004416C File Offset: 0x0004276C
		private void ReadDataSpaceDefinitions()
		{
			this.ThrowIfIncorrectReaderVersion();
			StorageInfo storageInfo = new StorageInfo(new StorageInfo(this._associatedStorage, "\u0006DataSpaces"), "DataSpaceInfo");
			if (storageInfo.Exists)
			{
				foreach (StreamInfo streamInfo in storageInfo.GetStreams())
				{
					using (Stream stream = streamInfo.GetStream(FileMode.Open))
					{
						using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.Unicode))
						{
							int num = binaryReader.ReadInt32();
							int num2 = binaryReader.ReadInt32();
							if (num < 8 || num2 < 0)
							{
								throw new FileFormatException(SR.Get("CorruptedData"));
							}
							ArrayList arrayList = new ArrayList(num2);
							byte[] array = null;
							int num3 = num - 8;
							if (num3 > 8192)
							{
								throw new FileFormatException(SR.Get("CorruptedData"));
							}
							if (num3 > 0)
							{
								array = binaryReader.ReadBytes(num3);
								if (array.Length != num3)
								{
									throw new FileFormatException(SR.Get("CorruptedData"));
								}
							}
							for (int j = 0; j < num2; j++)
							{
								arrayList.Add(ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(binaryReader));
							}
							this.SetDataSpaceDefinition(streamInfo.Name, new DataSpaceManager.DataSpaceDefinition(arrayList, array));
						}
					}
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x000442C0 File Offset: 0x000428C0
		private void WriteDataSpaceDefinitions()
		{
			this.ThrowIfIncorrectUpdaterVersion();
			StorageInfo parent = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
			checked
			{
				if (0 < this._dataSpaceDefinitions.Count)
				{
					StorageInfo storageInfo = new StorageInfo(parent, "DataSpaceInfo");
					storageInfo.Create();
					foreach (object obj in this._dataSpaceDefinitions.Keys)
					{
						string text = (string)obj;
						using (Stream stream = new StreamInfo(storageInfo, text).GetStream())
						{
							using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.Unicode))
							{
								DataSpaceManager.DataSpaceDefinition dataSpaceDefinition = (DataSpaceManager.DataSpaceDefinition)this._dataSpaceDefinitions[text];
								int num = 8;
								if (dataSpaceDefinition.ExtraData != null)
								{
									num += dataSpaceDefinition.ExtraData.Length;
								}
								binaryWriter.Write(num);
								binaryWriter.Write(dataSpaceDefinition.TransformStack.Count);
								if (dataSpaceDefinition.ExtraData != null)
								{
									binaryWriter.Write(dataSpaceDefinition.ExtraData);
								}
								foreach (object obj2 in dataSpaceDefinition.TransformStack)
								{
									ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(binaryWriter, (string)obj2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0004445C File Offset: 0x00042A5C
		private void ReadTransformDefinitions()
		{
			this.ThrowIfIncorrectReaderVersion();
			StorageInfo storageInfo = new StorageInfo(new StorageInfo(this._associatedStorage, "\u0006DataSpaces"), "TransformInfo");
			checked
			{
				if (storageInfo.Exists)
				{
					foreach (StorageInfo storageInfo2 in storageInfo.GetSubStorages())
					{
						using (Stream stream = new StreamInfo(storageInfo2, "\u0006Primary").GetStream(FileMode.Open))
						{
							using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.Unicode))
							{
								int num = binaryReader.ReadInt32();
								int classType = binaryReader.ReadInt32();
								if (num < 0)
								{
									throw new FileFormatException(SR.Get("CorruptedData"));
								}
								DataSpaceManager.TransformInstance transformInstance = new DataSpaceManager.TransformInstance(classType, ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(binaryReader));
								int num2 = (int)(unchecked((long)num) - stream.Position);
								if (num2 < 0)
								{
									throw new FileFormatException(SR.Get("CorruptedData"));
								}
								if (num2 > 0)
								{
									if (num2 > 8192)
									{
										throw new FileFormatException(SR.Get("CorruptedData"));
									}
									byte[] array = binaryReader.ReadBytes(num2);
									if (array.Length != num2)
									{
										throw new FileFormatException(SR.Get("CorruptedData"));
									}
									transformInstance.ExtraData = array;
								}
								if (stream.Length > stream.Position)
								{
									int num3 = (int)(stream.Length - stream.Position);
									byte[] buffer = new byte[num3];
									PackagingUtilities.ReliableRead(stream, buffer, 0, num3);
									MemoryStream memoryStream;
									if (this._associatedStorage.OpenAccess == FileAccess.Read)
									{
										memoryStream = new MemoryStream(buffer, false);
									}
									else
									{
										memoryStream = new MemoryStream();
										memoryStream.Write(buffer, 0, num3);
									}
									memoryStream.Seek(0L, SeekOrigin.Begin);
									transformInstance.transformPrimaryStream = new DataSpaceManager.DirtyStateTrackingStream(memoryStream);
								}
								transformInstance.transformStorage = storageInfo2;
								this.SetTransformDefinition(storageInfo2.Name, transformInstance);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00044658 File Offset: 0x00042C58
		private void WriteTransformDefinitions()
		{
			this.ThrowIfIncorrectUpdaterVersion();
			StorageInfo storageInfo = new StorageInfo(this._associatedStorage, "\u0006DataSpaces");
			StorageInfo storageInfo2 = new StorageInfo(storageInfo, "TransformInfo");
			checked
			{
				if (0 < this._transformDefinitions.Count)
				{
					using (IEnumerator enumerator = this._transformDefinitions.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							string text = (string)obj;
							DataSpaceManager.TransformInstance transformInstanceOf = this.GetTransformInstanceOf(text);
							string fileName;
							if (transformInstanceOf.transformEnvironment != null)
							{
								fileName = transformInstanceOf.transformEnvironment.TransformLabel;
							}
							else
							{
								fileName = text;
							}
							using (Stream stream = new StreamInfo(new StorageInfo(storageInfo2, fileName), "\u0006Primary").GetStream())
							{
								using (BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.Unicode))
								{
									int num = 8 + ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(null, transformInstanceOf.typeName);
									if (transformInstanceOf.ExtraData != null)
									{
										num += transformInstanceOf.ExtraData.Length;
									}
									binaryWriter.Write(num);
									binaryWriter.Write(1);
									ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(binaryWriter, transformInstanceOf.typeName);
									if (transformInstanceOf.ExtraData != null)
									{
										binaryWriter.Write(transformInstanceOf.ExtraData);
									}
									if (transformInstanceOf.transformPrimaryStream != null)
									{
										byte[] buffer = ((MemoryStream)((DataSpaceManager.DirtyStateTrackingStream)transformInstanceOf.transformPrimaryStream).BaseStream).GetBuffer();
										stream.Write(buffer, 0, buffer.Length);
									}
								}
							}
						}
						return;
					}
				}
				if (storageInfo2.Exists)
				{
					storageInfo.Delete(true, "TransformInfo");
				}
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0004483C File Offset: 0x00042E3C
		internal void CreateDataSpaceMapping(CompoundFileReference containerReference, string label)
		{
			this._dataSpaceMap[containerReference] = label;
			this._dirtyFlag = true;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00044854 File Offset: 0x00042E54
		internal Stream CreateDataSpaceStream(CompoundFileStreamReference containerReference, Stream rawStream)
		{
			Stream stream = rawStream;
			IDictionary dictionary = new Hashtable();
			string text = this._dataSpaceMap[containerReference] as string;
			foreach (object obj in this.GetDataSpaceDefinition(text).TransformStack)
			{
				string text2 = (string)obj;
				DataSpaceManager.TransformInstance transformInstanceOf = this.GetTransformInstanceOf(text2);
				if (transformInstanceOf.transformReference == null)
				{
					transformInstanceOf.transformEnvironment = new TransformEnvironment(this, text2);
					transformInstanceOf.transformReference = this.InstantiateDataTransformObject(transformInstanceOf.ClassType, transformInstanceOf.typeName, transformInstanceOf.transformEnvironment);
				}
				IDataTransform transformReference = transformInstanceOf.transformReference;
				if (!transformReference.IsReady)
				{
					this.CallTransformInitializers(new TransformInitializationEventArgs(transformReference, text, containerReference.FullName, text2));
					if (!transformReference.IsReady)
					{
						throw new InvalidOperationException(SR.Get("TransformObjectInitFailed"));
					}
				}
				stream = transformReference.GetTransformedStream(stream, dictionary);
			}
			stream = new BufferedStream(stream);
			stream = new StreamWithDictionary(stream, dictionary);
			this._transformedStreams.Add(stream);
			return stream;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00044984 File Offset: 0x00042F84
		private void ReadDataSpaceVersionInformation(StorageInfo dataSpaceStorage)
		{
			if (this._fileFormatVersion == null && dataSpaceStorage.StreamExists("Version"))
			{
				using (Stream stream = dataSpaceStorage.GetStreamInfo("Version").GetStream(FileMode.Open))
				{
					this._fileFormatVersion = FormatVersion.LoadFromStream(stream);
					if (!((IEqualityComparer)ContainerUtilities.StringCaseInsensitiveComparer).Equals(this._fileFormatVersion.FeatureIdentifier, DataSpaceManager.DataSpaceVersionIdentifier))
					{
						throw new FileFormatException(SR.Get("InvalidTransformFeatureName", new object[]
						{
							this._fileFormatVersion.FeatureIdentifier,
							DataSpaceManager.DataSpaceVersionIdentifier
						}));
					}
					this._fileFormatVersion.WriterVersion = DataSpaceManager.DataSpaceCurrentWriterVersion;
				}
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00044A40 File Offset: 0x00043040
		private void EnsureDataSpaceVersionInformation()
		{
			if (this._fileFormatVersion == null)
			{
				this._fileFormatVersion = new FormatVersion(DataSpaceManager.DataSpaceVersionIdentifier, DataSpaceManager.DataSpaceCurrentWriterVersion, DataSpaceManager.DataSpaceCurrentReaderVersion, DataSpaceManager.DataSpaceCurrentUpdaterVersion);
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00044A6C File Offset: 0x0004306C
		private void ThrowIfIncorrectReaderVersion()
		{
			this.EnsureDataSpaceVersionInformation();
			if (!this._fileFormatVersion.IsReadableBy(DataSpaceManager.DataSpaceCurrentReaderVersion))
			{
				throw new FileFormatException(SR.Get("ReaderVersionError", new object[]
				{
					this._fileFormatVersion.ReaderVersion,
					DataSpaceManager.DataSpaceCurrentReaderVersion
				}));
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00044AC0 File Offset: 0x000430C0
		private void ThrowIfIncorrectUpdaterVersion()
		{
			this.EnsureDataSpaceVersionInformation();
			if (!this._fileFormatVersion.IsUpdatableBy(DataSpaceManager.DataSpaceCurrentUpdaterVersion))
			{
				throw new FileFormatException(SR.Get("UpdaterVersionError", new object[]
				{
					this._fileFormatVersion.UpdaterVersion,
					DataSpaceManager.DataSpaceCurrentUpdaterVersion
				}));
			}
		}

		// Token: 0x040010AB RID: 4267
		private const int KnownBytesInMapTableHeader = 8;

		// Token: 0x040010AC RID: 4268
		private const int KnownBytesInDataSpaceDefinitionHeader = 8;

		// Token: 0x040010AD RID: 4269
		private const int KnownBytesInTransformDefinitionHeader = 8;

		// Token: 0x040010AE RID: 4270
		private const int AllowedExtraDataMaximumSize = 8192;

		// Token: 0x040010AF RID: 4271
		private const string DataSpaceStorageName = "\u0006DataSpaces";

		// Token: 0x040010B0 RID: 4272
		private const string DataSpaceVersionName = "Version";

		// Token: 0x040010B1 RID: 4273
		private const string DataSpaceMapTableName = "DataSpaceMap";

		// Token: 0x040010B2 RID: 4274
		private const string DataSpaceDefinitionsStorageName = "DataSpaceInfo";

		// Token: 0x040010B3 RID: 4275
		private const string TransformDefinitions = "TransformInfo";

		// Token: 0x040010B4 RID: 4276
		private const string TransformPrimaryInfo = "\u0006Primary";

		// Token: 0x040010B5 RID: 4277
		private static readonly string DataSpaceVersionIdentifier = "Microsoft.Container.DataSpaces";

		// Token: 0x040010B6 RID: 4278
		private static readonly VersionPair DataSpaceCurrentWriterVersion = new VersionPair(1, 0);

		// Token: 0x040010B7 RID: 4279
		private static readonly VersionPair DataSpaceCurrentReaderVersion = new VersionPair(1, 0);

		// Token: 0x040010B8 RID: 4280
		private static readonly VersionPair DataSpaceCurrentUpdaterVersion = new VersionPair(1, 0);

		// Token: 0x040010B9 RID: 4281
		private FormatVersion _fileFormatVersion;

		// Token: 0x040010BA RID: 4282
		private bool _dirtyFlag;

		// Token: 0x040010BB RID: 4283
		private StorageRoot _associatedStorage;

		// Token: 0x040010BC RID: 4284
		private SortedList _dataSpaceMap;

		// Token: 0x040010BD RID: 4285
		private byte[] _mapTableHeaderPreservation;

		// Token: 0x040010BE RID: 4286
		private Hashtable _dataSpaceDefinitions;

		// Token: 0x040010BF RID: 4287
		private Hashtable _transformDefinitions;

		// Token: 0x040010C0 RID: 4288
		private ArrayList _transformedStreams;

		// Token: 0x040010C1 RID: 4289
		private static readonly Hashtable _transformLookupTable = new Hashtable(ContainerUtilities.StringCaseInsensitiveComparer);

		// Token: 0x040010C3 RID: 4291
		internal const int TransformIdentifierTypes_PredefinedTransformName = 1;

		// Token: 0x02000306 RID: 774
		private class TransformInstance
		{
			// Token: 0x06001675 RID: 5749 RVA: 0x000614AD File Offset: 0x0005FAAD
			internal TransformInstance(int classType, string name) : this(classType, name, null, null, null, null)
			{
			}

			// Token: 0x06001676 RID: 5750 RVA: 0x000614BB File Offset: 0x0005FABB
			internal TransformInstance(int classType, string name, IDataTransform instance, TransformEnvironment environment) : this(classType, name, instance, environment, null, null)
			{
			}

			// Token: 0x06001677 RID: 5751 RVA: 0x000614CA File Offset: 0x0005FACA
			internal TransformInstance(int classType, string name, IDataTransform instance, TransformEnvironment environment, Stream primaryStream, StorageInfo storage)
			{
				this.typeName = name;
				this.transformReference = instance;
				this.transformEnvironment = environment;
				this.transformPrimaryStream = primaryStream;
				this.transformStorage = storage;
				this._classType = classType;
			}

			// Token: 0x1700038D RID: 909
			// (get) Token: 0x06001678 RID: 5752 RVA: 0x000614FF File Offset: 0x0005FAFF
			// (set) Token: 0x06001679 RID: 5753 RVA: 0x00061507 File Offset: 0x0005FB07
			internal byte[] ExtraData
			{
				get
				{
					return this._extraData;
				}
				set
				{
					this._extraData = value;
				}
			}

			// Token: 0x1700038E RID: 910
			// (get) Token: 0x0600167A RID: 5754 RVA: 0x00061510 File Offset: 0x0005FB10
			internal int ClassType
			{
				get
				{
					return this._classType;
				}
			}

			// Token: 0x040019EA RID: 6634
			internal string typeName;

			// Token: 0x040019EB RID: 6635
			internal IDataTransform transformReference;

			// Token: 0x040019EC RID: 6636
			internal TransformEnvironment transformEnvironment;

			// Token: 0x040019ED RID: 6637
			internal Stream transformPrimaryStream;

			// Token: 0x040019EE RID: 6638
			internal StorageInfo transformStorage;

			// Token: 0x040019EF RID: 6639
			private int _classType;

			// Token: 0x040019F0 RID: 6640
			private byte[] _extraData;
		}

		// Token: 0x02000307 RID: 775
		private class DirtyStateTrackingStream : Stream
		{
			// Token: 0x1700038F RID: 911
			// (get) Token: 0x0600167B RID: 5755 RVA: 0x00061518 File Offset: 0x0005FB18
			public override bool CanRead
			{
				get
				{
					return this._baseStream != null && this._baseStream.CanRead;
				}
			}

			// Token: 0x17000390 RID: 912
			// (get) Token: 0x0600167C RID: 5756 RVA: 0x0006152F File Offset: 0x0005FB2F
			public override bool CanSeek
			{
				get
				{
					return this._baseStream != null && this._baseStream.CanSeek;
				}
			}

			// Token: 0x17000391 RID: 913
			// (get) Token: 0x0600167D RID: 5757 RVA: 0x00061546 File Offset: 0x0005FB46
			public override bool CanWrite
			{
				get
				{
					return this._baseStream != null && this._baseStream.CanWrite;
				}
			}

			// Token: 0x17000392 RID: 914
			// (get) Token: 0x0600167E RID: 5758 RVA: 0x0006155D File Offset: 0x0005FB5D
			public override long Length
			{
				get
				{
					this.CheckDisposed();
					return this._baseStream.Length;
				}
			}

			// Token: 0x17000393 RID: 915
			// (get) Token: 0x0600167F RID: 5759 RVA: 0x00061570 File Offset: 0x0005FB70
			// (set) Token: 0x06001680 RID: 5760 RVA: 0x00061583 File Offset: 0x0005FB83
			public override long Position
			{
				get
				{
					this.CheckDisposed();
					return this._baseStream.Position;
				}
				set
				{
					this.CheckDisposed();
					this._baseStream.Position = value;
				}
			}

			// Token: 0x06001681 RID: 5761 RVA: 0x00061597 File Offset: 0x0005FB97
			public override void SetLength(long newLength)
			{
				this.CheckDisposed();
				if (newLength != this._baseStream.Length)
				{
					this._dirty = true;
				}
				this._baseStream.SetLength(newLength);
			}

			// Token: 0x06001682 RID: 5762 RVA: 0x000615C0 File Offset: 0x0005FBC0
			public override long Seek(long offset, SeekOrigin origin)
			{
				this.CheckDisposed();
				return this._baseStream.Seek(offset, origin);
			}

			// Token: 0x06001683 RID: 5763 RVA: 0x000615D5 File Offset: 0x0005FBD5
			public override int Read(byte[] buffer, int offset, int count)
			{
				this.CheckDisposed();
				return this._baseStream.Read(buffer, offset, count);
			}

			// Token: 0x06001684 RID: 5764 RVA: 0x000615EB File Offset: 0x0005FBEB
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.CheckDisposed();
				this._baseStream.Write(buffer, offset, count);
				this._dirty = true;
			}

			// Token: 0x06001685 RID: 5765 RVA: 0x00061608 File Offset: 0x0005FC08
			public override void Flush()
			{
				this.CheckDisposed();
				this._baseStream.Flush();
			}

			// Token: 0x06001686 RID: 5766 RVA: 0x0006161B File Offset: 0x0005FC1B
			internal DirtyStateTrackingStream(Stream baseStream)
			{
				this._baseStream = baseStream;
			}

			// Token: 0x17000394 RID: 916
			// (get) Token: 0x06001687 RID: 5767 RVA: 0x0006162A File Offset: 0x0005FC2A
			internal bool DirtyFlag
			{
				get
				{
					return this._baseStream != null && this._dirty;
				}
			}

			// Token: 0x17000395 RID: 917
			// (get) Token: 0x06001688 RID: 5768 RVA: 0x0006163C File Offset: 0x0005FC3C
			internal Stream BaseStream
			{
				get
				{
					return this._baseStream;
				}
			}

			// Token: 0x06001689 RID: 5769 RVA: 0x00061644 File Offset: 0x0005FC44
			protected override void Dispose(bool disposing)
			{
				try
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
				}
				finally
				{
					this._baseStream = null;
					base.Dispose(disposing);
				}
			}

			// Token: 0x0600168A RID: 5770 RVA: 0x00061688 File Offset: 0x0005FC88
			private void CheckDisposed()
			{
				if (this._baseStream == null)
				{
					throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
				}
			}

			// Token: 0x040019F1 RID: 6641
			private bool _dirty;

			// Token: 0x040019F2 RID: 6642
			private Stream _baseStream;
		}

		// Token: 0x02000308 RID: 776
		private struct DataSpaceDefinition
		{
			// Token: 0x0600168B RID: 5771 RVA: 0x000616A3 File Offset: 0x0005FCA3
			internal DataSpaceDefinition(ArrayList transformStack, byte[] extraData)
			{
				this._transformStack = transformStack;
				this._extraData = extraData;
			}

			// Token: 0x17000396 RID: 918
			// (get) Token: 0x0600168C RID: 5772 RVA: 0x000616B3 File Offset: 0x0005FCB3
			internal ArrayList TransformStack
			{
				get
				{
					return this._transformStack;
				}
			}

			// Token: 0x17000397 RID: 919
			// (get) Token: 0x0600168D RID: 5773 RVA: 0x000616BB File Offset: 0x0005FCBB
			internal byte[] ExtraData
			{
				get
				{
					return this._extraData;
				}
			}

			// Token: 0x040019F3 RID: 6643
			private ArrayList _transformStack;

			// Token: 0x040019F4 RID: 6644
			private byte[] _extraData;
		}

		// Token: 0x02000309 RID: 777
		// (Invoke) Token: 0x0600168F RID: 5775
		internal delegate void TransformInitializeEventHandler(object sender, TransformInitializationEventArgs e);
	}
}
