using System;
using System.Collections.Generic;
using System.Text;

namespace MyTimerApp.Core
{
    public class TimerPreset
    {
        // 設定を識別するID
        public Guid Id { get; set; } = Guid.NewGuid();

        // 設定名
        public string Name { get; set; } = string.Empty;

        // 設定時間
        public TimeSpan Duration { get; set; }
    }
}