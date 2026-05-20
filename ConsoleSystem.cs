// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleSystem
using Facepunch.Utility;
using Network;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

public class ConsoleSystem
{
	public class Arg
	{
		public Command cmd;

		public bool Unrestricted;

		public bool FromClient;

		public string ArgsStr = string.Empty;

		public string[] Args;

		public bool Invalid = true;

		internal string Reply = string.Empty;

		[NonSerialized]
		public Connection connection;

		public Arg(string rconCommand)
		{
			rconCommand = RemoveInvalidCharacters(rconCommand);
			BuildCommand(rconCommand);
		}

		private void BuildCommand(string command)
		{
			if (string.IsNullOrEmpty(command))
			{
				Invalid = true;
				return;
			}
			if (command.IndexOf('.') <= 0 || command.IndexOf(' ', 0, command.IndexOf('.')) != -1)
			{
				command = "global." + command;
			}
			if (command.IndexOf('.') <= 0)
			{
				return;
			}
			string text = command.Substring(0, command.IndexOf('.'));
			if (text.Length <= 1)
			{
				return;
			}
			text = text.ToLower();
			string text2 = command.Substring(text.Length + 1);
			if (text2.Length > 1)
			{
				if (text2.IndexOf(' ') > 0)
				{
					ArgsStr = text2.Substring(text2.IndexOf(' '));
					ArgsStr = ArgsStr.Trim();
					Args = ArgsStr.SplitQuotesStrings();
					text2 = text2.Substring(0, text2.IndexOf(' '));
					text2.ToLower();
				}
				cmd = Index.Find(text + "." + text2);
				Invalid = (cmd == null);
			}
		}

		private static string RemoveInvalidCharacters(string str)
		{
			if (str == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in str)
			{
				if (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSeparator(c) || char.IsSymbol(c) || c == '\n' || c == '\t')
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		public bool CheckPermissions()
		{
			if (cmd == null)
			{
				return false;
			}
			if (Unrestricted)
			{
				return true;
			}
			if (FromClient)
			{
				return cmd.isClient;
			}
			if (cmd.isAdmin)
			{
				if (connection == null)
				{
					return true;
				}
				if (connection.connected && connection.authLevel > 0)
				{
					return true;
				}
			}
			if (cmd.isUser && connection != null && connection.connected)
			{
				return true;
			}
			return false;
		}

		public void ReplyWith(string strValue)
		{
			Reply = strValue;
		}

		public bool HasArgs(int iMinimum = 1)
		{
			if (Args == null)
			{
				return false;
			}
			return Args.Length >= iMinimum;
		}

		public void SetConnection(Connection usr)
		{
			if (usr.connected)
			{
				connection = usr;
			}
		}

		public string GetString(int iArg, string def = "")
		{
			if (HasArgs(iArg + 1))
			{
				return Args[iArg];
			}
			return def;
		}

		public int GetInt(int iArg, int def = 0)
		{
			string @string = GetString(iArg, null);
			if (@string == null)
			{
				return def;
			}
			if (int.TryParse(@string, out int result))
			{
				return result;
			}
			return def;
		}

		public uint GetUInt(int iArg, uint def = 0)
		{
			string @string = GetString(iArg, null);
			if (@string == null)
			{
				return def;
			}
			if (uint.TryParse(@string, out uint result))
			{
				return result;
			}
			return def;
		}

		public ulong GetUInt64(int iArg, ulong def = 0)
		{
			string @string = GetString(iArg, null);
			if (@string == null)
			{
				return def;
			}
			if (ulong.TryParse(@string, out ulong result))
			{
				return result;
			}
			return def;
		}

		public float GetFloat(int iArg, float def = 0f)
		{
			string @string = GetString(iArg, null);
			if (@string == null)
			{
				return def;
			}
			if (float.TryParse(@string, out float result))
			{
				return result;
			}
			return def;
		}

		public bool GetBool(int iArg, bool def = false)
		{
			string @string = GetString(iArg, null);
			if (@string == null)
			{
				return def;
			}
			if (bool.TryParse(@string, out bool result))
			{
				return result;
			}
			return def;
		}

		public Vector3 GetVector3(int iArg, Vector3 def)
		{
			return GetString(iArg, null)?.ToVector3() ?? def;
		}

		public Color GetColor(int iArg, Color def)
		{
			return GetString(iArg, null)?.ToColor() ?? def;
		}
	}

	public class Factory : Attribute
	{
		public string Name;

		public Factory(string systemName)
		{
			Name = systemName;
		}
	}

	public class ConsoleAttribute : Attribute
	{
		public virtual void Setup(Command sys)
		{
		}
	}

	[AttributeUsage(AttributeTargets.All)]
	public sealed class Admin : ConsoleAttribute
	{
		public override void Setup(Command sys)
		{
			sys.isAdmin = true;
		}
	}

	[AttributeUsage(AttributeTargets.All)]
	public sealed class User : ConsoleAttribute
	{
		public override void Setup(Command sys)
		{
			sys.isUser = true;
		}
	}

	[AttributeUsage(AttributeTargets.All)]
	public sealed class ClientInfo : ConsoleAttribute
	{
		public override void Setup(Command sys)
		{
			sys.isClient = true;
			sys.isClientInfo = true;
			Action<Arg> oc = sys.Call;
			sys.Call = delegate(Arg arg)
			{
				string b = sys.GetString();
				oc(arg);
				string text = sys.GetString();
				if (!(text == b))
				{
					ClientRunOnServer(BuildCommand("setinfo", sys.namefull, text));
				}
			};
		}
	}

	[AttributeUsage(AttributeTargets.All)]
	public sealed class Client : ConsoleAttribute
	{
		public override void Setup(Command sys)
		{
			sys.isClient = true;
		}
	}

	[AttributeUsage(AttributeTargets.All)]
	public sealed class Help : ConsoleAttribute
	{
		public string helpDescription;

		public string argsDescription;

		public Help(string strHelp, string strArgs = "")
		{
			helpDescription = strHelp;
			argsDescription = strArgs;
		}

		public override void Setup(Command sys)
		{
			sys.description = helpDescription;
			sys.arguments = argsDescription;
		}
	}

	public class Command
	{
		public string name;

		public string parent;

		public string namefull;

		public Func<string> GetString;

		public Action<string> SetString;

		public Action<Arg> Call;

		public bool isCommand;

		public bool isVariable;

		public bool isSaved;

		public bool isAdmin;

		public bool isUser;

		public bool isClient;

		public bool isClientInfo;

		public string description = "no description";

		public string arguments = "void";

		public event Action<Command> OnValueChanged;

		internal void ValueChanged()
		{
			if (this.OnValueChanged != null)
			{
				this.OnValueChanged(this);
			}
		}

		public float GetFloat()
		{
			return GetString().ToFloat();
		}

		public void SetFloat(float f)
		{
			string text = f.ToString("0.00");
			if (!(GetString() == text))
			{
				SetString(text);
				ValueChanged();
			}
		}

		public bool GetBool()
		{
			return GetString().ToBool();
		}

		public void SetBool(bool val)
		{
			if (GetBool() != val)
			{
				SetString((!val) ? "0" : "1");
				ValueChanged();
			}
		}
	}

	public static class Index
	{
		private static bool isBuilt = false;

		private static List<Command> list = new List<Command>();

		private static Dictionary<string, Command> dictionary = new Dictionary<string, Command>(StringComparer.OrdinalIgnoreCase);

		public static List<Command> GetAll()
		{
			Build();
			return list;
		}

		public static Command Find(string strName)
		{
			Build();
			if (!strName.Contains("."))
			{
				strName = "global." + strName;
			}
			if (!dictionary.TryGetValue(strName, out Command value))
			{
				return null;
			}
			return value;
		}

		private static void Build()
		{
			if (isBuilt)
			{
				return;
			}
			isBuilt = true;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type[] types = assemblies[i].GetTypes();
				for (int j = 0; j < types.Length; j++)
				{
					object[] customAttributes = types[j].GetCustomAttributes(typeof(Factory), inherit: false);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						Factory factory = customAttributes[0] as Factory;
						BuildFields(types[j], factory);
						BuildProperties(types[j], factory);
						BuildFunctions(types[j], factory);
					}
				}
			}
		}

		private static void BuildFields(Type type, Factory factory)
		{
			FieldInfo[] fields = type.GetFields();
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (fieldInfo.IsStatic)
				{
					Type fieldType = fieldInfo.FieldType;
					FieldInfo fieldCopy = fieldInfo;
					Command obj = new Command();
					obj.name = fieldInfo.Name;
					obj.parent = factory.Name;
					obj.namefull = factory.Name + "." + fieldInfo.Name;
					obj.isVariable = true;
					obj.GetString = (() => fieldCopy.GetValue(null).ToString());
					if (fieldType == typeof(float))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToFloat());
						};
					}
					if (fieldType == typeof(int))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToInt());
						};
					}
					if (fieldType == typeof(string))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str);
						};
					}
					if (fieldType == typeof(bool))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToBool());
						};
					}
					obj.Call = delegate(Arg arg)
					{
						if (arg.HasArgs() && !(obj.GetString() == arg.Args[0]))
						{
							obj.SetString(arg.Args[0]);
							obj.ValueChanged();
						}
					};
					DoGenericSetup(obj, fieldInfo.GetCustomAttributes(inherit: true));
					dictionary.Add(obj.namefull, obj);
					list.Add(obj);
				}
			}
		}

		private static string BuildProperties(Type type, Factory factory)
		{
			string empty = string.Empty;
			PropertyInfo[] properties = type.GetProperties();
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (propertyInfo.GetGetMethod().IsStatic)
				{
					PropertyInfo fieldCopy = propertyInfo;
					Type propertyType = propertyInfo.PropertyType;
					Command obj = new Command();
					obj.name = propertyInfo.Name;
					obj.parent = factory.Name;
					obj.namefull = factory.Name + "." + propertyInfo.Name;
					obj.isVariable = true;
					obj.GetString = (() => fieldCopy.GetValue(null, null).ToString());
					if (propertyType == typeof(float))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToFloat(), null);
						};
					}
					if (propertyType == typeof(int))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToInt(), null);
						};
					}
					if (propertyType == typeof(string))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str, null);
						};
					}
					if (propertyType == typeof(bool))
					{
						obj.SetString = delegate(string str)
						{
							fieldCopy.SetValue(null, str.ToBool(), null);
						};
					}
					obj.Call = delegate(Arg arg)
					{
						if (arg.HasArgs())
						{
							obj.SetString(arg.Args[0]);
						}
					};
					DoGenericSetup(obj, propertyInfo.GetCustomAttributes(inherit: true));
					dictionary.Add(obj.namefull, obj);
					list.Add(obj);
				}
			}
			return empty;
		}

		private static string BuildFunctions(Type type, Factory factory)
		{
			string empty = string.Empty;
			MethodInfo[] methods = type.GetMethods();
			MethodInfo[] array = methods;
			foreach (MethodInfo methodInfo in array)
			{
				if (!methodInfo.IsStatic)
				{
					continue;
				}
				object[] customAttributes = methodInfo.GetCustomAttributes(inherit: true);
				if (customAttributes.Length == 0)
				{
					continue;
				}
				MethodInfo fieldCopy = methodInfo;
				Command command = new Command();
				command.name = methodInfo.Name;
				command.parent = factory.Name;
				command.namefull = factory.Name + "." + methodInfo.Name;
				command.isCommand = true;
				command.GetString = (() => string.Empty);
				command.SetString = delegate
				{
				};
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == 0)
				{
					command.Call = delegate
					{
						fieldCopy.Invoke(null, null);
					};
				}
				else if (parameters.Length == 1 && parameters[0].ParameterType == typeof(Arg))
				{
					command.Call = delegate(Arg arg)
					{
						object[] parameters2 = new Arg[1]
						{
							arg
						};
						fieldCopy.Invoke(null, parameters2);
					};
				}
				else
				{
					string text = string.Empty;
					ParameterInfo[] array2 = parameters;
					foreach (ParameterInfo parameterInfo in array2)
					{
						text = text + parameterInfo.ParameterType.ToString() + ", ";
					}
					text = text.Trim(' ', ',');
					UnityEngine.Debug.LogWarning("Fucked up Console Function! " + command.namefull + " (" + text + ") ");
				}
				DoGenericSetup(command, methodInfo.GetCustomAttributes(inherit: true));
				dictionary.Add(command.namefull, command);
				list.Add(command);
			}
			return empty;
		}

		private static void DoGenericSetup(Command cmd, object[] attributes)
		{
			cmd.namefull = cmd.namefull.ToLower();
			cmd.name = cmd.name.ToLower();
			cmd.parent = cmd.parent.ToLower();
			for (int i = 0; i < attributes.Length; i++)
			{
				((ConsoleAttribute)attributes[i])?.Setup(cmd);
			}
		}
	}

	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class Saved : ConsoleAttribute
	{
		public override void Setup(Command sys)
		{
			sys.isSaved = true;
		}
	}

	public struct RunOptions
	{
		public bool forwardToServer;

		public bool giveFeedback;
	}

	public class SystemRealm
	{
		public bool isServer;

		public void File(RunOptions options, string strFile)
		{
			string[] array = strFile.Split(new char[1]
			{
				'\n'
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text[0] != '#')
				{
					Normal(options, text);
				}
			}
		}

		public bool Quiet(string strCommand, params object[] args)
		{
			return Normal(new RunOptions
			{
				forwardToServer = true
			}, strCommand, args);
		}

		public bool Normal(string strCommand, params object[] args)
		{
			return Normal(new RunOptions
			{
				forwardToServer = true,
				giveFeedback = true
			}, strCommand, args);
		}

		public bool Normal(RunOptions options, string strCommand, params object[] args)
		{
			string text = BuildCommand(strCommand, args);
			Arg arg = new Arg(text);
			arg.FromClient = !isServer;
			if (!arg.Invalid && arg.CheckPermissions())
			{
				bool flag = Run.Internal(arg, options.giveFeedback);
				if (options.giveFeedback && flag && arg.Reply != null && arg.Reply.Length > 0)
				{
					UnityEngine.Debug.Log(arg.Reply);
				}
				return flag;
			}
			if (isServer || !options.forwardToServer || !ClientRunOnServer(text))
			{
				if (options.giveFeedback)
				{
					UnityEngine.Debug.Log("Command not found");
				}
				return false;
			}
			return true;
		}
	}

	public static class Run
	{
		public static SystemRealm Client = new SystemRealm();

		public static SystemRealm Server = new SystemRealm
		{
			isServer = true
		};

		internal static bool Unrestricted(string strCommand, bool WantsFeedback = false)
		{
			Arg arg = new Arg(strCommand);
			arg.Unrestricted = true;
			if (arg.Invalid)
			{
				if (WantsFeedback)
				{
					UnityEngine.Debug.Log("Invalid command: " + strCommand);
				}
				return false;
			}
			bool result = Internal(arg, WantsFeedback);
			if (arg.Reply != null && arg.Reply.Length > 0)
			{
				UnityEngine.Debug.Log(arg.Reply);
			}
			return result;
		}

		internal static bool Internal(Arg arg, bool bWantReply = true)
		{
			if (arg.Invalid)
			{
				return false;
			}
			if (!arg.CheckPermissions())
			{
				return false;
			}
			string text = (!arg.cmd.isVariable) ? string.Empty : arg.cmd.GetString();
			try
			{
				arg.cmd.Call(arg);
			}
			catch (Exception ex)
			{
				arg.ReplyWith("Error: " + arg.cmd.namefull + " - " + ex.Message + " (" + ex.Source + ")");
				UnityEngine.Debug.LogException(ex);
				return false;
				IL_00ba:;
			}
			if (arg.cmd.isVariable)
			{
				string text2 = arg.cmd.GetString();
				if (text != text2)
				{
					if (bWantReply)
					{
						arg.ReplyWith(arg.cmd.namefull + ": changed from " + text.QuoteSafe() + " to " + text2.QuoteSafe());
					}
				}
				else
				{
					arg.ReplyWith(arg.cmd.namefull + ": " + text2.QuoteSafe());
				}
			}
			return true;
		}
	}

	public static void UpdateValuesFromCommandLine()
	{
		Dictionary<string, string> switches = CommandLine.GetSwitches();
		foreach (KeyValuePair<string, string> item in switches)
		{
			string text = item.Value;
			if (text == string.Empty)
			{
				text = "1";
			}
			string str = item.Key.Substring(1);
			Run.Unrestricted(str + " " + text.QuoteSafe());
		}
	}

	public static bool ClientRunOnServer(string strCommand)
	{
		if (Net.cl == null || !Net.cl.IsConnected())
		{
			return false;
		}
		Net.cl.write.Start();
		Net.cl.write.PacketID(Message.Type.ConsoleCommand);
		Net.cl.write.String(strCommand);
		Net.cl.write.Send(new SendInfo(broadcast: true));
		return true;
	}

	internal static void OnConsoleMessage(Message packet)
	{
		UnityEngine.Debug.Log(packet.read.String());
	}

	internal static void OnConsoleCommand(Message packet)
	{
		Run.Client.Quiet(packet.read.String());
	}

	public static string SaveToConfigString(bool bServer)
	{
		string text = string.Empty;
		List<Command> list = (!bServer) ? Index.GetAll().FindAll((Command x) => x.isSaved && x.isClient) : Index.GetAll().FindAll((Command x) => x.isSaved && x.isAdmin);
		foreach (Command item in list)
		{
			text = text + item.namefull + " " + item.GetString().QuoteSafe();
			text += Environment.NewLine;
		}
		return text;
	}

	internal static string BuildCommand(string strCommand, params object[] args)
	{
		if (args == null || args.Length == 0)
		{
			return strCommand;
		}
		foreach (object obj in args)
		{
			if (obj == null)
			{
				strCommand += " \"\"";
			}
			else if (obj is Color)
			{
				Color color = (Color)obj;
				strCommand = strCommand + " " + $"{color.r},{color.g},{color.b},{color.a}".QuoteSafe();
			}
			else if (obj is Vector3)
			{
				Vector3 vector = (Vector3)obj;
				strCommand = strCommand + " " + $"{vector.x},{vector.y},{vector.z}".QuoteSafe();
			}
			else
			{
				strCommand = strCommand + " " + obj.ToString().QuoteSafe();
			}
		}
		return strCommand;
	}
}
