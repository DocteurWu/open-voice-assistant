namespace HeyClicky.Platform.Win32;

internal readonly record struct StaleWatchPointerEvent(StaleWatchPointerKind Kind, int X, int Y, long PressedTicks);
