// .                    @@             _____ _______ _    _ _____ _____ ____
//          @       @@@@@             / ____|__   __| |  | |  __ \_   _/ __ \
//         @@@  @@@@                 | (___    | |  | |  | | |  | || || |  | |
//         @@@@@@@@@  @    @          \___ \   | |  | |  | | |  | || || |  | |
//        @@@@       @@@@@@@          ____) |  | |  | |__| | |__| || || |__| |
//    @@@@@             @@@          |_____/   |_|   \____/|_____/_____\____/
//     @@@      @@@      @@        ___     _    _   _  __   _____  ___  ___  _  _
//      @@    @@@@@@@    @@       |  _|  / _ \ | | | || _ \|_   _|| __|| __|| \| |
//      @@    @@@@@@@    @   @    | __| | (_) || |_| ||   /  | |  | _| | _| | .` |
//    @@@@      @@@      @@@@     |_|    \___/  \___/ |_|_\  |_|  |___||___||_|\_|
//     @@@@             @@@        https://github.com/UnlostWorld/StudioFourteen
//       @@@@@      @@@@@
//        @@@@@@@@@@@@@@                This software is licensed under the
//            @@@@  @                  GNU AFFERO GENERAL PUBLIC LICENSE v3

namespace StudioFourteen.Services.Library.GameData.Library;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using global::Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;
using static FFXIVClientStructs.FFXIV.Client.Game.Character.DrawDataContainer;
using BNpcCustomize = StudioFourteen.Services.Library.GameData.Sheets.BNpcCustomize;

public class BNpcBaseLibraryEntry : ExcelLibraryEntry
{
	private readonly BNpcBase bNpcBase;
	private readonly string? name;
	private readonly TextureIconReference? icon;

	public BNpcBaseLibraryEntry(SourceBase source, BNpcBase npc)
		: base(source, npc.RowId)
	{
		this.bNpcBase = npc;

		CustomizeData? customize = this.Customize;
		if (customize == null)
			return;

		this.icon = customize.Value.GetIcon();

		if (Studio.Library.GameData.BattleNpcNameIndex.TryGetValue($"{this.bNpcBase.RowId}", out uint nameRowId))
		{
			BNpcName? name = Studio.DataManager.GetRow<BNpcName>(nameRowId);
			if (name != null)
			{
				this.name = name.Value.Singular.ExtractText();
			}
		}
	}

	public override string? DisplayName => string.IsNullOrEmpty(this.name) ? null : this.name;
	public override string? SubTitle => $"#{this.bNpcBase.RowId}";

	public CustomizeData? Customize
	{
		get
		{
			BNpcCustomize? customize = Studio.DataManager.GetRow<BNpcCustomize>(this.bNpcBase.BNpcCustomize.RowId);
			return customize?.Data;
		}
	}
}

public class BNpcBaseLibrarySource : ExcelSheetLibrarySource<BNpcBase, BNpcBaseLibraryEntry>
{
	private readonly Dictionary<uint, uint> duplicateRowMap = new();

	public bool IsDuplicate(BNpcBase bNpc)
	{
		return this.duplicateRowMap.ContainsKey(bNpc.RowId);
	}

	protected override void Scan()
	{
		this.Deduplicate();
		base.Scan();
	}

	protected override bool IncludeEntry(BNpcBase row)
	{
		if (this.duplicateRowMap.ContainsKey(row.RowId))
			return false;

		return base.IncludeEntry(row);
	}

	private void Deduplicate()
	{
		this.duplicateRowMap.Clear();

		Stopwatch sw = new();
		sw.Start();
		int count = 0;

		ExcelSheet<BNpcBase>? battleNpcSheet = Studio.DataManager.GetExcelSheet<BNpcBase>();
		if (battleNpcSheet != null)
			this.Deduplicate(battleNpcSheet, ref count);

		sw.Stop();
		Studio.Log.Information($"Found {count} duplicate appearances in {sw.ElapsedMilliseconds}ms");
	}

	private void Deduplicate(ExcelSheet<BNpcBase> sheet, ref int count)
	{
		Dictionary<string, uint> hashToRowMap = new();
		foreach (BNpcBase npc in sheet)
		{
			string? name = null;
			if (Studio.Library.GameData.BattleNpcNameIndex.TryGetValue($"{npc.RowId}", out uint nameRowId))
			{
				BNpcName? bNpcName = Studio.DataManager.GetRow<BNpcName>(nameRowId);
				if (bNpcName != null)
				{
					name = bNpcName.Value.Singular.ExtractText();
				}
			}

			string hash = name + npc.GetAppearanceHash();

			if (hashToRowMap.TryGetValue(hash, out uint originalRowId))
			{
				this.duplicateRowMap.Add(npc.RowId, originalRowId);
				count++;
			}
			else
			{
				hashToRowMap.Add(hash, npc.RowId);
			}
		}
	}
}