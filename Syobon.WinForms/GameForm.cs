using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;
using Syobon.Core;

namespace Syobon.WinForms;

/// <summary>
/// Double-buffered tear-free WinForms canvas displaying the swapped 480x420 front buffer.
/// </summary>
internal sealed class GameCanvas : Control
{
    private readonly object _frameLock = new object();
    private Bitmap _frontBuffer;

    public GameCanvas(Bitmap initialFrontBuffer)
    {
        _frontBuffer = initialFrontBuffer;
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.Opaque,
            true);
        UpdateStyles();
        TabStop = false;
    }

    public void SwapFrontBuffer(ref Bitmap backBuffer)
    {
        lock (_frameLock)
        {
            Bitmap tmp = _frontBuffer;
            _frontBuffer = backBuffer;
            backBuffer = tmp;
        }
    }

    protected override bool IsInputKey(Keys keyData)
    {
        return keyData switch
        {
            Keys.Left or Keys.Right or Keys.Up or Keys.Down => true,
            _ => base.IsInputKey(keyData)
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.CompositingMode = CompositingMode.SourceCopy;
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        lock (_frameLock)
        {
            e.Graphics.DrawImageUnscaled(_frontBuffer, 0, 0);
        }
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        // Opaque canvas paints every pixel in OnPaint.
    }
}

/// <summary>
/// Main window hosting the dedicated 30 TPS Stopwatch simulation thread without blocking the UI thread.
/// </summary>
public sealed class GameForm : Form
{
    private readonly SyobonSimulation _simulation;
    private readonly AssetManager _assets;
    private readonly GameRenderer _renderer = new GameRenderer();
    private readonly IAudioEngine _audio;
    private readonly GameCanvas _canvas;

    private readonly object _inputLock = new object();
    private InputState _liveInput;

    private readonly ManualResetEventSlim _stopEvent = new ManualResetEventSlim(false);
    private Thread? _simThread;
    private Bitmap _backBuffer;
    private Bitmap _initialFrontBuffer;
    private int _paintPending;
    private bool _disposed;

    public GameForm(SyobonSimulation simulation, AssetManager assets, IAudioEngine audio)
    {
        _simulation = simulation;
        _assets = assets;
        _audio = audio;

        Text = audio.IsAvailable
            ? GameConstants.WindowTitle
            : $"{GameConstants.WindowTitle} [Audio: {audio.StatusMessage}]";

        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(GameConstants.ScreenWidth, GameConstants.ScreenHeight);
        KeyPreview = true;
        BackColor = Color.FromArgb(GameConstants.SkyBgR, GameConstants.SkyBgG, GameConstants.SkyBgB);

        if (_assets.AppIcon != null)
        {
            Icon = _assets.AppIcon;
        }

        _initialFrontBuffer = new Bitmap(GameConstants.ScreenWidth, GameConstants.ScreenHeight, PixelFormat.Format32bppPArgb);
        _backBuffer = new Bitmap(GameConstants.ScreenWidth, GameConstants.ScreenHeight, PixelFormat.Format32bppPArgb);

        // Paint initial title frame before showing window so there is no white flash.
        using (var g = Graphics.FromImage(_initialFrontBuffer))
        {
            _renderer.Render(g, _simulation.State, _assets);
        }

        _canvas = new GameCanvas(_initialFrontBuffer)
        {
            Dock = DockStyle.Fill
        };
        Controls.Add(_canvas);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _simThread = new Thread(SimulationLoop)
        {
            IsBackground = true,
            Name = "SyobonSimulation30Tps"
        };
        _simThread.Start();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        SetKey(e.KeyCode, true);
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        SetKey(e.KeyCode, false);
        base.OnKeyUp(e);
    }

    protected override void OnDeactivate(EventArgs e)
    {
        lock (_inputLock)
        {
            _liveInput = default;
        }
        base.OnDeactivate(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        StopSimulationThread();
        _simulation.HaltAllAudio();
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            _disposed = true;
            if (disposing)
            {
                StopSimulationThread();
                _stopEvent.Dispose();
                _backBuffer.Dispose();
                _initialFrontBuffer.Dispose();
            }
        }
        base.Dispose(disposing);
    }

    private void StopSimulationThread()
    {
        _stopEvent.Set();
        Thread? thread = _simThread;
        if (thread != null && thread.IsAlive && thread != Thread.CurrentThread)
        {
            thread.Join(TimeSpan.FromSeconds(2));
        }
        _simThread = null;
    }

    private void SetKey(Keys code, bool held)
    {
        lock (_inputLock)
        {
            switch (code)
            {
                case Keys.Left: _liveInput.Left = held; break;
                case Keys.Right: _liveInput.Right = held; break;
                case Keys.Up: _liveInput.Up = held; break;
                case Keys.Down: _liveInput.Down = held; break;
                case Keys.Z:
                case Keys.OemSemicolon: _liveInput.JumpZ = held; break;
                case Keys.Enter: _liveInput.Enter = held; break;
                case Keys.Space: _liveInput.Space = held; break;
                case Keys.Escape: _liveInput.Escape = held; break;
                case Keys.F1: _liveInput.F1 = held; break;
                case Keys.O: _liveInput.O = held; break;
                case Keys.D0: _liveInput.Digit0 = held; break;
                case Keys.D1: _liveInput.Digit1 = held; break;
                case Keys.D2: _liveInput.Digit2 = held; break;
                case Keys.D3: _liveInput.Digit3 = held; break;
                case Keys.D4: _liveInput.Digit4 = held; break;
                case Keys.D5: _liveInput.Digit5 = held; break;
                case Keys.D6: _liveInput.Digit6 = held; break;
                case Keys.D7: _liveInput.Digit7 = held; break;
                case Keys.D8: _liveInput.Digit8 = held; break;
                case Keys.D9: _liveInput.Digit9 = held; break;
            }
        }
    }

    private InputState SnapshotInput()
    {
        lock (_inputLock)
        {
            return _liveInput;
        }
    }

    private void SimulationLoop()
    {
        var clock = new FixedTimestepClock();
        clock.Reset(Stopwatch.GetTimestamp());

        while (!_stopEvent.IsSet)
        {
            InputState input = SnapshotInput();
            int targetTps = _simulation.GetTargetTps(input);
            int due = clock.ConsumeDueTicks(Stopwatch.GetTimestamp(), Stopwatch.Frequency, targetTps);

            if (due > 0)
            {
                for (int i = 0; i < due; i++)
                {
                    _simulation.Tick(input);
                    if (_simulation.ExitRequested)
                    {
                        RequestCloseOnUiThread();
                        return;
                    }
                }

                using (var g = Graphics.FromImage(_backBuffer))
                {
                    _renderer.Render(g, _simulation.State, _assets);
                }

                _canvas.SwapFrontBuffer(ref _backBuffer);
                RequestInvalidateOnUiThread();
            }

            double waitMs = clock.RemainingWaitMs(targetTps);
            if (waitMs >= 2.0)
            {
                _stopEvent.Wait((int)(waitMs - 1.0));
            }
            else
            {
                Thread.Yield();
            }
        }
    }

    private void RequestInvalidateOnUiThread()
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (Interlocked.Exchange(ref _paintPending, 1) != 0) return;

        try
        {
            BeginInvoke(new Action(() =>
            {
                Interlocked.Exchange(ref _paintPending, 0);
                if (!IsDisposed && !_canvas.IsDisposed)
                {
                    _canvas.Invalidate();
                }
            }));
        }
        catch (InvalidOperationException)
        {
            Interlocked.Exchange(ref _paintPending, 0);
        }
    }

    private void RequestCloseOnUiThread()
    {
        if (IsDisposed || !IsHandleCreated) return;
        try
        {
            BeginInvoke(new Action(() =>
            {
                if (!IsDisposed)
                {
                    Close();
                }
            }));
        }
        catch (InvalidOperationException)
        {
        }
    }
}
