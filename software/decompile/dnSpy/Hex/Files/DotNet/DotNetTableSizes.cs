using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex.Files.DotNet;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003CE RID: 974
	internal sealed class DotNetTableSizes
	{
		// Token: 0x06002172 RID: 8562 RVA: 0x000868F4 File Offset: 0x00084AF4
		public void InitializeSizes(bool bigStrings, bool bigGuid, bool bigBlob, uint[] rowCounts)
		{
			this.bigStrings = bigStrings;
			this.bigGuid = bigGuid;
			this.bigBlob = bigBlob;
			this.rowCounts = rowCounts;
			for (int i = 0; i < this.tableInfos.Length; i++)
			{
				TableInfo tableInfo = this.tableInfos[i];
				int offset = 0;
				ReadOnlyCollection<ColumnInfo> cols = tableInfo.Columns;
				ColumnInfo[] newCols = new ColumnInfo[cols.Count];
				for (int j = 0; j < cols.Count; j++)
				{
					ColumnInfo col = cols[j];
					int size = this.GetSize(col.ColumnSize);
					newCols[j] = new ColumnInfo(col.Index, col.Name, col.ColumnSize, offset, size);
					offset += size;
				}
				this.tableInfos[i] = new TableInfo(tableInfo.Table, tableInfo.Name, newCols, offset);
			}
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000869C8 File Offset: 0x00084BC8
		private int GetSize(ColumnSize columnSize)
		{
			if (ColumnSize.Module <= columnSize && columnSize <= ColumnSize.CustomDebugInformation)
			{
				int table = (int)(columnSize - ColumnSize.Module);
				if (((table >= this.rowCounts.Length) ? 0U : this.rowCounts[table]) <= 65535U)
				{
					return 2;
				}
				return 4;
			}
			else if (ColumnSize.TypeDefOrRef <= columnSize && columnSize <= ColumnSize.HasCustomDebugInformation)
			{
				CodedToken info;
				switch (columnSize)
				{
				case ColumnSize.TypeDefOrRef:
					info = CodedToken.TypeDefOrRef;
					break;
				case ColumnSize.HasConstant:
					info = CodedToken.HasConstant;
					break;
				case ColumnSize.HasCustomAttribute:
					info = CodedToken.HasCustomAttribute;
					break;
				case ColumnSize.HasFieldMarshal:
					info = CodedToken.HasFieldMarshal;
					break;
				case ColumnSize.HasDeclSecurity:
					info = CodedToken.HasDeclSecurity;
					break;
				case ColumnSize.MemberRefParent:
					info = CodedToken.MemberRefParent;
					break;
				case ColumnSize.HasSemantic:
					info = CodedToken.HasSemantic;
					break;
				case ColumnSize.MethodDefOrRef:
					info = CodedToken.MethodDefOrRef;
					break;
				case ColumnSize.MemberForwarded:
					info = CodedToken.MemberForwarded;
					break;
				case ColumnSize.Implementation:
					info = CodedToken.Implementation;
					break;
				case ColumnSize.CustomAttributeType:
					info = CodedToken.CustomAttributeType;
					break;
				case ColumnSize.ResolutionScope:
					info = CodedToken.ResolutionScope;
					break;
				case ColumnSize.TypeOrMethodDef:
					info = CodedToken.TypeOrMethodDef;
					break;
				case ColumnSize.HasCustomDebugInformation:
					info = CodedToken.HasCustomDebugInformation;
					break;
				default:
					throw new InvalidOperationException(string.Format("Invalid ColumnSize: {0}", columnSize));
				}
				uint maxRows = 0U;
				using (IEnumerator<Table> enumerator = info.TableTypes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int index = (int)enumerator.Current;
						uint tableRows = (index >= this.rowCounts.Length) ? 0U : this.rowCounts[index];
						if (tableRows > maxRows)
						{
							maxRows = tableRows;
						}
					}
				}
				if (maxRows << info.Bits <= 65535U)
				{
					return 2;
				}
				return 4;
			}
			else
			{
				switch (columnSize)
				{
				case ColumnSize.Byte:
					return 1;
				case ColumnSize.Int16:
					return 2;
				case ColumnSize.UInt16:
					return 2;
				case ColumnSize.Int32:
					return 4;
				case ColumnSize.UInt32:
					return 4;
				case ColumnSize.Strings:
					if (!this.bigStrings)
					{
						return 2;
					}
					return 4;
				case ColumnSize.GUID:
					if (!this.bigGuid)
					{
						return 2;
					}
					return 4;
				case ColumnSize.Blob:
					if (!this.bigBlob)
					{
						return 2;
					}
					return 4;
				default:
					throw new InvalidOperationException(string.Format("Invalid ColumnSize: {0}", columnSize));
				}
			}
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x00086BC0 File Offset: 0x00084DC0
		public TableInfo[] CreateTables(byte majorVersion, byte minorVersion)
		{
			int maxPresentTables;
			return this.CreateTables(majorVersion, minorVersion, out maxPresentTables);
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x00086BD8 File Offset: 0x00084DD8
		public TableInfo[] CreateTables(byte majorVersion, byte minorVersion, out int maxPresentTables)
		{
			maxPresentTables = ((majorVersion == 1 && minorVersion == 0) ? 42 : 56);
			TableInfo[] tableInfos = new TableInfo[56];
			tableInfos[0] = new TableInfo(Table.Module, "Module", new ColumnInfo[]
			{
				new ColumnInfo(0, "Generation", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Mvid", ColumnSize.GUID, 0, 0),
				new ColumnInfo(3, "EncId", ColumnSize.GUID, 0, 0),
				new ColumnInfo(4, "EncBaseId", ColumnSize.GUID, 0, 0)
			}, 0);
			tableInfos[1] = new TableInfo(Table.TypeRef, "TypeRef", new ColumnInfo[]
			{
				new ColumnInfo(0, "ResolutionScope", ColumnSize.ResolutionScope, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Namespace", ColumnSize.Strings, 0, 0)
			}, 0);
			tableInfos[2] = new TableInfo(Table.TypeDef, "TypeDef", new ColumnInfo[]
			{
				new ColumnInfo(0, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Namespace", ColumnSize.Strings, 0, 0),
				new ColumnInfo(3, "Extends", ColumnSize.TypeDefOrRef, 0, 0),
				new ColumnInfo(4, "FieldList", ColumnSize.Field, 0, 0),
				new ColumnInfo(5, "MethodList", ColumnSize.Method, 0, 0)
			}, 0);
			tableInfos[3] = new TableInfo(Table.FieldPtr, "FieldPtr", new ColumnInfo[]
			{
				new ColumnInfo(0, "Field", ColumnSize.Field, 0, 0)
			}, 0);
			tableInfos[4] = new TableInfo(Table.Field, "Field", new ColumnInfo[]
			{
				new ColumnInfo(0, "Flags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Signature", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[5] = new TableInfo(Table.MethodPtr, "MethodPtr", new ColumnInfo[]
			{
				new ColumnInfo(0, "Method", ColumnSize.Method, 0, 0)
			}, 0);
			tableInfos[6] = new TableInfo(Table.Method, "Method", new ColumnInfo[]
			{
				new ColumnInfo(0, "RVA", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "ImplFlags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(2, "Flags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(3, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(4, "Signature", ColumnSize.Blob, 0, 0),
				new ColumnInfo(5, "ParamList", ColumnSize.Param, 0, 0)
			}, 0);
			tableInfos[7] = new TableInfo(Table.ParamPtr, "ParamPtr", new ColumnInfo[]
			{
				new ColumnInfo(0, "Param", ColumnSize.Param, 0, 0)
			}, 0);
			tableInfos[8] = new TableInfo(Table.Param, "Param", new ColumnInfo[]
			{
				new ColumnInfo(0, "Flags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Sequence", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(2, "Name", ColumnSize.Strings, 0, 0)
			}, 0);
			tableInfos[9] = new TableInfo(Table.InterfaceImpl, "InterfaceImpl", new ColumnInfo[]
			{
				new ColumnInfo(0, "Class", ColumnSize.TypeDef, 0, 0),
				new ColumnInfo(1, "Interface", ColumnSize.TypeDefOrRef, 0, 0)
			}, 0);
			tableInfos[10] = new TableInfo(Table.MemberRef, "MemberRef", new ColumnInfo[]
			{
				new ColumnInfo(0, "Class", ColumnSize.MemberRefParent, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Signature", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[11] = new TableInfo(Table.Constant, "Constant", new ColumnInfo[]
			{
				new ColumnInfo(0, "Type", ColumnSize.Byte, 0, 0),
				new ColumnInfo(1, "Padding", ColumnSize.Byte, 0, 0),
				new ColumnInfo(2, "Parent", ColumnSize.HasConstant, 0, 0),
				new ColumnInfo(3, "Value", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[12] = new TableInfo(Table.CustomAttribute, "CustomAttribute", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.HasCustomAttribute, 0, 0),
				new ColumnInfo(1, "Type", ColumnSize.CustomAttributeType, 0, 0),
				new ColumnInfo(2, "Value", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[13] = new TableInfo(Table.FieldMarshal, "FieldMarshal", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.HasFieldMarshal, 0, 0),
				new ColumnInfo(1, "NativeType", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[14] = new TableInfo(Table.DeclSecurity, "DeclSecurity", new ColumnInfo[]
			{
				new ColumnInfo(0, "Action", ColumnSize.Int16, 0, 0),
				new ColumnInfo(1, "Parent", ColumnSize.HasDeclSecurity, 0, 0),
				new ColumnInfo(2, "PermissionSet", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[15] = new TableInfo(Table.ClassLayout, "ClassLayout", new ColumnInfo[]
			{
				new ColumnInfo(0, "PackingSize", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "ClassSize", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(2, "Parent", ColumnSize.TypeDef, 0, 0)
			}, 0);
			tableInfos[16] = new TableInfo(Table.FieldLayout, "FieldLayout", new ColumnInfo[]
			{
				new ColumnInfo(0, "OffSet", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "Field", ColumnSize.Field, 0, 0)
			}, 0);
			tableInfos[17] = new TableInfo(Table.StandAloneSig, "StandAloneSig", new ColumnInfo[]
			{
				new ColumnInfo(0, "Signature", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[18] = new TableInfo(Table.EventMap, "EventMap", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.TypeDef, 0, 0),
				new ColumnInfo(1, "EventList", ColumnSize.Event, 0, 0)
			}, 0);
			tableInfos[19] = new TableInfo(Table.EventPtr, "EventPtr", new ColumnInfo[]
			{
				new ColumnInfo(0, "Event", ColumnSize.Event, 0, 0)
			}, 0);
			tableInfos[20] = new TableInfo(Table.Event, "Event", new ColumnInfo[]
			{
				new ColumnInfo(0, "EventFlags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "EventType", ColumnSize.TypeDefOrRef, 0, 0)
			}, 0);
			tableInfos[21] = new TableInfo(Table.PropertyMap, "PropertyMap", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.TypeDef, 0, 0),
				new ColumnInfo(1, "PropertyList", ColumnSize.Property, 0, 0)
			}, 0);
			tableInfos[22] = new TableInfo(Table.PropertyPtr, "PropertyPtr", new ColumnInfo[]
			{
				new ColumnInfo(0, "Property", ColumnSize.Property, 0, 0)
			}, 0);
			tableInfos[23] = new TableInfo(Table.Property, "Property", new ColumnInfo[]
			{
				new ColumnInfo(0, "PropFlags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "Type", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[24] = new TableInfo(Table.MethodSemantics, "MethodSemantics", new ColumnInfo[]
			{
				new ColumnInfo(0, "Semantic", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Method", ColumnSize.Method, 0, 0),
				new ColumnInfo(2, "Association", ColumnSize.HasSemantic, 0, 0)
			}, 0);
			tableInfos[25] = new TableInfo(Table.MethodImpl, "MethodImpl", new ColumnInfo[]
			{
				new ColumnInfo(0, "Class", ColumnSize.TypeDef, 0, 0),
				new ColumnInfo(1, "MethodBody", ColumnSize.MethodDefOrRef, 0, 0),
				new ColumnInfo(2, "MethodDeclaration", ColumnSize.MethodDefOrRef, 0, 0)
			}, 0);
			tableInfos[26] = new TableInfo(Table.ModuleRef, "ModuleRef", new ColumnInfo[]
			{
				new ColumnInfo(0, "Name", ColumnSize.Strings, 0, 0)
			}, 0);
			tableInfos[27] = new TableInfo(Table.TypeSpec, "TypeSpec", new ColumnInfo[]
			{
				new ColumnInfo(0, "Signature", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[28] = new TableInfo(Table.ImplMap, "ImplMap", new ColumnInfo[]
			{
				new ColumnInfo(0, "MappingFlags", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "MemberForwarded", ColumnSize.MemberForwarded, 0, 0),
				new ColumnInfo(2, "ImportName", ColumnSize.Strings, 0, 0),
				new ColumnInfo(3, "ImportScope", ColumnSize.ModuleRef, 0, 0)
			}, 0);
			tableInfos[29] = new TableInfo(Table.FieldRVA, "FieldRVA", new ColumnInfo[]
			{
				new ColumnInfo(0, "RVA", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "Field", ColumnSize.Field, 0, 0)
			}, 0);
			tableInfos[30] = new TableInfo(Table.ENCLog, "ENCLog", new ColumnInfo[]
			{
				new ColumnInfo(0, "Token", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "FuncCode", ColumnSize.UInt32, 0, 0)
			}, 0);
			tableInfos[31] = new TableInfo(Table.ENCMap, "ENCMap", new ColumnInfo[]
			{
				new ColumnInfo(0, "Token", ColumnSize.UInt32, 0, 0)
			}, 0);
			tableInfos[32] = new TableInfo(Table.Assembly, "Assembly", new ColumnInfo[]
			{
				new ColumnInfo(0, "HashAlgId", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "MajorVersion", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(2, "MinorVersion", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(3, "BuildNumber", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(4, "RevisionNumber", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(5, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(6, "PublicKey", ColumnSize.Blob, 0, 0),
				new ColumnInfo(7, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(8, "Locale", ColumnSize.Strings, 0, 0)
			}, 0);
			tableInfos[33] = new TableInfo(Table.AssemblyProcessor, "AssemblyProcessor", new ColumnInfo[]
			{
				new ColumnInfo(0, "Processor", ColumnSize.UInt32, 0, 0)
			}, 0);
			tableInfos[34] = new TableInfo(Table.AssemblyOS, "AssemblyOS", new ColumnInfo[]
			{
				new ColumnInfo(0, "OSPlatformId", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "OSMajorVersion", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(2, "OSMinorVersion", ColumnSize.UInt32, 0, 0)
			}, 0);
			tableInfos[35] = new TableInfo(Table.AssemblyRef, "AssemblyRef", new ColumnInfo[]
			{
				new ColumnInfo(0, "MajorVersion", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "MinorVersion", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(2, "BuildNumber", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(3, "RevisionNumber", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(4, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(5, "PublicKeyOrToken", ColumnSize.Blob, 0, 0),
				new ColumnInfo(6, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(7, "Locale", ColumnSize.Strings, 0, 0),
				new ColumnInfo(8, "HashValue", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[36] = new TableInfo(Table.AssemblyRefProcessor, "AssemblyRefProcessor", new ColumnInfo[]
			{
				new ColumnInfo(0, "Processor", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "AssemblyRef", ColumnSize.AssemblyRef, 0, 0)
			}, 0);
			tableInfos[37] = new TableInfo(Table.AssemblyRefOS, "AssemblyRefOS", new ColumnInfo[]
			{
				new ColumnInfo(0, "OSPlatformId", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "OSMajorVersion", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(2, "OSMinorVersion", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(3, "AssemblyRef", ColumnSize.AssemblyRef, 0, 0)
			}, 0);
			tableInfos[38] = new TableInfo(Table.File, "File", new ColumnInfo[]
			{
				new ColumnInfo(0, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(2, "HashValue", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[39] = new TableInfo(Table.ExportedType, "ExportedType", new ColumnInfo[]
			{
				new ColumnInfo(0, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "TypeDefId", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(2, "TypeName", ColumnSize.Strings, 0, 0),
				new ColumnInfo(3, "TypeNamespace", ColumnSize.Strings, 0, 0),
				new ColumnInfo(4, "Implementation", ColumnSize.Implementation, 0, 0)
			}, 0);
			tableInfos[40] = new TableInfo(Table.ManifestResource, "ManifestResource", new ColumnInfo[]
			{
				new ColumnInfo(0, "Offset", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(1, "Flags", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(2, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(3, "Implementation", ColumnSize.Implementation, 0, 0)
			}, 0);
			tableInfos[41] = new TableInfo(Table.NestedClass, "NestedClass", new ColumnInfo[]
			{
				new ColumnInfo(0, "NestedClass", ColumnSize.TypeDef, 0, 0),
				new ColumnInfo(1, "EnclosingClass", ColumnSize.TypeDef, 0, 0)
			}, 0);
			if (majorVersion == 1 && minorVersion == 1)
			{
				tableInfos[42] = new TableInfo(Table.GenericParam, "GenericParam", new ColumnInfo[]
				{
					new ColumnInfo(0, "Number", ColumnSize.UInt16, 0, 0),
					new ColumnInfo(1, "Flags", ColumnSize.UInt16, 0, 0),
					new ColumnInfo(2, "Owner", ColumnSize.TypeOrMethodDef, 0, 0),
					new ColumnInfo(3, "Name", ColumnSize.Strings, 0, 0),
					new ColumnInfo(4, "Kind", ColumnSize.TypeDefOrRef, 0, 0)
				}, 0);
			}
			else
			{
				tableInfos[42] = new TableInfo(Table.GenericParam, "GenericParam", new ColumnInfo[]
				{
					new ColumnInfo(0, "Number", ColumnSize.UInt16, 0, 0),
					new ColumnInfo(1, "Flags", ColumnSize.UInt16, 0, 0),
					new ColumnInfo(2, "Owner", ColumnSize.TypeOrMethodDef, 0, 0),
					new ColumnInfo(3, "Name", ColumnSize.Strings, 0, 0)
				}, 0);
			}
			tableInfos[43] = new TableInfo(Table.MethodSpec, "MethodSpec", new ColumnInfo[]
			{
				new ColumnInfo(0, "Method", ColumnSize.MethodDefOrRef, 0, 0),
				new ColumnInfo(1, "Instantiation", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[44] = new TableInfo(Table.GenericParamConstraint, "GenericParamConstraint", new ColumnInfo[]
			{
				new ColumnInfo(0, "Owner", ColumnSize.GenericParam, 0, 0),
				new ColumnInfo(1, "Constraint", ColumnSize.TypeDefOrRef, 0, 0)
			}, 0);
			tableInfos[45] = new TableInfo((Table)45, string.Empty, new ColumnInfo[0], 0);
			tableInfos[46] = new TableInfo((Table)46, string.Empty, new ColumnInfo[0], 0);
			tableInfos[47] = new TableInfo((Table)47, string.Empty, new ColumnInfo[0], 0);
			tableInfos[48] = new TableInfo(Table.Document, "Document", new ColumnInfo[]
			{
				new ColumnInfo(0, "Name", ColumnSize.Blob, 0, 0),
				new ColumnInfo(1, "HashAlgorithm", ColumnSize.GUID, 0, 0),
				new ColumnInfo(2, "Hash", ColumnSize.Blob, 0, 0),
				new ColumnInfo(3, "Language", ColumnSize.GUID, 0, 0)
			}, 0);
			tableInfos[49] = new TableInfo(Table.MethodDebugInformation, "MethodDebugInformation", new ColumnInfo[]
			{
				new ColumnInfo(0, "Document", ColumnSize.Document, 0, 0),
				new ColumnInfo(1, "SequencePoints", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[50] = new TableInfo(Table.LocalScope, "LocalScope", new ColumnInfo[]
			{
				new ColumnInfo(0, "Method", ColumnSize.Method, 0, 0),
				new ColumnInfo(1, "ImportScope", ColumnSize.ImportScope, 0, 0),
				new ColumnInfo(2, "VariableList", ColumnSize.LocalVariable, 0, 0),
				new ColumnInfo(3, "ConstantList", ColumnSize.LocalConstant, 0, 0),
				new ColumnInfo(4, "StartOffset", ColumnSize.UInt32, 0, 0),
				new ColumnInfo(5, "Length", ColumnSize.UInt32, 0, 0)
			}, 0);
			tableInfos[51] = new TableInfo(Table.LocalVariable, "LocalVariable", new ColumnInfo[]
			{
				new ColumnInfo(0, "Attributes", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(1, "Index", ColumnSize.UInt16, 0, 0),
				new ColumnInfo(2, "Name", ColumnSize.Strings, 0, 0)
			}, 0);
			tableInfos[52] = new TableInfo(Table.LocalConstant, "LocalConstant", new ColumnInfo[]
			{
				new ColumnInfo(0, "Name", ColumnSize.Strings, 0, 0),
				new ColumnInfo(1, "Signature", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[53] = new TableInfo(Table.ImportScope, "ImportScope", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.ImportScope, 0, 0),
				new ColumnInfo(1, "Imports", ColumnSize.Blob, 0, 0)
			}, 0);
			tableInfos[54] = new TableInfo(Table.StateMachineMethod, "StateMachineMethod", new ColumnInfo[]
			{
				new ColumnInfo(0, "MoveNextMethod", ColumnSize.Method, 0, 0),
				new ColumnInfo(1, "KickoffMethod", ColumnSize.Method, 0, 0)
			}, 0);
			tableInfos[55] = new TableInfo(Table.CustomDebugInformation, "CustomDebugInformation", new ColumnInfo[]
			{
				new ColumnInfo(0, "Parent", ColumnSize.HasCustomDebugInformation, 0, 0),
				new ColumnInfo(1, "Kind", ColumnSize.GUID, 0, 0),
				new ColumnInfo(2, "Value", ColumnSize.Blob, 0, 0)
			}, 0);
			return this.tableInfos = tableInfos;
		}

		// Token: 0x04000CCA RID: 3274
		private bool bigStrings;

		// Token: 0x04000CCB RID: 3275
		private bool bigGuid;

		// Token: 0x04000CCC RID: 3276
		private bool bigBlob;

		// Token: 0x04000CCD RID: 3277
		private uint[] rowCounts;

		// Token: 0x04000CCE RID: 3278
		private TableInfo[] tableInfos;
	}
}
