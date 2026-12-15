using System;

// 本檔只用 BCL（離線測試直接編這個檔）。
namespace PeepingTom;

internal static class WatchRules {
    /// <summary>主視窗「最近被畫過」的容許框架差：Framework.Update 與 Draw 的先後不同只差一格，所以取 2。</summary>
    internal const long VisibleFrameSlack = 2;

    /// <summary><paramref name="lastDrawnFrame"/> 小於 0＝從沒畫過。關窗、條件擋住、Dalamud 自動隱藏介面都會讓差值變大。</summary>
    internal static bool IsRecentlyDrawn(long currentFrame, long lastDrawnFrame) {
        return lastDrawnFrame >= 0 && currentFrame - lastDrawnFrame <= VisibleFrameSlack;
    }

    /// <summary>
    /// 每次 Framework.Update 判一次。換區事件觸發時 IsPvP 還是上一區的值，所以事件只設旗標、不看 PvP；
    /// 進 PvP 由這裡以上一幀比對抓上升緣。
    /// </summary>
    internal static bool ShouldSettle(bool settleRequested, bool inPvp, bool wasInPvp) {
        return settleRequested || inPvp && !wasInPvp;
    }

    internal static bool ShouldPoll(TimeSpan sinceLastPoll, int pollFrequencyMs) {
        return sinceLastPoll > TimeSpan.FromMilliseconds(pollFrequencyMs);
    }

    internal enum FocusAction {
        Keep,
        Restore,
        Forget,
    }

    /// <summary>
    /// 滑過名單時改掉的焦點目標要不要還原。焦點已經不是我們設的那位＝使用者自己換過，只忘掉記下的舊值。
    /// </summary>
    internal static FocusAction DecideFocus(bool hasSaved, bool hoveringRow, ulong ourFocusId, ulong? currentFocusId) {
        if (!hasSaved || hoveringRow) {
            return FocusAction.Keep;
        }

        return currentFocusId == ourFocusId ? FocusAction.Restore : FocusAction.Forget;
    }
}
