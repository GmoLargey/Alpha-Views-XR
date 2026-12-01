// Alpha Views XR Injector.
// SPDX-License-Identifier: GPL-3.0-only - Copyright (C) 2026 GmoLargey
//
// For OpenVR (SteamVR) games only. Points the OpenVR runtime (%LOCALAPPDATA%\openvr\openvrpaths.vrpath)
// at GmoLargey's OpenComposite-Depth, which runs OpenVR games on the OpenXR runtime, so Alpha Views XR
// (an OpenXR layer) works in them too. Also picks the OpenXR runtime OpenComposite runs on.
//
// OpenComposite lives in %LOCALAPPDATA%\AlphaViewsXR\OpenComposite\bin (vrclient_x64.dll, vrclient.dll),
// first copied from the version installed with Alpha Views XR (<install>\OpenComposite), and replaceable
// from a newer OpenComposite-Depth zip.
//
// Build with build.bat (the .NET Framework compiler that comes with Windows).
// "--uninstall" (run by the uninstaller): if games use OpenComposite, puts back what they used before.
// "--sync" (run by the installer): updates the user's OpenComposite to the installed version, if it came from there.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

class AlphaViewsXRInjector : Form
{
	const string ReleasesUrl = "https://github.com/GmoLargey/OpenComposite-Depth/releases";

	readonly string bundledDir;   // <install>\OpenComposite: the version that came with Alpha Views XR
	readonly string dataDir;      // %LOCALAPPDATA%\AlphaViewsXR
	readonly string ocRuntime;    // folder that holds bin\vrclient_x64.dll
	readonly string ocBin;
	readonly string vrpathFile;
	readonly string backupFile;   // openvrpaths.vrpath as it was before the injector first changed it
	readonly string cfgFile;      // remembered: your default OpenXR runtime, runtimes you added
	readonly string sourceFile;   // where the OpenComposite in ocBin came from

	readonly Label statusLabel = new Label();
	readonly Label detailLabel = new Label();
	readonly Label ocLabel = new Label();
	readonly Label openxrLabel = new Label();
	readonly Button ocButton = new Button();
	readonly Button defaultButton = new Button();
	readonly Button steamButton = new Button();
	readonly CheckBox lockBox = new CheckBox();
	readonly ComboBox xrBox = new ComboBox();
	readonly List<string> xrPaths = new List<string>();
	bool updatingLock;

	AlphaViewsXRInjector()
	{
		bundledDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'), "OpenComposite");
		dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlphaViewsXR");
		ocRuntime = Path.Combine(dataDir, "OpenComposite");
		ocBin = Path.Combine(ocRuntime, "bin");
		vrpathFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "openvr", "openvrpaths.vrpath");
		backupFile = Path.Combine(dataDir, "openvrpaths.vrpath.original");
		cfgFile = Path.Combine(dataDir, "injector.cfg");
		sourceFile = Path.Combine(ocBin, "source.txt");

		Text = "Alpha Views XR Injector";
		Font = new Font("Segoe UI", 10f);
		FormBorderStyle = FormBorderStyle.FixedSingle;
		MaximizeBox = false;
		StartPosition = FormStartPosition.CenterScreen;
		ClientSize = new Size(560, 640);
		try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

		Label about = new Label {
			Text = "For OpenVR (SteamVR) games only: loads GmoLargey's OpenComposite-Depth so "
				+ "Alpha Views XR works in them. Not needed for OpenXR games.",
			BackColor = Color.FromArgb(232, 240, 250), Padding = new Padding(8)
		};
		about.SetBounds(12, 12, 536, 64);

		statusLabel.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
		statusLabel.SetBounds(16, 84, 528, 34);
		detailLabel.SetBounds(16, 118, 528, 40);
		detailLabel.ForeColor = Color.DimGray;

		ocButton.Text = "Use OpenComposite";
		ocButton.SetBounds(16, 162, 172, 48);
		ocButton.Click += delegate { UseOpenComposite(); };
		defaultButton.Text = "Default";
		defaultButton.SetBounds(194, 162, 172, 48);
		defaultButton.Click += delegate { RestoreDefault(true); };
		steamButton.Text = "Use SteamVR";
		steamButton.SetBounds(372, 162, 172, 48);
		steamButton.Click += delegate { Switch(SteamVRPath()); };
		ToolTip tips = new ToolTip();
		tips.SetToolTip(defaultButton, "Put back the OpenVR runtime list you had before using the injector");

		lockBox.Text = "Lock the file so SteamVR can't switch it back";
		lockBox.SetBounds(16, 216, 528, 26);
		lockBox.CheckedChanged += delegate { if (!updatingLock) SetLocked(lockBox.Checked); };

		Label xrTitle = new Label { Text = "OpenXR runtime (what OpenComposite runs on):" };
		xrTitle.SetBounds(16, 252, 528, 22);
		xrBox.DropDownStyle = ComboBoxStyle.DropDownList;
		xrBox.SetBounds(16, 276, 528, 28);
		Button xrSet = new Button { Text = "Set" };
		xrSet.SetBounds(16, 310, 172, 32);
		xrSet.Click += delegate { SetOpenXR(); };
		Button xrAdd = new Button { Text = "Add runtime..." };
		xrAdd.SetBounds(194, 310, 172, 32);
		xrAdd.Click += delegate { AddRuntime(); };
		tips.SetToolTip(xrAdd, "Add an OpenXR runtime that isn't listed: pick its .json file");
		openxrLabel.SetBounds(16, 348, 528, 64);
		openxrLabel.ForeColor = Color.DarkRed;

		Label ocTitle = new Label { Text = "OpenComposite-Depth:" };
		ocTitle.SetBounds(16, 416, 528, 22);
		ocLabel.SetBounds(16, 438, 528, 40);
		ocLabel.ForeColor = Color.DimGray;
		Button update = new Button { Text = "Update OpenComposite-Depth..." };
		update.SetBounds(16, 482, 260, 34);
		update.Click += delegate { UpdateFromZip(); };
		tips.SetToolTip(update, "Pick a newer OpenComposite-Depth release zip");
		LinkLabel releases = new LinkLabel { Text = "Get new versions" };
		releases.SetBounds(284, 489, 260, 24);
		releases.LinkClicked += delegate { Process.Start(ReleasesUrl); };

		Button settings = new Button { Text = "OpenComposite settings" };
		settings.SetBounds(16, 522, 260, 32);
		settings.Click += delegate { EditSettings(); };
		Button log = new Button { Text = "Open OpenComposite log" };
		log.SetBounds(284, 522, 260, 32);
		log.Click += delegate { OpenLog(); };
		Button folder = new Button { Text = "Open OpenComposite folder" };
		folder.SetBounds(16, 560, 260, 32);
		folder.Click += delegate { Directory.CreateDirectory(ocBin); Process.Start("explorer.exe", "\"" + ocBin + "\""); };
		Button bundled = new Button { Text = "Back to the installed version" };
		bundled.SetBounds(284, 560, 260, 32);
		bundled.Click += delegate { if (CopyBundled(true)) MessageBox.Show(this, "OpenComposite is back to the version installed with Alpha Views XR.", Text); Refresh2(); };
		Button gameCopies = new Button { Text = "Find game copies..." };
		gameCopies.SetBounds(16, 598, 260, 32);
		gameCopies.Click += delegate { using (GameCopiesForm f = new GameCopiesForm(bundledDir)) f.ShowDialog(this); };
		tips.SetToolTip(gameCopies, "OpenComposite put in a game's own folder (as openvr_api.dll) by hand: find those copies and update them");

		Controls.AddRange(new Control[] { about, statusLabel, detailLabel, ocButton, defaultButton, steamButton, lockBox, xrTitle, xrBox, xrSet, xrAdd,
			openxrLabel, ocTitle, ocLabel, update, releases, settings, log, folder, bundled, gameCopies });

		Directory.CreateDirectory(dataDir);
		// Remember the OpenXR runtime you started with, as "your default".
		if (Cfg("openxr_default") == null && ActiveOpenXR() != null)
			SetCfg("openxr_default", ActiveOpenXR());
		CopyBundled(false);

		// SteamVR may rewrite the file while we're in the background, so recheck on focus
		Activated += delegate { Refresh2(); };
		Refresh2();
	}

	// ---- remembered settings (key=value lines; "openxr_added" can repeat) ----

	List<KeyValuePair<string, string>> LoadCfg()
	{
		List<KeyValuePair<string, string>> l = new List<KeyValuePair<string, string>>();
		if (File.Exists(cfgFile))
			foreach (string line in File.ReadAllLines(cfgFile)) {
				int eq = line.IndexOf('=');
				if (eq > 0)
					l.Add(new KeyValuePair<string, string>(line.Substring(0, eq), line.Substring(eq + 1)));
			}
		return l;
	}

	void SaveCfg(List<KeyValuePair<string, string>> l)
	{
		Directory.CreateDirectory(dataDir);
		File.WriteAllLines(cfgFile, l.Select(kv => kv.Key + "=" + kv.Value).ToArray());
	}

	string Cfg(string key)
	{
		foreach (KeyValuePair<string, string> kv in LoadCfg())
			if (kv.Key == key)
				return kv.Value;
		return null;
	}

	void SetCfg(string key, string value)
	{
		List<KeyValuePair<string, string>> l = LoadCfg();
		l.RemoveAll(kv => kv.Key == key);
		l.Add(new KeyValuePair<string, string>(key, value));
		SaveCfg(l);
	}

	// ---- OpenComposite files ----

	// Copies the installed version into the user folder: when there's none yet, when it was the installed version
	// and Alpha Views XR has been updated since (force = always, "Back to the installed version").
	bool CopyBundled(bool force)
	{
		string[] names = { "vrclient_x64.dll", "vrclient.dll" };
		if (!File.Exists(Path.Combine(bundledDir, names[0]))) {
			if (force)
				MessageBox.Show(this, "No OpenComposite was installed with Alpha Views XR here:\n" + bundledDir, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return false;
		}
		foreach (string n in names)
			DeleteOld(Path.Combine(ocBin, n));
		string mine = Path.Combine(ocBin, names[0]);
		bool fromBundle = !File.Exists(sourceFile) || File.ReadAllText(sourceFile).StartsWith("installed");
		bool changed = false;
		foreach (string n in names)
			if (File.Exists(Path.Combine(bundledDir, n)) && !SameFile(Path.Combine(ocBin, n), Path.Combine(bundledDir, n)))
				changed = true;
		if (!force && File.Exists(mine) && !(fromBundle && changed))
			return false;
		try {
			Directory.CreateDirectory(ocBin);
			foreach (string n in names)
				if (File.Exists(Path.Combine(bundledDir, n)))
					CopyInUse(Path.Combine(bundledDir, n), Path.Combine(ocBin, n));
			File.WriteAllText(sourceFile, "installed with Alpha Views XR");
			return true;
		} catch (Exception e) {
			if (force)
				MessageBox.Show(this, "Couldn't copy OpenComposite (is a game still running?):\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
			return false;
		}
	}

	// Copies over a DLL even while a game has it loaded: Windows lets a loaded file be renamed, so it moves aside
	// to <name>.old (deleted next time, once nothing uses it) and the game picks up the new one when it restarts.
	internal static void CopyInUse(string from, string to)
	{
		try {
			File.Copy(from, to, true);
		} catch (IOException) {
			if (!File.Exists(to))
				throw;
			string old = to + ".old";
			DeleteOld(to);
			if (File.Exists(old))
				old = to + "." + DateTime.Now.Ticks + ".old"; // the last .old is still in use too
			File.Move(to, old);
			File.Copy(from, to, true);
		}
	}

	// Deletes <name>.old files left by CopyInUse, if nothing uses them any more.
	static void DeleteOld(string file)
	{
		string dir = Path.GetDirectoryName(file);
		if (!Directory.Exists(dir))
			return;
		foreach (string f in Directory.GetFiles(dir, Path.GetFileName(file) + ".*old"))
			try { File.Delete(f); } catch { }
	}

	internal static bool SameFile(string a, string b)
	{
		FileInfo fa = new FileInfo(a), fb = new FileInfo(b);
		return fa.Exists && fb.Exists && fa.Length == fb.Length && File.ReadAllBytes(a).SequenceEqual(File.ReadAllBytes(b));
	}

	// 64 or 32 for a Windows DLL (its PE header's machine), 0 if it isn't one.
	internal static int DllBits(byte[] d)
	{
		if (d.Length < 0x40 || d[0] != 'M' || d[1] != 'Z')
			return 0;
		int pe = BitConverter.ToInt32(d, 0x3C);
		if (pe < 0 || pe + 6 > d.Length || d[pe] != 'P' || d[pe + 1] != 'E')
			return 0;
		int machine = BitConverter.ToUInt16(d, pe + 4);
		return machine == 0x8664 ? 64 : machine == 0x14c ? 32 : 0;
	}

	// A release zip has openvr_api.dll (top level, or in x64\ and x86\ folders): whichever of them are
	// 64 and 32-bit become vrclient_x64.dll and vrclient.dll. The ini you have is kept.
	void UpdateFromZip()
	{
		OpenFileDialog dlg = new OpenFileDialog { Title = "Pick an OpenComposite-Depth release zip", Filter = "Release zip (*.zip)|*.zip" };
		if (dlg.ShowDialog(this) != DialogResult.OK)
			return;
		try {
			byte[] dll64 = null, dll32 = null;
			using (ZipArchive zip = ZipFile.OpenRead(dlg.FileName))
				foreach (ZipArchiveEntry e in zip.Entries) {
					string n = e.Name.ToLowerInvariant();
					if (n != "openvr_api.dll" && n != "vrclient_x64.dll" && n != "vrclient.dll")
						continue;
					byte[] d;
					using (Stream s = e.Open())
					using (MemoryStream m = new MemoryStream()) { s.CopyTo(m); d = m.ToArray(); }
					int bits = DllBits(d);
					if (bits == 64 && dll64 == null) dll64 = d;
					if (bits == 32 && dll32 == null) dll32 = d;
				}
			if (dll64 == null && dll32 == null) {
				MessageBox.Show(this, "That zip has no openvr_api.dll in it.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			Directory.CreateDirectory(ocBin);
			if (dll64 != null) File.WriteAllBytes(Path.Combine(ocBin, "vrclient_x64.dll"), dll64);
			if (dll32 != null) File.WriteAllBytes(Path.Combine(ocBin, "vrclient.dll"), dll32);
			File.WriteAllText(sourceFile, "zip " + Path.GetFileName(dlg.FileName) + " (" + DateTime.Now.ToString("yyyy-MM-dd") + ")");
			string msg = "Updated from " + Path.GetFileName(dlg.FileName) + ":\n"
				+ (dll64 != null ? "64-bit games: updated\n" : "64-bit games: not in the zip, kept the one you had\n")
				+ (dll32 != null ? "32-bit games: updated" : "32-bit games: not in the zip, kept the one you had");
			MessageBox.Show(this, msg, Text);
		} catch (Exception e) {
			MessageBox.Show(this, "Couldn't update OpenComposite (is a game still running?):\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		Refresh2();
	}

	// ---- vrpath file ----

	static readonly JavaScriptSerializer json = new JavaScriptSerializer();

	Dictionary<string, object> LoadVrpath()
	{
		if (File.Exists(vrpathFile)) {
			Dictionary<string, object> d = json.DeserializeObject(File.ReadAllText(vrpathFile)) as Dictionary<string, object>;
			if (d != null)
				return d;
		}
		Dictionary<string, object> n = new Dictionary<string, object>();
		n["jsonid"] = "vrpathreg";
		n["version"] = 1;
		return n;
	}

	static List<string> Runtimes(Dictionary<string, object> d)
	{
		object o;
		if (!d.TryGetValue("runtime", out o) || !(o is IEnumerable) || o is string)
			return new List<string>();
		return ((IEnumerable)o).Cast<object>().Select(x => Convert.ToString(x)).ToList();
	}

	static bool SamePath(string a, string b)
	{
		if (a == null || b == null)
			return false;
		try {
			return string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
		} catch {
			return false;
		}
	}

	internal static string SteamDir()
	{
		string steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
		return Path.GetFullPath(steam ?? @"C:\Program Files (x86)\Steam");
	}

	string SteamVRPath()
	{
		foreach (string r in Runtimes(LoadVrpath()))
			if (!SamePath(r, ocRuntime) && r.IndexOf("SteamVR", StringComparison.OrdinalIgnoreCase) >= 0 && File.Exists(Path.Combine(r, "bin", "vrclient_x64.dll")))
				return r;
		return Path.Combine(SteamDir(), "steamapps", "common", "SteamVR");
	}

	void UseOpenComposite()
	{
		if (!File.Exists(Path.Combine(ocBin, "vrclient_x64.dll")))
			CopyBundled(true);
		Switch(ocRuntime);
	}

	void Switch(string runtime)
	{
		bool toOC = SamePath(runtime, ocRuntime);
		if (!File.Exists(Path.Combine(runtime, "bin", "vrclient_x64.dll"))) {
			MessageBox.Show(this, toOC
				? "OpenComposite isn't there yet. Click \"Update OpenComposite-Depth...\" and pick a release zip."
				: "SteamVR wasn't found at:\n" + runtime, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		try {
			Dictionary<string, object> d = LoadVrpath();
			List<string> runtimes = Runtimes(d);
			// Keep SteamVR in the list behind OpenComposite, so switching back is only a reorder
			string steam = toOC ? SteamVRPath() : null;
			runtimes.RemoveAll(r => SamePath(r, runtime));
			runtimes.Insert(0, runtime);
			if (steam != null && !runtimes.Any(r => SamePath(r, steam)) && Directory.Exists(steam))
				runtimes.Add(steam);
			d["runtime"] = runtimes.ToArray();
			WriteVrpath(d);
		} catch (Exception e) {
			MessageBox.Show(this, "Couldn't change the OpenVR runtime:\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		Refresh2();
	}

	// Puts back openvrpaths.vrpath as it was before the injector first changed it.
	bool RestoreDefault(bool ask)
	{
		if (!File.Exists(backupFile)) {
			if (ask)
				MessageBox.Show(this, "The OpenVR runtime list hasn't been changed by the injector: it's already your default.", Text);
			return false;
		}
		try {
			bool locked = IsLocked();
			if (locked)
				File.SetAttributes(vrpathFile, File.GetAttributes(vrpathFile) & ~FileAttributes.ReadOnly);
			File.Copy(backupFile, vrpathFile, true);
			if (locked)
				File.SetAttributes(vrpathFile, File.GetAttributes(vrpathFile) | FileAttributes.ReadOnly);
		} catch (Exception e) {
			if (ask)
				MessageBox.Show(this, "Couldn't put back the OpenVR runtime list:\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
			return false;
		}
		if (ask)
			Refresh2();
		return true;
	}

	void WriteVrpath(Dictionary<string, object> d)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(vrpathFile));
		Directory.CreateDirectory(dataDir);
		bool locked = IsLocked();
		if (File.Exists(vrpathFile)) {
			if (!File.Exists(backupFile))
				File.Copy(vrpathFile, backupFile);
			if (locked)
				File.SetAttributes(vrpathFile, File.GetAttributes(vrpathFile) & ~FileAttributes.ReadOnly);
		}
		StringBuilder sb = new StringBuilder();
		WriteJson(sb, d, "");
		sb.Append("\n");
		File.WriteAllText(vrpathFile, sb.ToString(), new UTF8Encoding(false));
		if (locked)
			File.SetAttributes(vrpathFile, File.GetAttributes(vrpathFile) | FileAttributes.ReadOnly);
	}

	// Tab-indented like the file SteamVR writes
	static void WriteJson(StringBuilder sb, object v, string indent)
	{
		IDictionary<string, object> dict = v as IDictionary<string, object>;
		if (dict != null) {
			sb.Append("{\n");
			int i = 0;
			foreach (KeyValuePair<string, object> kv in dict.OrderBy(k => k.Key, StringComparer.Ordinal)) {
				sb.Append(indent + "\t" + json.Serialize(kv.Key) + " : ");
				WriteJson(sb, kv.Value, indent + "\t");
				sb.Append(++i < dict.Count ? ",\n" : "\n");
			}
			sb.Append(indent + "}");
			return;
		}
		if (v is IEnumerable && !(v is string)) {
			List<object> items = ((IEnumerable)v).Cast<object>().ToList();
			sb.Append("\n" + indent + "[\n");
			for (int i = 0; i < items.Count; i++) {
				sb.Append(indent + "\t");
				WriteJson(sb, items[i], indent + "\t");
				sb.Append(i + 1 < items.Count ? ",\n" : "\n");
			}
			sb.Append(indent + "]");
			return;
		}
		sb.Append(json.Serialize(v));
	}

	bool IsLocked()
	{
		return File.Exists(vrpathFile) && (File.GetAttributes(vrpathFile) & FileAttributes.ReadOnly) != 0;
	}

	void SetLocked(bool locked)
	{
		try {
			if (File.Exists(vrpathFile)) {
				FileAttributes a = File.GetAttributes(vrpathFile);
				File.SetAttributes(vrpathFile, locked ? a | FileAttributes.ReadOnly : a & ~FileAttributes.ReadOnly);
			}
		} catch (Exception e) {
			MessageBox.Show(this, e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		Refresh2();
	}

	// ---- status ----

	void Refresh2()
	{
		List<string> runtimes = Runtimes(LoadVrpath());
		string current = runtimes.FirstOrDefault();
		bool isOC = SamePath(current, ocRuntime);

		if (current == null) {
			statusLabel.Text = "No OpenVR runtime set";
			statusLabel.ForeColor = Color.DarkRed;
		} else if (isOC) {
			statusLabel.Text = "OpenVR games use: OpenComposite";
			statusLabel.ForeColor = Color.FromArgb(0, 120, 60);
		} else if (current.IndexOf("SteamVR", StringComparison.OrdinalIgnoreCase) >= 0) {
			statusLabel.Text = "OpenVR games use: SteamVR";
			statusLabel.ForeColor = Color.FromArgb(30, 80, 160);
		} else {
			statusLabel.Text = "OpenVR games use: another runtime";
			statusLabel.ForeColor = Color.DarkOrange;
		}
		detailLabel.Text = current ?? vrpathFile;
		ocButton.Enabled = !isOC;
		steamButton.Enabled = isOC || current == null || current.IndexOf("SteamVR", StringComparison.OrdinalIgnoreCase) < 0;
		defaultButton.Enabled = File.Exists(backupFile);

		updatingLock = true;
		lockBox.Checked = IsLocked();
		updatingLock = false;

		string xr = ActiveOpenXR(), def = Cfg("openxr_default");
		if (!xrBox.DroppedDown) {
			xrPaths.Clear();
			xrBox.Items.Clear();
			List<string> found = FoundOpenXR();
			if (xr != null && !found.Any(p => SamePath(p, xr)))
				found.Insert(0, xr);
			foreach (string p in found) {
				xrPaths.Add(p);
				string tags = (SamePath(p, xr) ? "active" : "") + (SamePath(p, def) ? (SamePath(p, xr) ? ", " : "") + "your default" : "");
				xrBox.Items.Add(XrName(p) + (tags.Length > 0 ? "  (" + tags + ")" : ""));
				if (SamePath(p, xr))
					xrBox.SelectedIndex = xrBox.Items.Count - 1;
			}
		}

		bool xrIsSteam = xr != null && xr.IndexOf("SteamVR", StringComparison.OrdinalIgnoreCase) >= 0;
		if (isOC && xrIsSteam)
			openxrLabel.Text = "Won't work: SteamVR's OpenXR runtime finds its OpenVR client through the same file, so it loads "
				+ "OpenComposite again and games start without VR. Pick your headset's or streamer's runtime above and click Set.";
		else if (xr == null)
			openxrLabel.Text = "No OpenXR runtime is active.";
		else
			openxrLabel.Text = "";

		string src = File.Exists(sourceFile) ? File.ReadAllText(sourceFile).Trim() : null;
		string bits = (File.Exists(Path.Combine(ocBin, "vrclient_x64.dll")) ? "64-bit" : "")
			+ (File.Exists(Path.Combine(ocBin, "vrclient.dll")) ? (File.Exists(Path.Combine(ocBin, "vrclient_x64.dll")) ? " and 32-bit" : "32-bit") : "");
		ocLabel.Text = bits.Length == 0 ? "Not there yet: click \"Update OpenComposite-Depth...\" and pick a release zip."
			: bits + " games, " + (src ?? "version unknown") + "\r\n" + ocBin;
	}

	static string XrName(string json)
	{
		string l = json.ToLowerInvariant();
		string name = l.Contains("steamvr") ? "SteamVR" : l.Contains("virtualdesktop") ? "Virtual Desktop (VDXR)"
			: l.Contains("pico") ? "PICO Streaming" : l.Contains("oculus") ? "Meta Quest Link (Oculus)"
			: l.Contains("mixedreality") ? "Windows Mixed Reality" : l.Contains("varjo") ? "Varjo" : Path.GetFileNameWithoutExtension(json);
		// Tell apart two runtimes from the same vendor, e.g. two builds in different folders
		string dir = Path.GetFileName(Path.GetDirectoryName(json));
		return name + " - " + dir;
	}

	// OpenXR runtimes on this PC: registered ones, the usual install places, and ones you added.
	List<string> FoundOpenXR()
	{
		List<string> list = new List<string>();
		Action<string> add = p => { if (p != null && File.Exists(p) && !list.Any(x => SamePath(x, p))) list.Add(p); };
		try {
			using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
			using (RegistryKey k = hklm.OpenSubKey(@"SOFTWARE\Khronos\OpenXR\1\AvailableRuntimes")) {
				if (k != null)
					foreach (string name in k.GetValueNames())
						add(name);
			}
		} catch {
		}
		string pf = Environment.GetEnvironmentVariable("ProgramW6432") ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		add(Path.Combine(SteamDir(), @"steamapps\common\SteamVR\steamxr_win64.json"));
		add(Path.Combine(pf, @"Oculus\Support\oculus-runtime\oculus_openxr_64.json"));
		add(Path.Combine(pf, @"Virtual Desktop Streamer\OpenXR\virtualdesktop-openxr.json"));
		add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "MixedRealityRuntime.json"));
		add(Path.Combine(pf, @"Varjo\varjo-openxr\VarjoOpenXR.json"));
		foreach (KeyValuePair<string, string> kv in LoadCfg())
			if (kv.Key == "openxr_added")
				add(kv.Value);
		add(Cfg("openxr_default"));
		return list;
	}

	void AddRuntime()
	{
		OpenFileDialog dlg = new OpenFileDialog { Title = "Pick an OpenXR runtime's .json file", Filter = "OpenXR runtime (*.json)|*.json" };
		if (dlg.ShowDialog(this) != DialogResult.OK)
			return;
		try {
			Dictionary<string, object> d = json.DeserializeObject(File.ReadAllText(dlg.FileName)) as Dictionary<string, object>;
			object rt;
			if (d == null || !d.TryGetValue("runtime", out rt) || !(rt is Dictionary<string, object>) || !((Dictionary<string, object>)rt).ContainsKey("library_path")) {
				MessageBox.Show(this, "That isn't an OpenXR runtime file (it has no \"runtime\" with a \"library_path\").", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
		} catch (Exception e) {
			MessageBox.Show(this, "Couldn't read that file:\n" + e.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}
		List<KeyValuePair<string, string>> l = LoadCfg();
		if (!l.Any(kv => kv.Key == "openxr_added" && SamePath(kv.Value, dlg.FileName))) {
			l.Add(new KeyValuePair<string, string>("openxr_added", dlg.FileName));
			SaveCfg(l);
		}
		Refresh2();
		int i = xrPaths.FindIndex(p => SamePath(p, dlg.FileName));
		if (i >= 0)
			xrBox.SelectedIndex = i;
	}

	void SetOpenXR()
	{
		if (xrBox.SelectedIndex < 0)
			return;
		string json = xrPaths[xrBox.SelectedIndex];
		if (SamePath(json, ActiveOpenXR()))
			return;
		// HKLM needs admin, so run reg.exe elevated (Windows asks once)
		ProcessStartInfo psi = new ProcessStartInfo("reg.exe",
			"add \"HKLM\\SOFTWARE\\Khronos\\OpenXR\\1\" /v ActiveRuntime /t REG_SZ /d \"" + json + "\" /f /reg:64");
		psi.Verb = "runas";
		psi.UseShellExecute = true;
		psi.WindowStyle = ProcessWindowStyle.Hidden;
		try {
			using (Process p = Process.Start(psi))
				p.WaitForExit();
		} catch (System.ComponentModel.Win32Exception) {
			return; // admin prompt declined
		}
		Refresh2();
		if (!SamePath(json, ActiveOpenXR()))
			MessageBox.Show(this, "The OpenXR runtime didn't change.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
	}

	static string ActiveOpenXR()
	{
		try {
			using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
			using (RegistryKey k = hklm.OpenSubKey(@"SOFTWARE\Khronos\OpenXR\1")) {
				return k == null ? null : k.GetValue("ActiveRuntime") as string;
			}
		} catch {
			return null;
		}
	}

	// ---- buttons ----

	void EditSettings()
	{
		Directory.CreateDirectory(ocBin);
		string ini = Path.Combine(ocBin, "opencomposite.ini");
		if (!File.Exists(ini)) {
			string template = Path.Combine(bundledDir, "opencomposite.ini");
			if (File.Exists(template))
				File.Copy(template, ini);
			else
				File.WriteAllText(ini, "; OpenComposite settings for every game\r\n");
		}
		Process.Start("notepad.exe", "\"" + ini + "\"");
	}

	void OpenLog()
	{
		string log = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"OpenComposite\logs\opencomposite.log");
		if (File.Exists(log))
			Process.Start("notepad.exe", "\"" + log + "\"");
		else
			MessageBox.Show(this, "No log yet:\n" + log, Text);
	}

	// Uninstalling Alpha Views XR: if OpenVR games use OpenComposite, give them back what they had.
	void Uninstall()
	{
		if (!SamePath(Runtimes(LoadVrpath()).FirstOrDefault(), ocRuntime))
			return;
		if (!RestoreDefault(false))
			Switch(SteamVRPath());
		if (IsLocked())
			File.SetAttributes(vrpathFile, File.GetAttributes(vrpathFile) & ~FileAttributes.ReadOnly);
	}

	[STAThread]
	static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		AlphaViewsXRInjector f = new AlphaViewsXRInjector();
		if (args.Length > 0 && args[0] == "--uninstall") {
			try { f.Uninstall(); } catch { }
			return;
		}
		// Run by the installer: making the form already brought the user's OpenComposite up to the installed
		// version (CopyBundled), unless they put in their own from a zip. Nothing else to do.
		if (args.Length > 0 && args[0] == "--sync")
			return;
		Application.Run(f);
	}
}

// "Find game copies...": OpenComposite put in a game's own folder by hand, as openvr_api.dll (the OpenVR runtime
// setting doesn't reach those games). Finds them in the Steam libraries, or one you pick, and updates them from the
// version installed with Alpha Views XR, keeping the old file as openvr_api.dll.bak. Valve's own openvr_api.dll is
// never listed: OpenComposite exports VRClientCoreFactory and VR_InitInternal2, Valve's only the second.
class GameCopiesForm : Form
{
	readonly string bundledDir;
	readonly ListView list = new ListView();
	readonly Label info = new Label();
	readonly Button updateButton = new Button();
	readonly Button addButton = new Button();
	int valveCopies;

	public GameCopiesForm(string bundledDir)
	{
		this.bundledDir = bundledDir;
		Text = "OpenComposite in game folders";
		Font = new Font("Segoe UI", 10f);
		MinimizeBox = false;
		StartPosition = FormStartPosition.CenterParent;
		ClientSize = new Size(760, 420);

		Label about = new Label {
			Text = "Games with OpenComposite copied into their own folder (as openvr_api.dll) don't use the injector's. "
				+ "Ticked: older than the one installed with Alpha Views XR. The old file is kept as openvr_api.dll.bak.",
			Dock = DockStyle.Top, Height = 48, Padding = new Padding(8, 6, 8, 0)
		};
		list.View = View.Details;
		list.CheckBoxes = true;
		list.FullRowSelect = true;
		list.Columns.Add("File", 470);
		list.Columns.Add("Version", 260);
		list.Dock = DockStyle.Fill;

		Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 84 };
		info.SetBounds(10, 4, 740, 24);
		info.ForeColor = Color.DimGray;
		updateButton.Text = "Update ticked";
		updateButton.SetBounds(10, 38, 180, 36);
		updateButton.Click += delegate { UpdateTicked(); };
		addButton.Text = "Add a file...";
		addButton.SetBounds(198, 38, 180, 36);
		addButton.Click += delegate { AddFile(); };
		Button close = new Button { Text = "Close", DialogResult = DialogResult.Cancel };
		close.SetBounds(570, 38, 180, 36);
		close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		bottom.Controls.AddRange(new Control[] { info, updateButton, addButton, close });
		CancelButton = close;

		Controls.Add(list);
		Controls.Add(bottom);
		Controls.Add(about);
		Shown += delegate { Search(); };
	}

	string Bundled(int bits)
	{
		return Path.Combine(bundledDir, bits == 64 ? "vrclient_x64.dll" : "vrclient.dll");
	}

	// Searches the Steam libraries' games on another thread; the list fills in as copies turn up.
	void Search()
	{
		info.Text = "Searching the Steam libraries...";
		updateButton.Enabled = addButton.Enabled = false;
		Cursor = Cursors.AppStarting;
		System.Threading.Thread t = new System.Threading.Thread(delegate () {
			try {
				foreach (string lib in SteamLibraries())
					foreach (string file in FindFiles(Path.Combine(lib, "steamapps", "common"), "openvr_api.dll", 6)) {
						string f = file;
						BeginInvoke((MethodInvoker)delegate { AddEntry(f, false); });
					}
				BeginInvoke((MethodInvoker)delegate {
					Cursor = Cursors.Default;
					updateButton.Enabled = addButton.Enabled = true;
					ShowSummary();
				});
			} catch { } // closed while searching
		});
		t.IsBackground = true;
		t.Start();
	}

	void ShowSummary()
	{
		int ticked = list.Items.Cast<ListViewItem>().Count(i => i.Checked);
		info.Text = (list.Items.Count == 0 ? "No game folder has its own OpenComposite." : list.Items.Count + " found, " + ticked + " ticked to update.")
			+ (valveCopies > 0 ? "  (" + valveCopies + " with Valve's own openvr_api.dll: left alone.)" : "");
	}

	// Lists a found or picked file if it's OpenComposite. Returns why not (for "Add a file..."), null if listed.
	string AddEntry(string file, bool picked)
	{
		foreach (ListViewItem i in list.Items)
			if (string.Equals((string)i.Tag, file, StringComparison.OrdinalIgnoreCase))
				return null;
		byte[] d;
		try { d = File.ReadAllBytes(file); } catch (Exception e) { return e.Message; }
		HashSet<string> ex = DllExports(d);
		if (!ex.Contains("VRClientCoreFactory") || !ex.Contains("VR_InitInternal2")) {
			if (!picked) valveCopies++;
			return "That's Valve's openvr_api.dll, not OpenComposite.";
		}
		int bits = AlphaViewsXRInjector.DllBits(d);
		string status;
		bool tick = false;
		if (!File.Exists(Bundled(bits)))
			status = "no " + bits + "-bit OpenComposite installed to update it with";
		else if (AlphaViewsXRInjector.SameFile(file, Bundled(bits)))
			status = "up to date";
		else if (ex.Contains("OC_GetSubmitView_v1"))
			status = "a different new build (" + bits + "-bit)";
		else {
			status = "old (" + bits + "-bit): box cut-outs lag the head";
			tick = true;
		}
		list.Items.Add(new ListViewItem(new[] { file, status }) { Tag = file, Checked = tick });
		return null;
	}

	void AddFile()
	{
		OpenFileDialog dlg = new OpenFileDialog { Title = "Pick a game's openvr_api.dll", Filter = "openvr_api.dll|openvr_api.dll|DLL files (*.dll)|*.dll" };
		if (dlg.ShowDialog(this) != DialogResult.OK)
			return;
		string why = AddEntry(dlg.FileName, true);
		if (why != null)
			MessageBox.Show(this, why, Text);
		ShowSummary();
	}

	void UpdateTicked()
	{
		int done = 0;
		List<string> failed = new List<string>();
		foreach (ListViewItem i in list.Items.Cast<ListViewItem>().Where(i => i.Checked).ToList()) {
			string file = (string)i.Tag;
			try {
				string src = Bundled(AlphaViewsXRInjector.DllBits(File.ReadAllBytes(file)));
				if (!File.Exists(src))
					throw new FileNotFoundException("no OpenComposite of the same bitness was installed with Alpha Views XR");
				// The first update keeps the game's file as .bak (renaming works even while the game runs);
				// later ones replace it in place, or move a running one aside to .old (deleted next time).
				string bak = file + ".bak";
				if (!File.Exists(bak)) {
					File.Move(file, bak);
					File.Copy(src, file);
				} else
					AlphaViewsXRInjector.CopyInUse(src, file);
				done++;
			} catch (Exception e) {
				failed.Add(file + ": " + e.Message);
			}
			list.Items.Remove(i);
			AddEntry(file, true);
		}
		ShowSummary();
		MessageBox.Show(this, done + " updated." + (failed.Count > 0 ? "\n\nCouldn't update:\n" + string.Join("\n", failed) : "")
			+ (done > 0 ? "\n\nA game that's running picks it up when it restarts." : ""), Text);
	}

	static List<string> SteamLibraries()
	{
		List<string> libs = new List<string>();
		string steam = AlphaViewsXRInjector.SteamDir();
		libs.Add(steam);
		try {
			string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
			if (File.Exists(vdf))
				foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
					libs.Add(m.Groups[1].Value.Replace("\\\\", "\\"));
		} catch { }
		return libs.Where(Directory.Exists).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	// Files with this name under root, at most depth folders down. A folder that can't be read is skipped.
	static IEnumerable<string> FindFiles(string root, string name, int depth)
	{
		if (!Directory.Exists(root))
			yield break;
		Stack<KeyValuePair<string, int>> todo = new Stack<KeyValuePair<string, int>>();
		todo.Push(new KeyValuePair<string, int>(root, 0));
		while (todo.Count > 0) {
			KeyValuePair<string, int> d = todo.Pop();
			string[] files = new string[0], dirs = new string[0];
			try {
				files = Directory.GetFiles(d.Key, name);
				if (d.Value < depth)
					dirs = Directory.GetDirectories(d.Key);
			} catch { }
			foreach (string f in files)
				yield return f;
			foreach (string s in dirs)
				todo.Push(new KeyValuePair<string, int>(s, d.Value + 1));
		}
	}

	// Names a Windows DLL exports (from its PE export table), empty if it isn't one.
	static HashSet<string> DllExports(byte[] d)
	{
		HashSet<string> names = new HashSet<string>();
		try {
			int pe = BitConverter.ToInt32(d, 0x3C);
			if (d[pe] != 'P' || d[pe + 1] != 'E')
				return names;
			int coff = pe + 4, sections = BitConverter.ToUInt16(d, coff + 2), optSize = BitConverter.ToUInt16(d, coff + 16), opt = coff + 20;
			bool pe64 = BitConverter.ToUInt16(d, opt) == 0x20b;
			uint exportRva = BitConverter.ToUInt32(d, opt + (pe64 ? 112 : 96));
			if (exportRva == 0)
				return names;
			int table = opt + optSize;
			Func<uint, int> offset = rva => {
				for (int s = 0; s < sections; s++) {
					int h = table + s * 40;
					uint va = BitConverter.ToUInt32(d, h + 12), size = Math.Max(BitConverter.ToUInt32(d, h + 8), BitConverter.ToUInt32(d, h + 16));
					if (rva >= va && rva < va + size)
						return (int)(rva - va + BitConverter.ToUInt32(d, h + 20));
				}
				return -1;
			};
			int e = offset(exportRva);
			uint count = BitConverter.ToUInt32(d, e + 24);
			int namePtrs = offset(BitConverter.ToUInt32(d, e + 32));
			for (int i = 0; i < count && i < 100000; i++) {
				int s = offset(BitConverter.ToUInt32(d, namePtrs + 4 * i)), end = s;
				while (end < d.Length && d[end] != 0)
					end++;
				names.Add(Encoding.ASCII.GetString(d, s, end - s));
			}
		} catch { }
		return names;
	}
}
