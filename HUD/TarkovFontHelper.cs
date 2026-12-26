using TMPro;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System;

namespace EFTBallisticCalculator.HUD
{
    public static class TarkovFontHelper
    {
        private static Font _cachedTarkovFont = null;
        private static bool _initAttempted = false;

        public static Font GetTarkovFont()
        {
            // 字体提取逻辑因 4.1 API 变更暂时停用，回退系统默认字体
            // (原实现引用了 4.0 的 LocaleManagerClass，已移除)
            return _cachedTarkovFont;
        }
        public static GUIStyle ApplyTarkovFont(this GUIStyle style)
        {
            Font tFont = GetTarkovFont();
            if (tFont != null)
            {
                style.font = tFont;
            }
            return style;
        }
    }
}