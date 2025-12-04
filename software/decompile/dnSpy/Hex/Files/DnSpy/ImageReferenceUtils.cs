using System;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Images;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000408 RID: 1032
	internal static class ImageReferenceUtils
	{
		// Token: 0x06002287 RID: 8839 RVA: 0x0008DCD4 File Offset: 0x0008BED4
		public static ImageReference? GetImageReference(string filename)
		{
			string text = ImageReferenceUtils.GetExtension(filename).ToUpperInvariant();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1727679921U)
			{
				if (num <= 491423190U)
				{
					if (num <= 103273549U)
					{
						if (num != 84452811U)
						{
							if (num != 103273549U)
							{
								goto IL_2C4;
							}
							if (!(text == "BAML"))
							{
								goto IL_2C4;
							}
							goto IL_282;
						}
						else if (!(text == "VBX"))
						{
							goto IL_2C4;
						}
					}
					else if (num != 479227308U)
					{
						if (num != 491423190U)
						{
							goto IL_2C4;
						}
						if (!(text == "XML"))
						{
							goto IL_2C4;
						}
						return new ImageReference?(DsImages.XMLFile);
					}
					else
					{
						if (!(text == "XSLT"))
						{
							goto IL_2C4;
						}
						return new ImageReference?(DsImages.XSLTransform);
					}
				}
				else if (num <= 1602122576U)
				{
					if (num != 560210952U)
					{
						if (num != 1602122576U)
						{
							goto IL_2C4;
						}
						if (!(text == "JPG"))
						{
							goto IL_2C4;
						}
						goto IL_2AE;
					}
					else
					{
						if (!(text == "XSD"))
						{
							goto IL_2C4;
						}
						return new ImageReference?(DsImages.XMLSchema);
					}
				}
				else if (num != 1708783731U)
				{
					if (num != 1727679921U)
					{
						goto IL_2C4;
					}
					if (!(text == "VB"))
					{
						goto IL_2C4;
					}
				}
				else
				{
					if (!(text == "CS"))
					{
						goto IL_2C4;
					}
					goto IL_261;
				}
				return new ImageReference?(DsImages.VBFileNode);
			}
			if (num <= 2901073660U)
			{
				if (num <= 2166467505U)
				{
					if (num != 2133898005U)
					{
						if (num != 2166467505U)
						{
							goto IL_2C4;
						}
						if (!(text == "CSX"))
						{
							goto IL_2C4;
						}
					}
					else
					{
						if (!(text == "CUR"))
						{
							goto IL_2C4;
						}
						return new ImageReference?(DsImages.Cursor);
					}
				}
				else if (num != 2870218531U)
				{
					if (num != 2901073660U)
					{
						goto IL_2C4;
					}
					if (!(text == "PNG"))
					{
						goto IL_2C4;
					}
					goto IL_2AE;
				}
				else
				{
					if (!(text == "JPEG"))
					{
						goto IL_2C4;
					}
					goto IL_2AE;
				}
			}
			else if (num <= 3794885971U)
			{
				if (num != 2977371928U)
				{
					if (num != 3794885971U)
					{
						goto IL_2C4;
					}
					if (!(text == "XAML"))
					{
						goto IL_2C4;
					}
					goto IL_282;
				}
				else
				{
					if (!(text == "BMP"))
					{
						goto IL_2C4;
					}
					goto IL_2AE;
				}
			}
			else if (num != 3883003983U)
			{
				if (num != 4290479134U)
				{
					goto IL_2C4;
				}
				if (!(text == "ICO"))
				{
					goto IL_2C4;
				}
				goto IL_2AE;
			}
			else
			{
				if (!(text == "TXT"))
				{
					goto IL_2C4;
				}
				return new ImageReference?(DsImages.TextFile);
			}
			IL_261:
			return new ImageReference?(DsImages.CSFileNode);
			IL_282:
			return new ImageReference?(DsImages.WPFFile);
			IL_2AE:
			return new ImageReference?(DsImages.Image);
			IL_2C4:
			return null;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0008DFB0 File Offset: 0x0008C1B0
		private static string GetExtension(string s)
		{
			int i = s.LastIndexOf('.');
			if (i < 0)
			{
				return string.Empty;
			}
			return s.Substring(i + 1);
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x0008DFDC File Offset: 0x0008C1DC
		public static ImageReference GetImageReference(ResourceTypeCode typeCode)
		{
			if (typeCode >= ResourceTypeCode.UserTypes)
			{
				return DsImages.UserDefinedDataType;
			}
			switch (typeCode)
			{
			case ResourceTypeCode.Null:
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
			case (ResourceTypeCode)17:
			case (ResourceTypeCode)18:
			case (ResourceTypeCode)19:
			case (ResourceTypeCode)20:
			case (ResourceTypeCode)21:
			case (ResourceTypeCode)22:
			case (ResourceTypeCode)23:
			case (ResourceTypeCode)24:
			case (ResourceTypeCode)25:
			case (ResourceTypeCode)26:
			case (ResourceTypeCode)27:
			case (ResourceTypeCode)28:
			case (ResourceTypeCode)29:
			case (ResourceTypeCode)30:
			case (ResourceTypeCode)31:
			case ResourceTypeCode.ByteArray:
			case ResourceTypeCode.Stream:
				break;
			case ResourceTypeCode.String:
				return DsImages.String;
			default:
				if (typeCode != ResourceTypeCode.UserTypes)
				{
				}
				break;
			}
			return DsImages.Binary;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0008E094 File Offset: 0x0008C294
		public static ImageReference GetImageReference(Table table)
		{
			switch (table)
			{
			case Table.Module:
				return DsImages.ModulePublic;
			case Table.TypeRef:
				return DsImages.ClassPublic;
			case Table.TypeDef:
				return DsImages.ClassPublic;
			case Table.FieldPtr:
				return DsImages.FieldPublic;
			case Table.Field:
				return DsImages.FieldPublic;
			case Table.MethodPtr:
				return DsImages.MethodPublic;
			case Table.Method:
				return DsImages.MethodPublic;
			case Table.ParamPtr:
				return DsImages.Parameter;
			case Table.Param:
				return DsImages.Parameter;
			case Table.InterfaceImpl:
				return DsImages.InterfacePublic;
			case Table.MemberRef:
				return DsImages.Property;
			case Table.Constant:
				return DsImages.ConstantPublic;
			case Table.StandAloneSig:
				return DsImages.LocalVariable;
			case Table.EventMap:
				return DsImages.EventPublic;
			case Table.EventPtr:
				return DsImages.EventPublic;
			case Table.Event:
				return DsImages.EventPublic;
			case Table.PropertyMap:
				return DsImages.Property;
			case Table.PropertyPtr:
				return DsImages.Property;
			case Table.Property:
				return DsImages.Property;
			case Table.ModuleRef:
				return DsImages.ModulePublic;
			case Table.TypeSpec:
				return DsImages.Template;
			case Table.Assembly:
				return DsImages.Assembly;
			case Table.AssemblyProcessor:
				return DsImages.Assembly;
			case Table.AssemblyOS:
				return DsImages.Assembly;
			case Table.AssemblyRef:
				return DsImages.Assembly;
			case Table.AssemblyRefProcessor:
				return DsImages.Assembly;
			case Table.AssemblyRefOS:
				return DsImages.Assembly;
			case Table.File:
				return DsImages.ModuleFile;
			case Table.ExportedType:
				return DsImages.ClassPublic;
			case Table.ManifestResource:
				return DsImages.SourceFileGroup;
			case Table.NestedClass:
				return DsImages.ClassPublic;
			case Table.MethodSpec:
				return DsImages.MethodPublic;
			}
			return DsImages.Metadata;
		}
	}
}
