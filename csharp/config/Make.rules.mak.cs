# **********************************************************************
#
# Copyright (c) 2003-2015 ZeroC, Inc. All rights reserved.
#
# This copy of Ice is licensed to you under the terms described in the
# ICE_LICENSE file included in this distribution.
#
# **********************************************************************

#
# Select an installation base directory. The directory will be created
# if it does not exist.
#

!if "$(PREFIX)" == ""
prefix			= C:\Ice-$(VERSION)
!else
prefix			= $(PREFIX)
!endif

#
# Ice invokes unmanaged code to implement the following features:
#
# - Protocol compression
# - Signal processing in the Ice.Application class (Windows only)
#
# Enable MANAGED below if you do not require these features and prefer that
# the Ice run time use only managed code.
#

#MANAGED		= yes

#
# Enable the UNITY flag to build for the Unity3D Web player. Enabling this
# setting also implies MANAGED. In addition to the features removed by
# MANAGED, this flag removes the following:
#
# - File I/O: property loading, file logger (Ice.LogFile), I/O redirection
#   (Ice.StdOut, Ice.StdErr)
# - ICE_CONFIG environment variable
#
#UNITY			= yes

#
# Define DEBUG as yes if you want to build with debug information and
# assertions enabled.
#

DEBUG			= no

#
# Define OPTIMIZE as yes if you want to build with optimization.
#

OPTIMIZE		= yes

#
# Define FRAMEWORK as: 3.5, netstandard2_1, net60, net80, net10
#

FRAMEWORK 		= net10

#
# Set the key file used for strong name signing of assemblies.
#
!if "$(KEYFILE)" == ""
KEYFILE                 = $(top_srcdir)\..\config\IceDevKey.snk
!endif

#
# Define if you want the Ice assemblies to be authenticode signed.
#
#SIGN_CERTIFICATE	= MyCertFile.pfx
#SIGN_PASSWORD		= MyCertPassword
#SIGN_TIMESTAMPSERVER	= http://timestamp.verisign.com/scripts/timstamp.dll

# ----------------------------------------------------------------------
# Don't change anything below this line!
# ----------------------------------------------------------------------

#
# Common definitions
#
ice_language = csharp
slice_translator = slice2cs.exe

!if exist ($(top_srcdir)\..\config\Make.common.rules.mak)
!include $(top_srcdir)\..\config\Make.common.rules.mak
!else
!include $(top_srcdir)\config\Make.common.rules.mak
!endif

bindir			= $(top_srcdir)\bin
assembliesdir   = $(top_srcdir)\Assemblies

install_bindir          = $(prefix)\bin
install_assembliesdir   = $(prefix)\Assemblies
install_configdir   	= $(prefix)\config
install_libdir		= $(prefix)\lib

!if "$(ice_src_dist)" != ""
refdir = $(assembliesdir)
!else
refdir = $(ice_dir)\Assemblies
!endif

!if "$(PATCH_VERSION)" != "0" && "$(PATCH_VERSION)" != "51"
generate_policies   = yes
!endif

MCS = csc -nologo

#
# UNITY implies MANAGED.
#
!if "$(UNITY)" == "yes"
MANAGED	= yes
!endif

MCSFLAGS = /warnaserror-

!if "$(DEBUG)" == "yes"
!if "$(OPTIMIZE)" == "yes"
MCSFLAGS 		= $(MCSFLAGS) -debug:pdbonly
!else
MCSFLAGS 		= $(MCSFLAGS) -debug
!endif
MCSFLAGS 		= $(MCSFLAGS) -define:DEBUG
!endif

!if "$(DEBUG)" == "no"
MCSFLAGS 		= $(MCSFLAGS) -debug:pdbonly
!endif

!if "$(OPTIMIZE)" == "yes"
MCSFLAGS 		= $(MCSFLAGS) -optimize+
!endif

!if "$(MANAGED)" == "yes"
MCSFLAGS		= $(MCSFLAGS) -define:MANAGED
!endif

!if "$(UNITY)" == "yes"
MCSFLAGS		= $(MCSFLAGS) -define:UNITY
!endif

# Define for SupressMessage to work
#MCSFLAGS		= $(MCSFLAGS) -define:CODE_ANALYSIS

!if "$(FRAMEWORK)" == "3.5"
MCSFLAGS = $(MCSFLAGS) /noconfig /nostdlib+ /define:DOTNET3_5
MCSFLAGS = $(MCSFLAGS) /reference:"$(FRAMEWORKDIR)\v2.0.50727\mscorlib.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(FRAMEWORKDIR)\v2.0.50727\System.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(FRAMEWORKDIR)\v2.0.50727\System.Data.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(PROGRAMFILES)\Reference Assemblies\Microsoft\Framework\v3.5\System.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(PROGRAMFILES)\Reference Assemblies\Microsoft\Framework\v3.0\System.Runtime.Serialization.dll"
!elseif "$(FRAMEWORK)" == "net10"
NET10DIR=C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\10.0.3\ref\net10.0
MCSFLAGS = $(MCSFLAGS) /deterministic+ /highentropyva+ /unsafe- /checked- /fullpaths
MCSFLAGS = $(MCSFLAGS) /define:NET;NET10_0;NETCOREAPP;NET5_0_OR_GREATER;NET6_0_OR_GREATER;NET7_0_OR_GREATER;NET8_0_OR_GREATER;NET9_0_OR_GREATER;NET10_0_OR_GREATER;NETCOREAPP1_0_OR_GREATER;NETCOREAPP1_1_OR_GREATER;NETCOREAPP2_0_OR_GREATER;NETCOREAPP2_1_OR_GREATER;NETCOREAPP2_2_OR_GREATER;NETCOREAPP3_0_OR_GREATER;NETCOREAPP3_1_OR_GREATER
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\Microsoft.CSharp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\Microsoft.VisualBasic.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\Microsoft.VisualBasic.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\Microsoft.Win32.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\Microsoft.Win32.Registry.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\mscorlib.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\netstandard.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.AppContext.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Buffers.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Collections.Concurrent.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Collections.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Collections.Immutable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Collections.NonGeneric.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Collections.Specialized.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.Annotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.DataAnnotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.EventBasedAsync.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ComponentModel.TypeConverter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Configuration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Console.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Data.Common.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Data.DataSetExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Data.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.Contracts.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.Debug.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.DiagnosticSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.FileVersionInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.Process.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.StackTrace.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.TextWriterTraceListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.Tools.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.TraceSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Diagnostics.Tracing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Drawing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Drawing.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Dynamic.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Formats.Asn1.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Formats.Tar.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Globalization.Calendars.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Globalization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Globalization.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Compression.Brotli.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Compression.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Compression.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Compression.ZipFile.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.FileSystem.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.FileSystem.DriveInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.FileSystem.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.FileSystem.Watcher.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.IsolatedStorage.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.MemoryMappedFiles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Pipelines.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Pipes.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.Pipes.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.IO.UnmanagedMemoryStream.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Linq.AsyncEnumerable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Linq.Expressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Linq.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Linq.Queryable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Memory.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Http.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Http.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.HttpListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Mail.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.NameResolution.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.NetworkInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Ping.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Quic.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Requests.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.ServerSentEvents.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.ServicePoint.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.Sockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.WebClient.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.WebHeaderCollection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.WebProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.WebSockets.Client.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Net.WebSockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Numerics.Vectors.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ObjectModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.DispatchProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Emit.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Emit.ILGeneration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Emit.Lightweight.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Metadata.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Reflection.TypeExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Resources.Reader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Resources.ResourceManager.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Resources.Writer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.CompilerServices.Unsafe.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.CompilerServices.VisualC.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Handles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.InteropServices.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.InteropServices.JavaScript.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.InteropServices.RuntimeInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Intrinsics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Loader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Serialization.Formatters.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Serialization.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Serialization.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Runtime.Serialization.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Claims.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.Algorithms.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.Cng.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.Csp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.OpenSsl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Cryptography.X509Certificates.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Principal.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.Principal.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Security.SecureString.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ServiceModel.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ServiceProcess.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.Encoding.CodePages.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.Encoding.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.Encodings.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Text.RegularExpressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Channels.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Overlapped.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Tasks.Dataflow.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Tasks.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Tasks.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Tasks.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Thread.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.ThreadPool.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Threading.Timer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Transactions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Transactions.Local.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.ValueTuple.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Web.HttpUtility.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.ReaderWriter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.XmlDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.XmlSerializer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.XPath.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\System.Xml.XPath.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET10DIR)\WindowsBase.dll"
!elseif "$(FRAMEWORK)" == "net80"
NET80DIR=C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\8.0.24\ref\net8.0
MCSFLAGS = $(MCSFLAGS) /deterministic+ /highentropyva+ /unsafe- /checked- /fullpaths
MCSFLAGS = $(MCSFLAGS) /define:NET;NET8_0;NETCOREAPP;NET5_0_OR_GREATER;NET6_0_OR_GREATER;NET7_0_OR_GREATER;NET8_0_OR_GREATER;NETCOREAPP1_0_OR_GREATER;NETCOREAPP1_1_OR_GREATER;NETCOREAPP2_0_OR_GREATER;NETCOREAPP2_1_OR_GREATER;NETCOREAPP2_2_OR_GREATER;NETCOREAPP3_0_OR_GREATER;NETCOREAPP3_1_OR_GREATER
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\Microsoft.CSharp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\Microsoft.VisualBasic.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\Microsoft.VisualBasic.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\Microsoft.Win32.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\Microsoft.Win32.Registry.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\mscorlib.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\netstandard.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.AppContext.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Buffers.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Collections.Concurrent.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Collections.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Collections.Immutable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Collections.NonGeneric.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Collections.Specialized.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.Annotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.DataAnnotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.EventBasedAsync.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ComponentModel.TypeConverter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Configuration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Console.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Data.Common.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Data.DataSetExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Data.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.Contracts.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.Debug.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.DiagnosticSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.FileVersionInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.Process.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.StackTrace.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.TextWriterTraceListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.Tools.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.TraceSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Diagnostics.Tracing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Drawing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Drawing.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Dynamic.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Formats.Asn1.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Formats.Tar.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Globalization.Calendars.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Globalization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Globalization.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Compression.Brotli.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Compression.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Compression.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Compression.ZipFile.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.FileSystem.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.FileSystem.DriveInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.FileSystem.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.FileSystem.Watcher.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.IsolatedStorage.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.MemoryMappedFiles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Pipes.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.Pipes.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.IO.UnmanagedMemoryStream.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Linq.Expressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Linq.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Linq.Queryable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Memory.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Http.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Http.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.HttpListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Mail.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.NameResolution.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.NetworkInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Ping.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Quic.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Requests.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.ServicePoint.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.Sockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.WebClient.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.WebHeaderCollection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.WebProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.WebSockets.Client.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Net.WebSockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Numerics.Vectors.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ObjectModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.DispatchProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Emit.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Emit.ILGeneration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Emit.Lightweight.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Metadata.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Reflection.TypeExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Resources.Reader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Resources.ResourceManager.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Resources.Writer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.CompilerServices.Unsafe.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.CompilerServices.VisualC.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Handles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.InteropServices.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.InteropServices.JavaScript.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.InteropServices.RuntimeInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Intrinsics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Loader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Serialization.Formatters.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Serialization.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Serialization.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Runtime.Serialization.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Claims.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.Algorithms.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.Cng.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.Csp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.OpenSsl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Cryptography.X509Certificates.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Principal.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.Principal.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Security.SecureString.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ServiceModel.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ServiceProcess.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.Encoding.CodePages.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.Encoding.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.Encodings.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Text.RegularExpressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Channels.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Overlapped.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Tasks.Dataflow.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Tasks.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Tasks.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Tasks.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Thread.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.ThreadPool.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Threading.Timer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Transactions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Transactions.Local.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.ValueTuple.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Web.HttpUtility.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.ReaderWriter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.XmlDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.XmlSerializer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.XPath.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\System.Xml.XPath.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET80DIR)\WindowsBase.dll"
!elseif "$(FRAMEWORK)" == "net60"
NET60DIR=C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\6.0.36\ref\net6.0
MCSFLAGS = $(MCSFLAGS) /deterministic+ /highentropyva+ /unsafe- /checked- /fullpaths
MCSFLAGS = $(MCSFLAGS) /noconfig /nostdlib+ /define:TRACE;DEBUG;NET;NET6_0;NETCOREAPP;NET5_0_OR_GREATER;NET6_0_OR_GREATER;NETCOREAPP1_0_OR_GREATER;NETCOREAPP1_1_OR_GREATER;NETCOREAPP2_0_OR_GREATER;NETCOREAPP2_1_OR_GREATER;NETCOREAPP2_2_OR_GREATER;NETCOREAPP3_0_OR_GREATER;NETCOREAPP3_1_OR_GREATER
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\Microsoft.CSharp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\Microsoft.VisualBasic.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\Microsoft.VisualBasic.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\Microsoft.Win32.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\Microsoft.Win32.Registry.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\mscorlib.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\netstandard.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.AppContext.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Buffers.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Collections.Concurrent.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Collections.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Collections.Immutable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Collections.NonGeneric.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Collections.Specialized.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.Annotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.DataAnnotations.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.EventBasedAsync.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ComponentModel.TypeConverter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Configuration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Console.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Data.Common.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Data.DataSetExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Data.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.Contracts.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.Debug.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.DiagnosticSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.FileVersionInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.Process.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.StackTrace.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.TextWriterTraceListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.Tools.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.TraceSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Diagnostics.Tracing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Drawing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Drawing.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Dynamic.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Formats.Asn1.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Globalization.Calendars.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Globalization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Globalization.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Compression.Brotli.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Compression.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Compression.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Compression.ZipFile.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.FileSystem.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.FileSystem.DriveInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.FileSystem.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.FileSystem.Watcher.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.IsolatedStorage.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.MemoryMappedFiles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Pipes.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.Pipes.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.IO.UnmanagedMemoryStream.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Linq.Expressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Linq.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Linq.Queryable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Memory.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Http.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Http.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.HttpListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Mail.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.NameResolution.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.NetworkInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Ping.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Requests.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.ServicePoint.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.Sockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.WebClient.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.WebHeaderCollection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.WebProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.WebSockets.Client.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Net.WebSockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Numerics.Vectors.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ObjectModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.DispatchProxy.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Emit.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Emit.ILGeneration.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Emit.Lightweight.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Metadata.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Reflection.TypeExtensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Resources.Reader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Resources.ResourceManager.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Resources.Writer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.CompilerServices.Unsafe.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.CompilerServices.VisualC.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Handles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.InteropServices.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.InteropServices.RuntimeInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Intrinsics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Loader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Serialization.Formatters.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Serialization.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Serialization.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Runtime.Serialization.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.AccessControl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Claims.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.Algorithms.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.Cng.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.Csp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.OpenSsl.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Cryptography.X509Certificates.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Principal.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.Principal.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Security.SecureString.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ServiceModel.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ServiceProcess.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.Encoding.CodePages.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.Encoding.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.Encodings.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Text.RegularExpressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Channels.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Overlapped.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Tasks.Dataflow.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Tasks.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Tasks.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Tasks.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Thread.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.ThreadPool.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Threading.Timer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Transactions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Transactions.Local.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.ValueTuple.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Web.HttpUtility.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.ReaderWriter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.XmlDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.XmlSerializer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.XPath.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\System.Xml.XPath.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NET60DIR)\WindowsBase.dll"
!elseif "$(FRAMEWORK)" == "netstandard2_1"
NETSTANDARDDIR=C:\Program Files\dotnet\packs\NETStandard.Library.Ref\2.1.0\ref\netstandard2.1
MCSFLAGS = $(MCSFLAGS) /deterministic+ /highentropyva+ /unsafe- /checked- /fullpaths
MCSFLAGS = $(MCSFLAGS) /noconfig /nostdlib+ /define:NETSTANDARD;NETSTANDARD2_0;NETSTANDARD1_0_OR_GREATER;NETSTANDARD1_1_OR_GREATER;NETSTANDARD1_2_OR_GREATER;NETSTANDARD1_3_OR_GREATER;NETSTANDARD1_4_OR_GREATER;NETSTANDARD1_5_OR_GREATER;NETSTANDARD1_6_OR_GREATER;NETSTANDARD2_0_OR_GREATER
MCSFLAGS = $(MCSFLAGS) /reference:"$(NUGET_PACKAGES)\microsoft.win32.registry\5.0.0\lib\netstandard2.0\Microsoft.Win32.Registry.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\Microsoft.Win32.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\mscorlib.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\netstandard.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.AppContext.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Collections.Concurrent.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Collections.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Collections.NonGeneric.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Collections.Specialized.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ComponentModel.Composition.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ComponentModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ComponentModel.EventBasedAsync.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ComponentModel.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ComponentModel.TypeConverter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Console.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Core.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Data.Common.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Data.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.Contracts.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.Debug.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.FileVersionInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.Process.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.StackTrace.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.TextWriterTraceListener.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.Tools.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.TraceSource.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Diagnostics.Tracing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Drawing.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Drawing.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Dynamic.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Globalization.Calendars.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Globalization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Globalization.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.Compression.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.Compression.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.Compression.ZipFile.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.FileSystem.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.FileSystem.DriveInfo.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.FileSystem.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.FileSystem.Watcher.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.IsolatedStorage.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.MemoryMappedFiles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.Pipes.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.IO.UnmanagedMemoryStream.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Linq.Expressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Linq.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Linq.Queryable.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Http.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.NameResolution.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.NetworkInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Ping.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Requests.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Security.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.Sockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.WebHeaderCollection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.WebSockets.Client.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Net.WebSockets.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ObjectModel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Reflection.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Reflection.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Reflection.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Resources.Reader.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Resources.ResourceManager.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Resources.Writer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.CompilerServices.VisualC.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Handles.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.InteropServices.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.InteropServices.RuntimeInformation.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Numerics.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Serialization.Formatters.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Serialization.Json.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Serialization.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Runtime.Serialization.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Claims.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Cryptography.Algorithms.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Cryptography.Csp.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Cryptography.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Cryptography.Primitives.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Cryptography.X509Certificates.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.Principal.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Security.SecureString.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ServiceModel.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Text.Encoding.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Text.Encoding.Extensions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Text.RegularExpressions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.Overlapped.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.Tasks.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.Tasks.Parallel.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.Thread.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.ThreadPool.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Threading.Timer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Transactions.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.ValueTuple.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Web.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Windows.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.Linq.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.ReaderWriter.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.Serialization.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.XDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.XmlDocument.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.XmlSerializer.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.XPath.dll"
MCSFLAGS = $(MCSFLAGS) /reference:"$(NETSTANDARDDIR)\System.Xml.XPath.XDocument.dll"
!endif

!if "$(ice_src_dist)" != ""
!if "$(ice_cpp_dir)" == "$(ice_dir)\cpp"
SLICE2CS		= $(ice_cpp_dir)\bin\slice2cs.exe
SLICEPARSERLIB		= $(ice_cpp_dir)\lib\slice.lib
!if !exist ("$(SLICEPARSERLIB)")
SLICEPARSERLIB		= $(ice_cpp_dir)\lib\sliced.lib
!endif
!else
SLICE2CS		= $(ice_cpp_dir)\bin$(x64suffix)\slice2cs.exe
SLICEPARSERLIB		= $(ice_cpp_dir)\lib$(x64suffix)\slice.lib
!if !exist ("$(SLICEPARSERLIB)")
SLICEPARSERLIB		= $(ice_cpp_dir)\lib$(x64suffix)\sliced.lib
!endif
!endif
!else
SLICE2CS		= $(ice_dir)\bin\slice2cs.exe
SLICEPARSERLIB		= $(ice_dir)\lib\slice.lib
!endif

EVERYTHING		= all clean install depend
EVERYTHING_EXCEPT_INSTALL = all clean depend

.SUFFIXES:
.SUFFIXES:		.cs .ice

DEPEND_DIR 	= .depend.mak

!if "$(GEN_SRCS)" != ""
$(GEN_SRCS): "$(SLICE2CS)" "$(SLICEPARSERLIB)"
GEN_DEPENDS = $(GEN_SRCS:.cs=.d)
GEN_DEPENDS = $(GEN_DEPENDS:generated\=.depend.mak\)
DEPENDS = $(DEPENDS) $(GEN_DEPENDS)
!endif

!if "$(CGEN_SRCS)" != ""
$(CGEN_SRCS): "$(SLICE2CS)" "$(SLICEPARSERLIB)"
CGEN_DEPENDS = $(CGEN_SRCS:.cs=.d)
CGEN_DEPENDS = $(CGEN_DEPENDS:generated\=.depend.mak\)
DEPENDS = $(DEPENDS) $(CGEN_DEPENDS)
!endif

!if "$(SGEN_SRCS)" != ""
$(SGEN_SRCS): "$(SLICE2CS)" "$(SLICEPARSERLIB)"
SGEN_DEPENDS = $(SGEN_SRCS:.cs=.d)
SGEN_DEPENDS = $(SGEN_DEPENDS:generated\=.depend.mak\)
DEPENDS = $(DEPENDS) $(SGEN_DEPENDS)
!endif

!if "$(GEN_AMD_SRCS)" != ""
$(GEN_AMD_SRCS): "$(SLICE2CS)" "$(SLICEPARSERLIB)"
GEN_AMD_DEPENDS = $(GEN_AMD_SRCS:.cs=.d)
GEN_AMD_DEPENDS = $(GEN_AMD_DEPENDS:generated\=.depend.mak\)
DEPENDS = $(DEPENDS) $(GEN_AMD_DEPENDS)
!endif

!if "$(SAMD_GEN_SRCS)" != ""
$(SAMD_GEN_SRCS): "$(SLICE2CS)" "$(SLICEPARSERLIB)"
SAMD_GEN_DEPENDS = $(SAMD_GEN_SRCS:.cs=.d)
SAMD_GEN_DEPENDS = $(SAMD_GEN_DEPENDS:generated\=.depend.mak\)
DEPENDS = $(DEPENDS) $(SAMD_GEN_DEPENDS)
!endif

!if exist(.depend.mak)
!include .depend.mak
!endif

depend::

!if "$(DEPENDS)" != ""
depend::
	@del /q .depend.mak

depend:: $(DEPENDS)
!endif

{$(SDIR)}.ice{$(DEPEND_DIR)}.d:
	@echo Generating dependencies for $<
	@"$(SLICE2CS)" --output-dir $(GDIR) $(SLICE2CSFLAGS) --depend $< |\
	cscript /NoLogo $(top_srcdir)\..\config\makedepend-slice.vbs $(*F).ice

{$(SDIR)}.ice{$(GDIR)}.cs:
	"$(SLICE2CS)" --output-dir $(GDIR) $(SLICE2CSFLAGS) $<

all:: $(TARGETS)

AL      = al
POLICY  = policy.$(SHORT_VERSION).$(PKG)

!if "$(generate_policies)" == "yes" && "$(POLICY_TARGET)" != ""
all:: $(assembliesdir)/$(POLICY_TARGET)
!endif

clean::
	del /q $(TARGETS) *.pdb

!if "$(GEN_SRCS)" != ""
clean::
	del /q $(GEN_SRCS)
!endif
!if "$(CGEN_SRCS)" != ""
clean::
	del /q $(CGEN_SRCS)
!endif
!if "$(SGEN_SRCS)" != ""
clean::
	del /q $(SGEN_SRCS)
!endif
!if "$(GEN_AMD_SRCS)" != ""
clean::
	del /q $(GEN_AMD_SRCS)
!endif
!if "$(SAMD_GEN_SRCS)" != ""
clean::
	del /q $(SAMD_GEN_SRCS)
!endif

!if "$(generate_policies)" == "yes" && "$(POLICY_TARGET)" != ""

$(assembliesdir)/$(POLICY_TARGET):
!if "$(PUBLIC_KEY_TOKEN)" == ""
!if "$(ice_src_dist)" != ""
	@sn -q -p "$(KEYFILE)" tmp.pub && \
	sn -q -t tmp.pub > tmp.publicKeyToken && \
	set /P TMP_TOKEN= < tmp.publicKeyToken && \
        cmd /c "set PUBLIC_KEY_TOKEN=%TMP_TOKEN:~-16% && \
	del tmp.pub tmp.publicKeyToken && \
	nmake /nologo /f Makefile.mak policy"
!else
	@sn -q -T $(ice_dir)\Assemblies\Ice.dll > tmp.publicKeyToken && \
	set /P TMP_TOKEN= < tmp.publicKeyToken && \
        cmd /c "set PUBLIC_KEY_TOKEN=%TMP_TOKEN:~-16% && \
	del tmp.publicKeyToken && \
	nmake /nologo /f Makefile.mak policy"
!endif
!endif

publicKeyToken = $(PUBLIC_KEY_TOKEN: =)

policy:
        @echo <<$(POLICY)
<configuration>
  <runtime>
    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
      <dependentAssembly>
        <assemblyIdentity name="$(PKG)" publicKeyToken="$(publicKeyToken)" culture=""/>
        <publisherPolicy apply="yes"/>
        <bindingRedirect oldVersion="$(SHORT_VERSION).0.0 - $(SHORT_VERSION).1.0" newVersion="$(VERSION).0"/>
      </dependentAssembly>
    </assemblyBinding>
  </runtime>
</configuration>
<<KEEP
	$(AL) /link:$(POLICY) /version:0.0.0.0 /out:$(POLICY_TARGET) /keyfile:"$(KEYFILE)"
	move $(POLICY) $(assembliesdir)
	move $(POLICY_TARGET) $(assembliesdir)

clean::
	del /q $(assembliesdir)\$(POLICY) $(assembliesdir)\$(POLICY_TARGET)

!endif

install::
