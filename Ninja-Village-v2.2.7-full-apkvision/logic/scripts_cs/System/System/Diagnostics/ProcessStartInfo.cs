using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.Diagnostics;

[StructLayout((LayoutKind)0)]
[TypeConverter(typeof(ExpandableObjectConverter))]
public sealed class ProcessStartInfo
{
	private string fileName;

	private string arguments;

	private string directory;

	private string verb;

	private ProcessWindowStyle windowStyle;

	private bool errorDialog;

	private IntPtr errorDialogParentHandle;

	private bool useShellExecute;

	private string userName;

	private string domain;

	private SecureString password;

	private string passwordInClearText;

	private bool loadUserProfile;

	private bool redirectStandardInput;

	private bool redirectStandardOutput;

	private bool redirectStandardError;

	private Encoding standardOutputEncoding;

	private Encoding standardErrorEncoding;

	private bool createNoWindow;

	private WeakReference weakParentProcess;

	internal StringDictionary environmentVariables;

	private static readonly string[] empty;

	private Collection<string> _argumentList;

	private IDictionary<string, string> environment;

	public Collection<string> ArgumentList => null;

	[SettingsBindable(true)]
	[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[MonitoringDescription("Command line arguments that will be passed to the application specified by the FileName property.")]
	[NotifyParentProperty(true)]
	[DefaultValue(null)]
	public string Arguments
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DefaultValue(null)]
	[MonitoringDescription("Set of environment variables that apply to this process and child processes.")]
	[NotifyParentProperty(true)]
	[Editor("System.Diagnostics.Design.StringDictionaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public StringDictionary EnvironmentVariables => null;

	[MonitoringDescription("Whether the process command input is read from the Process instance's StandardInput member.")]
	[NotifyParentProperty(true)]
	[DefaultValue(false)]
	public bool RedirectStandardInput
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[DefaultValue(false)]
	[MonitoringDescription("Whether the process output is written to the Process instance's StandardOutput member.")]
	[NotifyParentProperty(true)]
	public bool RedirectStandardOutput
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[NotifyParentProperty(true)]
	[MonitoringDescription("Whether the process's error output is written to the Process instance's StandardError member.")]
	[DefaultValue(false)]
	public bool RedirectStandardError => false;

	public Encoding StandardErrorEncoding => null;

	public Encoding StandardOutputEncoding => null;

	[NotifyParentProperty(true)]
	[DefaultValue(true)]
	[MonitoringDescription("Whether to use the operating system shell to start the process.")]
	public bool UseShellExecute
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[NotifyParentProperty(true)]
	public string UserName => null;

	public SecureString Password => null;

	[NotifyParentProperty(true)]
	public string Domain => null;

	[NotifyParentProperty(true)]
	public bool LoadUserProfile => false;

	[Editor("System.Diagnostics.Design.StartFileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[MonitoringDescription("The name of the application, document or URL to start.")]
	[SettingsBindable(true)]
	[DefaultValue(null)]
	[NotifyParentProperty(true)]
	[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public string FileName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[DefaultValue(null)]
	[NotifyParentProperty(true)]
	[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SettingsBindable(true)]
	[MonitoringDescription("The initial working directory for the process.")]
	[Editor("System.Diagnostics.Design.WorkingDirectoryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public string WorkingDirectory => null;

	internal bool HaveEnvVars => false;

	public Encoding StandardInputEncoding { get; }

	internal ProcessStartInfo(Process parent)
	{
	}

	public ProcessStartInfo(string fileName)
	{
	}
}
