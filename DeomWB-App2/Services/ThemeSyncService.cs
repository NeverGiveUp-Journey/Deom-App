using System;
using System.Collections.Generic;
using System.Text;

namespace DeomWB_App2.Services
{
    public class ThemeSyncService
    {
        public event Action<bool>? DarkModeChanged;

        public void NotifyDarkModeChanged(bool isDark)
        {
            DarkModeChanged?.Invoke(isDark);
        }
    }
}
