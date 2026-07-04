using System;
using Avalonia.Threading;

namespace CFL;

public class Switch
{
    private DispatcherTimer _dispatcherTimer;

    public void ON(int delayBetweenClicks)
    {
        _dispatcherTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(delayBetweenClicks)
        };
    }
}