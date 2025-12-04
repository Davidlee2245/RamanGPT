using System;
using dnlib.DotNet;
using dnlib.DotNet.Emit;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A6 RID: 1446
	internal sealed class ResourceRef
	{
		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x000B9514 File Offset: 0x000B7714
		public ModuleDef Module { get; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x000B951C File Offset: 0x000B771C
		public string Filename { get; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x000B9524 File Offset: 0x000B7724
		public string ResourceName { get; }

		// Token: 0x06002D7B RID: 11643 RVA: 0x000B952C File Offset: 0x000B772C
		private ResourceRef(ModuleDef module, string resourcesFilename, string resourceName)
		{
			this.Module = module;
			this.Filename = resourcesFilename;
			this.ResourceName = resourceName;
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000B954C File Offset: 0x000B774C
		public static ResourceRef TryCreate(object o)
		{
			PropertyDef pd = o as PropertyDef;
			if (pd != null)
			{
				if (pd.SetMethod != null)
				{
					return null;
				}
				o = pd.GetMethod;
			}
			MethodDef md = o as MethodDef;
			TypeDef type = (md != null) ? md.DeclaringType : null;
			if (type == null)
			{
				return null;
			}
			string resourceName = ResourceRef.GetResourceName(md);
			if (resourceName == null)
			{
				return null;
			}
			string resourcesFilename = ResourceRef.GetResourcesFilename(type);
			if (resourcesFilename == null)
			{
				return null;
			}
			ModuleDef module = type.Module;
			if (module == null)
			{
				return null;
			}
			return new ResourceRef(module, resourcesFilename, resourceName);
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000B95C0 File Offset: 0x000B77C0
		private static string GetResourcesFilename(TypeDef type)
		{
			foreach (MethodDef i in type.Methods)
			{
				if (i.IsStatic && i.MethodSig.GetParamCount() == 0)
				{
					TypeSig ret = i.MethodSig.GetRetType();
					if (ret != null && !(ret.FullName != "System.Resources.ResourceManager"))
					{
						CilBody body = i.Body;
						if (body != null)
						{
							ITypeDefOrRef resourceType = null;
							string resourceName = null;
							foreach (Instruction instr in body.Instructions)
							{
								if (instr.OpCode.Code == Code.Ldstr)
								{
									resourceName = (instr.Operand as string);
								}
								else if (instr.OpCode.Code == Code.Newobj)
								{
									IMethod ctor = instr.Operand as IMethod;
									if (ctor != null && ctor.DeclaringType != null && !(ctor.DeclaringType.FullName != "System.Resources.ResourceManager"))
									{
										string ctorFullName = ctor.FullName;
										if (ctorFullName == "System.Void System.Resources.ResourceManager::.ctor(System.Type)")
										{
											return (resourceType == null) ? null : (resourceType.ReflectionFullName + ".resources");
										}
										if (ctorFullName == "System.Void System.Resources.ResourceManager::.ctor(System.String,System.Reflection.Assembly)" || ctorFullName == "System.Void System.Resources.ResourceManager::.ctor(System.String,System.Reflection.Assembly,System.Type)")
										{
											return (resourceName == null) ? null : (resourceName + ".resources");
										}
									}
								}
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000B9790 File Offset: 0x000B7990
		private static string GetResourceName(MethodDef method)
		{
			if (!ResourceRef.IsResourcesClass(method.DeclaringType))
			{
				return null;
			}
			CilBody body = method.Body;
			if (body == null)
			{
				return null;
			}
			bool foundGetMethod = false;
			string resourceName = null;
			foreach (Instruction instr in body.Instructions)
			{
				if (instr.OpCode.Code == Code.Ldstr)
				{
					resourceName = (instr.Operand as string);
				}
				else if (instr.OpCode.Code == Code.Callvirt)
				{
					IMethod getStringMethod = instr.Operand as IMethod;
					if (getStringMethod != null && (!(getStringMethod.Name != "GetObject") || !(getStringMethod.Name != "GetStream") || !(getStringMethod.Name != "GetString")))
					{
						ITypeDefOrRef getStringDeclType = getStringMethod.DeclaringType;
						if (getStringDeclType != null && !(getStringDeclType.FullName != "System.Resources.ResourceManager"))
						{
							foundGetMethod = true;
							break;
						}
					}
				}
			}
			if (!foundGetMethod)
			{
				return null;
			}
			return resourceName;
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000B98A0 File Offset: 0x000B7AA0
		private static bool IsResourcesClass(TypeDef type)
		{
			if (type.BaseType == null || type.BaseType.FullName != "System.Object")
			{
				return false;
			}
			if (type.Fields.Count != 2)
			{
				return false;
			}
			bool hasCultureInfo = false;
			bool hasResourceManager = false;
			foreach (FieldDef fd in type.Fields)
			{
				if (fd.IsStatic)
				{
					TypeSig fieldType = fd.FieldType;
					string ftypeName = ((fieldType != null) ? fieldType.FullName : null) ?? string.Empty;
					if (ftypeName == "System.Globalization.CultureInfo")
					{
						hasCultureInfo = true;
					}
					else if (ftypeName == "System.Resources.ResourceManager")
					{
						hasResourceManager = true;
					}
				}
			}
			return hasCultureInfo && hasResourceManager;
		}
	}
}
