using System;
using System.Collections.Specialized;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000D9 RID: 217
	internal abstract class CompoundFileReference : IComparable
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060006D6 RID: 1750
		public abstract string FullName { get; }

		// Token: 0x060006D7 RID: 1751 RVA: 0x000312DA File Offset: 0x0002F8DA
		int IComparable.CompareTo(object ob)
		{
			return 0;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x000312DA File Offset: 0x0002F8DA
		public override bool Equals(object o)
		{
			return false;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000312DA File Offset: 0x0002F8DA
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0003DD1C File Offset: 0x0003C31C
		internal static int Save(CompoundFileReference reference, BinaryWriter writer)
		{
			int num = 0;
			bool flag = writer == null;
			CompoundFileStreamReference compoundFileStreamReference = reference as CompoundFileStreamReference;
			if (compoundFileStreamReference == null && !(reference is CompoundFileStorageReference))
			{
				throw new ArgumentException(SR.Get("UnknownReferenceSerialize"), "reference");
			}
			string[] array = ContainerUtilities.ConvertBackSlashPathToStringArrayPath(reference.FullName);
			int value = array.Length;
			if (!flag)
			{
				writer.Write(value);
			}
			num += ContainerUtilities.Int32Size;
			for (int i = 0; i < array.Length - ((compoundFileStreamReference == null) ? 0 : 1); i++)
			{
				if (!flag)
				{
					writer.Write(1);
				}
				num += ContainerUtilities.Int32Size;
				num += ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(writer, array[i]);
			}
			if (compoundFileStreamReference != null)
			{
				if (!flag)
				{
					writer.Write(0);
				}
				num += ContainerUtilities.Int32Size;
				num += ContainerUtilities.WriteByteLengthPrefixedDWordPaddedUnicodeString(writer, array[array.Length - 1]);
			}
			return num;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0003DDDC File Offset: 0x0003C3DC
		internal static CompoundFileReference Load(BinaryReader reader, out int bytesRead)
		{
			ContainerUtilities.CheckAgainstNull(reader, "reader");
			bytesRead = 0;
			int i = reader.ReadInt32();
			bytesRead += ContainerUtilities.Int32Size;
			if (i < 0)
			{
				throw new FileFormatException(SR.Get("CFRCorrupt"));
			}
			StringCollection stringCollection = null;
			string text = null;
			while (i > 0)
			{
				CompoundFileReference.RefComponentType refComponentType = (CompoundFileReference.RefComponentType)reader.ReadInt32();
				bytesRead += ContainerUtilities.Int32Size;
				if (refComponentType != CompoundFileReference.RefComponentType.Stream)
				{
					if (refComponentType != CompoundFileReference.RefComponentType.Storage)
					{
						throw new FileFormatException(SR.Get("UnknownReferenceComponentType"));
					}
					if (text != null)
					{
						throw new FileFormatException(SR.Get("CFRCorruptStgFollowStm"));
					}
					if (stringCollection == null)
					{
						stringCollection = new StringCollection();
					}
					int num;
					string value = ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(reader, out num);
					bytesRead += num;
					stringCollection.Add(value);
				}
				else
				{
					if (text != null)
					{
						throw new FileFormatException(SR.Get("CFRCorruptMultiStream"));
					}
					int num;
					text = ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(reader, out num);
					bytesRead += num;
				}
				i--;
			}
			CompoundFileReference result;
			if (text == null)
			{
				result = new CompoundFileStorageReference(ContainerUtilities.ConvertStringArrayPathToBackSlashPath(stringCollection));
			}
			else
			{
				result = new CompoundFileStreamReference(ContainerUtilities.ConvertStringArrayPathToBackSlashPath(stringCollection, text));
			}
			return result;
		}

		// Token: 0x020002EC RID: 748
		private enum RefComponentType
		{
			// Token: 0x040019C1 RID: 6593
			Stream,
			// Token: 0x040019C2 RID: 6594
			Storage
		}
	}
}
