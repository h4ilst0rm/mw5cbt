// MW5CBT - MechWarrior 5 Custom Build Tool
// https://github.com/h4ilst0rm/mw5cbt
//
// MW5CBT.csproj compiles this file together with a copy of the editor's MW5.cs in which
//   WriteAllLines(PakResponseFile, PakDirectories);
// becomes
//   WriteAllLines(PakResponseFile, MW5CBT.Rewrite(this, PakDirectories));

using System;
using System.Collections.Generic;
using System.IO;
using AutomationTool;

namespace MW5.Automation
{
	static class MW5CBT
	{
		const string ModsFolder = "Mods";
		const string Mount = "../../../MW5Mercs/";

		public static string[] Rewrite(PackageMW5Mod Cmd, string[] Lines)
		{
			Log("Start");

			// Where the cooker puts the mod's ModOverride content.
			string Root = String.Format("{0}/Saved/Cooked/WindowsNoEditor/MW5Mercs/Plugins/{1}/{2}", Cmd.ModPluginPath, Cmd.ModName, Cmd.ModSubstitutionPath);
			if (String.IsNullOrEmpty(Cmd.ModSubstitutionPath) || !Directory.Exists(Root + "/" + ModsFolder))
			{
				Log("no {0}/{1} folder, using default packaging", Cmd.ModSubstitutionPath, ModsFolder);
				Log("Stop");
				return Lines;
			}

			// PGI's line that packs the whole ModOverride folder into MW5Mercs/Content/.
			string DefaultLine = Line(Root + "/*", "Content/");
			int Index = Array.IndexOf(Lines, DefaultLine);
			if (Index < 0)
			{
				throw new AutomationException("MW5CBT: could not find the default override line in the pak response file, the editor's MW5.cs has probably changed. Expected: {0}", DefaultLine);
			}

			// Replace it with one line per entry: Mods/ goes to MW5Mercs/Plugins/, the rest keeps PGI's mapping.
			List<string> Result = new List<string>(Lines);
			Result.RemoveAt(Index);
			foreach (string Entry in Directory.GetFileSystemEntries(Root))
			{
				string Name = Path.GetFileName(Entry);
				string Source = Root + "/" + Name;
				string NewLine;
				if (String.Equals(Name, ModsFolder, StringComparison.OrdinalIgnoreCase))
				{
					NewLine = Line(Source + "/*", "Plugins/");
					CheckMods(Source, Cmd.ModSubstitutionPath);
				}
				else if (Directory.Exists(Entry))
				{
					NewLine = Line(Source + "/*", "Content/" + Name + "/");
				}
				else
				{
					NewLine = Line(Source, "Content/");
				}
				Result.Insert(Index++, NewLine);
			}

			Log("Stop");
			return Result.ToArray();
		}

		// Only Mods/<OtherMod>/Content/ lands in the other mod's content folder.
		static void CheckMods(string ModsRoot, string SubstitutionPath)
		{
			foreach (string File in Directory.GetFiles(ModsRoot))
			{
				Warn("{0}/{1} overrides nothing; move it into {0}/<OtherMod>/Content/", ModsFolder, Path.GetFileName(File));
			}
			foreach (string Dir in Directory.GetDirectories(ModsRoot))
			{
				string Mod = Path.GetFileName(Dir);
				if (Directory.Exists(Dir + "/Content"))
				{
					Log("{0}/{1}/{2}/Content -> Plugins/{2}/Content", SubstitutionPath, ModsFolder, Mod);
				}
				else
				{
					Warn("{0}/{1} has no Content/ folder and overrides nothing; use {0}/{1}/Content/<path>", ModsFolder, Mod);
				}
			}
		}

		static string Line(string Source, string Destination)
		{
			return String.Format("\"{0}\" \"{1}{2}\"", Source, Mount, Destination);
		}

		static void Log(string Format, params object[] Args)
		{
			CommandUtils.LogInformation("{0}", "MW5CBT: " + String.Format(Format, Args));
		}

		static void Warn(string Format, params object[] Args)
		{
			CommandUtils.LogWarning("{0}", "MW5CBT: " + String.Format(Format, Args));
		}
	}
}
