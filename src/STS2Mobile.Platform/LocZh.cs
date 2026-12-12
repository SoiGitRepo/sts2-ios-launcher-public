namespace STS2Mobile.Platform;

/// <summary>
/// Simplified Chinese for the launcher's user-visible text, keyed by the English text it replaces. Add an entry for every
/// <see cref="Loc.T(string)"/> call; a missing entry falls back to English. Placeholders and newlines must match the key.
/// </summary>
internal static class LocZh
{
    public static readonly Dictionary<string, string> Text = new(StringComparer.Ordinal)
    {
        // ---- shared words and row labels ----
        ["About"] = "关于",
        ["Account"] = "账号",
        ["Actions"] = "操作",
        ["Appearance"] = "外观",
        ["Back"] = "返回",
        ["Balanced"] = "均衡",
        ["Beta"] = "测试版",
        ["Custom"] = "自定义",
        ["Dark"] = "深色",
        ["Diagnostics"] = "诊断",
        ["Display & orientation"] = "显示与方向",
        ["Download"] = "下载",
        ["Effects"] = "特效",
        ["Full screen"] = "全屏",
        ["Game version"] = "游戏版本",
        ["Language"] = "语言",
        ["Light"] = "浅色",
        ["Links"] = "链接",
        ["Maximum"] = "最高",
        ["Mods"] = "模组",
        ["Ownership"] = "所有权",
        ["Play"] = "开始游戏",
        ["Performance & battery"] = "性能与电池",
        ["Prepare"] = "准备",
        ["Privacy & network"] = "隐私与网络",
        ["Recovery"] = "恢复",
        ["Reopen"] = "重新打开",
        ["Safe area"] = "安全区域",
        ["Security"] = "安全",
        ["Settings"] = "设置",
        ["Stable"] = "正式版",
        ["Storage"] = "存储",
        ["System"] = "跟随系统",
        ["Tools"] = "工具",
        ["Off"] = "关闭",
        ["On"] = "开启",
        ["Off for this launch"] = "本次启动关闭",
        ["Off when the app opens again"] = "重新打开后关闭",
        ["On when the app opens again"] = "重新打开后开启",
        ["Prepared for this launch"] = "本次启动已准备",
        ["Waiting for preparation"] = "等待准备",
        ["file"] = "文件",
        ["files"] = "文件",
        ["patch"] = "补丁",
        ["patches"] = "补丁",
        ["profile"] = "档案",
        ["profiles"] = "档案",
        ["tested"] = "已测试",
        ["untested"] = "未测试",
        ["not offered to this account"] = "未向此账号提供",
        ["Sign in"] = "登录",
        ["Sign in again"] = "重新登录",
        ["Sign out"] = "退出登录",
        ["Sign out of Steam"] = "退出 Steam 登录",
        ["Sign in to Steam"] = "登录 Steam",
        ["Sign in with a Steam account"] = "使用 Steam 账号登录",
        ["Cancel"] = "取消",
        ["Continue"] = "继续",
        ["Continue the download"] = "继续下载",
        ["Download the game"] = "下载游戏",
        ["Get the game"] = "获取游戏",
        ["Delete the game"] = "删除游戏",
        ["Choose a version"] = "选择版本",
        ["Update"] = "更新",
        ["Update available"] = "有可用更新",
        ["Switch to Stable"] = "切换到正式版",
        ["Switch to Beta"] = "切换到测试版",
        ["Ask Steam again"] = "重新询问 Steam",
        ["Scan a QR code with Steam on another device"] = "用另一台设备上的 Steam 扫码",
        ["Signed in"] = "已登录",
        ["Off when the game next starts"] = "下次游戏开始时关闭",
        ["On when the game next starts"] = "下次游戏开始时开启",
        ["Changes apply at Play"] = "开始游戏时生效",
        ["Changes apply after reopening"] = "重新打开后生效",
        ["On this {0}"] = "此 {0} 上",
        ["Installed on this {0}"] = "已安装在此 {0} 上",
        ["Installed on this {0} - Ready to play"] = "已安装在此 {0} 上 - 可以开始游戏",
        ["Installed on this {0} - Ready to play offline"] = "已安装在此 {0} 上 - 可离线开始游戏",
        ["{0} saved"] = "已保存 {0} 个",
        ["None"] = "无",
        ["v{0}, tested"] = "v{0}，已测试",
        ["v{0}{1}, {2}"] = "v{0}{1}，{2}",
        ["build {0}, untested"] = "构建 {0}，未测试",
        ["build {0}, {1}{2}"] = "构建 {0}，{1}{2}",
        [", the one on this {0}"] = "，正是此 {0} 上的版本",
        ["{0} - {1} {2}, {3} runs"] = "{0} - {1} 个{2}，{3} 局",
        ["{0}, updated {1}."] = "{0}，更新于 {1}。",
        ["{0} (on this {1})"] = "{0}（此 {1} 上已有）",
        ["{0}, {1}"] = "{0}，{1}",
        ["{0} {1}"] = "{0} {1}",
        ["{0}..."] = "{0}...",
        ["{0}: {1}%"] = "{0}：{1}%",
        ["{0}: {1}{2}"] = "{0}：{1}{2}",
        ["{0} saved"] = "已保存 {0} 个",

        // ---- entry screen ----
        ["Sign in to Steam to verify that you own the game.\nThis app keeps its saves in its own iPhone sandbox."] =
            "登录 Steam 以验证你拥有这款游戏。\n本应用把存档保存在自己的 iPhone 沙盒中。",
        ["Sign in to Steam to verify that you own the game.\nThis app keeps its saves in its own {0} sandbox."] =
            "登录 Steam 以验证你拥有这款游戏。\n本应用把存档保存在自己的 {0} 沙盒中。",
        ["Sign in to Steam to download the game you own.\nThis app holds none of it, and keeps its saves in its own iPhone sandbox."] =
            "登录 Steam 以下载你拥有的游戏。\n本应用不包含任何游戏文件，并把存档保存在自己的 iPhone 沙盒中。",
        ["Sign in to Steam to download the game you own.\nThis app holds none of it, and keeps its saves in its own {0} sandbox."] =
            "登录 Steam 以下载你拥有的游戏。\n本应用不包含任何游戏文件，并把存档保存在自己的 {0} 沙盒中。",
        ["The game is not on this iPhone yet."] = "此 iPhone 上还没有游戏。",
        ["The game is not on this {0} yet."] = "此 {0} 上还没有游戏。",
        ["The download stopped before it finished.\nIt carries on from where it was."] = "下载未完成就停止了。\n再次下载会从断点继续。",
        ["The game is on this iPhone. Nothing is sent to Steam until you press Play."] =
            "游戏已在此 iPhone 上。按下开始游戏之前，不会向 Steam 发送任何内容。",
        ["The game is on this iPhone. Play needs no connection to Steam, so it works offline too."] =
            "游戏已在此 iPhone 上。开始游戏无需连接 Steam，因此也可以离线游玩。",
        ["The game is on this {0}. Nothing is sent to Steam until you press Play."] =
            "游戏已在此 {0} 上。按下开始游戏之前，不会向 Steam 发送任何内容。",
        ["The game is on this {0}. Play needs no connection to Steam, so it works offline too."] =
            "游戏已在此 {0} 上。开始游戏无需连接 Steam，因此也可以离线游玩。",
        ["Cloud saves"] = "云存档",
        ["Steam account"] = "Steam 账号",

        // ---- setup overlay ----
        ["The game is ready.\nClose the app and open it again from the Home Screen, and the game starts."] =
            "游戏已就绪。\n关闭应用，再从主屏幕重新打开，游戏就会开始。",
        ["Sign in to Steam first."] = "请先登录 Steam。",
        ["Sign in to Steam first so the app knows which account's saves to back up."] =
            "请先登录 Steam，应用才能知道要备份哪个账号的存档。",
        ["Sign in to Steam first so the app knows which account's saves to export."] =
            "请先登录 Steam，应用才能知道要导出哪个账号的存档。",
        ["Sign in to Steam first so the app knows which account's saves to restore."] =
            "请先登录 Steam，应用才能知道要恢复哪个账号的存档。",
        ["Sign in to Steam first so the app knows which account to import saves into."] =
            "请先登录 Steam，应用才能知道要把存档导入哪个账号。",

        // ---- settings ----
        ["Follows iOS Appearance when set to System. Changes apply right away."] = "设为跟随系统时使用 iOS 外观设置。更改会立即生效。",
        ["Start in Landscape"] = "横屏启动",
        ["Start in Portrait"] = "竖屏启动",
        ["Lower FPS when idle"] = "空闲时降低帧率",
        ["Cool down when hot"] = "过热时降温",
        ["Drops to 30 fps while you are not touching the screen"] = "未触摸屏幕时降至 30 帧",
        ["Reopen to apply"] = "重新打开后生效",
        ["Battery saver presets update the choices below together. Render resolution is read when the app opens, so a change takes effect after reopening the app."] =
            "省电预设会同时调整下面的选项。渲染分辨率在应用打开时读取，因此更改后需重新打开应用才生效。",
        ["Lowers frame rate when this {0} gets warm"] = "此 {0} 发热时降低帧率",
        ["Screen fit applies when playing in landscape. You can also switch Portrait Mode and Screen Fit live in-game under Settings > Graphics."] =
            "屏幕适配在横屏游玩时生效。你也可以在游戏内“设置 > 图形”中实时切换竖屏模式和屏幕适配。",
        ["Full screen stretches landscape edge-to-edge across the entire display; HUD edges may sit near the notch or rounded corners. You can also switch live in-game under Settings > Graphics."] =
            "全屏会把横屏画面拉伸到整个屏幕；界面边缘可能贴近刘海或圆角。你也可以在游戏内“设置 > 图形”中实时切换。",
        ["Safe area adds black side bars beside the notch or Dynamic Island so nothing at the edges is clipped. You can also switch live in-game under Settings > Graphics."] =
            "安全区域会在刘海或灵动岛两侧添加黑边，避免边缘内容被裁剪。你也可以在游戏内“设置 > 图形”中实时切换。",
        ["Appearance {0}, {1}, Screen fit {2}, Battery saver {3}."] = "外观 {0}，{1}，屏幕适配 {2}，省电 {3}。",

        // ---- tools ----
        ["Unlock all"] = "全部解锁",
        ["Back up and unlock all"] = "备份并全部解锁",
        ["Cancel Unlock all"] = "取消全部解锁",
        ["Copying your saves to a backup..."] = "正在把存档复制到备份...",
        ["Clear shader cache"] = "清除着色器缓存",
        ["Clearing shader cache..."] = "正在清除着色器缓存...",
        ["Share game log"] = "分享游戏日志",
        ["Clear the shader cache on this {0}?\nYour game files, saves, and mods stay untouched. The next time you open the app, it will re-warm effects (this takes a few minutes) so shaders compile cleanly without redownloading the game."] =
            "要清除此 {0} 上的着色器缓存吗？\n游戏文件、存档和模组都不会被改动。下次打开应用时会重新预热特效（需要几分钟），让着色器干净地重新编译，无需重新下载游戏。",
        ["Shader cache cleared"] = "着色器缓存已清除",
        ["Freed {0}. Shaders will re-warm the next time you open the app. Your game files and saves stay untouched."] =
            "已释放 {0}。下次打开应用时会重新预热着色器。游戏文件和存档不会被改动。",
        ["Shader cache not cleared"] = "未能清除着色器缓存",
        ["The shader cache could not be cleared ({0}). Try again."] = "无法清除着色器缓存（{0}）。请重试。",
        ["Unlock all marks every card, relic, potion, monster, event and act as discovered, reveals every epoch on the timeline and opens every ascension, as the game's own unlock all command does. It changes the save profile the game opens with; with mods on, that is the game's separate saves for mods. Runs in progress are kept."] =
            "全部解锁会像游戏自带的 unlock all 命令一样，把所有卡牌、遗物、药水、怪物、事件和章节标记为已发现，揭示时间线上的所有纪元，并开放所有进阶。它会修改游戏打开的存档档案；开启模组时，修改的是模组专用的存档。进行中的对局会保留。",
        ["If you play on a computer too and want to keep its progress, do not press Send to Steam Cloud after this: Send would replace the saves in Steam Cloud with these."] =
            "如果你也在电脑上游玩并想保留那边的进度，之后不要按“发送到 Steam 云存档”：发送会用这里的存档替换云端的存档。",
        ["Unlock everything when the game starts next?\nYour saves are copied to a backup on this iPhone first. The game cannot undo Unlock all, and your progress in Steam Cloud stays as it is unless you press Send.\n"] =
            "下次启动游戏时解锁全部内容？\n会先把存档备份到此 iPhone 上。游戏无法撤销“全部解锁”，除非你按“发送”，否则 Steam 云存档中的进度保持不变。\n",
        ["Unlock everything when the game starts next?\nYour saves are copied to a backup on this {0} first. The game cannot undo Unlock all, and your progress in Steam Cloud stays as it is unless you press Send.\n"] =
            "下次启动游戏时解锁全部内容？\n会先把存档备份到此 {0} 上。游戏无法撤销“全部解锁”，除非你按“发送”，否则 Steam 云存档中的进度保持不变。\n",
        ["Unlock all is queued: the game applies it when it starts next, before its main menu. Your saves were backed up first. Cancel it here to play without it.\n"] =
            "“全部解锁”已排队：下次启动游戏时会在主菜单之前应用。存档已先备份。可以在这里取消，正常游玩。\n",
        ["\nThe game version on this {0} does not have the unlock all command this app runs, so Unlock all is not offered."] =
            "\n此 {0} 上的游戏版本没有本应用要运行的 unlock all 命令，因此不提供“全部解锁”。",
        ["\nYour saves are copied to a backup on this {0} first.\n"] = "\n会先把存档备份到此 {0} 上。\n",
        ["Unlock all queued"] = "全部解锁已排队",
        ["There were no saves to back up. Unlock all is applied when the game starts next."] =
            "没有需要备份的存档。下次启动游戏时会应用“全部解锁”。",
        ["Your saves are backed up in {0}. Unlock all is applied when the game starts next."] =
            "存档已备份到 {0}。下次启动游戏时会应用“全部解锁”。",
        ["Unlock all not queued"] = "未能排队全部解锁",
        ["Your saves could not be backed up, or Unlock all could not be noted for the next start ({0}). Nothing was changed."] =
            "无法备份存档，或无法记录下次启动的“全部解锁”（{0}）。没有任何改动。",
        ["Unlock all cancelled"] = "已取消全部解锁",
        ["The game starts without it. The backup of your saves is kept."] = "游戏将正常启动，存档备份会保留。",
        ["Unlock all still queued"] = "全部解锁仍在排队",
        ["It could not be cancelled. Try again."] = "无法取消。请重试。",

        // ---- version ----
        ["A game of unknown version"] = "版本未知的游戏",
        ["Its Steam build"] = "其 Steam 构建",
        ["Steam's Stable now"] = "Steam 当前正式版",
        ["Steam's Beta now"] = "Steam 当前测试版",
        ["Steam could not be asked which builds it has now{0}. The game on this {1} is unchanged."] =
            "无法向 Steam 查询当前构建{0}。此 {1} 上的游戏没有变化。",
        ["Update available: Steam's {0} has a different build from the one on this {1}. Updating deletes the game and downloads the new build. {2}"] =
            "有可用更新：Steam 的{0}与此 {1} 上的构建不同。更新会删除现有游戏并下载新的构建。{2}",
        ["Up to date with Steam's {0}. The app never updates the game on its own."] =
            "已与 Steam 的{0}保持一致。应用不会自行更新游戏。",
        ["Choose a version from Steam to replace the game on this {0}. The app never updates the game on its own."] =
            "从 Steam 选择一个版本以替换此 {0} 上的游戏。应用不会自行更新游戏。",
        ["\nThis build has not been tested with this app, but every change the app makes was applied to it."] =
            "\n此构建尚未与本应用一起测试，但应用所需的所有改动都已应用。",
        ["\nThis build has not been tested with this app. It plays without: {0}."] =
            "\n此构建尚未与本应用一起测试。游玩时不会启用：{0}。",

        // ---- about ----
        ["Slay the Spire 2 on the Steam Store"] = "Steam 商店中的 Slay the Spire 2",
        ["Third-party components"] = "第三方组件",
        ["The full notices and license texts are in THIRD_PARTY_NOTICES.md in the app's source repository."] =
            "完整的声明和许可证文本位于应用源码仓库的 THIRD_PARTY_NOTICES.md。",
        ["STS2 Mobile {0} (build {1})"] = "STS2 Mobile {0}（构建 {1}）",
        ["An unofficial fan project, not made or endorsed by Mega Crit. The app holds none of the game: it downloads Slay the Spire 2 from Steam after you sign in with an account that owns it.\n"] =
            "非官方粉丝项目，并非由 Mega Crit 制作或认可。本应用不包含任何游戏文件：你使用拥有该游戏的 Steam 账号登录后，它会从 Steam 下载 Slay the Spire 2。\n",
        ["The app connects only to Steam and the storage Steam Cloud uses, to Mega Crit for the game's own requests, and to a relay you approve for a mod. It sends no logs, screenshots, run data or usage data to anyone. Your password goes only to Steam and is not stored; the sign-in is kept in this {0}'s Keychain."] =
            "应用只会连接 Steam 与 Steam 云存档使用的存储、游戏自身请求所需的 Mega Crit，以及你为某个模组批准的中继。它不会向任何人发送日志、截图、对局数据或使用数据。密码只会发送给 Steam 且不会被保存；登录凭证保存在此 {0} 的钥匙串中。",
        ["An unofficial fan project, not made or endorsed by Mega Crit. This app holds none of the game: it downloads Slay the Spire 2 from Steam after you sign in with an account that owns it."] =
            "非官方粉丝项目，并非由 Mega Crit 制作或认可。本应用不包含任何游戏文件：你使用拥有该游戏的 Steam 账号登录后，它会从 Steam 下载 Slay the Spire 2。",

        // ---- sign in, sign out, lock ----
        ["Steam did not accept that account name or password."] = "Steam 未接受该账号名或密码。",
        ["Steam is limiting sign-in attempts for now. Wait a while before trying again."] = "Steam 暂时限制了登录尝试。请稍等一段时间再试。",
        ["That sign-in request expired. Start again."] = "该登录请求已过期。请重新开始。",
        ["The sign-in was declined in the Steam app."] = "登录已在 Steam 应用中拒绝。",
        ["Steam refused the sign-in ({0})."] = "Steam 拒绝了登录（{0}）。",
        ["Steam is busy right now. Try again in a moment."] = "Steam 当前繁忙。请稍后重试。",
        ["Steam no longer accepts the sign-in stored on this {0} ({1}). Sign in again."] = "Steam 不再接受此 {0} 上保存的登录（{1}）。请重新登录。",
        ["The Steam sign-in on this {0} can no longer be read. Sign in again."] = "无法再读取此 {0} 上的 Steam 登录。请重新登录。",
        ["Steam was not used because the sign-in on this {0} was not unlocked. Try again, and use Face ID or your passcode when asked."] =
            "由于此 {0} 上的登录未解锁，未使用 Steam。请重试，并在提示时使用 Face ID 或锁屏密码。",
        ["This Steam account does not own Slay the Spire 2. Sign in with an account that does."] = "此 Steam 账号不拥有 Slay the Spire 2。请使用拥有该游戏的账号登录。",
        ["Steam could not be reached. Check the connection and try again."] = "无法连接 Steam。请检查网络后重试。",
        ["Sign-in could not continue ({0}). Try again."] = "无法继续登录（{0}）。请重试。",
        ["The game could not start ({0}). Your saves are unchanged. Press Play to try again."] = "游戏无法启动（{0}）。存档未改动。按开始游戏重试。",
        ["Sign out of Steam on this iPhone?\nThe game and your saves stay on this iPhone. To play again, you sign in again."] =
            "要在此 iPhone 上退出 Steam 登录吗？\n游戏和存档仍会保留在此 iPhone 上。再次游玩时需要重新登录。",
        ["Sign out of Steam on this {0}?\nThe game and your saves stay on this {0}. To play again, you sign in again."] =
            "要在此 {0} 上退出 Steam 登录吗？\n游戏和存档仍会保留在此 {0} 上。再次游玩时需要重新登录。",
        ["The game and your saves are still on this {0}."] = "游戏和存档仍在此 {0} 上。",
        ["Sign-in not deleted"] = "登录未删除",
        ["Not signed out"] = "未退出登录",
        ["Signed out"] = "已退出登录",
        ["Signed out on this {0} only"] = "仅在此 {0} 上退出",
        ["Steam has ended this {0}'s sign-in, so it no longer works, but it could not be deleted from this {0}. Sign in again to play. "] =
            "Steam 已终止此 {0} 的登录，因此它已失效，但无法从此 {0} 删除。请重新登录后再游玩。 ",
        ["The sign-in could not be deleted from this {0}, so it may come back when the app opens again. Try Sign out again. "] =
            "无法从此 {0} 删除登录，重新打开应用后它可能恢复。请再次尝试退出登录。 ",
        ["This {0} is signed out of Steam, and Steam has ended its sign-in. Sign in again to play. "] =
            "此 {0} 已退出 Steam 登录，Steam 也已终止该登录。请重新登录后再游玩。 ",
        ["This {0} is signed out, but Steam could not be told to end the sign-in. It may still be listed under Authorized Devices in your Steam account's settings, where you can remove it. "] =
            "此 {0} 已退出登录，但无法通知 Steam 终止该登录。它可能仍列在 Steam 账号设置的“已授权设备”中，你可以在那里移除它。 ",
        ["Changing the lock on the Steam sign-in..."] = "正在更改 Steam 登录的锁定设置...",
        ["The lock on the Steam sign-in was not changed. Try again."] = "Steam 登录的锁定设置未更改。请重试。",
        ["This iPhone has no passcode, so the Steam sign-in cannot be locked. Set a passcode in Settings, then turn the lock on again."] =
            "此 iPhone 没有锁屏密码，因此无法锁定 Steam 登录。请在“设置”中设置锁屏密码，然后再次开启锁定。",
        ["This {0} has no passcode, so the Steam sign-in cannot be locked. Set a passcode in Settings, then turn the lock on again."] =
            "此 {0} 没有锁屏密码，因此无法锁定 Steam 登录。请在“设置”中设置锁屏密码，然后再次开启锁定。",
        ["Turn off the Face ID or passcode lock"] = "关闭 Face ID 或锁屏密码锁定",
        ["Turn on the Face ID or passcode lock"] = "开启 Face ID 或锁屏密码锁定",
        ["The app asks for Face ID or your passcode before using Steam, such as downloads, Workshop, or Steam Cloud. Offline play does not prompt."] =
            "应用在使用 Steam 前会要求 Face ID 或锁屏密码，例如下载、创意工坊或 Steam 云存档。离线游玩不会提示。",
        ["Set a passcode in Settings on this {0} to lock your Steam sign-in."] = "请在此 {0} 的“设置”中设置锁屏密码，以锁定 Steam 登录。",
        ["Steam downloads, Workshop, and Steam Cloud connect without prompting."] = "Steam 下载、创意工坊和 Steam 云存档连接时不会提示。",
        ["No passcode set on this {0}"] = "此 {0} 未设置锁屏密码",
        ["Stored in this {0}'s Keychain. Password is not saved."] = "保存在此 {0} 的钥匙串中。不会保存密码。",
        ["Revoke this {0}'s Steam token and forget sign-in"] = "撤销此 {0} 的 Steam 令牌并忘记登录",

        // ---- mods with code ----
        ["Mods with code"] = "含代码的模组",
        ["Mods with code are on. A code mod runs with the app's access, so playing with one needs the Face ID or passcode lock on your Steam sign-in: then no mod can use the sign-in without you seeing the prompt. Turn the lock on and play?"] =
            "含代码的模组已开启。代码模组以应用权限运行，因此游玩时需要为 Steam 登录开启 Face ID 或锁屏密码锁定：这样任何模组都无法在你不知情时使用登录。要开启锁定并游玩吗？",
        ["Turn on the lock and play"] = "开启锁定并游玩",
        ["This iPhone has no passcode, so your Steam sign-in cannot be locked and a code mod can read it without a prompt. Set a passcode in Settings to lock it."] =
            "此 iPhone 没有锁屏密码，因此无法锁定 Steam 登录，代码模组可以在无提示的情况下读取它。请在“设置”中设置锁屏密码以锁定。",
        ["This {0} has no passcode, so your Steam sign-in cannot be locked and a code mod can read it without a prompt. Set a passcode in Settings to lock it."] =
            "此 {0} 没有锁屏密码，因此无法锁定 Steam 登录，代码模组可以在无提示的情况下读取它。请在“设置”中设置锁屏密码以锁定。",
        ["Steam multiplayer this launch"] = "本次启动使用 Steam 联机",
        ["On: mods can use Steam lobbies. Face ID unlocks your sign-in once, when you press Play. If Steam disconnects, reopen the app"] =
            "开启：模组可以使用 Steam 大厅。按下开始游戏时，Face ID 会解锁登录一次。如果 Steam 断开，请重新打开应用",
        ["Off: the game gets no Steam connection, so mods cannot use your sign-in. Mods that use Steam lobbies need it on"] =
            "关闭：游戏不会获得 Steam 连接，模组无法使用你的登录。使用 Steam 大厅的模组需要开启此选项",
        ["Signing in to Steam for multiplayer..."] = "正在登录 Steam 以进行联机...",
        ["Not signed in to Steam"] = "未登录 Steam",
        [" Or turn off Steam multiplayer to play without it."] = " 或者关闭 Steam 联机，在不使用它的情况下游玩。",
        ["Starting the game with Steam multiplayer..."] = "正在启动游戏（启用 Steam 联机）...",
        ["Starting the game without Steam multiplayer..."] = "正在启动游戏（不启用 Steam 联机）...",
        ["\nThis zip came from a different Steam account folder and will be imported into your current account."] =
            "\n此压缩包来自另一个 Steam 账号的文件夹，将导入到当前账号。",
        [", including modded saves"] = "，包括模组存档",

        // ---- cloud diagnostics ----
        ["The Steam sign-in on this {0} can no longer be read. Sign in again under Steam account."] = "无法再读取此 {0} 上的 Steam 登录。请在“Steam 账号”中重新登录。",
        ["Steam Cloud was not used because the stored sign-in was not unlocked. Try again and complete Face ID or passcode verification."] =
            "由于保存的登录未解锁，未使用 Steam 云存档。请重试并完成 Face ID 或锁屏密码验证。",
        ["Your Steam Cloud storage quota for Slay the Spire 2 is full."] = "Slay the Spire 2 的 Steam 云存档存储空间已满。",
        ["Steam refused the Cloud request ({0}). Sign in again under Steam account."] = "Steam 拒绝了云存档请求（{0}）。请在“Steam 账号”中重新登录。",
        ["Steam Cloud is busy right now ({0}). Wait a moment and try again."] = "Steam 云存档当前繁忙（{0}）。请稍后重试。",
        ["Steam Cloud reported a file conflict. Try Get from Steam Cloud first, or wait for your other device to finish syncing."] =
            "Steam 云存档报告文件冲突。请先尝试“从 Steam 云存档获取”，或等待另一台设备完成同步。",
        ["A file listed by Steam Cloud is no longer there. Try again to refresh the list."] = "Steam 云存档列出的某个文件已不存在。请重试以刷新列表。",
        ["Steam Cloud refused the {0} ({1}: {2}). Try again."] = "Steam 云存档拒绝了{0}（{1}: {2}）。请重试。",
        ["Steam Cloud storage refused the {0} (HTTP 403). The signed transfer link may have expired; try again."] =
            "Steam 云存储拒绝了{0}（HTTP 403）。签名传输链接可能已过期，请重试。",
        ["A file was not found on Steam Cloud storage (HTTP 404). Try again to refresh the list."] = "Steam 云存储中找不到某个文件（HTTP 404）。请重试以刷新列表。",
        ["Steam Cloud storage is temporarily unavailable (HTTP {0}). Wait a moment and try again."] = "Steam 云存储暂时不可用（HTTP {0}）。请稍后重试。",
        ["Steam Cloud storage returned HTTP {0} during the {1}. Try again."] = "Steam 云存储在此{1}期间返回 HTTP {0}。请重试。",
        ["Could not reach Steam Cloud storage during the {0}. Check your internet connection and try again."] =
            "在此{0}期间无法连接 Steam 云存储。请检查网络后重试。",
        ["Steam Cloud took too long to respond during the {0}. Check your connection and try again."] =
            "Steam 云存档在此{0}期间响应超时。请检查网络后重试。",
        ["This {0} ran out of storage space. Free up space and try again."] = "此 {0} 存储空间不足。请清理空间后重试。",
        ["The Steam Cloud {0} failed ({1}). Check your connection and try again."] = "Steam 云存档{0}失败（{1}）。请检查网络后重试。",
        [" Try again to refresh the list."] = " 请重试以刷新列表。",
        [" Try again."] = " 请重试。",
        [" Your current saves were left unchanged."] = " 当前存档未改动。",
        [" Your previous saves were saved as a new backup."] = " 之前的存档已保存为新的备份。",

        // ---- game install ----
        ["Your saves and Steam sign-in stay on this iPhone."] = "存档和 Steam 登录仍会保留在此 iPhone 上。",
        ["Your saves and Steam sign-in stay on this {0}."] = "存档和 Steam 登录仍会保留在此 {0} 上。",
        ["Which version of the game do you want?\nSteam's normal version (Stable), or its beta. Saves do not always move between them."] =
            "要哪个版本的游戏？\nSteam 的正式版（Stable）或测试版（Beta）。两个版本之间的存档不总能通用。",
        ["This build has not been tested with this app. The app patches it on this iPhone after the download, and if a change the game needs cannot be made to this build, it tells you then."] =
            "此构建尚未与本应用一起测试。下载后应用会在此 iPhone 上为它打补丁；如果游戏所需的某项改动无法应用到此构建，届时会告知你。",
        ["This build has not been tested with this app. The app patches it on this {0} after the download, and if a change the game needs cannot be made to this build, it tells you then."] =
            "此构建尚未与本应用一起测试。下载后应用会在此 {0} 上为它打补丁；如果游戏所需的某项改动无法应用到此构建，届时会告知你。",
        ["This build has not been tested with this app, but its code was checked first: every change the game needs fits it, and it has everything the app's code uses."] =
            "此构建尚未与本应用一起测试，但已先检查其代码：游戏所需的每项改动都适用，应用代码用到的东西也齐全。",
        ["This build has not been tested with this app, but its code was checked first: it runs, and plays without: {0}."] =
            "此构建尚未与本应用一起测试，但已先检查其代码：可以运行，游玩时不启用：{0}。",
        ["Saves made in the beta may not open in Stable."] = "测试版中产生的存档可能无法在正式版中打开。",
        ["{0} Only its code was fetched to check that, and nothing else was downloaded or deleted."] =
            "{0} 为检查只下载了它的代码，没有下载或删除其他内容。",
        ["Steam has no {0} version for this account, so nothing was downloaded or deleted."] = "Steam 未向此账号提供{0}，因此没有下载或删除任何内容。",
        ["Steam has no {0} version for this account."] = "Steam 未向此账号提供{0}。",
        ["Only code was fetched for the check, and nothing else was downloaded or deleted."] = "为检查只下载了代码，没有下载或删除其他内容。",
        ["Nothing was downloaded or deleted."] = "没有下载或删除任何内容。",
        ["The {0} version needs {1} free and this {2} has {3}, so nothing was downloaded or deleted.\nFree up some space and try again."] =
            "{0}需要 {1} 可用空间，而此 {2} 只有 {3}，因此没有下载或删除任何内容。\n请清理一些空间后重试。",
        ["The {0} version needs {1} free and this {2} has {3}."] = "{0}需要 {1} 可用空间，而此 {2} 只有 {3}。",
        ["This deletes the game on this {0}{1}, then downloads Steam's {2} version ({3})."] =
            "这会删除此 {0} 上的游戏{1}，然后下载 Steam 的{2}（{3}）。",
        ["Download Steam's {0} version ({1})?"] = "要下载 Steam 的{0}（{1}）吗？",
        ["Your saves are copied to a backup before anything is deleted."] = "删除任何内容之前会先备份存档。",
        ["Setting it up needs {0} free for a while. {1}"] = "设置过程需要临时占用 {0} 可用空间。{1}",
        ["Delete the game from this {0}? That frees {1}.\n{2} Playing again means downloading it again."] =
            "要从此 {0} 删除游戏吗？这会释放 {1}。\n{2} 再次游玩需要重新下载。",
        ["Delete what was downloaded so far?\n{0} Playing means downloading the game from the start."] =
            "要删除目前下载的内容吗？\n{0} 游玩时需要从头下载游戏。",
        ["The game was deleted. {0}"] = "游戏已删除。{0}",
        ["Download complete"] = "下载完成",
        ["Steam's {0} version (v{1}, {2}, {3}) came from Steam and every file was checked. "] =
            "Steam 的{0}（v{1}，{2}，{3}）已从 Steam 下载，并校验了每个文件。 ",
        ["Your saves were copied to a backup first. "] = "存档已先复制到备份。 ",
        ["Next the app prepares it for this {0}, once."] = "接下来应用会为它在此 {0} 上做一次准备。",
        ["Not downloaded"] = "未下载",
        ["Game deleted"] = "游戏已删除",
        ["Your saves could not be copied to a backup ({0}), so nothing was downloaded or deleted.\nFree up some space and try again."] =
            "无法把存档复制到备份（{0}），因此没有下载或删除任何内容。\n请清理一些空间后重试。",
        ["Checking Steam's {0} version with this app.\nOnly its code comes first ({1}), to see that it runs before the whole game is downloaded."] =
            "正在用本应用检查 Steam 的{0}。\n先只下载它的代码（{1}），确认可以运行后再下载整个游戏。",
        ["Downloading the game: {0}%, {1} of {2}.\nIf you leave this app, it carries on from here when you come back."] =
            "正在下载游戏：{0}%，{1} / {2}。\n如果离开应用，回来后会从这里继续。",
        ["This {0} ran out of space, so the download stopped."] = "此 {0} 空间不足，下载已停止。",
        ["Steam refused the download ({0})."] = "Steam 拒绝了下载（{0}）。",
        ["The downloaded game was not what this app expects ({0})."] = "下载的游戏与预期不符（{0}）。",
        ["The download stopped because Steam could not be reached. Check the connection and try again."] = "由于无法连接 Steam，下载已停止。请检查网络后重试。",
        ["Something went wrong and the download stopped ({0}). Try again."] = "出现问题，下载已停止（{0}）。请重试。",
        ["\nWhat it already fetched is kept. {0}"] = "\n已下载的内容会保留。{0}",
        ["{0} does not fit this build, so the game would start without it: {1}."] = "{0} 不适用于此构建，游戏启动时不会启用它：{1}。",
        ["Steam's {0} version ({1}) cannot run with this app: {2}."] = "Steam 的{0}（{1}）无法与本应用一起运行：{2}。",

        // ---- backups and saves ----
        ["There are no saves for this account on this {0} yet."] = "此 {0} 上还没有该账号的存档。",
        ["Saved {0} {1} ({2} {3})."] = "已保存 {0} 个{1}（{2} 个{3}）。",
        ["Could not create a backup ({0})."] = "无法创建备份（{0}）。",
        ["Opened the share sheet for {0} ({1} {2})."] = "已为 {0} 打开分享面板（{1} 个{2}）。",
        ["Could not export saves ({0})."] = "无法导出存档（{0}）。",
        ["Import saves from this zip?\n"] = "要从这个压缩包导入存档吗？\n",
        ["{0} {1}, {2} {3}, {4} finished runs ({5}){6}.{7}\nYour current saves are automatically backed up first so you can undo this at any time. Your device settings stay unchanged."] =
            "{0} 个{1}，{2} 个{3}，{4} 局已完成（{5}）{6}。{7}\n当前存档会先自动备份，因此你随时可以撤销。设备设置保持不变。",
        ["Imported {0} {1}.{2}"] = "已导入 {0} 个{1}。{2}",
        ["The saves archive could not be imported ({0}). Your current saves were left unchanged."] = "无法导入存档压缩包（{0}）。当前存档未改动。",
        ["Restore \"{0}\" from {1}?\nYour current saves are automatically backed up first so you can undo this at any time. Your device settings stay unchanged."] =
            "要从 {1} 恢复“{0}”吗？\n当前存档会先自动备份，因此你随时可以撤销。设备设置保持不变。",
        ["Restored {0} {1} from {2}.{3}"] = "已从{2}恢复 {0} 个{1}。{3}",
        ["The backup could not be restored ({0}). Your current saves were left unchanged."] = "无法恢复备份（{0}）。当前存档未改动。",
        ["Delete backup \"{0}\" from {1}?\nThis frees disk space and cannot be undone. Your live saves are not affected."] =
            "要删除 {1} 的备份“{0}”吗？\n这会释放磁盘空间，且无法撤销。当前存档不受影响。",
        ["Removed backup from {0}."] = "已删除 {0} 的备份。",
        ["The backup could not be deleted ({0})."] = "无法删除备份（{0}）。",
        ["This backup holds the Steam Cloud files that were replaced during a Send. Restoring puts them back on this {0}; use Send afterward if you also want to push them to Steam Cloud."] =
            "此备份保存了“发送”时被替换的 Steam 云存档文件。恢复会把它们放回此 {0}；如果也想推送到 Steam 云存档，请之后再按“发送”。",
        ["Restoring replaces only your modded saves folder. Your standard saves and settings on this {0} stay untouched."] =
            "恢复只会替换模组存档文件夹。此 {0} 上的标准存档和设置保持不变。",
        ["Restoring replaces the saves on this {0} while keeping your settings. Your current saves are backed up first."] =
            "恢复会替换此 {0} 上的存档，但保留设置。当前存档会先备份。",
        ["Available backups ({0})"] = "可用备份（{0}）",
        ["Restoring any backup automatically saves a copy of your current saves first, so you can always go back."] =
            "恢复任何备份前都会先自动复制当前存档，因此你随时可以回退。",
        ["Use Back up saves now above, or let automatic backups run before Cloud Get, Cloud Send, branch switches, Unlock all, Restore, and Import."] =
            "可以使用上方的“立即备份存档”，或让应用在云存档获取、云存档发送、切换分支、全部解锁、恢复和导入之前自动备份。",
        ["The choice could not be saved: "] = "无法保存选择：",
        ["The imported files could not be read: "] = "无法读取导入的文件：",
        ["The log could not be copied: "] = "无法复制日志：",
        ["The zip could not be imported: "] = "无法导入压缩包：",
        ["The choice could not be saved. Try again."] = "无法保存选择。请重试。",
        ["The appearance choice could not be saved. Try again."] = "无法保存外观选择。请重试。",
        ["The setting could not be saved. Try again."] = "无法保存设置。请重试。",
        ["Settings unchanged"] = "设置未更改",
        ["The chosen file could not be read. Try choosing it again."] = "无法读取所选文件。请重新选择。",
        ["The Files picker could not be opened. Try again."] = "无法打开“文件”选择器。请重试。",
        ["The share sheet could not be shown. Try again."] = "无法显示分享面板。请重试。",
        ["Local save backups could not be listed ("] = "无法列出本地存档备份（",
        ["No backups yet"] = "还没有备份",
        ["Backups unavailable"] = "备份不可用",
        ["Cannot back up saves"] = "无法备份存档",
        ["Cannot export saves"] = "无法导出存档",
        ["Cannot import saves"] = "无法导入存档",
        ["Cannot restore"] = "无法恢复",
        ["Last played: "] = "上次游玩：",
        ["Workshop mods up to date"] = "创意工坊模组已是最新",
        ["Each mod from the Steam Workshop is its latest version for this game."] = "来自 Steam 创意工坊的每个模组都是此游戏的最新版本。",
        ["Browse Steam Workshop"] = "浏览 Steam 创意工坊",
        ["Check Workshop updates"] = "检查创意工坊更新",
        ["Check installed Workshop mods for updates"] = "检查已安装创意工坊模组的更新",
        ["Get mods"] = "获取模组",
        ["Import not started"] = "导入未开始",
        ["Import a mod .zip from Files below, or browse the Steam Workshop above."] = "从下方“文件”导入模组 .zip，或浏览上方的 Steam 创意工坊。",
        ["Search, subscriptions, and direct installs"] = "搜索、订阅与直接安装",
        ["Steam Workshop unavailable"] = "Steam 创意工坊不可用",
        ["Mod loader"] = "模组加载器",
        ["Mod not imported"] = "模组未导入",
        ["Mod problems"] = "模组问题",
        ["Mod unchanged"] = "模组未更改",
        ["Mods unavailable"] = "模组不可用",
        ["Mods unchanged"] = "模组未更改",
        ["Mods pending"] = "模组待生效",
        ["No mods installed"] = "未安装模组",
        ["No cloud saves found"] = "未找到云存档",
        ["No preview called "] = "未调用预览 ",
        ["Nothing to send"] = "没有可发送的内容",
        ["Standard saves"] = "标准存档",
        ["Steam Cloud already matches these local saves, so nothing was sent."] = "Steam 云存档已与这些本地存档一致，因此没有发送任何内容。",
        ["Steam Cloud has no saves for this account yet. "] = "Steam 云存档中还没有此账号的存档。 ",
        ["Steam Cloud sync"] = "Steam 云存档同步",
        ["Download newer saves from PC or Steam Cloud"] = "从 PC 或 Steam 云存档下载较新的存档",
        ["Get from Steam Cloud"] = "从 Steam 云存档获取",
        ["Upload Modded profile saves to Steam Cloud"] = "上传模组档案存档到 Steam 云存档",
        ["Upload saves on this {0} to Steam Cloud"] = "上传此 {0} 上的存档到 Steam 云存档",
        ["Send will compare and upload your Modded profile saves (mod config files are excluded). Get always updates both Standard and Modded profiles."] =
            "“发送”会比较并上传你的模组档案存档（不含模组配置文件）。“获取”始终会更新标准档案和模组档案。",
        ["Your latest play is in Modded saves ({0}). Standard saves were last changed {1}. Switch to Modded saves above if you want to upload modded progress."] =
            "你最近一次游玩在模组存档中（{0}）。标准存档上次更改于 {1}。如果想上传模组进度，请在上方切换到模组存档。",
        ["No modded saves on this {0} yet."] = "此 {0} 上还没有模组存档。",
        ["No saves on this {0} yet. Use Get from Steam Cloud to download your PC progress."] =
            "此 {0} 上还没有存档。使用“从 Steam 云存档获取”下载你的 PC 进度。",
        ["{0} saved"] = "已保存 {0} 个",
        ["Both sides hold identical saves."] = "两边存档完全一致。",
        ["Identical on both sides: {0} {1}."] = "两边一致：{0} 个{1}。",

        // ---- mods list ----
        ["Off when the app opens again"] = "重新打开后关闭",
        ["On when the app opens again"] = "重新打开后开启",
        ["Changing pending"] = "更改待生效",
        ["Changes pending"] = "更改待生效",
        ["Changes are saved. Press Apply changes below when ready: the app closes and your updates take effect on reopen."] =
            "更改已保存。准备好后按下方“应用更改”：应用会关闭，重新打开后更改生效。",
        ["Mods could not be prepared"] = "无法准备模组",
        ["Last start stopped early"] = "上次启动提前停止",
        ["Steam sign-in unlocked"] = "Steam 登录已解锁",
        ["Blocked network connections"] = "被阻止的网络连接",
        ["Installed mods ({0})"] = "已安装的模组（{0}）",
        ["The last start with mods stopped before the main menu, while {0} was loading."] = "上次启用模组的启动未到达主菜单，停止在加载 {0} 时。",
        ["The last start with mods stopped before the main menu, before any mod loaded."] = "上次启用模组的启动未到达主菜单，任何模组都未加载。",
        ["The last start with mods stopped before the main menu, after every mod had loaded."] = "上次启用模组的启动未到达主菜单，所有模组都已加载之后停止。",
        ["Failed at the last start: {0}{1}"] = "上次启动失败：{0}{1}",
        ["Not loaded at the last start: {0}"] = "上次启动未加载：{0}",
        ["The last start stopped while this mod was loading."] = "上次启动停止在此模组加载时。",
        ["The last start stopped before this mod loaded."] = "上次启动在此模组加载前停止。",
        ["Loaded at the last start."] = "上次启动已加载。",
        ["the game's loader gave no reason."] = "游戏加载器未给出原因。",
        [" That start had no Steam multiplayer: if this mod uses Steam lobbies, turn on Steam multiplayer before Play."] =
            " 那次启动未启用 Steam 联机：如果此模组使用 Steam 大厅，请在开始游戏前开启 Steam 联机。",
        ["It sent requests to Steam as you, outside the app's lobbies: {0}{1}."] = "它以你的身份向 Steam 发送了应用大厅之外的请求：{0}{1}。",
        [" and {0} more"] = " 以及另外 {0} 个",
        ["Loaded at the last start, but {0} {1} could not apply: {2}{3}"] = "上次启动已加载，但有 {0} 个{1}未能应用：{2}{3}",
        [" And {0} more."] = " 以及另外 {0} 个。",
        ["The manifest could not be read. Import its zip again."] = "无法读取清单。请重新导入它的压缩包。",
        ["The mod's code file is missing. Import its zip again."] = "模组的代码文件缺失。请重新导入它的压缩包。",
        ["The mod's prepared pack is missing. Import its zip again."] = "模组已准备的包缺失。请重新导入它的压缩包。",
        ["Delete {0} from this {1}? Its imported files will be removed. Your game and saves are kept."] =
            "要从此 {1} 删除 {0} 吗？它的导入文件会被移除。游戏和存档会保留。",

        // ---- workshop ----
        ["Needs {0}."] = "需要 {0}。",
        ["This version is on this {0} as {1}."] = "此版本已在此 {0} 上作为 {1} 安装。",
        ["On this {0} as {1}. Updating replaces that copy; your saves and the mods' settings are kept."] =
            "已在此 {0} 上作为 {1} 安装。更新会替换该副本；存档和模组设置会保留。",
        [" with {0} required mod{1}"] = "，包含 {0} 个必需模组{1}",
        ["Nothing on the Slay the Spire 2 Workshop matches \"{0}\"."] = "Slay the Spire 2 创意工坊中没有与“{0}”匹配的内容。",
        ["The most subscribed Slay the Spire 2 mods. Search, or open one to see what it needs."] = "订阅最多的 Slay the Spire 2 模组。可以搜索，或打开一个查看它的依赖。",
        ["Slay the Spire 2 mods matching \"{0}\"."] = "与“{0}”匹配的 Slay the Spire 2 模组。",
        ["The Steam Workshop has updates for:\n{0}\n\nEach update replaces the copy on this {1}; your saves and the mods' settings are kept. "] =
            "Steam 创意工坊有以下更新：\n{0}\n\n每个更新都会替换此 {1} 上的副本；存档和模组设置会保留。 ",
        ["A mod's new code runs inside the app with the same access the app has. An update whose code has something its copy here did not is asked about first."] =
            "模组的新代码会在应用内以与应用相同的权限运行。如果更新后的代码包含本地副本所没有的内容，会先询问。",
        ["Downloading {0}"] = "正在下载 {0}",
        ["Downloading {0} ({1} of {2})"] = "正在下载 {0}（{1} / {2}）",
        ["{0} was not updated. The copy on this {1} stays as it was.{2}"] = "{0} 未更新。此 {1} 上的副本保持不变。{2}",
        ["{0} was not added.{1}"] = "{0} 未添加。{1}",
        [" Added before it: {0}."] = " 在此之前已添加：{0}。",
        ["On this {0}. "] = "此 {0} 上已有。 ",
        ["Results ({0})"] = "结果（{0}）",
        ["Update eligible"] = "可更新",

        // ---- account ----
        ["Switch Steam account"] = "切换 Steam 账号",
        ["Sign in with a different account or refresh credentials"] = "使用其他账号登录或刷新凭证",
        ["Signing in with another account keeps the game and each account's saves separate."] = "使用其他账号登录时，游戏和各账号的存档会彼此独立保留。",
        ["Open the Steam app, approve this sign-in under Steam Guard, then come back here."] = "打开 Steam 应用，在 Steam 令牌中批准此登录，然后回到这里。",
        ["Face ID or passcode lock"] = "Face ID 或锁屏密码锁定",

        // ---- preparation / progress ----
        ["Preparing the game..."] = "正在准备游戏...",
        ["Verifying Steam ownership..."] = "正在验证 Steam 所有权...",
        ["Converting the game's textures for this {0}: {1} of {2}.\nThis happens once. If you leave this app, it carries on from here when you come back."] =
            "正在为此 {0} 转换游戏贴图：{1} / {2}。\n这只会发生一次。如果离开应用，回来后会从这里继续。",
        ["Writing the game's pack.\nThis happens once and is nearly done."] = "正在写入游戏包。\n这只会发生一次，即将完成。",
        ["Patching the game's code for this {0}."] = "正在为此 {0} 修补游戏代码。",
        ["Preparing effects for this {0} so the game does not pause during play: step {1} of {2}.\nThis happens once and takes a few minutes. If you leave this app, it carries on from here when you come back."] =
            "正在为此 {0} 准备特效，避免游玩时卡顿：步骤 {1} / {2}。\n这只会发生一次，需要几分钟。如果离开应用，回来后会从这里继续。",
        ["This {0} ran out of space while preparing the game. Free up some space and try again."] = "此 {0} 在准备游戏时空间不足。请清理一些空间后重试。",
        ["The game could not be prepared ({0}). What was done is kept, so trying again carries on."] =
            "无法准备游戏（{0}）。已完成的部分会保留，重试会从断点继续。",
        ["The game's pack on this {0} could not be opened. Download the game again."] = "无法打开此 {0} 上的游戏包。请重新下载游戏。",
        ["The game could not finish starting ({0}).\n{1}"] = "游戏未能完成启动（{0}）。\n{1}",
        ["The game could not be prepared. Download the game again."] = "无法准备游戏。请重新下载游戏。",
        ["The downloaded game could not be prepared. Download the game again."] = "下载的游戏无法准备。请重新下载游戏。",
        ["Not prepared"] = "未准备",
        ["Open the app again"] = "重新打开应用",
        ["Close the app, then open it again."] = "关闭应用，然后重新打开。",
        ["Close the app"] = "关闭应用",
        ["Backing up your saves..."] = "正在备份存档...",
        ["Preparing saves archive..."] = "正在准备存档压缩包...",
        ["Backing up current saves and importing..."] = "正在备份当前存档并导入...",
        ["Backing up current saves and restoring..."] = "正在备份当前存档并恢复...",
        ["Checking the saves archive..."] = "正在检查存档压缩包...",
        ["Checking Steam Cloud for saves..."] = "正在检查 Steam 云存档...",
        ["Comparing local saves with Steam Cloud..."] = "正在比较本地存档与 Steam 云存档...",
        ["Getting ready to download..."] = "正在准备下载...",
        ["Checking the code with Steam..."] = "正在向 Steam 检查代码...",
        ["Asking Steam which versions it has..."] = "正在询问 Steam 有哪些版本...",
        ["Asking Steam for its current build..."] = "正在询问 Steam 当前构建...",
        ["Asking Steam for the game's file list..."] = "正在向 Steam 请求游戏文件列表...",
        ["Deleting the game..."] = "正在删除游戏...",
        ["Deleting the mod..."] = "正在删除模组...",
        ["Adding the mod..."] = "正在添加模组...",
        ["Checking the mod's zip..."] = "正在检查模组压缩包...",
        ["Checking the mods against the game..."] = "正在对照游戏检查模组...",
        ["Update available"] = "有可用更新",
        ["The game is ready."] = "游戏已就绪。",
        ["The game starts without it. The backup of your saves is kept."] = "游戏将在不启用它的情况下启动。存档备份会保留。",
        ["The setting could not be saved. Try again."] = "无法保存设置。请重试。",
        ["Log not shared"] = "日志未分享",
        ["Open the game's log."] = "打开游戏日志。",
        ["The game could not be prepared ({0}). What was done is kept, so trying again carries on."] =
            "无法准备游戏（{0}）。已完成的部分会保留，重试会从断点继续。",
        ["Your saves are copied to a backup before anything is deleted."] = "删除任何内容之前会先备份存档。",
        ["Starting the game..."] = "正在启动游戏...",
        ["Signing in..."] = "正在登录...",
        ["Signing out..."] = "正在退出登录...",
        ["Working..."] = "正在处理...",
        ["Settings"] = "设置",
        ["Appearance"] = "外观",
        ["Display & orientation"] = "显示与方向",
        ["Performance & battery"] = "性能与电池",
        ["Connects only to Steam and Steam Cloud storage, to Mega Crit for the game's own requests, and to relays you explicitly approve for mods. Sends no logs, screenshots or usage data. Your password goes only to Steam and is not stored; sign-in tokens stay in this {0}'s Keychain."] =
            "只会连接 Steam 与 Steam 云存储、游戏自身请求所需的 Mega Crit，以及你为模组明确批准的中继。不会发送日志、截图或使用数据。密码只会发送给 Steam 且不会被保存；登录凭证保存在此 {0} 的钥匙串中。",
        ["Saves not imported"] = "存档未导入",
        ["Saves not shared"] = "存档未分享",
        ["Signing out of Steam..."] = "正在退出 Steam 登录...",
        ["This game version does not run with this app ({0}). Download another version."] = "此游戏版本无法与本应用一起运行（{0}）。请下载其他版本。",

        // ---- settings, steps and sign-in chrome ----
        ["Launch orientation"] = "启动方向",
        ["Landscape screen fit"] = "横屏适配",
        ["Battery saver"] = "省电模式",
        ["Render resolution"] = "渲染分辨率",
        ["Checking ownership"] = "正在验证所有权",
        ["Preparing the game"] = "准备游戏",
        ["Preparing effects"] = "准备特效",
        ["Starting the game"] = "正在启动游戏",
        ["Scan with Steam"] = "用 Steam 扫码",
        ["Steam Guard"] = "Steam 令牌",
        ["QR sign-in"] = "扫码登录",
        ["Password sign-in"] = "密码登录",
        ["Steam account name"] = "Steam 账号名",
        ["Steam Guard code"] = "Steam 令牌代码",
        ["Enter your Steam account name."] = "请输入 Steam 账号名。",
        ["Enter your Steam password."] = "请输入 Steam 密码。",
        ["Enter the Steam Guard code."] = "请输入 Steam 令牌代码。",
        ["Enter the Steam Guard code shown in the Steam app."] = "请输入 Steam 应用中显示的令牌代码。",
        ["Your password is sent only to Steam, encrypted. It is not stored."] = "密码只会加密发送给 Steam，不会保存。",
        ["Scan this code with the Steam app on another device and approve the sign-in."] = "用另一台设备上的 Steam 应用扫描此二维码并批准登录。",
        ["Token lock"] = "令牌锁",
        ["Try again"] = "重试",
        ["Not changed"] = "未更改",
        ["No passcode"] = "未设置锁屏密码",
        ["Could not continue"] = "无法继续",
        ["Game did not start"] = "游戏未启动",
        ["Mod unavailable"] = "模组不可用",
        ["Game & saves"] = "游戏与存档",
        ["Account & app"] = "账号与应用",

        // ---- mods screen and flows ----
        ["Apply changes"] = "应用更改",
        ["Active on launch"] = "本次启动生效",
        ["Start unmodded"] = "不使用模组启动",
        ["Turn mods on"] = "开启模组",
        ["Turn mods off"] = "关闭模组",
        ["Enable mods"] = "启用模组",
        ["Import from Files"] = "从“文件”导入",
        ["Import mod"] = "导入模组",
        ["Play with mods"] = "启用模组游玩",
        ["Play without mods"] = "不使用模组游玩",
        ["Add code mod"] = "添加代码模组",
        ["Add code mods"] = "添加代码模组",
        ["Allow relay"] = "允许中继",
        ["Keep relay off"] = "保持中继关闭",
        ["Replace mod"] = "替换模组",
        ["Replace mods"] = "替换模组",
        ["Delete mod"] = "删除模组",
        ["Mod added"] = "模组已添加",
        ["Mods added"] = "模组已添加",
        ["Mod deleted"] = "模组已删除",
        ["Mods updated"] = "模组已更新",
        ["Mod not deleted"] = "模组未删除",
        ["Mod not added"] = "模组未添加",
        ["Mod not updated"] = "模组未更新",
        ["Mods are enabled. With mods on, the game plays from a separate modded saves folder."] = "模组已启用。开启模组时，游戏使用单独的模组存档文件夹。",
        ["Mods are disabled. Your imported mods stay saved here for later."] = "模组已关闭。已导入的模组会保留在这里，供以后使用。",
        ["Mods are off."] = "模组已关闭。",
        ["Mods are on."] = "模组已开启。",
        ["Mods could not be prepared."] = "无法准备模组。",
        ["Mod changes pending reopen."] = "模组更改将在重新打开后生效。",
        ["No mods imported."] = "尚未导入模组。",
        ["Save backups"] = "存档备份",
        ["Back up, export, import, and restore local saves"] = "备份、导出、导入和恢复本地存档",
        ["Off in the game's Settings > Mods, so the game skips it. Turn it on there to load it."] = "已在游戏“设置 > 模组”中关闭，游戏会跳过它。要在那里开启才会加载。",
        ["The rejected connections are listed on the Mods screen."] = "被拒绝的连接会列在“模组”界面。",
        ["The log from the last game launch (plus watch.log if present), which a mod's author asks for first. It shows your Steam account number."] = "上次启动游戏的日志（如有 watch.log 也一并包含），模组作者通常会先要它。日志会显示你的 Steam 账号编号。",
        ["Your mod changes take effect when the app opens again.\nClose the app and open it again from the Home Screen."] = "模组更改会在重新打开应用后生效。\n请关闭应用，再从主屏幕重新打开。",
        ["Play this time without mods? Your mods stay installed and the Mods screen says what each one did."] = "这次不使用模组游玩？模组仍会保留，“模组”界面会说明每个模组的情况。",
        ["\nTurn off or delete the affected mod, or disable mods above to play."] = "\n请关闭或删除受影响的模组，或在上面关闭模组后再游玩。",

        // ---- cloud saves ----
        ["Standard saves"] = "标准存档",
        ["Modded saves"] = "模组存档",
        ["Save files"] = "存档文件",
        ["Finished runs"] = "已完成的局",
        ["Last change"] = "最近更改",
        ["Newer copy"] = "较新的副本",
        ["Only on side"] = "仅在一边",
        ["Steam Cloud"] = "Steam 云存档",
        ["Send to Steam Cloud"] = "发送到 Steam 云存档",
        ["Confirm sync"] = "确认同步",
        ["Nothing syncs on its own. Every Get or Send compares files first and backs up anything replaced."] = "不会自动同步。每次“获取”或“发送”都会先比较文件，并备份被替换的内容。",
        ["Download my Steam Cloud saves"] = "下载我的 Steam 云存档",
        ["Use my Steam Cloud saves"] = "使用我的 Steam 云存档",
        ["Saves sent"] = "存档已发送",
        ["Saves not sent"] = "存档未发送",
        ["Saves downloaded"] = "存档已下载",
        ["Saves not downloaded"] = "存档未下载",
        ["Steam Cloud download"] = "Steam 云存档下载",
        ["Already up to date"] = "已是最新",
        ["Your local saves already match Steam Cloud, so nothing needed to be downloaded."] = "本地存档已与 Steam 云存档一致，无需下载。",
        ["Your current saves are copied to a backup first."] = "会先把当前存档复制到备份。",
        ["Your local saves were not changed."] = "本地存档未改动。",
        ["Steam Cloud has no saves for this account yet. "] = "Steam 云存档中还没有此账号的存档。 ",
        ["Nothing to send"] = "没有可发送的内容",
        ["Cloud send"] = "云存档发送",
        ["Keep Steam Cloud as it is"] = "保持 Steam 云存档不变",
        ["Send my saves to Steam Cloud"] = "把我的存档发送到 Steam 云存档",
        ["Dry run: nothing sent"] = "试运行：未发送任何内容",
        ["Nothing changed: Steam Cloud is as it was."] = "没有变化：Steam 云存档保持原样。",
        ["Caution: you are uploading Modded save profiles to Steam Cloud's main save slots. If you used content mods, those saves may not open in an unmodded PC game."] = "注意：你正在把模组存档档案上传到 Steam 云存档的主存档位置。如果使用了内容模组，这些存档可能无法在未装模组的 PC 游戏中打开。",
        ["Test mode: Send shows and logs what it would send, and sends nothing."] = "测试模式：发送只会显示并记录将要发送的内容，不会真正发送。",

        // ---- backups ----
        ["Back up saves now"] = "立即备份存档",
        ["Backup details"] = "备份详情",
        ["Restore this backup"] = "恢复此备份",
        ["Export saves"] = "导出存档",
        ["Import saves"] = "导入存档",
        ["Save a local snapshot of your current saves"] = "为当前存档创建本地快照",
        ["Import a saves .zip from Files (backs up current saves first)"] = "从“文件”导入存档 .zip（会先备份当前存档）",
        ["Zip your local saves and share or save to Files"] = "把本地存档打包并分享或保存到“文件”",
        ["Backup created"] = "备份已创建",
        ["Backup restored"] = "备份已恢复",
        ["Backup deleted"] = "备份已删除",
        ["Export ready"] = "导出完成",
        ["Export failed"] = "导出失败",
        ["Import failed"] = "导入失败",
        ["Manual backup"] = "手动备份",
        ["Delete backup"] = "删除备份",
        ["Restore backup"] = "恢复备份",
        ["No saves to back up"] = "没有可备份的存档",
        ["No saves to export"] = "没有可导出的存档",
        ["Saves imported"] = "存档已导入",
        ["Saves not imported"] = "存档未导入",
        ["Saves not shared"] = "存档未分享",
        ["Cannot restore"] = "无法恢复",
        ["Restore failed"] = "恢复失败",
        ["Could not delete backup"] = "无法删除备份",

        // ---- tools ----
        ["Game files"] = "游戏文件",
        ["Shader cache"] = "着色器缓存",
        ["No log yet"] = "还没有日志",
        ["Re-warms effects on next launch without redownloading the game"] = "下次启动时重新预热特效，无需重新下载游戏",
        ["Clearing the shader cache forces shaders to re-warm on the next launch without redownloading the game."] = "清除着色器缓存会强制在下次启动时重新预热着色器，无需重新下载游戏。",
        ["The Steam Store page could not be offered."] = "无法打开 Steam 商店页面。",
        ["Unlock all cancelled."] = "已取消全部解锁。",
        ["Opens store.steampowered.com in Safari after confirmation"] = "确认后在 Safari 中打开 store.steampowered.com",

        // ---- workshop ----
        ["Steam Workshop"] = "Steam 创意工坊",
        ["Subscribed on Steam"] = "Steam 已订阅",
        ["Search mods, link, or Workshop ID"] = "搜索模组、链接或创意工坊 ID",
        ["Search the Slay the Spire 2 Workshop, list the mods you are subscribed to on Steam, or paste a mod's Workshop link or ID."] = "搜索 Slay the Spire 2 创意工坊、列出你在 Steam 订阅的模组，或粘贴模组的创意工坊链接或 ID。",
        ["The Slay the Spire 2 mods this Steam account is subscribed to. Downloading one here does not change your subscriptions."] = "此 Steam 账号订阅的 Slay the Spire 2 模组。在这里下载不会改变你的订阅。",
        ["This Steam account is not subscribed to any Slay the Spire 2 mods."] = "此 Steam 账号没有订阅任何 Slay the Spire 2 模组。",
        ["Checking the Steam Workshop for updates..."] = "正在检查 Steam 创意工坊更新...",
        ["Asking Steam about the mod..."] = "正在向 Steam 查询该模组...",
        ["Asking Steam for your subscriptions..."] = "正在向 Steam 查询你的订阅...",
        ["Searching the Steam Workshop..."] = "正在搜索 Steam 创意工坊...",
        ["Update all"] = "全部更新",

        // ---- version ----
        ["Beta version"] = "测试版",
        ["Normal version"] = "正式版",
        ["Steam build"] = "Steam 构建",
        ["Available on Steam"] = "Steam 上可用",
        ["update available"] = "有可用更新",
        ["Install on this {0} ({1})"] = "安装到这台 {0}（{1}）",
        ["Saves imported"] = "存档已导入",
        ["Saves not imported"] = "存档未导入",
        ["Saves not shared"] = "存档未分享",
        ["Profiles"] = "档案",
        ["Files"] = "文件",
        ["Code"] = "代码",
        ["Pack"] = "资源包",
        ["Last played: {0}"] = "上次游玩：{0}",
        ["Delete {0}"] = "删除 {0}",

        // ---- upstream v1.5.0 launcher text ----
        ["The notices, and where each license text comes from, are in THIRD_PARTY_NOTICES.md in the app's source repository."] =
            "完整的声明以及各许可文本的来源见应用源码仓库中的 THIRD_PARTY_NOTICES.md。",
        ["Without code mods, the app connects only to Steam and the storage Steam Cloud uses, to Mega Crit for the game's own requests, and to relays you approve for mods, and sends no logs, screenshots or usage data to anyone. Your saves and runs go to your Steam Cloud only when you press Send and confirm. A code mod is trusted code that runs inside the app and is not held to this. Your password goes only to Steam and is not stored; the sign-in is kept in an encrypted file whose key stays in this {0}'s Keychain."] =
            "未安装代码模组时，应用只连接 Steam、Steam 云存档使用的存储、Mega Crit（用于游戏自身的请求），以及你为模组批准的中继服务器，不向任何人发送日志、截图或使用数据。只有当你按下“发送”并确认后，存档和运行记录才会进入你的 Steam 云。代码模组是受信任的代码，在应用内运行，不受上述限制。你的密码只发送给 Steam，不会被保存；登录信息保存在加密文件中，密钥只留在此 {0} 的钥匙串中。",
        ["Kept encrypted under a key in this {0}'s Keychain. Password is not saved."] =
            "保存于此 {0} 钥匙串中的密钥加密保护。不会保存密码。",
        ["Preparing effects for this {0}: step {1} of {2}.\nThis takes a few minutes. If you leave the app, it carries on when you come back."] =
            "正在为此 {0} 准备特效：第 {1} 步，共 {2} 步。\n这需要几分钟。如果离开本应用，回来时会从断点继续。",
        ["Clear the shader cache on this {0}?\nYou will need to close and reopen the app. Preparing effects for the installed game takes a few minutes."] =
            "清除此 {0} 上的着色器缓存？\n需要关闭并重新打开应用。为已安装的游戏准备特效需要几分钟。",
        ["Shader cache cleared. Freed {0}. Close and reopen the app to prepare effects for the installed game."] =
            "着色器缓存已清除，释放了 {0}。请关闭并重新打开应用，为已安装的游戏准备特效。",
        ["In-game haptics"] = "游戏内触感反馈",
        ["Taptic feedback for cards, choices, purchases, and the map"] = "为卡牌、选择、购买和地图提供触感反馈",
        ["You can also switch Portrait Mode, Screen Fit, and Haptics live in-game under Settings > Graphics."] =
            "你也可以在游戏内的“设置 > 图形”中实时切换竖屏模式、屏幕适配和触感反馈。",
        ["Applies when playing in landscape. Safe area adds black side bars beside the notch or Dynamic Island; Full screen stretches edge-to-edge."] =
            "在横屏游玩时生效。安全区域会在刘海或灵动岛两侧添加黑边；全屏则铺满整个屏幕。",
        ["Full screen stretches landscape edge-to-edge across the entire display; HUD edges may sit near the notch or rounded corners."] =
            "全屏会让横屏画面铺满整个显示屏；HUD 边缘可能靠近刘海或圆角。",
        ["Safe area adds black side bars beside the notch or Dynamic Island so nothing at the edges is clipped."] =
            "安全区域会在刘海或灵动岛两侧添加黑边，避免边缘内容被遮挡。",
        ["Appearance {0}, {1}, Screen fit {2}, Haptics {3}, Battery saver {4}."] =
            "外观 {0}，{1}，屏幕适配 {2}，触感反馈 {3}，省电模式 {4}。",
        // ---- merge follow-up: strings upstream v1.5.0 added or changed ----
        ["This launch already loaded the game, so your mod changes take effect when the app opens again.\nClose the app and open it again from the Home Screen."] = "本次启动已加载游戏，因此你的模组更改会在重新打开应用后生效。\n请关闭应用，再从主屏幕重新打开。",
        ["Mods turn on when the app opens again, because the app gets ready for mods as it starts.\nClose the app and open it again from the Home Screen."] = "重新打开应用后模组才会开启，因为应用会在启动时准备模组。\n请关闭应用，再从主屏幕重新打开。",
        ["Preparing your mod changes..."] = "正在准备你的模组更改...",
        ["Changes are saved. Apply changes below asks you to close the app; they take effect when you open it again."] = "更改已保存。点击下方“应用更改”会要求你关闭应用；重新打开后生效。",
        ["Changes are saved. They take effect when you press Play."] = "更改已保存。按下“开始游戏”后生效。",
        ["After the shader cache is cleared, the app prepares effects again when it is reopened. The game is not downloaded again."] = "清除着色器缓存后，应用会在下次重新打开时重新准备特效。不会重新下载游戏。",
        ["Prepares effects again at the next start, with no new download"] = "下次启动时重新准备特效，无需重新下载",
        ["Opens store.steampowered.com in your browser after you confirm"] = "确认后在浏览器中打开 store.steampowered.com",
        ["Backup failed"] = "备份失败",
        ["Mod cannot be prepared"] = "无法准备模组",
        ["Modded saves updated"] = "模组存档已更新",
        ["Modded saves not updated"] = "模组存档未更新",
        ["Queued"] = "已排队",
        ["Unavailable"] = "不可用",
        ["Ready"] = "就绪",
        ["Empty"] = "空",
        ["Password"] = "密码",
        ["Paste"] = "粘贴",
        ["Last game launch's log (with watch.log if present). Includes your Steam account number."] = "上次开始游戏的日志（如有 watch.log 也会包含）。其中包含你的 Steam 账号数字 ID。",
        ["{0} is installed. The Mods screen shows when the change applies."] = "{0} 已安装。模组页面会显示更改何时生效。",
        ["{0} are installed. The Mods screen shows when the change applies."] = "{0} 已安装。模组页面会显示更改何时生效。",
        ["{0} was added. It is prepared when the game next starts."] = "{0} 已添加，将在下次游戏开始时准备。",
        ["{0} were added. They are prepared when the game next starts."] = "{0} 已添加，将在下次游戏开始时准备。",
        [" Removed {0} known export-only files from its prepared pack."] = " 已从其准备包中移除 {0} 个已知的仅导出文件。",
        [" Removed {0} known export-only files from their prepared packs."] = " 已从它们各自的准备包中移除 {0} 个已知的仅导出文件。",
        ["Some effects could not be prepared. Close and reopen the app to play. Effects may pause briefly the first time they appear."] =
            "部分特效无法准备。请关闭并重新打开应用后再开始游戏；特效首次出现时可能短暂停顿。",
        ["The shader cache could not be cleared. Close and reopen the app before trying again."] =
            "着色器缓存无法清除。请关闭并重新打开应用后再试。",
    };
}