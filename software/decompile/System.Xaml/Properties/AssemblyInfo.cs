using System;
using System.Diagnostics;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Markup;
using System.Xaml.Permissions;

[assembly: AssemblyVersion("5.0.0.0")]
[assembly: Dependency("mscorlib,", LoadHint.Always)]
[assembly: Dependency("System,", LoadHint.Always)]
[assembly: Dependency("System.Xml,", LoadHint.Sometimes)]
[assembly: XmlnsDefinition("http://schemas.microsoft.com/winfx/2006/xaml", "System.Windows.Markup")]
[assembly: AssemblyCompany("Microsoft Corporation")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyCopyright("© Microsoft Corporation. All rights reserved.")]
[assembly: AssemblyFileVersion("5.0.20.52003")]
[assembly: AssemblyInformationalVersion("5.0.0-rtm.20520.3+9e81b0885121e9958e48895ae48be9639a396528")]
[assembly: AssemblyProduct("System.Xaml")]
[assembly: AssemblyTitle("System.Xaml")]
[assembly: AssemblyMetadata("RepositoryUrl", "https://github.com/dotnet/wpf")]
[assembly: NeutralResourcesLanguage("en-US")]
[assembly: CLSCompliant(true)]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32 | DllImportSearchPath.AssemblyDirectory)]
[assembly: AssemblyDefaultAlias("System.Xaml")]
[assembly: AssemblyMetadata("FileVersion", "5.0.20.52003")]
[assembly: AssemblyMetadata("BuiltBy", "a0019LG")]
[assembly: AssemblyMetadata("Repository", "https://github.com/dotnet/wpf")]
[assembly: AssemblyMetadata("Commit", "9e81b0885121e9958e48895ae48be9639a396528")]
[assembly: AssemblyMetadata("Language", "C#")]
// System.ObjectModel, Version=5.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a
[assembly: TypeForwardedTo(typeof(ValueSerializerAttribute))]
// System.Security.Permissions, Version=5.0.0.0, Culture=neutral, PublicKeyToken=cc7b13ffcd2ddd51
[assembly: TypeForwardedTo(typeof(XamlLoadPermission))]
// System.Windows.Extensions, Version=5.0.0.0, Culture=neutral, PublicKeyToken=cc7b13ffcd2ddd51
[assembly: TypeForwardedTo(typeof(XamlAccessLevel))]
