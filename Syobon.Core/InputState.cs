namespace Syobon.Core;

/// <summary>
/// Immutable per-tick input snapshot mapped from DxLib.h / DxLib.cpp key aliases.
/// </summary>
public struct InputState
{
    public bool Left;
    public bool Right;
    public bool Up;
    public bool Down;
    public bool JumpZ;       // Z or ';' alias (DxLib.cpp:174)
    public bool Enter;
    public bool Space;
    public bool Escape;
    public bool F1;
    public bool O;
    public bool Digit0;
    public bool Digit1;
    public bool Digit2;
    public bool Digit3;
    public bool Digit4;
    public bool Digit5;
    public bool Digit6;
    public bool Digit7;
    public bool Digit8;
    public bool Digit9;
}
