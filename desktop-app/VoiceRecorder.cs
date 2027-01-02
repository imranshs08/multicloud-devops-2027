using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    // Native Windows 60-Second Spoken Interview Practice Recorder & Playback (winmm.dll MCI, zero external deps, strict C# 5).
    public static class VoiceRecorderUI
    {
        [DllImport("winmm.dll", EntryPoint = "mciSendStringW", CharSet = CharSet.Unicode)]
        private static extern int MciSendString(string command, StringBuilder returnString, int returnLength, IntPtr hwndCallback);

        private static bool _isRecording = false;
        private static bool _isPlaying = false;
        private static int _recRemainSec = 60;
        private static int _lastDurationSec = 0;
        private static string _wavPath = "";
        private static DispatcherTimer _recTimer = null;
        private static SoundPlayer _player = null;

        private static int SendMci(string cmd)
        {
            StringBuilder sb = new StringBuilder(256);
            return MciSendString(cmd, sb, sb.Capacity, IntPtr.Zero);
        }

        private static void EnsurePath(string backupDir)
        {
            try
            {
                if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);
            }
            catch { }
            _wavPath = IOPath.Combine(backupDir, "voice-practice-latest.wav");
        }

        public static void StopAny()
        {
            try
            {
                if (_recTimer != null) { _recTimer.Stop(); _recTimer = null; }
                if (_isRecording)
                {
                    SendMci("stop devopsrec");
                    if (!string.IsNullOrEmpty(_wavPath))
                        SendMci("save devopsrec \"" + _wavPath + "\"");
                    SendMci("close devopsrec");
                    _isRecording = false;
                }
                if (_isPlaying && _player != null)
                {
                    _player.Stop();
                    _player.Dispose();
                    _player = null;
                    _isPlaying = false;
                }
            }
            catch
            {
                _isRecording = false;
                _isPlaying = false;
            }
        }

        public static UIElement BuildCompactRecorder(string backupDir, Dispatcher disp)
        {
            EnsurePath(backupDir);
            Border box = new Border
            {
                Background = Theme.BrushHex("#080E1C"),
                BorderBrush = _isRecording ? Theme.Danger : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(9, 7, 9, 7),
                Margin = new Thickness(0, 8, 0, 0)
            };
            StackPanel sp = new StackPanel();

            bool hasClip = File.Exists(_wavPath) && new FileInfo(_wavPath).Length > 100;
            TextBlock statusTb = new TextBlock
            {
                Text = _isRecording ? ("● REC  00:" + _recRemainSec.ToString("00") + " left — speak your 60s pitch clearly!")
                    : (hasClip ? ("60s Voice Pitch Ready (" + (_lastDurationSec > 0 ? _lastDurationSec + "s" : "saved") + ") — play back to check clarity & pace")
                    : "60s Spoken Interview Drill — record & review your English pitch locally"),
                FontSize = 10.2,
                FontWeight = FontWeights.SemiBold,
                Foreground = _isRecording ? Theme.Danger : (hasClip ? Theme.GreenText : Theme.Muted),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 5)
            };
            sp.Children.Add(statusTb);

            WrapPanel bar = new WrapPanel();
            Button recBtn = Theme.ActionButton(_isRecording ? "■ Stop (" + _recRemainSec + "s)" : "● Record 60s",
                _isRecording ? Theme.DangerBg : Theme.BrushHex("#2A1215"),
                Theme.Danger, Theme.Danger, 9, 4, 10.2);
            recBtn.Margin = new Thickness(0, 0, 5, 2);

            Button playBtn = Theme.ActionButton(_isPlaying ? "■ Stop Play" : "▶ Play Back",
                Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 9, 4, 10.2);
            playBtn.Margin = new Thickness(0, 0, 5, 2);
            playBtn.IsEnabled = hasClip && !_isRecording;
            playBtn.Opacity = playBtn.IsEnabled ? 1.0 : 0.45;

            Button delBtn = Theme.ActionButton("Clear", Theme.Card, Theme.Border, Theme.Muted, 8, 4, 10.2);
            delBtn.Margin = new Thickness(0, 0, 0, 2);
            delBtn.IsEnabled = hasClip && !_isRecording;
            delBtn.Opacity = delBtn.IsEnabled ? 1.0 : 0.45;

            Action updateButtons = delegate
            {
                bool clipExists = File.Exists(_wavPath) && new FileInfo(_wavPath).Length > 100;
                box.BorderBrush = _isRecording ? Theme.Danger : Theme.Border;
                recBtn.Content = _isRecording ? ("■ Stop (" + _recRemainSec + "s)") : "● Record 60s";
                playBtn.Content = _isPlaying ? "■ Stop Play" : "▶ Play Back";
                playBtn.IsEnabled = clipExists && !_isRecording;
                playBtn.Opacity = playBtn.IsEnabled ? 1.0 : 0.45;
                delBtn.IsEnabled = clipExists && !_isRecording;
                delBtn.Opacity = delBtn.IsEnabled ? 1.0 : 0.45;
            };

            recBtn.Click += delegate
            {
                if (_isRecording)
                {
                    int elapsed = Math.Max(1, 60 - _recRemainSec);
                    StopAny();
                    _lastDurationSec = elapsed;
                    statusTb.Text = "Saved " + elapsed + "s pitch — click ▶ Play Back to listen & self-critique!";
                    statusTb.Foreground = Theme.GreenText;
                    updateButtons();
                    return;
                }

                // Stop playback if running
                StopAny();
                try { if (File.Exists(_wavPath)) File.Delete(_wavPath); } catch { }
                SendMci("close devopsrec");
                int rcOpen = SendMci("open new Type waveaudio Alias devopsrec");
                if (rcOpen != 0)
                {
                    statusTb.Text = "No Windows microphone detected (MCI code " + rcOpen + "). Check Windows Sound Privacy.";
                    statusTb.Foreground = Theme.Warn;
                    return;
                }
                SendMci("set devopsrec time format ms bitspersample 16 channels 1 samplespersec 16000");
                int rcRec = SendMci("record devopsrec");
                if (rcRec != 0)
                {
                    SendMci("close devopsrec");
                    statusTb.Text = "Could not start mic capture (MCI code " + rcRec + ").";
                    statusTb.Foreground = Theme.Warn;
                    return;
                }
                _isRecording = true;
                _recRemainSec = 60;
                statusTb.Text = "● REC  00:60 left — speak your 60s explanation aloud!";
                statusTb.Foreground = Theme.Danger;
                updateButtons();

                _recTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _recTimer.Tick += delegate
                {
                    if (!_isRecording) { if (_recTimer != null) _recTimer.Stop(); return; }
                    _recRemainSec--;
                    if (_recRemainSec <= 0)
                    {
                        StopAny();
                        _lastDurationSec = 60;
                        try { SystemSounds.Asterisk.Play(); } catch { }
                        statusTb.Text = "60s complete! Click ▶ Play Back to review your fluency & structure.";
                        statusTb.Foreground = Theme.GreenText;
                        updateButtons();
                    }
                    else
                    {
                        statusTb.Text = "● REC  00:" + _recRemainSec.ToString("00") + " left — speak clearly (STAR / Crisp 5-YOE pitch)!";
                        recBtn.Content = "■ Stop (" + _recRemainSec + "s)";
                    }
                };
                _recTimer.Start();
            };

            playBtn.Click += delegate
            {
                if (_isPlaying)
                {
                    StopAny();
                    statusTb.Text = "Playback stopped.";
                    statusTb.Foreground = Theme.Muted;
                    updateButtons();
                    return;
                }
                if (!File.Exists(_wavPath)) return;
                try
                {
                    _player = new SoundPlayer(_wavPath);
                    _player.Play();
                    _isPlaying = true;
                    statusTb.Text = "▶ Playing back your recorded pitch...";
                    statusTb.Foreground = Theme.Sky;
                    updateButtons();
                }
                catch (Exception ex)
                {
                    statusTb.Text = "Playback error: " + ex.Message;
                    statusTb.Foreground = Theme.Warn;
                }
            };

            delBtn.Click += delegate
            {
                StopAny();
                try { if (File.Exists(_wavPath)) File.Delete(_wavPath); } catch { }
                _lastDurationSec = 0;
                statusTb.Text = "Recording cleared. Ready for next 60s drill!";
                statusTb.Foreground = Theme.Muted;
                updateButtons();
            };

            bar.Children.Add(recBtn);
            bar.Children.Add(playBtn);
            bar.Children.Add(delBtn);
            sp.Children.Add(bar);

            box.Child = sp;
            return box;
        }
    }
}
