using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;
using MediaColor = System.Windows.Media.Color;
using MediaBrush = System.Windows.Media.Brush;
using MediaSolidBrush = System.Windows.Media.SolidColorBrush;
using MediaFontFamily = System.Windows.Media.FontFamily;
using MediaPoint = System.Windows.Point;
using IOPath = System.IO.Path;

namespace DevOps2027Tracker
{
    public class DailyTask
    {
        public string Id { get; set; }
        public string Slot { get; set; }
        public string Text { get; set; }
        public bool Done { get; set; }
    }

    public class DailyLog
    {
        public List<DailyTask> Tasks { get; set; }
        public string Note { get; set; }
        public bool LabDone { get; set; }
        public bool RevDone { get; set; }
        public bool EnglishDone { get; set; }

        public DailyLog()
        {
            Tasks = new List<DailyTask>();
            Note = "";
        }
    }

    public class DayExtras
    {
        public string LabSlot { get; set; }
        public string LabTitle { get; set; }
        public string LabTask { get; set; }
        public string LabUrl { get; set; }
        public string RevSlot { get; set; }
        public string RevTitle { get; set; }
        public string RevTask { get; set; }
        public string RevUrl { get; set; }
        public string RevQuizUrl { get; set; }
        public string EngPrompt { get; set; }
    }

    public class QaReviewMeta
    {
        public string Rating { get; set; }  // "again", "good", "easy"
        public string NextDue { get; set; } // yyyy-MM-dd
        public int MissCount { get; set; }
        public int Reps { get; set; }
    }

    public class ExamScoreRecord
    {
        public string DateIso { get; set; }
        public string ExamCode { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public int Pct { get; set; }
        public bool Passed { get; set; }
        public int DurationSec { get; set; }
        public string WeakestDomain { get; set; }
    }

    public class ProgressState
    {
        public Dictionary<string, bool> Weeks { get; set; }
        public Dictionary<string, bool> Topics { get; set; }
        public Dictionary<string, bool> Projects { get; set; }
        public Dictionary<string, bool> ProjectSteps { get; set; }
        public Dictionary<string, string> ProjectUrls { get; set; }
        public Dictionary<string, bool> WatchedVideos { get; set; }
        public Dictionary<string, bool> MasteredQAs { get; set; }
        public Dictionary<string, QaReviewMeta> QaReviews { get; set; }
        public Dictionary<string, bool> RecapDone { get; set; }
        public Dictionary<string, bool> LabsDone { get; set; }
        public Dictionary<string, string> LabsMastery { get; set; }
        public List<StudySession> StudySessions { get; set; }
        public FocusTimerState ActiveTimer { get; set; }
        public Dictionary<string, DailyLog> DailyLogs { get; set; }
        public double WidgetLeft { get; set; }
        public double WidgetTop { get; set; }
        public bool WidgetTopmost { get; set; }
        public double DocFontSize { get; set; }
        public double UiScale { get; set; }
        public bool SlotReminders { get; set; }
        public bool DelayReminders { get; set; }
        public string DelaySnoozeUntilIso { get; set; }
        public bool AutoGitBackup { get; set; }
        public string LastGitBackupIso { get; set; }
        public List<string> PinnedDocs { get; set; }
        public string LastTab { get; set; }
        public string LastLabId { get; set; }
        public string LastDocRel { get; set; }
        public List<ExamScoreRecord> ExamHistory { get; set; }
        public CareerState Career { get; set; }

        public ProgressState()
        {
            Weeks = new Dictionary<string, bool>();
            Topics = new Dictionary<string, bool>();
            Projects = new Dictionary<string, bool>();
            ProjectSteps = new Dictionary<string, bool>();
            ProjectUrls = new Dictionary<string, string>();
            WatchedVideos = new Dictionary<string, bool>();
            MasteredQAs = new Dictionary<string, bool>();
            QaReviews = new Dictionary<string, QaReviewMeta>();
            RecapDone = new Dictionary<string, bool>();
            LabsDone = new Dictionary<string, bool>();
            LabsMastery = new Dictionary<string, string>();
            StudySessions = new List<StudySession>();
            ActiveTimer = new FocusTimerState();
            DailyLogs = new Dictionary<string, DailyLog>();
            WidgetLeft = -1;
            WidgetTop = -1;
            WidgetTopmost = false;
            DocFontSize = 13.5;
            UiScale = 1.20;
            SlotReminders = true;
            DelayReminders = true;
            DelaySnoozeUntilIso = "";
            AutoGitBackup = true;
            LastGitBackupIso = "";
            PinnedDocs = new List<string>();
            LastTab = "today";
            LastLabId = "";
            LastDocRel = "";
            ExamHistory = new List<ExamScoreRecord>();
            Career = new CareerState();
        }
    }

    public class QaItem
    {
        public string Key { get; set; }
        public string Topic { get; set; }
        public int Index { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class VideoItem
    {
        public string Topic { get; set; }
        public int Index { get; set; }
        public string Label { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
    }

    public class SkillDef
    {
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string WeeksText { get; set; }
        public string[] WeekIds { get; set; }
    }

    public class WeekDef
    {
        public string Id { get; set; }
        public string Phase { get; set; }
        public string Dates { get; set; }
        public string StartIso { get; set; }
        public string EndIso { get; set; }
        public string Title { get; set; }
        public string Gate { get; set; }
    }

    public class ProjectDef
    {
        public string Id { get; set; }
        public string Group { get; set; }
        public string Title { get; set; }
        public string Week { get; set; }
        public string Folder { get; set; }
    }

    public class NoteEntry
    {
        public string Week { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Target { get; set; }
        public bool IsUrl { get; set; }
    }

    public class RepoTopicStatus
    {
        public string Status { get; set; }
        public string Label { get; set; }
    }

    public class RepoData
    {
        public Dictionary<string, RepoTopicStatus> TopicStatuses { get; set; }
        public Dictionary<string, List<VideoItem>> VideosByTopic { get; set; }
        public Dictionary<string, List<QaItem>> QaByTopic { get; set; }
        public Dictionary<string, string> NotePathByTopic { get; set; }
        public List<NoteEntry> Notes { get; set; }
        public int SyllabusDone { get; set; }
        public int SyllabusTotal { get; set; }
        public string LastCommit { get; set; }
        public int DirtyCount { get; set; }
        public int ProgressDirtyCount { get; set; }
        public int AheadCount { get; set; }
        public string GitSummary { get; set; }

        public RepoData()
        {
            TopicStatuses = new Dictionary<string, RepoTopicStatus>();
            VideosByTopic = new Dictionary<string, List<VideoItem>>();
            QaByTopic = new Dictionary<string, List<QaItem>>();
            NotePathByTopic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Notes = new List<NoteEntry>();
            LastCommit = "Unavailable";
            GitSummary = "";
        }
    }

    public static class Theme
    {
        public static MediaBrush SidebarBg = BrushHex("#060A13");
        public static MediaBrush Bg = BrushHex("#090E1A");
        public static MediaBrush Panel = BrushHex("#101726");
        public static MediaBrush PanelSoft = BrushHex("#0C1220");
        public static MediaBrush Card = BrushHex("#151F33");
        public static MediaBrush CardHover = BrushHex("#1B2840");
        public static MediaBrush Border = BrushHex("#1E293B");
        public static MediaBrush BorderStrong = BrushHex("#334155");
        public static MediaBrush Text = BrushHex("#F1F5F9");
        public static MediaBrush Muted = BrushHex("#94A3B8");
        public static MediaBrush Subtle = BrushHex("#64748B");
        public static MediaBrush Sky = BrushHex("#38BDF8");
        public static MediaBrush Indigo = BrushHex("#818CF8");
        public static MediaBrush Green = BrushHex("#10B981");
        public static MediaBrush GreenBg = BrushHex("#0B2E26");
        public static MediaBrush GreenBorder = BrushHex("#10B981");
        public static MediaBrush BlueBg = BrushHex("#0C2A44");
        public static MediaBrush BlueBorder = BrushHex("#38BDF8");
        public static MediaBrush BlueText = BrushHex("#BAE6FD");
        public static MediaBrush GreenText = BrushHex("#6EE7B7");
        public static MediaBrush Warn = BrushHex("#FBBF24");
        public static MediaBrush WarnBg = BrushHex("#2A200D");
        public static MediaBrush Danger = BrushHex("#F87171");
        public static MediaBrush DangerBg = BrushHex("#2F161B");
        public static MediaFontFamily Font = new MediaFontFamily("Segoe UI");

        public static MediaBrush BrushHex(string hex)
        {
            MediaColor c = (MediaColor)System.Windows.Media.ColorConverter.ConvertFromString(hex);
            MediaSolidBrush b = new MediaSolidBrush(c);
            b.Freeze();
            return b;
        }

        public static MediaBrush BrushArgb(byte a, byte r, byte g, byte b)
        {
            MediaSolidBrush br = new MediaSolidBrush(MediaColor.FromArgb(a, r, g, b));
            br.Freeze();
            return br;
        }

        public static System.Windows.Media.LinearGradientBrush AccentGradient()
        {
            System.Windows.Media.LinearGradientBrush g = new System.Windows.Media.LinearGradientBrush();
            g.StartPoint = new MediaPoint(0, 0);
            g.EndPoint = new MediaPoint(1, 0);
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#38BDF8"), 0));
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#818CF8"), 0.55));
            g.GradientStops.Add(new GradientStop((MediaColor)System.Windows.Media.ColorConverter.ConvertFromString("#34D399"), 1));
            g.Freeze();
            return g;
        }

        public static void InstallGlobalStyles(Application app)
        {
            if (app == null) return;
            try
            {
                string xaml = @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                    xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">

  <!-- Slim Dark Rounded ScrollBar -->
  <Style x:Key=""DarkThumb"" TargetType=""Thumb"">
    <Setter Property=""OverridesDefaultStyle"" Value=""True""/>
    <Setter Property=""IsTabStop"" Value=""False""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""Thumb"">
          <Border x:Name=""tb"" Background=""#334155"" CornerRadius=""4"" Margin=""1""/>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""tb"" Property=""Background"" Value=""#64748B""/>
            </Trigger>
            <Trigger Property=""IsDragging"" Value=""True"">
              <Setter TargetName=""tb"" Property=""Background"" Value=""#38BDF8""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""ScrollBar"">
    <Setter Property=""OverridesDefaultStyle"" Value=""True""/>
    <Setter Property=""Background"" Value=""Transparent""/>
    <Setter Property=""Width"" Value=""8""/>
    <Setter Property=""MinWidth"" Value=""8""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""ScrollBar"">
          <Grid Background=""Transparent"">
            <Track x:Name=""PART_Track"" IsDirectionReversed=""True"">
              <Track.Thumb>
                <Thumb Style=""{StaticResource DarkThumb}""/>
              </Track.Thumb>
            </Track>
          </Grid>
          <ControlTemplate.Triggers>
            <Trigger Property=""Orientation"" Value=""Horizontal"">
              <Setter TargetName=""PART_Track"" Property=""IsDirectionReversed"" Value=""False""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
    <Style.Triggers>
      <Trigger Property=""Orientation"" Value=""Horizontal"">
        <Setter Property=""Width"" Value=""Auto""/>
        <Setter Property=""MinWidth"" Value=""0""/>
        <Setter Property=""Height"" Value=""8""/>
        <Setter Property=""MinHeight"" Value=""8""/>
      </Trigger>
    </Style.Triggers>
  </Style>

  <!-- Crisp Modern Dark CheckBox -->
  <Style TargetType=""CheckBox"">
    <Setter Property=""Foreground"" Value=""#E2E8F0""/>
    <Setter Property=""FontFamily"" Value=""Segoe UI""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""CheckBox"">
          <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
            <Border x:Name=""box"" Width=""17"" Height=""17"" CornerRadius=""5""
                    Background=""#0C1220"" BorderBrush=""#334155"" BorderThickness=""1.5""
                    VerticalAlignment=""Center"" SnapsToDevicePixels=""True"">
              <Path x:Name=""chk"" Data=""M 3.5,8.5 L 7,12 L 13.5,4.5""
                    Stroke=""#052E1E"" StrokeThickness=""2.1"" StrokeStartLineCap=""Round""
                    StrokeEndLineCap=""Round"" StrokeLineJoin=""Round"" Visibility=""Collapsed""/>
            </Border>
            <ContentPresenter Margin=""7,0,0,0"" VerticalAlignment=""Center"" RecognizesAccessKey=""True""/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""#38BDF8""/>
            </Trigger>
            <Trigger Property=""IsChecked"" Value=""True"">
              <Setter TargetName=""box"" Property=""Background"" Value=""#10B981""/>
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""#34D399""/>
              <Setter TargetName=""chk"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter TargetName=""box"" Property=""Opacity"" Value=""0.45""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <!-- Modern Dark TextBox with Sky Focus Ring -->
  <Style TargetType=""TextBox"">
    <Setter Property=""Foreground"" Value=""#F1F5F9""/>
    <Setter Property=""Background"" Value=""#0C1220""/>
    <Setter Property=""CaretBrush"" Value=""#38BDF8""/>
    <Setter Property=""SelectionBrush"" Value=""#0EA5E9""/>
    <Setter Property=""BorderBrush"" Value=""#1E293B""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""TextBox"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""
                  CornerRadius=""7"" SnapsToDevicePixels=""True"">
            <ScrollViewer x:Name=""PART_ContentHost"" Margin=""0"" VerticalAlignment=""{TemplateBinding VerticalContentAlignment}""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#334155""/>
            </Trigger>
            <Trigger Property=""IsKeyboardFocused"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#38BDF8""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <!-- Sleek Dark ComboBox -->
  <Style TargetType=""ComboBoxItem"">
    <Setter Property=""Foreground"" Value=""#E2E8F0""/>
    <Setter Property=""Background"" Value=""#0F172A""/>
    <Setter Property=""Padding"" Value=""10,6""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""ComboBoxItem"">
          <Border x:Name=""ib"" Background=""{TemplateBinding Background}"" Padding=""{TemplateBinding Padding}"" CornerRadius=""5"" Margin=""3,1"">
            <ContentPresenter/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsHighlighted"" Value=""True"">
              <Setter TargetName=""ib"" Property=""Background"" Value=""#1E3A5F""/>
              <Setter Property=""Foreground"" Value=""#BAE6FD""/>
            </Trigger>
            <Trigger Property=""IsSelected"" Value=""True"">
              <Setter TargetName=""ib"" Property=""Background"" Value=""#0C2A44""/>
              <Setter Property=""Foreground"" Value=""#38BDF8""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""ComboBox"">
    <Setter Property=""Foreground"" Value=""#F1F5F9""/>
    <Setter Property=""Background"" Value=""#0C1220""/>
    <Setter Property=""BorderBrush"" Value=""#1E293B""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""9,5""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""ComboBox"">
          <Grid>
            <ToggleButton x:Name=""ToggleButton"" Focusable=""False""
                          IsChecked=""{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}""
                          ClickMode=""Press"" Background=""Transparent"" BorderThickness=""0"">
              <ToggleButton.Template>
                <ControlTemplate TargetType=""ToggleButton"">
                  <Border x:Name=""cbd"" Background=""#0C1220"" BorderBrush=""#1E293B"" BorderThickness=""1"" CornerRadius=""7"">
                    <Grid>
                      <Grid.ColumnDefinitions>
                        <ColumnDefinition Width=""*""/>
                        <ColumnDefinition Width=""24""/>
                      </Grid.ColumnDefinitions>
                      <Path Grid.Column=""1"" Data=""M 0,0 L 4,4 L 8,0"" Stroke=""#94A3B8"" StrokeThickness=""1.5""
                            HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
                    </Grid>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property=""IsMouseOver"" Value=""True"">
                      <Setter TargetName=""cbd"" Property=""BorderBrush"" Value=""#38BDF8""/>
                    </Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>
              </ToggleButton.Template>
            </ToggleButton>
            <ContentPresenter x:Name=""ContentSite"" IsHitTestVisible=""False""
                              Content=""{TemplateBinding SelectionBoxItem}""
                              Margin=""10,5,26,5"" VerticalAlignment=""Center"" HorizontalAlignment=""Left""/>
            <Popup x:Name=""Popup"" Placement=""Bottom"" IsOpen=""{TemplateBinding IsDropDownOpen}""
                   AllowsTransparency=""True"" Focusable=""False"" PopupAnimation=""Fade"">
              <Border MinWidth=""{TemplateBinding ActualWidth}"" MaxHeight=""320"" Margin=""0,3,0,0""
                      Background=""#0F172A"" BorderBrush=""#334155"" BorderThickness=""1"" CornerRadius=""8"" Padding=""2"">
                <ScrollViewer VerticalScrollBarVisibility=""Auto"">
                  <StackPanel IsItemsHost=""True"" KeyboardNavigation.DirectionalNavigation=""Contained""/>
                </ScrollViewer>
              </Border>
            </Popup>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <!-- Crisp Dark ToolTip -->
  <Style TargetType=""ToolTip"">
    <Setter Property=""Background"" Value=""#0F172A""/>
    <Setter Property=""Foreground"" Value=""#E2E8F0""/>
    <Setter Property=""BorderBrush"" Value=""#334155""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""8,5""/>
    <Setter Property=""FontSize"" Value=""11""/>
  </Style>
</ResourceDictionary>";
                ResourceDictionary rd = (ResourceDictionary)System.Windows.Markup.XamlReader.Parse(xaml);
                app.Resources.MergedDictionaries.Add(rd);
            }
            catch { }
        }

        private static bool ShowDarkConfirm(string title, string heading, string body, string yesText, bool isDanger)
        {
            Window dlg = new Window();
            dlg.Title = title;
            dlg.Width = 420;
            dlg.SizeToContent = SizeToContent.Height;
            dlg.WindowStyle = WindowStyle.None;
            dlg.AllowsTransparency = true;
            dlg.Background = System.Windows.Media.Brushes.Transparent;
            dlg.ResizeMode = ResizeMode.NoResize;
            dlg.ShowInTaskbar = false;
            dlg.Topmost = true;
            Window owner = Application.Current != null && Application.Current.MainWindow != null && Application.Current.MainWindow.IsVisible
                ? Application.Current.MainWindow : null;
            if (owner != null)
            {
                dlg.Owner = owner;
                dlg.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            bool confirmed = false;
            MediaBrush accent = isDanger ? Danger : Sky;
            Border card = new Border
            {
                Background = Panel,
                BorderBrush = accent,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                Padding = new Thickness(20, 18, 20, 16),
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, ShadowDepth = 6, Opacity = 0.65 }
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = title.ToUpperInvariant(), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = accent, Margin = new Thickness(0, 0, 0, 6) });
            sp.Children.Add(new TextBlock { Text = heading, FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            sp.Children.Add(new TextBlock { Text = body, FontSize = 12.5, Foreground = Muted, TextWrapping = TextWrapping.Wrap, LineHeight = 19, Margin = new Thickness(0, 0, 0, 16) });

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button cancelBtn = ActionButton("Cancel", Card, BorderStrong, Text, 14, 7, 12);
            cancelBtn.Margin = new Thickness(0, 0, 8, 0);
            cancelBtn.Click += delegate { confirmed = false; dlg.Close(); };
            Button yesBtn = ActionButton(yesText, isDanger ? DangerBg : BlueBg, isDanger ? Danger : BlueBorder, isDanger ? Danger : BlueText, 16, 7, 12);
            yesBtn.Click += delegate { confirmed = true; dlg.Close(); };
            btnRow.Children.Add(cancelBtn);
            btnRow.Children.Add(yesBtn);
            sp.Children.Add(btnRow);
            card.Child = sp;
            dlg.Content = card;

            dlg.PreviewKeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.Key == Key.Escape) { confirmed = false; dlg.Close(); ke.Handled = true; }
                else if (ke.Key == Key.Enter) { confirmed = true; dlg.Close(); ke.Handled = true; }
            };
            dlg.ShowDialog();
            return confirmed;
        }

        public static bool ConfirmToggle(string itemLabel, bool markDone)
        {
            return ShowDarkConfirm(
                markDone ? "Confirm Completion" : "Confirm Uncheck",
                markDone ? "Mark this item completed?" : "Remove completion mark?",
                itemLabel,
                markDone ? "Yes, Mark Done" : "Yes, Uncheck",
                !markDone);
        }

        public static bool ConfirmDelete(string itemLabel)
        {
            return ShowDarkConfirm(
                "Confirm Delete",
                "Delete this task permanently?",
                itemLabel,
                "Delete Task",
                true);
        }

        public static Border ProgressBar(double pct, MediaBrush fill, double height)
        {
            if (pct < 0) pct = 0;
            if (pct > 100) pct = 100;
            Grid g = new Grid();
            g.Height = height;
            Border track = new Border();
            track.Background = BrushArgb(55, 148, 163, 184);
            track.CornerRadius = new CornerRadius(height / 2);
            g.Children.Add(track);

            if (pct > 0)
            {
                Grid inner = new Grid();
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0, 100 - pct), GridUnitType.Star) });
                Border bar = new Border();
                bar.Background = fill;
                bar.CornerRadius = new CornerRadius(height / 2);
                Grid.SetColumn(bar, 0);
                inner.Children.Add(bar);
                g.Children.Add(inner);
            }

            Border wrap = new Border();
            wrap.Child = g;
            return wrap;
        }

        public static Border SectionCard(Thickness pad, Thickness margin, MediaBrush borderBrush)
        {
            return new Border
            {
                Background = Panel,
                BorderBrush = borderBrush ?? Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = pad,
                Margin = margin
            };
        }

        public static Border Pill(string text, MediaBrush bg, MediaBrush border, MediaBrush fg, double fontSize)
        {
            Border b = new Border
            {
                Background = bg,
                BorderBrush = border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(8, 2, 8, 2),
                VerticalAlignment = VerticalAlignment.Center
            };
            b.Child = new TextBlock { Text = text, FontSize = fontSize, FontWeight = FontWeights.SemiBold, Foreground = fg };
            return b;
        }

        public static Button ActionButton(string label, MediaBrush bg, MediaBrush border, MediaBrush fg, double padH, double padV, double fontSize)
        {
            Button btn = new Button();
            btn.Content = label;
            btn.Foreground = fg;
            btn.Background = bg;
            btn.BorderBrush = border;
            btn.BorderThickness = new Thickness(1);
            btn.FontFamily = Font;
            btn.FontSize = fontSize;
            btn.FontWeight = FontWeights.SemiBold;
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Thickness(padH, padV, padH, padV);

            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(System.Windows.Controls.Border));
            bd.Name = "bd";
            bd.SetValue(System.Windows.Controls.Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            bd.SetValue(System.Windows.Controls.Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            bd.SetValue(System.Windows.Controls.Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            bd.SetValue(System.Windows.Controls.Border.CornerRadiusProperty, new CornerRadius(7));
            bd.SetValue(System.Windows.Controls.Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            bd.SetValue(System.Windows.Controls.Border.SnapsToDevicePixelsProperty, true);
            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, new TemplateBindingExtension(Button.HorizontalContentAlignmentProperty));
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            btn.HorizontalContentAlignment = HorizontalAlignment.Center;

            Trigger hover = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(System.Windows.Controls.Border.OpacityProperty, 0.87, "bd"));
            tpl.Triggers.Add(hover);

            Trigger pressed = new Trigger { Property = Button.IsPressedProperty, Value = true };
            pressed.Setters.Add(new Setter(System.Windows.Controls.Border.OpacityProperty, 0.72, "bd"));
            tpl.Triggers.Add(pressed);

            Trigger disabled = new Trigger { Property = Button.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(System.Windows.Controls.Border.OpacityProperty, 0.42, "bd"));
            tpl.Triggers.Add(disabled);

            btn.Template = tpl;
            return btn;
        }
    }

    public static class Catalog
    {
        public static readonly string WebBase = "https://imranshs08.github.io/multicloud-devops-2027/";

        public static readonly List<SkillDef> Skills = BuildSkills();
        public static readonly List<WeekDef> Weeks = BuildWeeks();
        public static readonly List<ProjectDef> Projects = BuildProjects();

        private static string[] Expand(string range)
        {
            List<string> list = new List<string>();
            string[] parts = range.Split(',');
            for (int p = 0; p < parts.Length; p++)
            {
                string part = parts[p].Trim();
                if (part.Contains("–") || part.Contains("-"))
                {
                    string[] ab = part.Split(new char[] { '–', '-' });
                    if (ab.Length == 2)
                    {
                        int a = int.Parse(ab[0].Trim().Substring(1));
                        int b = int.Parse(ab[1].Trim().Substring(1));
                        for (int i = a; i <= b; i++) list.Add("W" + i.ToString("00"));
                    }
                }
                else if (part.StartsWith("W"))
                {
                    list.Add(part);
                }
            }
            return list.ToArray();
        }

        private static SkillDef S(string slug, string name, string cat, string wks)
        {
            SkillDef s = new SkillDef();
            s.Slug = slug; s.Name = name; s.Category = cat; s.WeeksText = wks; s.WeekIds = Expand(wks);
            return s;
        }

        private static List<SkillDef> BuildSkills()
        {
            return new List<SkillDef> {
                S("aws","AWS (30+ Services)","Cloud","W16–W19, W21–W22"),
                S("azure","Microsoft Azure","Cloud","W04–W08, W22"),
                S("hardware","Hardware & RAID","Foundations","W01"),
                S("networking","Networking & CIDR","Foundations","W01"),
                S("linux","Linux (70+ Cmds)","Foundations","W02–W03, W23"),
                S("nginx","Nginx Reverse Proxy","Foundations","W23"),
                S("bash","Bash Scripting","Foundations","W03, W23"),
                S("db-ops","DB Ops (RDS/PG)","Foundations","W20"),
                S("git","Git","SCM & CI/CD","W03"),
                S("github","GitHub","SCM & CI/CD","W03"),
                S("gitlab","GitLab CI/CD","SCM & CI/CD","W24"),
                S("maven","Apache Maven","SCM & CI/CD","W24"),
                S("jenkins","Jenkins","SCM & CI/CD","W27"),
                S("github-actions","GitHub Actions + OIDC","SCM & CI/CD","W28"),
                S("argocd","Argo CD (GitOps)","SCM & CI/CD","W33"),
                S("terraform","Terraform","IaC & Python","W25–W26"),
                S("ansible","Ansible","IaC & Python","W29"),
                S("python","Python & Boto3","IaC & Python","W34–W35"),
                S("flask","Flask REST APIs","IaC & Python","W35"),
                S("docker","Docker","Containers & K8s","W09, W28"),
                S("trivy","Trivy + SBOM/cosign","Containers & K8s","W27–W28"),
                S("sonarqube","SonarQube (SAST)","Containers & K8s","W30"),
                S("vault","Vault & ESO Secrets","Containers & K8s","W30–W31"),
                S("kubernetes","Kubernetes (CKA)","Containers & K8s","W10–W15, W22"),
                S("openshift","Red Hat OpenShift","Containers & K8s","W44–W48"),
                S("helm","Helm & Kustomize","Containers & K8s","W32"),
                S("prometheus","Prometheus","Obs & GenAI","W36"),
                S("grafana","Grafana & Loki","Obs & GenAI","W37"),
                S("opentelemetry","OpenTelemetry","Obs & GenAI","W38"),
                S("jaeger","Jaeger / Tempo","Obs & GenAI","W38"),
                S("rag","LLMs & RAG","Obs & GenAI","W39–W40"),
                S("huggingface","Hugging Face","Obs & GenAI","W39"),
                S("claude","Claude AI","Obs & GenAI","W40"),
                S("gemini","Google Gemini","Obs & GenAI","W40"),
                S("streamlit","Streamlit","Obs & GenAI","W40")
            };
        }

        private static WeekDef W(string id, string phase, string startIso, string endIso, string title, string gate)
        {
            DateTime s = DateTime.Parse(startIso);
            DateTime e = DateTime.Parse(endIso);
            WeekDef w = new WeekDef();
            w.Id = id; w.Phase = phase; w.StartIso = startIso; w.EndIso = endIso;
            w.Dates = s.ToString("MMM dd, yyyy") + " – " + e.ToString("MMM dd, yyyy");
            w.Title = title; w.Gate = gate;
            return w;
        }

        private static List<WeekDef> BuildWeeks()
        {
            return new List<WeekDef> {
                W("W01","P1","2026-12-28","2027-01-03","Hardware & Deep Networking / CIDR Mastery","Paper CIDR Split Drill"),
                W("W02","P1","2027-01-04","2027-01-10","Linux Core, FHS, systemd, Boot & Storage/LVM","Custom systemd + LVM Lab"),
                W("W03","P1","2027-01-11","2027-01-17","Linux Debug (lsof/inodes/strace), Bash & Git/GitHub","Health Script + Git Rebase"),
                W("W04","P2","2027-01-18","2027-01-24","Azure M01–M08: MG/Sub/RG, Entra ID, RBAC, MFA & KV","Project AZ-4"),
                W("W05","P2","2027-01-25","2027-01-31","Azure M09–M16: VMs, Storage, Disks, DNS, VMSS & AppSvc","Projects AZ-1 & AZ-2"),
                W("W06","P2","2027-02-01","2027-02-07","Azure M17–M23: VNet, Peering, NSG/ASG, NAT, FW & AppGW","Project AZ-3"),
                W("W07","P2","2027-02-08","2027-02-14","Azure M24–M30: Traffic Mgr, CDN, MySQL, Monitor/KQL","AZ-104 Mock #1 (≥78%)"),
                W("W08","P2","2027-02-15","2027-02-21","AZ-104 Timed Mocks, Weak-Spot Review & Exam Day!","🎯 AZ-104 Exam (Feb 21)"),
                W("W09","P3","2027-02-22","2027-02-28","Docker Deep Dive: Multi-Stage, Non-Root & Compose","Distroless <50MB Image"),
                W("W10","P3","2027-03-01","2027-03-07","Kubernetes Core 1/2: etcd, Pods, Deploy/STS/DS & Probes","Core K8s Manifests Cold"),
                W("W11","P3","2027-03-08","2027-03-14","Kubernetes Core 2/2: Services, Ingress, RBAC & NetPol","Multi-Tier K8s App"),
                W("W12","P4","2027-03-15","2027-03-21","CKA 1/4: kubeadm Init/Upgrade, etcd Backup/Restore","etcd Restore <6 Min"),
                W("W13","P4","2027-03-22","2027-03-28","CKA 2/4: Workloads, Scheduling, Affinity, QoS & Storage","Affinity + PVC Lab"),
                W("W14","P4","2027-03-29","2027-04-04","CKA 3/4: Gateway API, NetworkPolicy & crictl Debug","Break-Fix Node Lab"),
                W("W15","P4","2027-04-05","2027-04-11","CKA 4/4: Lightning Labs, Mocks, killer.sh & Exam!","🎯 CKA Exam (Apr 11!)"),
                W("W16","P5","2027-04-12","2027-04-18","AWS M01–M11: IAM/IMDSv2, EC2, S3, CLI, AMI/EBS/EFS","Project AWS-1"),
                W("W17","P5","2027-04-19","2027-04-25","AWS M12–M13: VPC, Subnets, Peering, TGW, NAT & NACL","Project AWS-2"),
                W("W18","P5","2027-04-26","2027-05-02","AWS M14–M18: ALB/NLB, ASG, Route 53, SNS & SQS","Project AWS-3"),
                W("W19","P5","2027-05-03","2027-05-09","AWS M19–M25: Lambda, CloudWatch, CloudTrail & CF","Project AWS-4"),
                W("W20","P5","2027-05-10","2027-05-16","DB Ops for SREs: RDS Multi-AZ, Proxy & Migrations","Restore Drill + Plan"),
                W("W21","P5","2027-05-17","2027-05-23","AWS M26–M32: WAF, KMS, SCPs, ECS/EKS & Matrix","🎯 AWS SAA (May 23?)"),
                W("W22","P6","2027-05-24","2027-05-30","Pre-June Cert Buffer: AZ-104 + CKA + AWS Lock-In!","All 3 Certs < June 1"),
                W("W23","P7","2027-05-31","2027-06-06","Nginx Reverse Proxy, Deep Linux/Bash Polish & Mock #1","Nginx 504/Rate-Limit"),
                W("W24","P7","2027-06-07","2027-06-13","GitLab CI/CD (12 Mods) & Apache Maven (6 Mods)","Multi-Stage .gitlab-ci"),
                W("W25","P8","2027-06-21","2027-06-27","Terraform 1/2: Core, State, Remote Lock & Import","Remote Backend + Drift"),
                W("W26","P8","2027-06-28","2027-07-04","Terraform 2/2: Reusable Modules, for_each & checkov","AWS-8 & AZ-8"),
                W("W27","P8","2027-07-05","2027-07-11","Jenkins Declarative + Shared Libs & Trivy/SBOM/cosign","Signed Distroless CI"),
                W("W28","P8","2027-07-12","2027-07-18","GitHub Actions, Reusable Workflows & Keyless OIDC","AWS-5/6 & AZ-5/6"),
                W("W29","P8","2027-07-19","2027-07-25","Ansible Mastery: Roles, Jinja2, Vault & Dyn Inv","changed=0 Playbook"),
                W("W30","P9","2027-08-02","2027-08-08","DevSecOps Gates: SonarQube, Gitleaks & Vault KV v2","PR Quality Gate"),
                W("W31","P9","2027-08-09","2027-08-15","HashiCorp Vault Dynamic Secrets, K8s Auth & ESO","Dynamic Creds + ESO"),
                W("W32","P9","2027-08-16","2027-08-22","Helm Charts & Kustomize Overlays (Dev/Stage/Prod)","Chart + Overlays"),
                W("W33","P9","2027-08-23","2027-08-29","Argo CD GitOps, App-of-Apps, Rollouts & EKS/AKS","AWS-7 & AZ-7"),
                W("W34","P10","2027-08-30","2027-09-05","Python 1/2: Core, OOP, argparse, subprocess & requests","Typed CLI Tool"),
                W("W35","P10","2027-09-06","2027-09-12","Python 2/2: Boto3 Paginators, Azure SDK, Flask & pytest","Orphan Cleaner"),
                W("W36","P10","2027-09-13","2027-09-19","Prometheus, PromQL Histograms & Alertmanager","SLO Burn-Rate Alerts"),
                W("W37","P10","2027-09-20","2027-09-26","Grafana Dashboards-as-Code, Loki + Fluent Bit & LogQL","Central Log Stack"),
                W("W38","P10","2027-09-27","2027-10-03","OpenTelemetry Collector, Jaeger/Tempo, SRE & FinOps","3-Pillar Trace"),
                W("W39","P11","2027-10-11","2027-10-17","GenAI, LLMs, Prompting, Embeddings, Vector DBs & RAG","RAG Ingest Pipeline"),
                W("W40","P11","2027-10-18","2027-10-24","AI Security, MCP, Claude/Gemini & Streamlit CAP-1","CAP-1 + Warm DMs"),
                W("W41","P11","2027-10-25","2027-10-31","4 Full Recorded 60-Min Tech Mocks & 6 STAR Stories","Mocks 4/4 + Apps"),
                W("W42","P11","2027-11-01","2027-11-07","System Design (3 Whiteboards), Mesh/eBPF & Freeze","Final GitHub Audit"),
                W("W43","P11","2027-11-08","2027-11-14","15-Min Blank-File Drills, Peer Mock & Negotiation","Zero-AI Drills OK"),
                W("W44","P12","2027-11-22","2027-11-28","OpenShift 1/5: Arch, RHCOS, CRI-O, OLM & oc CLI","Sandbox / CRC Ready"),
                W("W45","P12","2027-11-29","2027-12-05","OpenShift 2/5: OAuth/IdP, RBAC, SCCs & Routes","Non-Root Route"),
                W("W46","P12","2027-12-06","2027-12-12","OpenShift 3/5: BuildConfigs/S2I, Tekton & OCP GitOps","Tekton → Argo CD"),
                W("W47","P12","2027-12-13","2027-12-19","OpenShift 4/5: ODF Storage, MachineSets & must-gather","EX280 Storage Lab"),
                W("W48","P12","2027-12-20","2027-12-26","OpenShift 5/5: OCP-1 Capstone, 2 EX280 Mocks & Grad!","🏆 OCP-1 · EX280?")
            };
        }

        private static ProjectDef P(string id, string grp, string title, string wk, string folder)
        {
            return new ProjectDef { Id = id, Group = grp, Title = title, Week = wk, Folder = folder };
        }

        private static List<ProjectDef> BuildProjects()
        {
            return new List<ProjectDef> {
                P("AWS-1","AWS","Static Site (S3 + CloudFront + Route 53)","W16","07-Projects-Portfolio/aws/aws-01-static-site-s3-cloudfront-r53"),
                P("AWS-2","AWS","Secure Multi-AZ VPC + NAT + NACL/SG","W17","07-Projects-Portfolio/aws/aws-02-secure-multi-az-vpc-nat-nacl-sg"),
                P("AWS-3","AWS","EC2 + ALB + Auto Scaling Group","W18","07-Projects-Portfolio/aws/aws-03-ec2-alb-asg"),
                P("AWS-4","AWS","3-Tier Multi-AZ App + RDS","W19","07-Projects-Portfolio/aws/aws-04-3tier-multi-az-app-rds"),
                P("AWS-5","AWS","Infra Provisioning w/ Jenkins","W28","07-Projects-Portfolio/aws/aws-05-infra-provisioning-jenkins"),
                P("AWS-6","AWS","Python Docker CI/CD + SBOM/cosign","W28","07-Projects-Portfolio/aws/aws-06-python-docker-cicd-sbom-cosign"),
                P("AWS-7","AWS","EKS + Terraform + Argo CD GitOps","W33","07-Projects-Portfolio/aws/aws-07-eks-terraform-argocd-gitops"),
                P("AWS-8","AWS","Reusable Terraform Modules","W26","07-Projects-Portfolio/aws/aws-08-reusable-terraform-modules"),
                P("AZ-1","Azure","VMs + AvSet + Advisor","W05","07-Projects-Portfolio/azure/az-01-vms-avset-advisor"),
                P("AZ-2","Azure","HA VMSS + Load Balancer","W05","07-Projects-Portfolio/azure/az-02-ha-vmss-load-balancer"),
                P("AZ-3","Azure","Secure VNet + Global Peering + NSG","W06","07-Projects-Portfolio/azure/az-03-secure-vnet-global-peering-nsg"),
                P("AZ-4","Azure","Entra IAM, RBAC, MFA & Key Vault","W04","07-Projects-Portfolio/azure/az-04-entra-iam-rbac-mfa-keyvault"),
                P("AZ-5","Azure","Python Docker CI/CD + SBOM/cosign","W28","07-Projects-Portfolio/azure/az-05-python-docker-cicd-sbom-cosign"),
                P("AZ-6","Azure","Infra w/ Jenkins + GitHub Actions","W28","07-Projects-Portfolio/azure/az-06-infra-jenkins-github-actions"),
                P("AZ-7","Azure","AKS + Terraform + Argo CD GitOps","W33","07-Projects-Portfolio/azure/az-07-aks-terraform-argocd-gitops"),
                P("AZ-8","Azure","Reusable Terraform Modules","W26","07-Projects-Portfolio/azure/az-08-reusable-terraform-modules"),
                P("CAP-1","AI","GenAI / RAG SRE Runbook Chatbot (Streamlit)","W40","07-Projects-Portfolio/capstone/cap-01-genai-rag-sre-runbook-chatbot"),
                P("OCP-1","OpenShift","Enterprise 3-Tier OpenShift App (SCC + GitOps)","W48","07-Projects-Portfolio/openshift/ocp-01-enterprise-3tier-scc-gitops")
            };
        }
    }

    public class TrackerEngine
    {
        public string RepoRoot { get; private set; }
        public string StatePath { get; private set; }
        public string BackupDir { get; private set; }
        public ProgressState State { get; private set; }
        public RepoData Repo { get; private set; }
        public event Action Changed;

        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        public TrackerEngine()
        {
            RepoRoot = FindRepoRoot();
            string appDir = IOPath.Combine(RepoRoot, "desktop-app");
            if (!Directory.Exists(appDir)) Directory.CreateDirectory(appDir);
            StatePath = IOPath.Combine(appDir, "progress.json");
            BackupDir = IOPath.Combine(appDir, "backups");
            State = LoadState();
            Repo = new RepoData();
            RefreshRepo(false);
        }

        private static string FindRepoRoot()
        {
            string cur = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 6 && !string.IsNullOrEmpty(cur); i++)
            {
                if (File.Exists(IOPath.Combine(cur, "data", "week-notes.js")) &&
                    File.Exists(IOPath.Combine(cur, "01-Roadmap", "syllabus-tracker.md")))
                {
                    return cur;
                }
                DirectoryInfo parent = Directory.GetParent(cur);
                cur = parent != null ? parent.FullName : null;
            }
            string fallback = @"c:\Users\Imran_PC\Downloads\multicloud-devops-2027\multicloud-devops-2027";
            return Directory.Exists(fallback) ? fallback : AppDomain.CurrentDomain.BaseDirectory;
        }

        private ProgressState TryDeserializeState(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string txt = File.ReadAllText(path, Encoding.UTF8);
                ProgressState st = _json.Deserialize<ProgressState>(txt);
                if (st == null) return null;
                if (st.Weeks == null) st.Weeks = new Dictionary<string, bool>();
                if (st.Topics == null) st.Topics = new Dictionary<string, bool>();
                if (st.Projects == null) st.Projects = new Dictionary<string, bool>();
                if (st.ProjectSteps == null) st.ProjectSteps = new Dictionary<string, bool>();
                if (st.ProjectUrls == null) st.ProjectUrls = new Dictionary<string, string>();
                if (st.WatchedVideos == null) st.WatchedVideos = new Dictionary<string, bool>();
                if (st.MasteredQAs == null) st.MasteredQAs = new Dictionary<string, bool>();
                if (st.QaReviews == null) st.QaReviews = new Dictionary<string, QaReviewMeta>();
                if (st.RecapDone == null) st.RecapDone = new Dictionary<string, bool>();
                if (st.LabsDone == null) st.LabsDone = new Dictionary<string, bool>();
                if (st.LabsMastery == null) st.LabsMastery = new Dictionary<string, string>();
                if (st.StudySessions == null) st.StudySessions = new List<StudySession>();
                if (st.ActiveTimer == null) st.ActiveTimer = new FocusTimerState();
                if (st.DailyLogs == null) st.DailyLogs = new Dictionary<string, DailyLog>();
                return st;
            }
            catch { return null; }
        }

        private ProgressState LoadState()
        {
            ProgressState st = TryDeserializeState(StatePath);
            if (st != null) return st;

            // Crash-recovery fallback: load newest valid rolling backup
            try
            {
                if (Directory.Exists(BackupDir))
                {
                    string[] baks = Directory.GetFiles(BackupDir, "progress-*.json");
                    Array.Sort(baks, StringComparer.OrdinalIgnoreCase);
                    for (int i = baks.Length - 1; i >= 0; i--)
                    {
                        ProgressState rec = TryDeserializeState(baks[i]);
                        if (rec != null)
                        {
                            try { File.Copy(baks[i], StatePath, true); } catch { }
                            return rec;
                        }
                    }
                }
            }
            catch { }
            return new ProgressState();
        }

        private readonly object _saveLock = new object();

        private void WriteStateAtomic(string raw)
        {
            lock (_saveLock)
            {
                string dir = IOPath.GetDirectoryName(StatePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string tmp = StatePath + ".tmp";

                // 1) Atomic write: write & flush temp file, then replace progress.json
                using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(raw);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Flush(true);
                }
                if (File.Exists(StatePath))
                {
                    try { File.Replace(tmp, StatePath, null); }
                    catch
                    {
                        File.Copy(tmp, StatePath, true);
                        try { File.Delete(tmp); } catch { }
                    }
                }
                else
                {
                    File.Move(tmp, StatePath);
                }

                // 2) Rolling daily backup (keeps last 30 days in desktop-app/backups/)
                try
                {
                    if (!Directory.Exists(BackupDir)) Directory.CreateDirectory(BackupDir);
                    string todayBak = IOPath.Combine(BackupDir, "progress-" + DateTime.Today.ToString("yyyy-MM-dd") + ".json");
                    File.Copy(StatePath, todayBak, true);

                    string[] all = Directory.GetFiles(BackupDir, "progress-*.json");
                    DateTime cutoff = DateTime.Today.AddDays(-30);
                    for (int i = 0; i < all.Length; i++)
                    {
                        string name = IOPath.GetFileNameWithoutExtension(all[i]);
                        if (name.Length == 19 && name.StartsWith("progress-"))
                        {
                            DateTime dt;
                            if (DateTime.TryParseExact(name.Substring(9), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt))
                            {
                                if (dt < cutoff) { try { File.Delete(all[i]); } catch { } }
                            }
                        }
                    }
                }
                catch { }
            }
        }

        public int BackupCount()
        {
            try
            {
                if (!Directory.Exists(BackupDir)) return 0;
                return Directory.GetFiles(BackupDir, "progress-*.json").Length;
            }
            catch { return 0; }
        }

        public List<string> ListBackupsNewestFirst()
        {
            List<string> res = new List<string>();
            try
            {
                if (!Directory.Exists(BackupDir)) return res;
                string[] files = Directory.GetFiles(BackupDir, "progress-*.json");
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                Array.Reverse(files);
                for (int i = 0; i < files.Length; i++) res.Add(IOPath.GetFileName(files[i]));
            }
            catch { }
            return res;
        }

        public string RestoreBackup(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return "No snapshot selected.";
            string src = IOPath.Combine(BackupDir, fileName);
            if (!File.Exists(src)) return "Snapshot not found: " + fileName;
            try
            {
                lock (_saveLock)
                {
                    if (!Directory.Exists(BackupDir)) Directory.CreateDirectory(BackupDir);
                    string preBak = IOPath.Combine(BackupDir, "pre-restore-" + DateTime.Now.ToString("yyyy-MM-dd-HHmmss") + ".json");
                    if (File.Exists(StatePath)) File.Copy(StatePath, preBak, true);
                    string json = File.ReadAllText(src, Encoding.UTF8);
                    JavaScriptSerializer ser = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
                    ProgressState parsed = ser.Deserialize<ProgressState>(json);
                    if (parsed == null) return "Selected snapshot is empty or corrupt JSON.";
                    string tmp = StatePath + ".restore.tmp";
                    File.WriteAllText(tmp, json, new UTF8Encoding(false));
                    if (File.Exists(StatePath)) File.Replace(tmp, StatePath, null);
                    else File.Move(tmp, StatePath);
                    State = parsed;
                }
                if (Changed != null) Changed();
                return "Restored " + fileName + " (previous state saved to pre-restore-*.json).";
            }
            catch (Exception ex) { return "Restore failed: " + ex.Message; }
        }

        public void SaveStateQuiet()
        {
            try
            {
                string raw = _json.Serialize(State);
                WriteStateAtomic(raw);
            }
            catch { }
        }

        public void SaveState()
        {
            SaveStateQuiet();
            if (Changed != null) Changed();
        }

        private int _gitRefreshBusy = 0;

        public void RefreshGitOnlyAsync()
        {
            if (Interlocked.CompareExchange(ref _gitRefreshBusy, 1, 0) != 0) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    string lastCommit = Repo.LastCommit;
                    int dirty = Repo.DirtyCount;
                    int progDirty = Repo.ProgressDirtyCount;
                    int ahead = Repo.AheadCount;
                    string summary = Repo.GitSummary;

                    string logOut = RunGit("log -1 --format=\"%h · %ar · %s\"");
                    if (!string.IsNullOrWhiteSpace(logOut)) lastCommit = logOut.Trim();
                    string stOut = RunGit("status --porcelain");
                    if (stOut != null)
                    {
                        string[] lines = stOut.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        dirty = lines.Length;
                        int pd = 0;
                        for (int li = 0; li < lines.Length; li++)
                        {
                            string pathPart = lines[li].Length > 3 ? lines[li].Substring(3).Trim().Replace('\\', '/') : lines[li];
                            if (pathPart.StartsWith("print/", StringComparison.OrdinalIgnoreCase) && pathPart.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                                continue;
                            pd++;
                        }
                        progDirty = pd;
                        summary = lines.Length == 0 ? "Clean working tree" : (lines.Length + " local file change(s)");
                    }
                    string aheadOut = RunGit("rev-list --count @{u}..HEAD");
                    int aheadN = 0;
                    if (!string.IsNullOrWhiteSpace(aheadOut) && int.TryParse(aheadOut.Trim(), out aheadN))
                    {
                        ahead = aheadN;
                        if (aheadN > 0) summary += " · ↑" + aheadN + " unpushed";
                    }

                    bool changed = (dirty != Repo.DirtyCount || progDirty != Repo.ProgressDirtyCount || ahead != Repo.AheadCount || summary != Repo.GitSummary || lastCommit != Repo.LastCommit);
                    if (changed)
                    {
                        Repo.LastCommit = lastCommit;
                        Repo.DirtyCount = dirty;
                        Repo.ProgressDirtyCount = progDirty;
                        Repo.AheadCount = ahead;
                        Repo.GitSummary = summary;
                        if (Changed != null) Changed();
                    }
                }
                catch { }
                finally { Interlocked.Exchange(ref _gitRefreshBusy, 0); }
            });
        }

        public void RefreshRepoAsync()
        {
            ThreadPool.QueueUserWorkItem(delegate { RefreshRepo(true); });
        }

        public void RefreshRepo(bool raiseEvent)
        {
            RepoData rd = new RepoData();

            // 1. Parse data/week-notes.js
            try
            {
                string wnPath = IOPath.Combine(RepoRoot, "data", "week-notes.js");
                if (File.Exists(wnPath))
                {
                    string txt = File.ReadAllText(wnPath, Encoding.UTF8);

                    // Parse TOPIC_STATUS
                    Match mSt = Regex.Match(txt, @"window\.TOPIC_STATUS\s*=\s*(\{[\s\S]*?\})\s*;");
                    if (mSt.Success)
                    {
                        MatchCollection entries = Regex.Matches(mSt.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\\{([^}]*)\\}");
                        foreach (Match e in entries)
                        {
                            string slug = e.Groups[1].Value;
                            string body = e.Groups[2].Value;
                            string status = Regex.Match(body, "status\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                            string label = Regex.Match(body, "label\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                            rd.TopicStatuses[slug] = new RepoTopicStatus { Status = status, Label = label };
                        }
                    }

                    // Parse WEEK_NOTES (supports both quoted JSON and unquoted JS keys + \u0026 escapes!)
                    Match mWn = Regex.Match(txt, @"window\.WEEK_NOTES\s*=\s*(\{[\s\S]*?\})\s*;");
                    if (mWn.Success)
                    {
                        bool parsedJson = false;
                        try
                        {
                            _json.MaxJsonLength = 8 * 1024 * 1024;
                            Dictionary<string, object> wnDict = _json.Deserialize<Dictionary<string, object>>(mWn.Groups[1].Value);
                            if (wnDict != null)
                            {
                                foreach (KeyValuePair<string, object> kv in wnDict)
                                {
                                    System.Collections.ArrayList arr = kv.Value as System.Collections.ArrayList;
                                    if (arr == null) continue;
                                    for (int i = 0; i < arr.Count; i++)
                                    {
                                        Dictionary<string, object> item = arr[i] as Dictionary<string, object>;
                                        if (item == null) continue;
                                        string title = item.ContainsKey("title") ? Convert.ToString(item["title"]) : "";
                                        string type = item.ContainsKey("type") ? Convert.ToString(item["type"]) : "";
                                        string file = item.ContainsKey("file") ? Convert.ToString(item["file"]) : "";
                                        string url = item.ContainsKey("url") ? Convert.ToString(item["url"]) : "";
                                        if (!string.IsNullOrEmpty(title))
                                        {
                                            NoteEntry ne = new NoteEntry();
                                            ne.Week = kv.Key;
                                            ne.Type = type;
                                            ne.Title = title;
                                            ne.IsUrl = !string.IsNullOrEmpty(url);
                                            ne.Target = ne.IsUrl ? url : file;
                                            rd.Notes.Add(ne);
                                        }
                                    }
                                }
                                parsedJson = true;
                            }
                        }
                        catch { }

                        if (!parsedJson)
                        {
                            MatchCollection wkBlocks = Regex.Matches(mWn.Groups[1].Value, "\"(W\\d+)\"\\s*:\\s*\\[([\\s\\S]*?)\\]");
                            foreach (Match wb in wkBlocks)
                            {
                                string wk = wb.Groups[1].Value;
                                MatchCollection objs = Regex.Matches(wb.Groups[2].Value, "\\{([^{}]*)\\}");
                                foreach (Match ob in objs)
                                {
                                    string body = ob.Groups[1].Value;
                                    string type = Regex.Match(body, "\"?type\"?\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                    string title = Regex.Match(body, "\"?title\"?\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                    string file = Regex.Match(body, "\"?file\"?\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                    string url = Regex.Match(body, "\"?url\"?\\s*:\\s*\"([^\"]+)\"").Groups[1].Value;
                                    if (!string.IsNullOrEmpty(title))
                                    {
                                        NoteEntry ne = new NoteEntry();
                                        ne.Week = wk;
                                        ne.Type = type;
                                        ne.Title = title;
                                        ne.IsUrl = !string.IsNullOrEmpty(url);
                                        ne.Target = ne.IsUrl ? url : file;
                                        rd.Notes.Add(ne);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 1a. Discover all 35 <slug>-notes.md paths for instant 1-click note jumps!
            try
            {
                string[] noteFiles = Directory.GetFiles(RepoRoot, "*-notes.md", SearchOption.AllDirectories);
                for (int i = 0; i < noteFiles.Length; i++)
                {
                    if (noteFiles[i].IndexOf(@"\.git\", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    string rel = noteFiles[i].Substring(RepoRoot.Length).TrimStart('\\', '/').Replace('\\', '/');
                    if (rel.StartsWith("01-Roadmap/", StringComparison.OrdinalIgnoreCase)) continue;
                    string fn = IOPath.GetFileNameWithoutExtension(noteFiles[i]);
                    if (fn.EndsWith("-notes", StringComparison.OrdinalIgnoreCase))
                    {
                        string slug = fn.Substring(0, fn.Length - 6).ToLowerInvariant();
                        rd.NotePathByTopic[slug] = rel;
                    }
                }
            }
            catch { }

            // 1b. Parse data/yt-resources.js (live video catalog across all 35 topics)
            try
            {
                string ytPath = IOPath.Combine(RepoRoot, "data", "yt-resources.js");
                if (File.Exists(ytPath))
                {
                    string ytTxt = File.ReadAllText(ytPath, Encoding.UTF8);
                    Match mYt = Regex.Match(ytTxt, @"window\.YT_PICKS\s*=\s*(\{[\s\S]*?\});\s*window\.YT_GUIDE");
                    if (mYt.Success)
                    {
                        _json.MaxJsonLength = 8 * 1024 * 1024;
                        Dictionary<string, object> dict = _json.Deserialize<Dictionary<string, object>>(mYt.Groups[1].Value);
                        if (dict != null)
                        {
                            foreach (KeyValuePair<string, object> kv in dict)
                            {
                                System.Collections.ArrayList arr = kv.Value as System.Collections.ArrayList;
                                if (arr == null) continue;
                                List<VideoItem> list = new List<VideoItem>();
                                for (int i = 0; i < arr.Count; i++)
                                {
                                    System.Collections.ArrayList row = arr[i] as System.Collections.ArrayList;
                                    if (row == null || row.Count < 3) continue;
                                    list.Add(new VideoItem
                                    {
                                        Topic = kv.Key,
                                        Index = i + 1,
                                        Label = Convert.ToString(row[0]),
                                        Title = Convert.ToString(row[1]),
                                        Url = Convert.ToString(row[2])
                                    });
                                }
                                rd.VideosByTopic[kv.Key] = list;
                            }
                        }
                    }
                }
            }
            catch { }

            // Auto-seed the 9 completed Hardware & RAID videos on first run
            if (State.WatchedVideos.Count == 0 && rd.VideosByTopic.ContainsKey("hardware"))
            {
                List<VideoItem> hw = rd.VideosByTopic["hardware"];
                for (int i = 0; i < Math.Min(9, hw.Count); i++)
                {
                    State.WatchedVideos[hw[i].Url] = true;
                }
                try
                {
                    WriteStateAtomic(_json.Serialize(State));
                }
                catch { }
            }

            // 1c. Parse all 4 data/q-*.js files (770 Senior 5-YOE Interview Q&As)
            try
            {
                string[] qFiles = new string[] {
                    "q-cloud-foundations.js", "q-cicd-iac.js", "q-containers-sec.js", "q-obs-ai.js"
                };
                _json.MaxJsonLength = 8 * 1024 * 1024;
                for (int f = 0; f < qFiles.Length; f++)
                {
                    string qp = IOPath.Combine(RepoRoot, "data", qFiles[f]);
                    if (!File.Exists(qp)) continue;
                    string qt = File.ReadAllText(qp, Encoding.UTF8);
                    Match mObj = Regex.Match(qt, @"Object\.assign\s*\(\s*window\.INTERVIEW_BANK\s*,\s*(\{[\s\S]*\})\s*\)\s*;");
                    if (!mObj.Success) continue;
                    Dictionary<string, object> dict = _json.Deserialize<Dictionary<string, object>>(mObj.Groups[1].Value);
                    if (dict == null) continue;
                    foreach (KeyValuePair<string, object> kv in dict)
                    {
                        System.Collections.ArrayList arr = kv.Value as System.Collections.ArrayList;
                        if (arr == null) continue;
                        List<QaItem> list = new List<QaItem>();
                        for (int i = 0; i < arr.Count; i++)
                        {
                            System.Collections.ArrayList pair = arr[i] as System.Collections.ArrayList;
                            if (pair == null || pair.Count < 2) continue;
                            list.Add(new QaItem
                            {
                                Key = kv.Key + "_" + i,
                                Topic = kv.Key,
                                Index = i,
                                Question = Convert.ToString(pair[0]),
                                Answer = Convert.ToString(pair[1])
                            });
                        }
                        rd.QaByTopic[kv.Key] = list;
                    }
                }
            }
            catch { }

            // 2. Count syllabus-tracker.md checkboxes
            try
            {
                string stPath = IOPath.Combine(RepoRoot, "01-Roadmap", "syllabus-tracker.md");
                if (File.Exists(stPath))
                {
                    string txt = File.ReadAllText(stPath, Encoding.UTF8);
                    rd.SyllabusDone = Regex.Matches(txt, @"\[[xX]\]").Count;
                    int open = Regex.Matches(txt, @"\[ \]").Count;
                    rd.SyllabusTotal = rd.SyllabusDone + open;
                }
            }
            catch { }

            // 3. Git info (best-effort, fast)
            try
            {
                string logOut = RunGit("log -1 --format=\"%h · %ar · %s\"");
                if (!string.IsNullOrWhiteSpace(logOut)) rd.LastCommit = logOut.Trim();
                string stOut = RunGit("status --porcelain");
                if (stOut != null)
                {
                    string[] lines = stOut.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    rd.DirtyCount = lines.Length;
                    int progDirty = 0;
                    for (int li = 0; li < lines.Length; li++)
                    {
                        string pathPart = lines[li].Length > 3 ? lines[li].Substring(3).Trim().Replace('\\', '/') : lines[li];
                        // Ignore pre-existing unrelated print PDF exports so they never trigger false sync alarms
                        if (pathPart.StartsWith("print/", StringComparison.OrdinalIgnoreCase) && pathPart.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                            continue;
                        progDirty++;
                    }
                    rd.ProgressDirtyCount = progDirty;
                    rd.GitSummary = lines.Length == 0 ? "Clean working tree" : (lines.Length + " local file change(s)");
                }
                string aheadOut = RunGit("rev-list --count @{u}..HEAD");
                int aheadN = 0;
                if (!string.IsNullOrWhiteSpace(aheadOut) && int.TryParse(aheadOut.Trim(), out aheadN))
                {
                    rd.AheadCount = aheadN;
                    if (aheadN > 0) rd.GitSummary += " · ↑" + aheadN + " unpushed";
                }
            }
            catch { }

            Repo = rd;
            if (raiseEvent && Changed != null) Changed();
        }

        public string RunGit(string args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            bool timedOut = false;
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "git";
                psi.Arguments = args;
                psi.WorkingDirectory = RepoRoot;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                psi.CreateNoWindow = true;

                using (Process p = new Process { StartInfo = psi })
                {
                    StringBuilder so = new StringBuilder();
                    StringBuilder se = new StringBuilder();
                    p.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && so.Length < ResourceGuard.MaxSubprocessOutputBytes) so.AppendLine(e.Data);
                    };
                    p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
                    {
                        if (e.Data != null && se.Length < ResourceGuard.MaxSubprocessOutputBytes) se.AppendLine(e.Data);
                    };
                    p.Start();
                    try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    bool done = p.WaitForExit(12000);
                    if (!done)
                    {
                        timedOut = true;
                        try { p.Kill(); } catch { }
                        return "git timed out after 12s: " + args;
                    }
                    p.WaitForExit();
                    string outStr = so.ToString();
                    string errStr = se.ToString();
                    return string.IsNullOrWhiteSpace(outStr) ? errStr : outStr;
                }
            }
            catch (Exception ex) { return ex.Message; }
            finally
            {
                sw.Stop();
                ResourceGuard.RecordGit(sw.ElapsedMilliseconds, timedOut);
            }
        }

        public string SyncMarkdownTrackersFromProgress()
        {
            int rowsUpdated = 0;
            int filesUpdated = 0;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string[] roots = new string[] {
                "02-Foundations", "03-AWS", "04-Azure",
                "05-DevOps-Tools", "06-GenAI-AIOps", "11-OpenShift"
            };

            // 1) Flip "⬜ Pending" -> "✅ Done" inside Markdown tracker tables for any watched YouTube URL
            for (int r = 0; r < roots.Length; r++)
            {
                string dir = IOPath.Combine(RepoRoot, roots[r]);
                if (!Directory.Exists(dir)) continue;
                string[] mdFiles;
                try { mdFiles = Directory.GetFiles(dir, "*.md", SearchOption.AllDirectories); }
                catch { continue; }

                for (int f = 0; f < mdFiles.Length; f++)
                {
                    string path = mdFiles[f];
                    string orig;
                    try { orig = File.ReadAllText(path, Encoding.UTF8); }
                    catch { continue; }
                    if (orig.IndexOf("youtube.com", StringComparison.OrdinalIgnoreCase) < 0) continue;

                    string[] lines = orig.Replace("\r\n", "\n").Split('\n');
                    int fileRows = 0;
                    int doneRows = 0;
                    int totalRows = 0;

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string ln = lines[i];
                        if (!ln.TrimStart().StartsWith("|")) continue;
                        Match mu = Regex.Match(ln, @"https://(?:www\.)?youtube\.com/(?:watch\?v=[A-Za-z0-9_-]+|playlist\?list=[A-Za-z0-9_-]+)");
                        if (!mu.Success) continue;

                        string url = mu.Value;
                        bool isDoneRow = (ln.IndexOf("✅ Done", StringComparison.Ordinal) >= 0);
                        bool isPendRow = (ln.IndexOf("⬜ Pending", StringComparison.Ordinal) >= 0);
                        if (!isDoneRow && !isPendRow) continue;

                        totalRows++;
                        bool watched = false;
                        if (State.WatchedVideos != null) State.WatchedVideos.TryGetValue(url, out watched);

                        if (isPendRow && watched)
                        {
                            string updated = ln.Replace("⬜ Pending", "✅ Done");
                            // Replace trailing date placeholder "— |" with today's date
                            updated = Regex.Replace(updated, @"\|\s*—\s*\|\s*$", "| " + today + " |");
                            lines[i] = updated;
                            fileRows++;
                            rowsUpdated++;
                            doneRows++;
                        }
                        else if (isDoneRow)
                        {
                            doneRows++;
                        }
                    }

                    if (fileRows > 0)
                    {
                        for (int i = 0; i < lines.Length; i++)
                        {
                            if (Regex.IsMatch(lines[i], @"Resource Tracker\s*\(\d+\s*/\s*\d+\s*Completed"))
                            {
                                string badge = (doneRows >= totalRows && totalRows > 0) ? " ✅" : "";
                                lines[i] = Regex.Replace(lines[i], @"Resource Tracker\s*\(\d+\s*/\s*\d+\s*Completed[^)]*\)",
                                    "Resource Tracker (" + doneRows + " / " + totalRows + " Completed" + badge + ")");
                            }
                        }
                        string eol = orig.Contains("\r\n") ? "\r\n" : "\n";
                        File.WriteAllText(path, string.Join(eol, lines), new UTF8Encoding(false));
                        filesUpdated++;
                    }
                }
            }

            // 2) Sync window.TOPIC_STATUS in data/week-notes.js + public window.LIVE_STATS in data/live-stats.js
            bool wnChanged = SyncWeekNotesTopicStatus();
            bool lsChanged = StudyAnalyticsEngine.WriteLiveStatsJs(this);

            if (rowsUpdated == 0 && !wnChanged && !lsChanged)
                return "Trackers already in sync with progress.json (0 changes).";
            return "Auto-synced " + rowsUpdated + " video row(s) across " + filesUpdated + " Markdown file(s)"
                + (wnChanged ? " + data/week-notes.js" : "")
                + (lsChanged ? " + data/live-stats.js" : "") + ".";
        }

        private bool SyncWeekNotesTopicStatus()
        {
            string wnPath = IOPath.Combine(RepoRoot, @"data\week-notes.js");
            if (!File.Exists(wnPath)) return false;
            string orig = File.ReadAllText(wnPath, Encoding.UTF8);
            Match mBlock = Regex.Match(orig, @"window\.TOPIC_STATUS\s*=\s*\{([\s\S]*?)\};");
            if (!mBlock.Success) return false;

            Dictionary<string, string[]> map = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            MatchCollection entries = Regex.Matches(mBlock.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\\{\\s*status\\s*:\\s*\"([^\"]+)\"(?:\\s*,\\s*label\\s*:\\s*\"([^\"]+)\")?\\s*\\}");
            foreach (Match e in entries)
            {
                map[e.Groups[1].Value] = new string[] { e.Groups[2].Value, e.Groups[3].Value };
            }

            bool dirty = false;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                bool expDone = false;
                bool hasExp = State.Topics != null && State.Topics.TryGetValue(sk.Slug, out expDone);

                int total = 0, watched = 0;
                if (Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    List<VideoItem> vids = Repo.VideosByTopic[sk.Slug];
                    total = vids.Count;
                    for (int v = 0; v < vids.Count; v++)
                    {
                        if (IsVideoWatched(vids[v])) watched++;
                    }
                }

                string newStatus = null;
                string newLabel = "";
                if (total > 0 && watched >= total) { newStatus = "done"; newLabel = watched + "/" + total; }
                else if (hasExp && expDone) { newStatus = "done"; newLabel = total > 0 ? (watched + "/" + total) : "Done"; }
                else if (watched > 0) { newStatus = "in-progress"; newLabel = watched + "/" + total; }

                if (newStatus != null)
                {
                    string[] cur;
                    if (!map.TryGetValue(sk.Slug, out cur) || cur[0] != newStatus || (cur[1] ?? "") != newLabel)
                    {
                        map[sk.Slug] = new string[] { newStatus, newLabel };
                        dirty = true;
                    }
                }
            }

            if (!dirty) return false;
            string eol = orig.Contains("\r\n") ? "\r\n" : "\n";
            List<string> keys = map.Keys.OrderBy(k => k).ToList();
            StringBuilder body = new StringBuilder();
            body.Append("window.TOPIC_STATUS = {").Append(eol);
            for (int i = 0; i < keys.Count; i++)
            {
                string k = keys[i];
                string st = map[k][0];
                string lbl = map[k][1];
                string comma = (i < keys.Count - 1) ? "," : "";
                if (!string.IsNullOrEmpty(lbl))
                    body.Append("  \"").Append(k).Append("\": { status: \"").Append(st).Append("\", label: \"").Append(lbl).Append("\" }").Append(comma).Append(eol);
                else
                    body.Append("  \"").Append(k).Append("\": { status: \"").Append(st).Append("\" }").Append(comma).Append(eol);
            }
            body.Append("};");
            string updated = orig.Substring(0, mBlock.Index) + body.ToString() + orig.Substring(mBlock.Index + mBlock.Length);
            File.WriteAllText(wnPath, updated, new UTF8Encoding(false));
            return true;
        }

        private readonly object _gitSyncLock = new object();
        private volatile bool _gitBackupRunning = false;
        public string LastGitBackupStatus { get; private set; }

        public void RunAutoGitBackupAsync()
        {
            if (_gitBackupRunning || !State.AutoGitBackup) return;
            System.Threading.Tasks.Task.Run(delegate { RunAutoGitBackupBlocking(); });
        }

        public string RunAutoGitBackupBlocking()
        {
            if (_gitBackupRunning) return "Backup already in progress.";
            lock (_gitSyncLock)
            {
                _gitBackupRunning = true;
                try
                {
                    string res = SyncStudyNotesToGit();
                    if (res.IndexOf("No new study-note", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        LastGitBackupStatus = "Up to date (0 changes)";
                    }
                    else if (res.IndexOf("fatal:", StringComparison.OrdinalIgnoreCase) >= 0 || res.IndexOf("error:", StringComparison.OrdinalIgnoreCase) >= 0 || res.IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        LastGitBackupStatus = "Offline / retry next cycle";
                    }
                    else
                    {
                        State.LastGitBackupIso = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        SaveStateQuiet();
                        LastGitBackupStatus = "Backed up to GitHub";
                    }
                    return res;
                }
                catch (Exception ex)
                {
                    LastGitBackupStatus = "Retry next cycle (" + ex.Message + ")";
                    return LastGitBackupStatus;
                }
                finally { _gitBackupRunning = false; }
            }
        }

        public string SyncStudyNotesToGit()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendLine(SyncMarkdownTrackersFromProgress());
            }
            catch (Exception ex)
            {
                sb.AppendLine("Tracker auto-sync skipped: " + ex.Message);
            }
            string[] allow = new string[] {
                "desktop-app/progress.json",
                "data/week-notes.js",
                "data/live-stats.js",
                "01-Roadmap", "02-Foundations", "03-AWS", "04-Azure",
                "05-DevOps-Tools", "06-GenAI-AIOps", "07-Projects-Portfolio",
                "08-Certifications", "09-Interview-Prep", "10-Career-and-SoftSkills", "11-OpenShift"
            };
            for (int i = 0; i < allow.Length; i++)
            {
                string full = IOPath.Combine(RepoRoot, allow[i].Replace('/', IOPath.DirectorySeparatorChar));
                if (File.Exists(full) || Directory.Exists(full))
                {
                    RunGit("add -- \"" + allow[i] + "\"");
                }
            }
            string staged = RunGit("diff --cached --name-only").Trim();
            if (string.IsNullOrEmpty(staged))
            {
                return "No new study-note or progress changes to commit.";
            }
            string msg = "docs(sync): desktop tracker update (" + DateTime.Now.ToString("yyyy-MM-dd") + ")";
            sb.AppendLine(RunGit("-c user.name=\"Imran Ahmad\" -c user.email=\"imranshs08@gmail.com\" commit -m \"" + msg + "\"").Trim());
            // Multi-laptop DR safety: pull --rebase --autostash before push; auto-abort if conflict!
            string pullOut = RunGit("pull --rebase --autostash origin main").Trim();
            if (pullOut.IndexOf("CONFLICT", StringComparison.OrdinalIgnoreCase) >= 0 || pullOut.IndexOf("could not apply", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                RunGit("rebase --abort");
                sb.AppendLine("Rebase conflict auto-aborted safely (resolve manually before pushing).");
                return sb.ToString();
            }
            if (!string.IsNullOrEmpty(pullOut)) sb.AppendLine(pullOut);
            sb.AppendLine(RunGit("push origin main").Trim());
            RefreshRepo(true);
            return sb.ToString();
        }

        public string GetSkillState(SkillDef sk, out string label)
        {
            bool explicitVal;
            bool hasExplicit = State.Topics.TryGetValue(sk.Slug, out explicitVal);
            RepoTopicStatus repoSt;
            bool hasRepo = Repo.TopicStatuses.TryGetValue(sk.Slug, out repoSt);

            if (hasExplicit && !explicitVal)
            {
                if (hasRepo && repoSt.Status == "in-progress")
                {
                    label = string.IsNullOrEmpty(repoSt.Label) ? "Active" : repoSt.Label;
                    return "in-progress";
                }
                label = "";
                return "pending";
            }

            bool allWksDone = sk.WeekIds.Length > 0;
            for (int i = 0; i < sk.WeekIds.Length; i++)
            {
                bool wd;
                if (!State.Weeks.TryGetValue(sk.WeekIds[i], out wd) || !wd) { allWksDone = false; break; }
            }

            if ((hasExplicit && explicitVal) || allWksDone || (hasRepo && repoSt.Status == "done"))
            {
                label = "Done";
                return "done";
            }
            if (hasRepo && repoSt.Status == "in-progress")
            {
                label = string.IsNullOrEmpty(repoSt.Label) ? "Active" : repoSt.Label;
                return "in-progress";
            }
            label = "";
            return "pending";
        }

        public void ToggleSkill(SkillDef sk)
        {
            string lbl;
            string cur = GetSkillState(sk, out lbl);
            State.Topics[sk.Slug] = (cur != "done");
            SaveState();
        }

        public bool IsDelayReminderSnoozed()
        {
            if (string.IsNullOrEmpty(State.DelaySnoozeUntilIso)) return false;
            DateTime until;
            if (DateTime.TryParse(State.DelaySnoozeUntilIso, out until))
                return DateTime.Now < until;
            return false;
        }

        public PaceReport CurrentPace()
        {
            List<string> unlocked = GetUnlockedQaTopics();
            int qaUnlocked = 0;
            int qaMastered = 0;
            for (int i = 0; i < unlocked.Count; i++)
            {
                if (Repo.QaByTopic.ContainsKey(unlocked[i]))
                {
                    List<QaItem> qlist = Repo.QaByTopic[unlocked[i]];
                    qaUnlocked += qlist.Count;
                    for (int j = 0; j < qlist.Count; j++)
                        if (IsQaMastered(qlist[j])) qaMastered++;
                }
            }
            int labsTotal, labsDone;
            List<LabStepItem> pendingLabs = WebTabsUI.GetUnlockedPendingLabs(this, out labsTotal, out labsDone);
            return PaceEngine.Evaluate(
                DateTime.Now,
                State,
                Repo,
                delegate(WeekDef w, int d) { string dummy; return GetVideosForDay(w, d, out dummy); },
                delegate(string url) { bool w = false; if (State.WatchedVideos != null) State.WatchedVideos.TryGetValue(url, out w); return w; },
                unlocked,
                qaMastered,
                qaUnlocked,
                pendingLabs,
                labsTotal,
                labsDone);
        }

        public int DoneSkills()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                string l;
                if (GetSkillState(Catalog.Skills[i], out l) == "done") c++;
            }
            return c;
        }

        public int InProgressSkills()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                string l;
                if (GetSkillState(Catalog.Skills[i], out l) == "in-progress") c++;
            }
            return c;
        }

        public int DoneWeeks()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                bool d;
                if (State.Weeks.TryGetValue(Catalog.Weeks[i].Id, out d) && d) c++;
            }
            return c;
        }

        public int DoneProjects()
        {
            int c = 0;
            for (int i = 0; i < Catalog.Projects.Count; i++)
            {
                bool d;
                if (State.Projects.TryGetValue(Catalog.Projects[i].Id, out d) && d) c++;
            }
            return c;
        }

        public static string TodayKey()
        {
            return DateTime.Today.ToString("yyyy-MM-dd");
        }

        public DailyLog EnsureLogForDate(DateTime date)
        {
            string key = date.ToString("yyyy-MM-dd");
            DailyLog log;
            if (State.DailyLogs.TryGetValue(key, out log) && log != null)
            {
                if (log.Tasks == null) log.Tasks = new List<DailyTask>();
                if (log.Note == null) log.Note = "";
                return log;
            }
            if (date.Date == DateTime.Today)
            {
                log = BuildDefaultTodayLog();
                CarryForwardTasksFromPreviousDays(date, log);
                State.DailyLogs[key] = log;
                try { WriteStateAtomic(_json.Serialize(State)); } catch { }
                return log;
            }
            log = new DailyLog();
            State.DailyLogs[key] = log;
            return log;
        }

        public DailyLog EnsureTodayLog()
        {
            return EnsureLogForDate(DateTime.Today);
        }

        public DayExtras GetDayExtras(WeekDef wk, int dayIdx)
        {
            DayExtras ex = new DayExtras();
            bool isSat = (dayIdx == 5);
            bool isSun = (dayIdx == 6);
            ex.LabSlot = isSat ? "20:00–22:30 (2.5h Sprint)" : (isSun ? "09:00–10:00 (Mock / Drill)" : "09:00–09:45 (45m Lab)");
            ex.RevSlot = isSun ? "08:00–09:00 (D+7 / D+30)" : (isSat ? "22:30–23:00 (Kill-Switch)" : "09:45–10:00 (15m D+1)");
            ex.RevUrl = "app:recap";
            ex.RevQuizUrl = "app:qa";

            if (wk.Id == "W01")
            {
                bool hwOk = IsTopicUnlocked("hardware");
                bool netOk = IsTopicUnlocked("networking");
                ex.LabUrl = "app:labs";
                ex.RevQuizUrl = "app:qa:" + ((dayIdx <= 1 || !netOk) ? "hardware" : "networking");
                if (dayIdx == 0)
                {
                    if (hwOk)
                    {
                        ex.LabUrl = "app:lab:w1_1";
                        ex.LabTitle = "W01 Lab 1.1 · Hardware Inspection";
                        ex.LabTask = "Run lscpu, free -h, vmstat 1 5, lsblk & numactl inside WSL2 Ubuntu.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Hardware & RAID Lab";
                        ex.LabTask = "Start or complete Hardware & RAID videos first to unlock Labs 1.1–1.3 & 1.6.";
                    }
                    ex.RevTitle = "D+1 Recall · CPU & ECC";
                    ex.RevTask = "Answer aloud: vCPU vs physical core, Optimize CPUs & SECDED ECC RAM.";
                    ex.EngPrompt = "Explain in English (60s): 'Why does 1 vCPU on AWS x86 differ from Graviton ARM?'";
                }
                else if (dayIdx == 1)
                {
                    if (hwOk)
                    {
                        ex.LabUrl = "app:lab:w1_2";
                        ex.LabTitle = "W01 Lab 1.2 · fio IOPS vs Throughput";
                        ex.LabTask = "Run 4KB random read vs 1MB sequential read in /tmp/lab-w01 & compare latency.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Storage IOPS Lab";
                        ex.LabTask = "Start or complete Hardware & RAID videos first to unlock Lab 1.2.";
                    }
                    ex.RevTitle = "D+1 Recall · Swap, NUMA & GPT";
                    ex.RevTask = "Explain OOMKilled (exit 137), NUMA remote access & UEFI/GPT vs BIOS/MBR.";
                    ex.EngPrompt = "Explain in English (60s): 'How does Linux handle memory pressure before killing a process?'";
                }
                else if (dayIdx == 2)
                {
                    if (hwOk && netOk)
                    {
                        ex.LabUrl = "app:lab:w1_5";
                        ex.LabTitle = "W01 Lab 1.3 & 1.5 · RAID + Net/TLS Trace";
                        ex.LabTask = "Run safe loop-file RAID check (or read /proc/mdstat) + ip, ss -tulpn, dig, curl timings & TLS 1.3 check.";
                    }
                    else if (hwOk)
                    {
                        ex.LabUrl = "app:lab:w1_3";
                        ex.LabTitle = "W01 Lab 1.3 · Safe Loop-File RAID 1 (mdadm)";
                        ex.LabTask = "Hardware & RAID lab only (Networking Lab 1.5 unlocks once you start/complete Networking & CIDR).";
                    }
                    else if (netOk)
                    {
                        ex.LabUrl = "app:lab:w1_5";
                        ex.LabTitle = "W01 Lab 1.5 · Net & TLS 1.3 Trace";
                        ex.LabTask = "Networking lab only (Hardware RAID Lab 1.3 unlocks once you start/complete Hardware & RAID).";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Hardware / Networking Labs";
                        ex.LabTask = "Start or complete Hardware & RAID or Networking & CIDR to unlock today's labs.";
                    }
                    ex.RevTitle = netOk ? "D+1 Recall · IOPS, RAID & OSI" : "D+1 Recall · IOPS & RAID";
                    ex.RevTask = netOk ? "Explain IOPS vs MB/s, RAID 0/1/5/10 write penalty & OSI L2 vs L3 vs L4 vs L7 (3 Q&As cold!)." : "Explain IOPS vs MB/s & RAID 0/1/5/10 write penalty (3 Hardware Q&As cold!).";
                    ex.EngPrompt = "Explain in English (60s): 'Why can a DB choke on latency when disk MB/s throughput looks fine?'";
                }
                else if (dayIdx == 3)
                {
                    if (netOk)
                    {
                        ex.LabUrl = "app:lab:w1_4";
                        ex.LabTitle = "W01 Lab 1.4 · Python CIDR Verifier";
                        ex.LabTask = "Run ipcalc + Python ipaddress script to split 10.10.0.0/16 w/ AWS/Azure -5 reserved IPs.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Networking & CIDR Lab 1.4";
                        ex.LabTask = "Unlocks once you start/complete Networking & CIDR (meanwhile practice Hardware Labs 1.1–1.3).";
                    }
                    ex.RevTitle = "D+1 Recall · Subnetting & TCP/UDP";
                    ex.RevTask = "Calculate usable IPs in /24, /26, /28 cold + explain TCP 3-way handshake vs UDP.";
                    ex.EngPrompt = "Explain in English (60s): 'Walk through what happens during curl https://api.example.com.'";
                }
                else if (dayIdx == 4)
                {
                    if (netOk)
                    {
                        ex.LabUrl = "app:lab:w1_5";
                        ex.LabTitle = "W01 Lab · DNS, DHCP & NAT Trace";
                        ex.LabTask = "Run dig +trace, inspect default gateway/routes (ip route) & test HTTP status codes with curl -v.";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · Networking Lab 1.5 (DNS/NAT)";
                        ex.LabTask = "Unlocks once you start/complete Networking & CIDR (zero unfinished-topic labs shown).";
                    }
                    ex.RevTitle = "D+1 Recall · NAT, VLAN, DNS & NTP";
                    ex.RevTask = "Explain SNAT/DNAT/PAT, DHCP DORA, A vs CNAME vs ALIAS records & DNS TTL traps.";
                    ex.EngPrompt = "Explain in English (60s): 'What is the difference between SNAT, DNAT, and PAT in cloud VPCs?'";
                }
                else if (dayIdx == 5)
                {
                    if (netOk)
                    {
                        ex.LabUrl = "app:lab:w1_6";
                        ex.LabTitle = "W01 Build Sprint & Lab 1.6 Cleanup";
                        ex.LabTask = "Design 2-AZ VPC CIDR on paper (0 overlap), run openssl TLS 1.3 check, then run W01 cleanup!";
                    }
                    else if (hwOk)
                    {
                        ex.LabUrl = "app:lab:w1_6";
                        ex.LabTitle = "W01 Lab 1.6 · Hardware & RAID Cleanup";
                        ex.LabTask = "Clean up /tmp/lab-w01 fio & RAID loop files (Networking VPC CIDR sprint unlocks with Networking).";
                    }
                    else
                    {
                        ex.LabTitle = "Locked · W01 Build & Cleanup";
                        ex.LabTask = "Start/complete Hardware & RAID or Networking & CIDR to unlock W01 labs.";
                    }
                    ex.RevTitle = "Saturday Audit · 502/503/504 & mTLS";
                    ex.RevTask = "Confirm /tmp/lab-w01 is removed + answer HTTP 502 vs 503 vs 504 & mTLS aloud.";
                    ex.EngPrompt = "Explain in English (60s): 'How do you troubleshoot a sudden HTTP 504 Gateway Timeout?'";
                }
                else
                {
                    if (netOk)
                    {
                        ex.LabUrl = "app:lab:w1_4";
                        ex.LabTitle = "W01 Exit Drill · Paper CIDR Split Cold";
                        ex.LabTask = "Zero AI: split 10.10.0.0/16 into 2 pub /24, 2 app /22, 2 DB /24 + verify usable counts.";
                    }
                    else
                    {
                        ex.LabUrl = "app:lab:w1_1";
                        ex.LabTitle = "W01 Drill · Hardware & RAID Check Cold";
                        ex.LabTask = "Zero AI: explain RAID 0/1/5/10, IOPS vs throughput & ECC/NUMA (CIDR drill unlocks w/ Networking).";
                    }
                    ex.RevTitle = "Sunday D+7 Spiral + 22-Q&A Bank";
                    ex.RevTask = "30m Technical Q&A (unlocked topics only) + 30m cold trace + update W01 Scorecard!";
                    ex.EngPrompt = "Give a 90s English weekly summary: what clicked in W01 & what feels weakest.";
                }
                return ex;
            }

            if (wk.Id == "W02")
            {
                ex.LabUrl = dayIdx == 0 ? "app:lab:w2_1" : (dayIdx == 1 ? "app:lab:w2_2" : (dayIdx == 2 ? "app:lab:w2_3" : (dayIdx == 3 ? "app:lab:w2_4" : (dayIdx == 4 ? "app:lab:w2_5" : "app:lab:w2_6"))));
            }
            else if (wk.Id == "W03")
            {
                ex.LabUrl = dayIdx == 0 ? "app:lab:w3_1" : (dayIdx == 1 ? "app:lab:w3_2" : (dayIdx == 2 ? "app:lab:w3_3" : (dayIdx == 3 ? "app:lab:w3_5" : (dayIdx == 4 ? "app:lab:w3_6" : (dayIdx == 5 ? "app:lab:w3_8" : "app:lab:c_1")))));
            }
            else
            {
                ex.LabUrl = Catalog.WebBase + "detail.html?week=" + wk.Id + "#checks";
            }

            ex.LabTitle = wk.Id + " Hands-On Lab (" + (isSat ? "Build Sprint" : (isSun ? "Mock / Break-Fix" : "Daily CLI")) + ")";
            ex.LabTask = isSat ? ("Complete " + wk.Gate + " & tear down any cloud resources ($0 bill!).")
                : (isSun ? ("30m blank-file drill from Recap Plan + verify " + wk.Gate + ".")
                : ("Type every command from today's " + wk.Id + " module (no copy-paste!) & commit notes."));
            ex.RevTitle = isSun ? "Sunday D+7 & D+30 Spiral Recap" : (isSat ? "Nightly $0 Teardown & Sanity Check" : "D+1 Daily Active Recall");
            ex.RevTask = isSun ? "Open Spaced Recap Plan: 30m Q&A (4 wks ago) + 30m blank-file drill + Scorecard."
                : (isSat ? "Verify zero idle cloud resources + review top 3 gotchas from this week."
                : "Close notes and explain 3 concepts from yesterday aloud without peeking.");
            ex.EngPrompt = "Explain today's main " + wk.Id + " concept aloud in English (60s, clear & simple structure).";
            return ex;
        }

        public int EnglishStreak()
        {
            int streak = 0;
            DateTime d = DateTime.Today;
            for (int i = 0; i < 365; i++)
            {
                string k = d.ToString("yyyy-MM-dd");
                DailyLog log;
                if (State.DailyLogs.TryGetValue(k, out log) && log != null && log.EnglishDone)
                {
                    streak++;
                    d = d.AddDays(-1);
                }
                else
                {
                    if (i == 0) { d = d.AddDays(-1); continue; }
                    break;
                }
            }
            return streak;
        }

        private DailyLog BuildDefaultTodayLog()
        {
            DailyLog log = new DailyLog();
            WeekDef wk = CurrentWeek();
            DayOfWeek dow = DateTime.Today.DayOfWeek;
            if (dow == DayOfWeek.Saturday)
            {
                log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–10:00", Text = "Morning Build Sprint: " + wk.Title });
                log.Tasks.Add(new DailyTask { Id = "t2", Slot = "20:00–22:30", Text = "Evening Hands-On Lab & Git Push (" + wk.Gate + ")" });
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "22:30–23:00", Text = "Cloud $0 Kill-Switch & Local Lab Cleanup" });
            }
            else if (dow == DayOfWeek.Sunday)
            {
                log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–09:00", Text = "D+7 / D+30 Spaced Recap (30m Q&A + 30m Blank-File Drill)" });
                log.Tasks.Add(new DailyTask { Id = "t2", Slot = "09:00–10:00", Text = "Break-Fix / Timed Mock Drill (" + wk.Id + ")" });
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "20:00–22:15", Text = "Weak-Spot Review & 22-Q&A Interview Snap Check" });
                log.Tasks.Add(new DailyTask { Id = "t4", Slot = "22:15–23:00", Text = "Weekly Scorecard, Update Tracker & Set Monday Goal" });
            }
            else
            {
                if (wk.Id == "W01" && InProgressSkills() > 0)
                {
                    log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–08:20", Text = "Finish Hardware & RAID last 2 videos (IOPS 13:07 + RAID 4:19)" });
                    log.Tasks.Add(new DailyTask { Id = "t2", Slot = "08:20–09:00", Text = "Start Networking & CIDR videos (Messer N10-009 zero-overlap)" });
                }
                else
                {
                    log.Tasks.Add(new DailyTask { Id = "t1", Slot = "08:00–09:00", Text = "Watch today's scoped video module (" + wk.Id + ": " + wk.Title + ")" });
                }
                log.Tasks.Add(new DailyTask { Id = "t3", Slot = "09:00–09:45", Text = "Hands-on lab — type every command & run cleanup" });
                log.Tasks.Add(new DailyTask { Id = "t4", Slot = "09:45–10:00", Text = "D+1 Active Recall (close notes, answer 3 Q&As aloud) & log notes" });
            }
            return log;
        }

        private void CarryForwardTasksFromPreviousDays(DateTime today, DailyLog todayLog)
        {
            if (State.DailyLogs == null || todayLog == null) return;
            if (todayLog.Tasks == null) todayLog.Tasks = new List<DailyTask>();
            HashSet<string> existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < todayLog.Tasks.Count; i++)
            {
                string norm = Regex.Replace(todayLog.Tasks[i].Text ?? "", @"^\[Carried[^\]]*\]\s*", "").Trim();
                existing.Add(norm);
            }

            // Look back up to 7 days for unfinished tasks — nothing is skipped!
            for (int back = 1; back <= 7; back++)
            {
                DateTime prev = today.AddDays(-back);
                string pk = prev.ToString("yyyy-MM-dd");
                DailyLog pLog;
                if (!State.DailyLogs.TryGetValue(pk, out pLog) || pLog == null || pLog.Tasks == null) continue;
                int added = 0;
                for (int i = 0; i < pLog.Tasks.Count; i++)
                {
                    DailyTask pt = pLog.Tasks[i];
                    if (pt.Done || string.IsNullOrWhiteSpace(pt.Text)) continue;
                    string clean = Regex.Replace(pt.Text, @"^\[Carried[^\]]*\]\s*", "").Trim();
                    if (existing.Contains(clean)) continue;
                    existing.Add(clean);
                    todayLog.Tasks.Insert(added++, new DailyTask
                    {
                        Id = "cf_" + pk + "_" + pt.Id,
                        Slot = "Carry-Over",
                        Text = "[Carried " + prev.ToString("MM/dd") + "] " + clean,
                        Done = false
                    });
                }
                if (added > 0) break; // Pull unfinished tasks from most recent incomplete day (avoids snowballing duplicates)
            }
        }

        public List<VideoItem> GetCarryOverVideos(WeekDef wk, int dayIdx)
        {
            List<VideoItem> carried = new List<VideoItem>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string dummy;

            // Include unwatched videos from earlier days of the current week
            for (int d = 0; d < dayIdx; d++)
            {
                List<VideoItem> earlier = GetVideosForDay(wk, d, out dummy);
                for (int i = 0; i < earlier.Count; i++)
                {
                    VideoItem v = earlier[i];
                    if (!IsVideoWatched(v) && seen.Add(v.Url)) carried.Add(v);
                }
            }

            // Include unwatched videos from any earlier weeks (only for topics already scheduled before wk)
            int wkIdx = Catalog.Weeks.FindIndex(w => w.Id == wk.Id);
            for (int w = 0; w < wkIdx; w++)
            {
                WeekDef pw = Catalog.Weeks[w];
                for (int d = 0; d < 7; d++)
                {
                    List<VideoItem> earlier = GetVideosForDay(pw, d, out dummy);
                    for (int i = 0; i < earlier.Count; i++)
                    {
                        VideoItem v = earlier[i];
                        if (!IsVideoWatched(v) && seen.Add(v.Url)) carried.Add(v);
                    }
                }
            }
            return carried;
        }

        public List<string> GetYesterdayOpenPillars(out string yestLabel)
        {
            List<string> open = new List<string>();
            DateTime y = DateTime.Today.AddDays(-1);
            yestLabel = y.ToString("ddd MMM dd");
            DailyLog yLog;
            if (State.DailyLogs == null || !State.DailyLogs.TryGetValue(y.ToString("yyyy-MM-dd"), out yLog) || yLog == null)
                return open;
            if (!yLog.LabDone) open.Add("Hands-On Lab");
            if (!yLog.RevDone) open.Add("Revision / Recall");
            if (!yLog.EnglishDone) open.Add("English & Speaking");
            return open;
        }

        public List<VideoItem> GetVideosForDay(WeekDef wk, int dayIdx, out string dayFocus)
        {
            List<VideoItem> outList = new List<VideoItem>();
            string[] names = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            string dName = (dayIdx >= 0 && dayIdx < 7) ? names[dayIdx] : "Today";

            // Exact curated day-by-day plan for W01 (Hardware & Networking)
            if (wk.Id == "W01")
            {
                List<VideoItem> hw = Repo.VideosByTopic.ContainsKey("hardware") ? Repo.VideosByTopic["hardware"] : new List<VideoItem>();
                List<VideoItem> net = Repo.VideosByTopic.ContainsKey("networking") ? Repo.VideosByTopic["networking"] : new List<VideoItem>();
                if (dayIdx == 0) { dayFocus = "Hardware #1–#5 · A+ 220-1201, Hyper-Threading, vCPU, Cache & ECC"; AddRange(outList, hw, 1, 5); return outList; }
                if (dayIdx == 1) { dayFocus = "Hardware #6–#9 · Swap/OOM, NUMA, UEFI/GPT & NVMe vs SATA vs HDD"; AddRange(outList, hw, 6, 9); return outList; }
                if (dayIdx == 2) { dayFocus = "Finish Hardware (17m 26s) + Start Networking (OSI, Devices, Ports)"; AddRange(outList, hw, 10, 11); AddRange(outList, net, 2, 4); return outList; }
                if (dayIdx == 3) { dayFocus = "Subnetting & TCP/UDP Deep Dive + Python CIDR Verifier Lab"; AddRange(outList, net, 5, 6); return outList; }
                if (dayIdx == 4) { dayFocus = "Core Cloud Services: NAT, VLANs, DHCP, DNS & Time Sync"; AddRange(outList, net, 7, 12); return outList; }
                if (dayIdx == 5) { dayFocus = "HTTP/1/2/3, 502/504, TLS 1.3, mTLS, CLI Tools + Full W01 Cleanup"; AddRange(outList, net, 13, 17); return outList; }
                dayFocus = "NetworkChuck Visual Subnetting Recap + D+7 Recall + Paper CIDR Drill";
                AddRange(outList, net, 1, 1);
                return outList;
            }

            // Automatic distribution across Mon–Sun for W02–W48
            List<VideoItem> pool = new List<VideoItem>();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (sk.WeekIds.Contains(wk.Id) && Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    pool.AddRange(Repo.VideosByTopic[sk.Slug]);
                }
            }
            if (pool.Count == 0)
            {
                dayFocus = dName + " · Execution, Mock & Lab Review (" + wk.Title + ")";
                return outList;
            }
            for (int i = 0; i < pool.Count; i++)
            {
                if (i % 7 == dayIdx) outList.Add(pool[i]);
            }
            dayFocus = dName + " · " + wk.Id + " Scheduled Queue (" + outList.Count + " of " + pool.Count + " links)";
            return outList;
        }

        private static void AddRange(List<VideoItem> dst, List<VideoItem> src, int from1Based, int to1Based)
        {
            for (int i = from1Based - 1; i <= to1Based - 1; i++)
            {
                if (i >= 0 && i < src.Count) dst.Add(src[i]);
            }
        }

        public static int TodayDayIndex(WeekDef wk)
        {
            DateTime start = DateTime.Parse(wk.StartIso);
            int idx = (int)(DateTime.Today - start).TotalDays;
            if (idx < 0) return 0;
            if (idx > 6) return 6;
            return idx;
        }

        public int TotalQaCount()
        {
            int c = 0;
            foreach (KeyValuePair<string, List<QaItem>> kv in Repo.QaByTopic) c += kv.Value.Count;
            return c;
        }

        public int MasteredQaCount()
        {
            int c = 0;
            foreach (KeyValuePair<string, List<QaItem>> kv in Repo.QaByTopic)
            {
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    bool d;
                    if (State.MasteredQAs.TryGetValue(kv.Value[i].Key, out d) && d) c++;
                }
            }
            return c;
        }

        public bool IsQaMastered(QaItem q)
        {
            bool d;
            return State.MasteredQAs.TryGetValue(q.Key, out d) && d;
        }

        public void ToggleQa(QaItem q)
        {
            State.MasteredQAs[q.Key] = !IsQaMastered(q);
            SaveState();
        }

        public QaReviewMeta GetQaReview(QaItem q)
        {
            if (q == null || State.QaReviews == null) return null;
            QaReviewMeta m;
            return State.QaReviews.TryGetValue(q.Key, out m) ? m : null;
        }

        public bool IsQaDue(QaItem q)
        {
            QaReviewMeta m = GetQaReview(q);
            if (m == null) return false;
            if (m.Rating == "again") return true;
            if (string.IsNullOrEmpty(m.NextDue)) return false;
            string todayIso = DateTime.Today.ToString("yyyy-MM-dd");
            return string.Compare(m.NextDue, todayIso, StringComparison.Ordinal) <= 0;
        }

        public void RateQa(QaItem q, string rating)
        {
            if (q == null) return;
            if (State.QaReviews == null) State.QaReviews = new Dictionary<string, QaReviewMeta>();
            QaReviewMeta m = GetQaReview(q) ?? new QaReviewMeta();
            string r = (rating ?? "good").ToLowerInvariant();
            int days;
            if (r == "again")
            {
                m.Rating = "again";
                m.MissCount++;
                m.Reps = 0;
                days = 1;
                State.MasteredQAs[q.Key] = false;
            }
            else if (r == "easy")
            {
                m.Rating = "easy";
                m.Reps += 2;
                days = m.Reps <= 2 ? 14 : 30;
                State.MasteredQAs[q.Key] = true;
            }
            else
            {
                m.Rating = "good";
                m.Reps += 1;
                days = m.Reps == 1 ? 3 : (m.Reps == 2 ? 7 : 14);
                State.MasteredQAs[q.Key] = true;
            }
            m.NextDue = DateTime.Today.AddDays(days).ToString("yyyy-MM-dd");
            State.QaReviews[q.Key] = m;
            SaveState();
        }

        public int DueQaCount(bool unlockedOnly)
        {
            int cnt = 0;
            List<string> unlocked = unlockedOnly ? GetUnlockedQaTopics() : null;
            foreach (KeyValuePair<string, List<QaItem>> kv in Repo.QaByTopic)
            {
                if (unlockedOnly && !unlocked.Contains(kv.Key)) continue;
                List<QaItem> list = kv.Value;
                for (int i = 0; i < list.Count; i++) if (IsQaDue(list[i])) cnt++;
            }
            return cnt;
        }

        public bool IsTopicUnlocked(string slug)
        {
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!string.Equals(sk.Slug, slug, StringComparison.OrdinalIgnoreCase)) continue;
                string lbl;
                string st = GetSkillState(sk, out lbl);
                if (st == "done" || st == "in-progress") return true;
                if (Repo.VideosByTopic.ContainsKey(sk.Slug))
                {
                    List<VideoItem> vids = Repo.VideosByTopic[sk.Slug];
                    for (int v = 0; v < vids.Count; v++)
                    {
                        if (IsVideoWatched(vids[v])) return true;
                    }
                }
                return false;
            }
            return false;
        }

        public List<string> GetUnlockedQaTopics()
        {
            List<string> unlocked = new List<string>();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!Repo.QaByTopic.ContainsKey(sk.Slug)) continue;
                if (IsTopicUnlocked(sk.Slug)) unlocked.Add(sk.Slug);
            }
            return unlocked;
        }

        public List<QaItem> GetTodaySnapQuestions(WeekDef wk, int dayIdx, int count)
        {
            // Smart SM-2 priority: (1) Due / Weak ('Again') highest-miss first -> (2) Unmastered -> (3) Rotational fallback!
            List<string> unlocked = GetUnlockedQaTopics();
            List<QaItem> pool = new List<QaItem>();
            for (int i = 0; i < unlocked.Count; i++)
            {
                if (Repo.QaByTopic.ContainsKey(unlocked[i]))
                    pool.AddRange(Repo.QaByTopic[unlocked[i]]);
            }
            List<QaItem> res = new List<QaItem>();
            if (pool.Count == 0) return res;

            List<QaItem> due = new List<QaItem>();
            List<QaItem> unmastered = new List<QaItem>();
            List<QaItem> mastered = new List<QaItem>();
            for (int i = 0; i < pool.Count; i++)
            {
                QaItem q = pool[i];
                if (IsQaDue(q)) due.Add(q);
                else if (!IsQaMastered(q)) unmastered.Add(q);
                else mastered.Add(q);
            }
            due.Sort(delegate(QaItem a, QaItem b)
            {
                QaReviewMeta ma = GetQaReview(a);
                QaReviewMeta mb = GetQaReview(b);
                int missCmp = (mb != null ? mb.MissCount : 0).CompareTo(ma != null ? ma.MissCount : 0);
                if (missCmp != 0) return missCmp;
                return string.Compare(ma != null ? ma.NextDue : "", mb != null ? mb.NextDue : "", StringComparison.Ordinal);
            });

            for (int i = 0; i < due.Count && res.Count < count; i++) res.Add(due[i]);
            if (res.Count < count && unmastered.Count > 0)
            {
                int start = (dayIdx * count) % unmastered.Count;
                for (int i = 0; i < unmastered.Count && res.Count < count; i++)
                    res.Add(unmastered[(start + i) % unmastered.Count]);
            }
            if (res.Count < count && mastered.Count > 0)
            {
                int start = (dayIdx * count) % mastered.Count;
                for (int i = 0; i < mastered.Count && res.Count < count; i++)
                    res.Add(mastered[(start + i) % mastered.Count]);
            }
            return res;
        }

        public bool IsVideoWatched(VideoItem v)
        {
            bool d;
            return State.WatchedVideos.TryGetValue(v.Url, out d) && d;
        }

        public void ToggleVideo(VideoItem v)
        {
            State.WatchedVideos[v.Url] = !IsVideoWatched(v);
            SaveState();
        }

        public VideoItem NextUnwatchedVideoToday()
        {
            WeekDef wk = CurrentWeek();
            string dummy;
            int todayIdx = TodayDayIndex(wk);
            // Zero-skip: surface oldest carried-over unwatched video FIRST!
            List<VideoItem> carried = GetCarryOverVideos(wk, todayIdx);
            if (carried.Count > 0) return carried[0];
            List<VideoItem> list = GetVideosForDay(wk, todayIdx, out dummy);
            for (int i = 0; i < list.Count; i++)
            {
                if (!IsVideoWatched(list[i])) return list[i];
            }
            return null;
        }

        public void GetTodayCounts(out int done, out int total)
        {
            DailyLog log = EnsureTodayLog();
            WeekDef wk = CurrentWeek();
            string dummy;
            int tIdx = TodayDayIndex(wk);
            List<VideoItem> vids = GetVideosForDay(wk, tIdx, out dummy);
            List<VideoItem> carried = GetCarryOverVideos(wk, tIdx);
            total = vids.Count + carried.Count + 3 + log.Tasks.Count; // Videos + Carry-Over + Lab + Revision + English + Tasks
            done = 0;
            for (int i = 0; i < vids.Count; i++) if (IsVideoWatched(vids[i])) done++;
            if (log.LabDone) done++;
            if (log.RevDone) done++;
            if (log.EnglishDone) done++;
            for (int i = 0; i < log.Tasks.Count; i++) if (log.Tasks[i].Done) done++;
        }

        public int DailyStreak()
        {
            int streak = 0;
            DateTime d = DateTime.Today;
            for (int i = 0; i < 365; i++)
            {
                string k = d.ToString("yyyy-MM-dd");
                DailyLog log;
                bool active = State.DailyLogs.TryGetValue(k, out log) && log != null && (
                    log.LabDone || log.RevDone || log.EnglishDone ||
                    (log.Tasks != null && log.Tasks.Any(t => t.Done))
                );
                if (active)
                {
                    streak++;
                    d = d.AddDays(-1);
                }
                else
                {
                    if (i == 0) { d = d.AddDays(-1); continue; }
                    break;
                }
            }
            return streak;
        }

        public WeekDef CurrentWeek()
        {
            DateTime today = DateTime.Today;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                DateTime e = DateTime.Parse(Catalog.Weeks[i].EndIso);
                if (today <= e) return Catalog.Weeks[i];
            }
            return Catalog.Weeks[Catalog.Weeks.Count - 1];
        }

        public static string StudySlotStatus(out bool inSlot)
        {
            DateTime now = DateTime.Now;
            bool isWeekend = (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday);
            int mins = now.Hour * 60 + now.Minute;
            if (mins >= 8 * 60 && mins < 10 * 60)
            {
                inSlot = true;
                return "IN STUDY SLOT · Morning (08:00–10:00)";
            }
            if (isWeekend && mins >= 20 * 60 && mins < 23 * 60)
            {
                inSlot = true;
                return "IN STUDY SLOT · Weekend (20:00–23:00)";
            }
            inSlot = false;
            if (mins < 8 * 60) return "Next slot: Today 08:00 AM";
            if (isWeekend && mins < 20 * 60) return "Next slot: Today 08:00 PM";
            return "Next slot: Tomorrow 08:00 AM";
        }

        public static int DaysUntil(string isoDate)
        {
            DateTime target = DateTime.Parse(isoDate);
            return (int)Math.Ceiling((target - DateTime.Today).TotalDays);
        }

        public static void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
        }

        public static string StartupShortcutPath()
        {
            return IOPath.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "DevOps2027Widget.lnk");
        }

        public static bool IsAutoStartEnabled()
        {
            return File.Exists(StartupShortcutPath());
        }

        public static void SetAutoStart(bool enable)
        {
            string lnk = StartupShortcutPath();
            if (!enable)
            {
                if (File.Exists(lnk)) File.Delete(lnk);
                return;
            }
            string exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(t);
            object sc = t.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
            sc.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { exe });
            sc.GetType().InvokeMember("Arguments", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "--widget" });
            sc.GetType().InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { IOPath.GetDirectoryName(exe) });
            sc.GetType().InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, sc, new object[] { "DevOps 2027 Desktop Widget" });
            sc.GetType().InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, sc, null);
        }
    }

    public class WidgetWindow : Window
    {
        private readonly TrackerEngine _eng;
        private readonly AppHost _host;
        private readonly StackPanel _body;
        private Border _outer;
        private Button _pinBtn;
        private TextBlock _slotTimerTxt;
        private Button _timerMiniBtn;

        public WidgetWindow(TrackerEngine eng, AppHost host)
        {
            _eng = eng;
            _host = host;

            Title = "DevOps 2027 Widget";
            SizeToContent = SizeToContent.WidthAndHeight;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = System.Windows.Media.Brushes.Transparent;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Topmost = _eng.State.WidgetTopmost;

            Border outer = new Border();
            _outer = outer;
            outer.Width = 316;
            outer.Margin = new Thickness(12);
            outer.CornerRadius = new CornerRadius(15);
            outer.Background = Theme.BrushArgb(244, 10, 15, 26);
            outer.BorderBrush = Theme.BorderStrong;
            outer.BorderThickness = new Thickness(1);
            outer.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 22, ShadowDepth = 5, Opacity = 0.62 };
            ApplyScale();
            outer.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { DragMove(); } catch { }
                    _eng.State.WidgetLeft = Left;
                    _eng.State.WidgetTop = Top;
                    _eng.SaveStateQuiet();
                }
            };

            StackPanel wrap = new StackPanel();
            Border topStrip = new Border { Height = 3, CornerRadius = new CornerRadius(14, 14, 0, 0), Background = Theme.AccentGradient(), Margin = new Thickness(0) };
            wrap.Children.Add(topStrip);

            _body = new StackPanel { Margin = new Thickness(14, 11, 14, 13) };
            wrap.Children.Add(_body);
            outer.Child = wrap;
            Content = outer;

            Loaded += delegate
            {
                Rect work = SystemParameters.WorkArea;
                double w = ActualWidth > 0 ? ActualWidth : 380;
                if (_eng.State.WidgetLeft >= 0 && _eng.State.WidgetTop >= 0 &&
                    _eng.State.WidgetLeft < work.Right - 60 && _eng.State.WidgetTop < work.Bottom - 60)
                {
                    Left = _eng.State.WidgetLeft;
                    Top = _eng.State.WidgetTop;
                }
                else
                {
                    Left = work.Right - w - 16;
                    Top = work.Top + 16;
                }
            };

            Render();
        }

        public void ApplyScale()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.20;
            double ws = Math.Min(1.36, Math.Max(0.95, s * 0.95));
            if (_outer != null) _outer.LayoutTransform = new ScaleTransform(ws, ws);
        }

        public void UpdateTimerText()
        {
            if (_slotTimerTxt == null) return;
            bool inSlot;
            string slotText = TrackerEngine.StudySlotStatus(out inSlot);
            if (_host.TimerRunning)
            {
                _slotTimerTxt.Text = "● " + _host.TimerText + " · " + _host.TimerLabel;
                _slotTimerTxt.Foreground = Theme.Warn;
            }
            else
            {
                _slotTimerTxt.Text = (inSlot ? "● " : "○ ") + slotText;
                _slotTimerTxt.Foreground = inSlot ? Theme.Green : Theme.Muted;
            }
            if (_timerMiniBtn != null)
            {
                _timerMiniBtn.Content = _host.TimerRunning ? ("⏸ " + _host.TimerText) : ("▶ " + _host.TimerText);
                _timerMiniBtn.Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText;
                _timerMiniBtn.BorderBrush = _host.TimerRunning ? Theme.Warn : Theme.Border;
            }
        }

        public void Render()
        {
            _body.Children.Clear();
            WeekDef wk = _eng.CurrentWeek();
            bool inSlot;
            string slotText = TrackerEngine.StudySlotStatus(out inSlot);

            // Top bar
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Ellipse dot = new Ellipse { Width = 7, Height = 7, Fill = inSlot ? Theme.Green : Theme.Sky, Margin = new Thickness(0, 0, 7, 0) };
            TextBlock ttl = new TextBlock { Text = "DEVOPS 2027 · " + wk.Id, FontFamily = Theme.Font, FontSize = 11, FontWeight = FontWeights.ExtraBold, Foreground = Theme.BlueText };
            titleRow.Children.Add(dot);
            titleRow.Children.Add(ttl);
            Grid.SetColumn(titleRow, 0);
            top.Children.Add(titleRow);

            StackPanel ctrls = new StackPanel { Orientation = Orientation.Horizontal };
            _pinBtn = Theme.ActionButton(Topmost ? "Pinned" : "Pin",
                Topmost ? Theme.BlueBg : Theme.PanelSoft,
                Topmost ? Theme.BlueBorder : Theme.Border,
                Topmost ? Theme.BlueText : Theme.Muted, 7, 2, 9.5);
            _pinBtn.Margin = new Thickness(0, 0, 4, 0);
            _pinBtn.Click += delegate
            {
                Topmost = !Topmost;
                _eng.State.WidgetTopmost = Topmost;
                _eng.SaveState();
                Render();
            };
            Button hideBtn = Theme.ActionButton("—", Theme.PanelSoft, Theme.Border, Theme.Muted, 7, 2, 9.5);
            hideBtn.Click += delegate { Hide(); };
            ctrls.Children.Add(_pinBtn);
            ctrls.Children.Add(hideBtn);
            Grid.SetColumn(ctrls, 1);
            top.Children.Add(ctrls);
            _body.Children.Add(top);

            // Live study slot line + zero-flicker timer toggle row
            Grid slotRow = new Grid { Margin = new Thickness(0, 6, 0, 7) };
            slotRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            slotRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _slotTimerTxt = new TextBlock
            {
                Text = _host.TimerRunning ? ("● " + _host.TimerText + " · " + _host.TimerLabel) : ((inSlot ? "● " : "○ ") + slotText),
                FontFamily = Theme.Font,
                FontSize = 10,
                Foreground = _host.TimerRunning ? Theme.Warn : (inSlot ? Theme.Green : Theme.Muted),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            slotRow.Children.Add(_slotTimerTxt);
            _timerMiniBtn = Theme.ActionButton(_host.TimerRunning ? ("⏸ " + _host.TimerText) : ("▶ " + _host.TimerText),
                _host.TimerRunning ? Theme.WarnBg : Theme.PanelSoft,
                _host.TimerRunning ? Theme.Warn : Theme.Border,
                _host.TimerRunning ? Theme.Warn : Theme.BlueText, 6, 2, 9.5);
            _timerMiniBtn.ToolTip = "Start / pause focus timer";
            _timerMiniBtn.Click += delegate { _host.ToggleTimer(); UpdateTimerText(); };
            Grid.SetColumn(_timerMiniBtn, 1);
            slotRow.Children.Add(_timerMiniBtn);
            _body.Children.Add(slotRow);

            // Active skill pill(s) + live Pace status pill
            PaceReport wPace = _eng.CurrentPace();
            WrapPanel pills = new WrapPanel { Margin = new Thickness(0, 0, 0, 9) };
            Border pacePill = Theme.Pill(
                wPace.DelayedCount > 0 ? ("▲ " + wPace.DelayedCount + " delayed") : "● On Track",
                PaceEngine.LevelBg(wPace.Overall), PaceEngine.LevelColor(wPace.Overall), PaceEngine.LevelFg(wPace.Overall), 9.5);
            pacePill.Margin = new Thickness(0, 0, 5, 4);
            pacePill.Cursor = Cursors.Hand;
            pacePill.ToolTip = wPace.Headline + " (click to open Pace & Alerts)";
            pacePill.MouseLeftButtonUp += delegate { _host.ShowDashboardTab("pace"); };
            pills.Children.Add(pacePill);
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!sk.WeekIds.Contains(wk.Id)) continue;
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                string txt = sk.Name + (!string.IsNullOrEmpty(lbl) ? " (" + lbl + ")" : "");
                Border p = Theme.Pill(txt,
                    st == "done" ? Theme.GreenBg : (st == "in-progress" ? Theme.BlueBg : Theme.Card),
                    st == "done" ? Theme.GreenBorder : (st == "in-progress" ? Theme.BlueBorder : Theme.Border),
                    st == "done" ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text),
                    10);
                p.Margin = new Thickness(0, 0, 5, 4);
                pills.Children.Add(p);
            }
            _body.Children.Add(pills);

            // Compact progress bars
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            int ds = _eng.DoneSkills(); int ip = _eng.InProgressSkills();
            int dw = _eng.DoneWeeks();
            int dp = _eng.DoneProjects();
            AddMiniBar("Today's Work", td + " / " + tt + " done", tt > 0 ? (td * 100.0 / tt) : 0, Theme.Warn);
            DailyLog tLog = _eng.EnsureTodayLog();
            string dummyW;
            List<VideoItem> tVids = _eng.GetVideosForDay(wk, TrackerEngine.TodayDayIndex(wk), out dummyW);
            bool vidAllDone = tVids.Count > 0 && tVids.All(v => _eng.IsVideoWatched(v));
            UniformGrid pilRow = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 7) };
            pilRow.Children.Add(PillarPill("Vid", vidAllDone));
            pilRow.Children.Add(PillarPill("Lab", tLog.LabDone));
            pilRow.Children.Add(PillarPill("Rev", tLog.RevDone));
            pilRow.Children.Add(PillarPill("Eng", tLog.EnglishDone));
            _body.Children.Add(pilRow);
            AddMiniBar("Skills", ds + " / 35" + (ip > 0 ? "  ·  " + ip + " active" : ""), ds * 100.0 / 35.0, Theme.Green);
            AddMiniBar("Weeks", dw + " / 48", dw * 100.0 / 48.0, Theme.Sky);
            AddMiniBar("Projects", dp + " / 18", dp * 100.0 / 18.0, Theme.Indigo);

            VideoItem nextVid = _eng.NextUnwatchedVideoToday();
            if (nextVid != null)
            {
                string shortT = nextVid.Title.Length > 31 ? nextVid.Title.Substring(0, 30) + "…" : nextVid.Title;
                Button vBtn = Theme.ActionButton("▶ Next: " + shortT + " ↗", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 5, 10);
                vBtn.Margin = new Thickness(0, 1, 0, 8);
                vBtn.Click += delegate { TrackerEngine.OpenUrl(nextVid.Url); };
                _body.Children.Add(vBtn);
            }

            // Exam countdown strip
            Grid cd = new Grid { Margin = new Thickness(0, 2, 0, 9) };
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cd.Children.Add(MiniCountdown("AZ-104", TrackerEngine.DaysUntil("2027-02-21") + "d", Theme.Sky, 0));
            cd.Children.Add(MiniCountdown("CKA", TrackerEngine.DaysUntil("2027-04-11") + "d", Theme.Green, 1));
            cd.Children.Add(MiniCountdown("AWS", TrackerEngine.DaysUntil("2027-05-23") + "d", Theme.Warn, 2));
            _body.Children.Add(cd);

            // Quick actions (Labs now opens native app tab!)
            UniformGrid btns = new UniformGrid { Columns = 4 };
            Button bDash = Theme.ActionButton("App", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 4, 5, 10.5);
            bDash.Margin = new Thickness(0, 0, 4, 0);
            bDash.Click += delegate { _host.ShowDashboardTab("today"); };
            Button bLabs = Theme.ActionButton("Labs", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 4, 5, 10.5);
            bLabs.Margin = new Thickness(0, 0, 4, 0);
            bLabs.Click += delegate { _host.ShowDashboardTab("labs"); };
            Button bNotes = Theme.ActionButton("Notes", Theme.Card, Theme.BorderStrong, Theme.Text, 4, 5, 10.5);
            bNotes.Margin = new Thickness(0, 0, 4, 0);
            bNotes.Click += delegate { _host.ShowDashboardTab("docs"); };
            Button bRef = Theme.ActionButton("↻", Theme.Card, Theme.Border, Theme.Muted, 4, 5, 11);
            bRef.ToolTip = "Refresh repo & Git status";
            bRef.Click += delegate { _eng.RefreshRepoAsync(); };
            btns.Children.Add(bDash);
            btns.Children.Add(bLabs);
            btns.Children.Add(bNotes);
            btns.Children.Add(bRef);
            _body.Children.Add(btns);
        }

        private Border PillarPill(string name, bool done)
        {
            Border b = new Border
            {
                Background = done ? Theme.GreenBg : Theme.PanelSoft,
                BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(2, 2, 2, 2),
                Margin = new Thickness(0, 0, 3, 0)
            };
            b.Child = new TextBlock
            {
                Text = (done ? "✓ " : "○ ") + name,
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = done ? Theme.GreenText : Theme.Muted,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
            };
            return b;
        }

        private void AddMiniBar(string label, string val, double pct, MediaBrush color)
        {
            Grid row = new Grid { Margin = new Thickness(0, 0, 0, 2) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(new TextBlock { Text = label, FontFamily = Theme.Font, FontSize = 10.5, Foreground = Theme.Muted });
            TextBlock tv = new TextBlock { Text = val, FontFamily = Theme.Font, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text };
            Grid.SetColumn(tv, 1);
            row.Children.Add(tv);
            _body.Children.Add(row);
            Border pb = Theme.ProgressBar(pct, color, 5);
            pb.Margin = new Thickness(0, 0, 0, 6);
            _body.Children.Add(pb);
        }

        private Border MiniCountdown(string lbl, string val, MediaBrush color, int col)
        {
            Border b = new Border();
            b.Background = Theme.PanelSoft;
            b.BorderBrush = Theme.Border;
            b.BorderThickness = new Thickness(1);
            b.CornerRadius = new CornerRadius(8);
            b.Padding = new Thickness(4, 5, 4, 5);
            b.Margin = new Thickness(col == 0 ? 0 : 3, 0, col == 2 ? 0 : 3, 0);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = lbl, FontFamily = Theme.Font, FontSize = 9.5, Foreground = Theme.Muted, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            sp.Children.Add(new TextBlock { Text = val, FontFamily = Theme.Font, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = color, HorizontalAlignment = System.Windows.HorizontalAlignment.Center });
            b.Child = sp;
            Grid.SetColumn(b, col);
            return b;
        }
    }

    public class DashboardWindow : Window
    {
        private readonly TrackerEngine _eng;
        private readonly AppHost _host;
        private string _activeTab = "today";
        private int _viewDayIdx = -1;
        private string _skillFilter = "all";
        private string _qaTopic = "all";
        private string _qaQuery = "";
        private bool _qaExpandAll = false;
        private bool _qaCompletedOnly = true;
        private bool _qaDueOnly = false;
        private List<QaItem> _qaOrder = null;
        private string _weekQuery = "";
        private string _weekPhaseFilter = "all";
        private bool _showPaceTests = false;
        private string _careerSubTab = "overview";
        private string _careerStageFilter = "All";
        private string _skillQuery = "";
        private string _auditFilter = "all";
        private string _recapFilter = "all";
        private string _labsFilter = "all";
        private bool _labsCompletedOnly = true;
        private bool _labsPlaygroundMode = true;
        private bool _labMaximized = false;
        private string _docRel = "01-Roadmap/5-month-master-plan.md";
        private readonly List<string> _docHistory = new List<string> { "01-Roadmap/5-month-master-plan.md" };
        private int _docHistIdx = 0;
        private string _docFilter = "";
        private string _docFind = "";
        private bool _docMaximized = false;
        private Border _sidebarBox;
        private Border _topBarBox;
        private Grid _rootGrid;
        private Button _scalePctBtn;
        private ScrollViewer _bodyScroll;
        private readonly StackPanel _navPanel = new StackPanel();
        private readonly ContentControl _content = new ContentControl();
        private TextBlock _pageTitleTxt;
        private TextBlock _pageSubTxt;
        private TextBlock _slotBadge;
        private Border _slotPill;
        private Button _topSandboxBtn;
        private Button _topPaceBtn;
        private Button _topTimerBtn;
        private TextBlock _gitStatusTxt;
        private TextBlock _timerReadout;
        private StackPanel _weekListHost;
        private StackPanel _qaListHost;
        private TextBlock _qaCountTxt;
        private WrapPanel _skillGridHost;

        public DashboardWindow(TrackerEngine eng, AppHost host)
        {
            _eng = eng;
            _host = host;

            Title = "Multi-Cloud & DevOps 2027 — Desktop Command Center";
            Width = 1320;
            Height = 820;
            MinWidth = 900;
            MinHeight = 580;
            WindowState = WindowState.Maximized;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Theme.Bg;
            Foreground = Theme.Text;
            FontFamily = Theme.Font;

            Closing += delegate(object s, System.ComponentModel.CancelEventArgs e)
            {
                if (!_host.IsExiting)
                {
                    e.Cancel = true;
                    Hide();
                    // Gentle async RAM trim when minimized to tray (~114 MB -> ~15 MB WorkingSet!)
                    System.Threading.Tasks.Task.Run(delegate { ResourceGuard.TrimIdleMemory(); });
                }
            };

            // Restore last opened doc & lab memory across restarts
            if (_eng != null && _eng.State != null)
            {
                if (!string.IsNullOrEmpty(_eng.State.LastDocRel))
                {
                    _docRel = _eng.State.LastDocRel.Replace('\\', '/').TrimStart('/');
                    _docHistory.Clear();
                    _docHistory.Add(_docRel);
                    _docHistIdx = 0;
                }
                if (!string.IsNullOrEmpty(_eng.State.LastLabId))
                {
                    LabPlaygroundUI.SelectChallenge(_eng.State.LastLabId);
                }
            }

            BuildShell();
            RefreshAll();
        }

        public void SwitchToTab(string tabId)
        {
            if (string.IsNullOrEmpty(tabId)) return;
            _activeTab = tabId;
            if (_eng != null && _eng.State != null && !string.Equals(_eng.State.LastTab, tabId, StringComparison.Ordinal))
            {
                _eng.State.LastTab = tabId;
                _eng.SaveStateQuiet();
            }
            if (tabId != "docs") _docMaximized = false;
            if (tabId == "pace" || tabId == "notes") _eng.RefreshGitOnlyAsync();
            RenderTabs();
            RenderActiveTab(_eng.CurrentWeek());
            if (_bodyScroll != null) _bodyScroll.ScrollToTop();
        }

        private void OpenCommandPalette()
        {
            List<PaletteItem> idx = CommandPalette.BuildIndex(
                _eng,
                delegate(string t) { SwitchToTab(t); },
                delegate(string labId)
                {
                    LabPlaygroundUI.SelectChallenge(labId);
                    _labsPlaygroundMode = true;
                    SwitchToTab("labs");
                },
                delegate(string sbId)
                {
                    SandboxLabUI.FocusSandbox(sbId);
                    SwitchToTab("sandbox");
                },
                delegate(string relDoc) { OpenDocInApp(relDoc); },
                delegate(string q)
                {
                    _qaQuery = q ?? "";
                    _qaCompletedOnly = false;
                    SwitchToTab("qa");
                },
                delegate { _host.ToggleTimer(); UpdateTopBar(); if (_activeTab == "today") RefreshTimerOnly(); },
                delegate { _eng.RefreshRepoAsync(); },
                delegate { ResourceGuard.TrimIdleMemory(); if (_activeTab == "notes") RenderActiveTab(_eng.CurrentWeek()); },
                delegate { ExamSimulator.Show(this, _eng, delegate { RefreshAll(); }); },
                delegate { CheatSheetDrawer.Show(this); }
            );
            CommandPalette.Show(this, idx);
        }

        private void BuildShell()
        {
            Grid root = new Grid();
            _rootGrid = root;
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(224) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // LEFT SIDEBAR
            Border side = new Border
            {
                Background = Theme.SidebarBg,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(0, 0, 1, 0),
                Padding = new Thickness(12, 14, 12, 12)
            };
            _sidebarBox = side;

            Grid sideGrid = new Grid();
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Brand
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Nav
            sideGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Utility Dock

            // Brand header
            StackPanel brand = new StackPanel { Margin = new Thickness(4, 0, 4, 14) };
            StackPanel bRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border logo = new Border
            {
                Width = 30, Height = 30, CornerRadius = new CornerRadius(8),
                Background = Theme.AccentGradient(),
                Margin = new Thickness(0, 0, 9, 0)
            };
            logo.Child = new TextBlock { Text = "27", FontSize = 12.5, FontWeight = FontWeights.ExtraBold, Foreground = Theme.BrushHex("#060A13"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            StackPanel bTxt = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            bTxt.Children.Add(new TextBlock { Text = "DevOps 2027", FontSize = 14.5, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text });
            bTxt.Children.Add(new TextBlock { Text = "Multi-Cloud · OCP 4", FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = Theme.Subtle });
            bRow.Children.Add(logo);
            bRow.Children.Add(bTxt);
            brand.Children.Add(bRow);
            Border bDiv = new Border { Height = 1, Background = Theme.Border, Margin = new Thickness(0, 12, 0, 0) };
            brand.Children.Add(bDiv);
            Grid.SetRow(brand, 0);
            sideGrid.Children.Add(brand);

            // Nav Scroll
            ScrollViewer navScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 2, 0) };
            navScroll.Content = _navPanel;
            Grid.SetRow(navScroll, 1);
            sideGrid.Children.Add(navScroll);

            // Utility Dock at bottom
            StackPanel dock = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            dock.Children.Add(new Border { Height = 1, Background = Theme.Border, Margin = new Thickness(0, 0, 0, 10) });

            UniformGrid dockBtns = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 6) };
            Button bWidget = Theme.ActionButton("📌 Widget", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 6, 5, 10.5);
            bWidget.Margin = new Thickness(0, 0, 3, 0);
            bWidget.Click += delegate { _host.ShowWidget(); };
            Button bWeb = Theme.ActionButton("🌐 Web ↗", Theme.Card, Theme.Border, Theme.Text, 6, 5, 10.5);
            bWeb.Margin = new Thickness(3, 0, 0, 0);
            bWeb.Click += delegate { WebTabsUI.OpenEdgeAppMode(Catalog.WebBase); };
            dockBtns.Children.Add(bWidget);
            dockBtns.Children.Add(bWeb);
            dock.Children.Add(dockBtns);

            Grid zoomRow = new Grid();
            zoomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            zoomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            zoomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            zoomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Button bZoomOut = Theme.ActionButton("A−", Theme.PanelSoft, Theme.Border, Theme.Muted, 8, 4, 10.5);
            bZoomOut.Margin = new Thickness(0, 0, 3, 0);
            bZoomOut.ToolTip = "Decrease UI size (Ctrl −)";
            bZoomOut.Click += delegate { ChangeUiScale(-0.10); };
            _scalePctBtn = Theme.ActionButton(GetScalePctText(), Theme.PanelSoft, Theme.Border, Theme.Muted, 6, 4, 10);
            _scalePctBtn.Margin = new Thickness(0, 0, 3, 0);
            _scalePctBtn.ToolTip = "Reset UI size to 110% (Ctrl 0)";
            _scalePctBtn.Click += delegate { SetUiScale(1.10); };
            Button bZoomIn = Theme.ActionButton("A+", Theme.PanelSoft, Theme.Border, Theme.Muted, 8, 4, 10.5);
            bZoomIn.Margin = new Thickness(0, 0, 3, 0);
            bZoomIn.ToolTip = "Increase UI size (Ctrl +)";
            bZoomIn.Click += delegate { ChangeUiScale(0.10); };
            Button bRef = Theme.ActionButton("↻", Theme.Card, Theme.Border, Theme.Sky, 9, 4, 11);
            bRef.ToolTip = "Refresh repo & Git status (Ctrl R)";
            bRef.Click += delegate { _eng.RefreshRepoAsync(); };
            Grid.SetColumn(_scalePctBtn, 1);
            Grid.SetColumn(bZoomIn, 2);
            Grid.SetColumn(bRef, 3);
            zoomRow.Children.Add(bZoomOut);
            zoomRow.Children.Add(_scalePctBtn);
            zoomRow.Children.Add(bZoomIn);
            zoomRow.Children.Add(bRef);
            dock.Children.Add(zoomRow);

            Grid.SetRow(dock, 2);
            sideGrid.Children.Add(dock);
            side.Child = sideGrid;
            Grid.SetColumn(side, 0);
            root.Children.Add(side);

            // RIGHT MAIN AREA
            Grid main = new Grid();
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Slim Top Bar
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Body
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Slim Status Footer

            Border topBar = new Border
            {
                Background = Theme.PanelSoft,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(20, 10, 20, 10)
            };
            _topBarBox = topBar;
            Grid tbGrid = new Grid();
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel tbLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _pageTitleTxt = new TextBlock { FontSize = 16.5, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, VerticalAlignment = VerticalAlignment.Center };
            _pageSubTxt = new TextBlock { FontSize = 11.5, Foreground = Theme.Muted, Margin = new Thickness(12, 2, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            tbLeft.Children.Add(_pageTitleTxt);
            tbLeft.Children.Add(_pageSubTxt);
            tbGrid.Children.Add(tbLeft);

            StackPanel tbRight = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _topSandboxBtn = Theme.ActionButton("● 0 UP", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 10.5);
            _topSandboxBtn.Margin = new Thickness(0, 0, 8, 0);
            _topSandboxBtn.Visibility = Visibility.Collapsed;
            _topSandboxBtn.Click += delegate { SwitchToTab("sandbox"); };
            tbRight.Children.Add(_topSandboxBtn);

            _topPaceBtn = Theme.ActionButton("● ON TRACK", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 10.5);
            _topPaceBtn.Margin = new Thickness(0, 0, 8, 0);
            _topPaceBtn.ToolTip = "Click to inspect Repo-Wide Pace & Drift Monitor";
            _topPaceBtn.Click += delegate { SwitchToTab("pace"); };
            tbRight.Children.Add(_topPaceBtn);

            Button cheatBtn = Theme.ActionButton("Cheat Sheet", Theme.Card, Theme.Border, Theme.Muted, 8, 4, 10.5);
            cheatBtn.Margin = new Thickness(0, 0, 6, 0);
            cheatBtn.ToolTip = "Floating SRE Cheat-Sheet Drawer (Ctrl+H) — park beside Labs Playground!";
            cheatBtn.Click += delegate { CheatSheetDrawer.Show(this); };
            tbRight.Children.Add(cheatBtn);

            Button cmdKBtn = Theme.ActionButton("⌘ Ctrl+K", Theme.Card, Theme.BorderStrong, Theme.Sky, 9, 4, 10.5);
            cmdKBtn.Margin = new Thickness(0, 0, 8, 0);
            cmdKBtn.ToolTip = "Global Command Palette (Ctrl+K) — jump to any Lab, Sandbox, Doc, Skill or Q&A";
            cmdKBtn.Click += delegate { OpenCommandPalette(); };
            tbRight.Children.Add(cmdKBtn);

            _topTimerBtn = Theme.ActionButton("▶ " + _host.TimerText + " · " + _host.TimerLabel, Theme.Card, Theme.Border, Theme.BlueText, 10, 4, 11);
            _topTimerBtn.Margin = new Thickness(0, 0, 8, 0);
            _topTimerBtn.ToolTip = "Click to start / pause Focus Timer from any tab";
            _topTimerBtn.Click += delegate { _host.ToggleTimer(); UpdateTopBar(); if (_activeTab == "today") RefreshTimerOnly(); };
            tbRight.Children.Add(_topTimerBtn);

            _slotPill = new Border { Background = Theme.Card, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(999), Padding = new Thickness(10, 4, 10, 4), VerticalAlignment = VerticalAlignment.Center };
            _slotBadge = new TextBlock { FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Muted };
            _slotPill.Child = _slotBadge;
            tbRight.Children.Add(_slotPill);

            Grid.SetColumn(tbRight, 1);
            tbGrid.Children.Add(tbRight);
            topBar.Child = tbGrid;
            Grid.SetRow(topBar, 0);
            main.Children.Add(topBar);

            // Body ScrollViewer
            _bodyScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(18, 14, 16, 14)
            };
            _bodyScroll.Content = _content;
            Grid.SetRow(_bodyScroll, 1);
            main.Children.Add(_bodyScroll);

            // Slim Status Bar Footer
            Border ftrWrap = new Border
            {
                Background = Theme.SidebarBg,
                BorderBrush = Theme.Border,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(18, 6, 18, 6)
            };
            Grid ftr = new Grid();
            ftr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ftr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _gitStatusTxt = new TextBlock { FontSize = 10.5, Foreground = Theme.Subtle, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            ftr.Children.Add(_gitStatusTxt);
            TextBlock hintTxt = new TextBlock { Text = "Ctrl+K Palette  ·  Ctrl+H Cheat-Sheet  ·  Ctrl+1–9 Tabs  ·  Ctrl+R Refresh  ·  Ctrl+/− Zoom", FontSize = 10, Foreground = Theme.Subtle, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(hintTxt, 1);
            ftr.Children.Add(hintTxt);
            ftrWrap.Child = ftr;
            Grid.SetRow(ftrWrap, 2);
            main.Children.Add(ftrWrap);

            Grid.SetColumn(main, 1);
            root.Children.Add(main);

            Content = root;
            ApplyUiScale();

            Loaded += delegate
            {
                SandboxLabUI.ProbeOnStartupAsync(Dispatcher, delegate
                {
                    RenderTabs();
                    UpdateTopBar();
                    if (_activeTab == "sandbox") RenderActiveTab(_eng.CurrentWeek());
                });
            };

            PreviewKeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.Key == Key.K && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    OpenCommandPalette();
                    ke.Handled = true;
                    return;
                }
                if (ke.Key == Key.H && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    CheatSheetDrawer.Show(this);
                    ke.Handled = true;
                    return;
                }
                if (ke.Key == Key.Escape && _activeTab == "docs" && _docMaximized)
                {
                    _docMaximized = false;
                    RenderActiveTab(_eng.CurrentWeek());
                    ke.Handled = true;
                    return;
                }
                if (ke.Key == Key.Escape && _activeTab == "labs" && _labMaximized)
                {
                    _labMaximized = false;
                    RenderActiveTab(_eng.CurrentWeek());
                    ke.Handled = true;
                    return;
                }
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    if (ke.Key == Key.OemPlus || ke.Key == Key.Add) { ChangeUiScale(0.10); ke.Handled = true; }
                    else if (ke.Key == Key.OemMinus || ke.Key == Key.Subtract) { ChangeUiScale(-0.10); ke.Handled = true; }
                    else if (ke.Key == Key.D0 || ke.Key == Key.NumPad0) { SetUiScale(1.10); ke.Handled = true; }
                    else if (ke.Key == Key.R) { _eng.RefreshRepoAsync(); ke.Handled = true; }
                    else if (ke.Key == Key.D1) { SwitchToTab("today"); ke.Handled = true; }
                    else if (ke.Key == Key.D2) { SwitchToTab("overview"); ke.Handled = true; }
                    else if (ke.Key == Key.D3) { SwitchToTab("skills"); ke.Handled = true; }
                    else if (ke.Key == Key.D4) { SwitchToTab("weeks"); ke.Handled = true; }
                    else if (ke.Key == Key.D5) { SwitchToTab("projects"); ke.Handled = true; }
                    else if (ke.Key == Key.D6) { SwitchToTab("qa"); ke.Handled = true; }
                    else if (ke.Key == Key.D7) { SwitchToTab("labs"); ke.Handled = true; }
                    else if (ke.Key == Key.D8) { SwitchToTab("docs"); ke.Handled = true; }
                    else if (ke.Key == Key.D9) { SwitchToTab("notes"); ke.Handled = true; }
                }
            };
        }

        private string GetScalePctText()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.10;
            return Math.Round(s * 100) + "%";
        }

        private void ChangeUiScale(double delta)
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.10;
            SetUiScale(Math.Round((s + delta) * 100) / 100.0);
        }

        private void SetUiScale(double val)
        {
            _eng.State.UiScale = Math.Max(0.90, Math.Min(1.55, val));
            ApplyUiScale();
            _eng.SaveStateQuiet();
        }

        public void ApplyUiScale()
        {
            double s = _eng.State.UiScale;
            if (s < 0.85 || s > 1.75) s = 1.10;
            if (_rootGrid != null) _rootGrid.LayoutTransform = new ScaleTransform(s, s);
            if (_scalePctBtn != null) _scalePctBtn.Content = Math.Round(s * 100) + "%";
            if (_host != null) _host.ApplyWidgetScale();
        }

        private void UpdateTopSandboxPill()
        {
            if (_topSandboxBtn == null) return;
            string tip;
            bool isBusyOp;
            string summary = SandboxLabUI.TopBladeSummary(out tip, out isBusyOp);
            if (string.IsNullOrEmpty(summary))
            {
                _topSandboxBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                _topSandboxBtn.Content = summary;
                _topSandboxBtn.ToolTip = tip;
                _topSandboxBtn.Background = isBusyOp ? Theme.WarnBg : Theme.GreenBg;
                _topSandboxBtn.BorderBrush = isBusyOp ? Theme.Warn : Theme.GreenBorder;
                _topSandboxBtn.Foreground = isBusyOp ? Theme.Warn : Theme.GreenText;
                _topSandboxBtn.Visibility = Visibility.Visible;
            }
        }

        public void UpdateTopBar()
        {
            bool inSlot;
            string slotTxt = TrackerEngine.StudySlotStatus(out inSlot);
            WeekDef curWk = _eng.CurrentWeek();
            string title = "Today's Work";
            string sub = DateTime.Today.ToString("ddd, MMM dd, yyyy") + "  ·  " + curWk.Id + " (" + curWk.Phase + ")";
            if (_activeTab == "overview") { title = "Command Overview"; sub = "Cert targets, active week & live repo scorecard"; }
            else if (_activeTab == "pace") { title = "Pace & Drift Monitor"; sub = "11-pillar repo health, all pending catch-ups & 16 edge-case tests"; }
            else if (_activeTab == "career") { title = "Career & Job Prep"; sub = "Readiness score, 6 STAR stories, timed mock arena & job CRM"; }
            else if (_activeTab == "skills") { title = "35 Core Skills"; sub = "Click any skill to toggle Done (Green)"; }
            else if (_activeTab == "weeks") { title = "48-Week Roadmap"; sub = "Dec 28, 2026 – Dec 26, 2027  ·  960 core hours"; }
            else if (_activeTab == "projects") { title = "18 Portfolio Projects"; sub = "8 AWS · 8 Azure · Capstone · OpenShift"; }
            else if (_activeTab == "qa") { title = "Senior 5-YOE Q&A Bank"; sub = "770 interview questions across 35 topics"; }
            else if (_activeTab == "audit") { title = "Hours & Dates Audit"; sub = "Watch time, buffers, exams & revision budget"; }
            else if (_activeTab == "recap") { title = "Spaced Recap Plan"; sub = "D+1 / D+7 / D+30 retention tracker"; }
            else if (_activeTab == "analytics") { title = "Time & Study Analytics"; sub = "Crash-safe Focus Timer · Day, Week, Month, Category & Topic breakdown"; }
            else if (_activeTab == "sandbox") { title = "1-Click DevOps Sandbox Lab"; sub = "Docker Engine, CLI packs, Combo CI/CD stack & LocalStack ($0 WSL2)"; }
            else if (_activeTab == "labs") { title = "Enterprise Labs Playground (P1–P12)"; sub = "106 incident labs across all 12 phases + direct live WSL2 shell"; }
            else if (_activeTab == "docs") { title = "Docs & Visual Field Manuals"; sub = "35/35 deep SRE notes + diagrams + PDFs"; }
            else if (_activeTab == "notes") { title = "Notes, Backups & Git Sync"; sub = "Commit, push & Windows startup controls"; }

            if (_pageTitleTxt != null) _pageTitleTxt.Text = title;
            if (_pageSubTxt != null) _pageSubTxt.Text = sub;

            if (_slotBadge != null)
            {
                _slotBadge.Text = (inSlot ? "● " : "○ ") + slotTxt;
                _slotBadge.Foreground = inSlot ? Theme.GreenText : Theme.Muted;
            }
            if (_slotPill != null)
            {
                _slotPill.Background = inSlot ? Theme.GreenBg : Theme.Card;
                _slotPill.BorderBrush = inSlot ? Theme.GreenBorder : Theme.Border;
            }
            if (_topPaceBtn != null)
            {
                PaceReport pr = _eng.CurrentPace();
                _topPaceBtn.Content = pr.DelayedCount > 0 ? ("▲ " + pr.DelayedCount + " DELAYED") : ("● " + PaceEngine.LevelBadge(pr.Overall));
                _topPaceBtn.Background = PaceEngine.LevelBg(pr.Overall);
                _topPaceBtn.BorderBrush = PaceEngine.LevelColor(pr.Overall);
                _topPaceBtn.Foreground = PaceEngine.LevelFg(pr.Overall);
                _topPaceBtn.ToolTip = pr.Headline + " — click for full breakdown";
            }
            UpdateTopSandboxPill();
            if (_topTimerBtn != null)
            {
                _topTimerBtn.Content = (_host.TimerRunning ? "⏸ " : "▶ ") + _host.TimerText + " · " + _host.TimerLabel;
                _topTimerBtn.Background = _host.TimerRunning ? Theme.WarnBg : Theme.Card;
                _topTimerBtn.BorderBrush = _host.TimerRunning ? Theme.Warn : Theme.Border;
                _topTimerBtn.Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText;
            }
            if (_gitStatusTxt != null)
            {
                _gitStatusTxt.Text = "Git: " + _eng.Repo.GitSummary + "   |   " + _eng.Repo.LastCommit;
            }
        }

        public void RefreshTimerOnly()
        {
            if (_topPaceBtn != null)
            {
                PaceReport pr = _eng.CurrentPace();
                _topPaceBtn.Content = pr.DelayedCount > 0 ? ("▲ " + pr.DelayedCount + " DELAYED") : ("● " + PaceEngine.LevelBadge(pr.Overall));
                _topPaceBtn.Background = PaceEngine.LevelBg(pr.Overall);
                _topPaceBtn.BorderBrush = PaceEngine.LevelColor(pr.Overall);
                _topPaceBtn.Foreground = PaceEngine.LevelFg(pr.Overall);
                _topPaceBtn.ToolTip = pr.Headline + " — click for full breakdown";
            }
            UpdateTopSandboxPill();
            if (_topTimerBtn != null)
            {
                _topTimerBtn.Content = (_host.TimerRunning ? "⏸ " : "▶ ") + _host.TimerText + " · " + _host.TimerLabel;
                _topTimerBtn.Background = _host.TimerRunning ? Theme.WarnBg : Theme.Card;
                _topTimerBtn.BorderBrush = _host.TimerRunning ? Theme.Warn : Theme.Border;
                _topTimerBtn.Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText;
            }
            if (_activeTab == "today" && _timerReadout != null)
            {
                _timerReadout.Text = _host.TimerText;
                _timerReadout.Foreground = _host.TimerRunning ? Theme.Warn : Theme.BlueText;
            }
            if (_host.TimerText == "00:00" && !_host.TimerRunning && _activeTab == "today")
            {
                RenderActiveTab(_eng.CurrentWeek());
            }
        }

        public void RefreshClockOnly()
        {
            UpdateTopBar();
            if (_activeTab == "overview") RenderActiveTab(_eng.CurrentWeek());
        }

        public void RefreshAll()
        {
            UpdateTopBar();
            RenderTabs();
            RenderActiveTab(_eng.CurrentWeek());
        }

        private void AddNavSection(string title)
        {
            _navPanel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = Theme.Subtle,
                Margin = new Thickness(8, _navPanel.Children.Count == 0 ? 0 : 12, 0, 4)
            });
        }

        private void AddNavItem(string id, string icon, string label, string badge, MediaBrush badgeFg, string shortcut)
        {
            bool act = (_activeTab == id);
            Border row = new Border
            {
                Background = act ? Theme.BlueBg : System.Windows.Media.Brushes.Transparent,
                BorderBrush = act ? Theme.BlueBorder : System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(act ? 1 : 0),
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(0, 1, 0, 2),
                Cursor = Cursors.Hand,
                ToolTip = string.IsNullOrEmpty(shortcut) ? label : (label + "  (" + shortcut + ")")
            };

            Grid g = new Grid { Height = 32 };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border bar = new Border { Width = 3, CornerRadius = new CornerRadius(2), Margin = new Thickness(0, 6, 0, 6), Background = act ? Theme.Sky : System.Windows.Media.Brushes.Transparent };
            g.Children.Add(bar);

            TextBlock ic = new TextBlock { Text = icon, FontSize = 12, Foreground = act ? Theme.Sky : Theme.Muted, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(ic, 1); g.Children.Add(ic);

            TextBlock lb = new TextBlock { Text = label, FontSize = 12, FontWeight = act ? FontWeights.Bold : FontWeights.Medium, Foreground = act ? Theme.Text : Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 4, 0) };
            Grid.SetColumn(lb, 2); g.Children.Add(lb);

            if (!string.IsNullOrEmpty(badge))
            {
                Border bp = new Border
                {
                    Background = act ? Theme.BrushArgb(90, 56, 189, 248) : Theme.Card,
                    CornerRadius = new CornerRadius(999),
                    Padding = new Thickness(6, 1, 6, 1),
                    Margin = new Thickness(0, 0, 7, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                bp.Child = new TextBlock { Text = badge, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = act ? Theme.BlueText : badgeFg };
                Grid.SetColumn(bp, 3); g.Children.Add(bp);
            }

            row.Child = g;
            row.MouseEnter += delegate { if (!act) row.Background = Theme.Card; };
            row.MouseLeave += delegate { if (!act) row.Background = System.Windows.Media.Brushes.Transparent; };
            row.MouseLeftButtonUp += delegate
            {
                SwitchToTab(id);
            };
            _navPanel.Children.Add(row);
        }

        private void RenderTabs()
        {
            _navPanel.Children.Clear();
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            int ds = _eng.DoneSkills();
            int dw = _eng.DoneWeeks();
            int dp = _eng.DoneProjects();
            int mq = _eng.MasteredQaCount();
            int tq = _eng.TotalQaCount();

            PaceReport prNav = _eng.CurrentPace();
            AddNavSection("DAILY");
            AddNavItem("today", "◉", "Today's Work", td + "/" + tt, td == tt && tt > 0 ? Theme.GreenText : Theme.Warn, "Ctrl+1");
            AddNavItem("analytics", "◴", "Time & Analytics", StudyAnalyticsEngine.FmtCompact(StudyAnalyticsEngine.ComputeSummary(_eng).TodaySec), Theme.GreenText, "");
            AddNavItem("pace", "△", "Pace & Alerts", prNav.DelayedCount > 0 ? (prNav.DelayedCount + "!") : "OK", PaceEngine.LevelFg(prNav.Overall), "");
            AddNavItem("overview", "◈", "Overview", null, Theme.Muted, "Ctrl+2");

            AddNavSection("CURRICULUM");
            AddNavItem("skills", "◆", "35 Skills", ds + "/35", Theme.GreenText, "Ctrl+3");
            AddNavItem("weeks", "▦", "48 Weeks", dw + "/48", Theme.Sky, "Ctrl+4");
            AddNavItem("projects", "★", "18 Projects", dp + "/18", Theme.Indigo, "Ctrl+5");
            AddNavItem("audit", "◷", "Hours & Dates", null, Theme.Muted, "");

            string _cBd;
            int jobPct = CareerTabUI.ComputeReadinessPct(_eng, out _cBd);
            AddNavSection("PRACTICE");
            AddNavItem("qa", "?", "Q&A Bank", mq + "/" + tq, Theme.Indigo, "Ctrl+6");
            AddNavItem("career", "◎", "Job & Career", jobPct + "%", jobPct >= 75 ? Theme.GreenText : Theme.Indigo, "");
            AddNavItem("recap", "↻", "Spaced Recap", null, Theme.Muted, "");
            AddNavItem("labs", "⌘", "Labs Playground", "106", Theme.GreenText, "Ctrl+7");
            int sbUp = SandboxLabUI.RunningCount();
            AddNavItem("sandbox", "▣", "Sandbox Lab", sbUp > 0 ? (sbUp + " UP") : "39", sbUp > 0 ? Theme.GreenText : Theme.Warn, "");

            AddNavSection("LIBRARY");
            AddNavItem("docs", "▤", "Docs & PDFs", "35", Theme.Sky, "Ctrl+8");
            bool hasHealthAlert = ResourceGuard.HasActiveAlert();
            AddNavItem("notes", "⇅", "Notes & Git", hasHealthAlert ? "!" : null, hasHealthAlert ? Theme.Danger : Theme.Muted, "Ctrl+9");
        }

        private void NavigateDoc(string relPath)
        {
            string norm = relPath.Replace('\\', '/').TrimStart('/');
            if (_eng != null && _eng.State != null && !string.Equals(_eng.State.LastDocRel, norm, StringComparison.OrdinalIgnoreCase))
            {
                _eng.State.LastDocRel = norm;
                _eng.SaveStateQuiet();
            }
            if (string.Equals(_docRel, norm, StringComparison.OrdinalIgnoreCase))
            {
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (_docHistIdx < _docHistory.Count - 1)
                _docHistory.RemoveRange(_docHistIdx + 1, _docHistory.Count - _docHistIdx - 1);
            _docHistory.Add(norm);
            _docHistIdx = _docHistory.Count - 1;
            _docRel = norm;
            RenderActiveTab(_eng.CurrentWeek());
        }

        private void OpenDocInApp(string relPath)
        {
            NavigateDoc(relPath);
            _activeTab = "docs";
            RenderTabs();
            RenderActiveTab(_eng.CurrentWeek());
        }

        private void RenderActiveTab(WeekDef curWk)
        {
            SandboxLabUI.IsSandboxTabActive = (_activeTab == "sandbox");
            UpdateTopBar();
            bool maxDoc = (_activeTab == "docs" && _docMaximized);
            bool maxLab = (_activeTab == "labs" && _labMaximized && _labsPlaygroundMode);
            bool hideChrome = maxDoc || maxLab;
            if (_sidebarBox != null) _sidebarBox.Visibility = hideChrome ? Visibility.Collapsed : Visibility.Visible;
            if (_topBarBox != null) _topBarBox.Visibility = hideChrome ? Visibility.Collapsed : Visibility.Visible;
            if (_rootGrid != null && _rootGrid.ColumnDefinitions.Count >= 1)
                _rootGrid.ColumnDefinitions[0].Width = hideChrome ? new GridLength(0) : new GridLength(224);

            if (_activeTab == "docs")
            {
                _bodyScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
                _bodyScroll.Padding = maxDoc ? new Thickness(8) : new Thickness(12, 10, 12, 10);
                double fSz = _eng.State.DocFontSize >= 10 ? _eng.State.DocFontSize : 14.0;
                _content.Content = WebTabsUI.BuildDocsReader(_eng, _docRel, fSz, _docMaximized,
                    _docFilter, _docFind, _docHistIdx > 0, _docHistIdx < _docHistory.Count - 1,
                    delegate(string r) { NavigateDoc(r); },
                    delegate { if (_docHistIdx > 0) { _docHistIdx--; _docRel = _docHistory[_docHistIdx]; RenderActiveTab(_eng.CurrentWeek()); } },
                    delegate { if (_docHistIdx < _docHistory.Count - 1) { _docHistIdx++; _docRel = _docHistory[_docHistIdx]; RenderActiveTab(_eng.CurrentWeek()); } },
                    delegate(string flt) { _docFilter = flt; },
                    delegate(string fnd) { _docFind = fnd; },
                    delegate(double sz) { _eng.State.DocFontSize = sz; _eng.SaveStateQuiet(); },
                    delegate { _docMaximized = !_docMaximized; RenderActiveTab(_eng.CurrentWeek()); });
                return;
            }
            if (_activeTab == "sandbox")
            {
                _bodyScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
                _bodyScroll.Padding = new Thickness(14, 10, 14, 10);
                _content.Content = SandboxLabUI.BuildTab(_eng, Dispatcher, delegate { RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); }, delegate(string rel) { OpenDocInApp(rel); });
                return;
            }
            _bodyScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            _bodyScroll.Padding = new Thickness(18, 14, 16, 14);

            if (_activeTab == "today") _content.Content = BuildTodayWork(curWk);
            else if (_activeTab == "analytics") _content.Content = StudyAnalyticsUI.BuildAnalyticsTab(
                _eng,
                delegate { RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); },
                delegate(string topicId)
                {
                    string np;
                    if (_eng.Repo != null && _eng.Repo.NotePathByTopic != null && _eng.Repo.NotePathByTopic.TryGetValue(topicId, out np) && !string.IsNullOrEmpty(np))
                        OpenDocInApp(np);
                    else { _qaTopic = topicId; _qaOrder = null; _activeTab = "qa"; RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); }
                });
            else if (_activeTab == "pace") _content.Content = PaceEngine.BuildPaceTab(
                _eng, _eng.CurrentPace(), _showPaceTests,
                delegate(string tgt) { HandleNavTarget(tgt); },
                delegate { _showPaceTests = !_showPaceTests; RenderActiveTab(_eng.CurrentWeek()); },
                delegate { _eng.State.DelaySnoozeUntilIso = DateTime.Now.AddHours(2).ToString("o"); _eng.SaveStateQuiet(); RenderActiveTab(_eng.CurrentWeek()); },
                delegate { _eng.State.DelaySnoozeUntilIso = ""; _eng.SaveStateQuiet(); RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "overview") _content.Content = BuildOverview(curWk);
            else if (_activeTab == "skills") _content.Content = BuildSkills();
            else if (_activeTab == "weeks") _content.Content = BuildWeeks();
            else if (_activeTab == "projects") _content.Content = BuildProjects();
            else if (_activeTab == "qa") _content.Content = BuildQaBank();
            else if (_activeTab == "career") _content.Content = CareerTabUI.BuildCareerTab(
                _eng, _careerSubTab, _careerStageFilter,
                delegate(string sub) { _careerSubTab = sub; RenderActiveTab(_eng.CurrentWeek()); if (_bodyScroll != null) _bodyScroll.ScrollToTop(); },
                delegate(string flt) { _careerStageFilter = flt; RenderActiveTab(_eng.CurrentWeek()); },
                delegate(string rel) { OpenDocInApp(rel); },
                delegate { RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "audit") _content.Content = WebTabsUI.BuildHoursAudit(_eng, _auditFilter, delegate(string f) { _auditFilter = f; RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "recap") _content.Content = WebTabsUI.BuildSpacedRecap(_eng, _recapFilter, delegate(string f) { _recapFilter = f; RenderActiveTab(_eng.CurrentWeek()); });
            else if (_activeTab == "labs")
            {
                if (_labMaximized && _labsPlaygroundMode) _bodyScroll.Padding = new Thickness(10, 8, 10, 8);
                StackPanel labsHost = new StackPanel();
                if (!(_labMaximized && _labsPlaygroundMode))
                {
                    WrapPanel modeBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
                    Button pgBtn = Theme.ActionButton("Phase 1 Live WSL2 Playground (28)", _labsPlaygroundMode ? Theme.BlueBg : Theme.Card, _labsPlaygroundMode ? Theme.Sky : Theme.Border, _labsPlaygroundMode ? Theme.Sky : Theme.Muted, 12, 6, 11.5);
                    pgBtn.Margin = new Thickness(0, 0, 7, 4);
                    pgBtn.Click += delegate { _labsPlaygroundMode = true; RenderActiveTab(_eng.CurrentWeek()); };
                    modeBar.Children.Add(pgBtn);
                    Button clsBtn = Theme.ActionButton("All 28 Lab Steps (Classic)", !_labsPlaygroundMode ? Theme.BlueBg : Theme.Card, !_labsPlaygroundMode ? Theme.Sky : Theme.Border, !_labsPlaygroundMode ? Theme.Sky : Theme.Muted, 12, 6, 11.5);
                    clsBtn.Margin = new Thickness(0, 0, 7, 4);
                    clsBtn.Click += delegate { _labsPlaygroundMode = false; _labMaximized = false; RenderActiveTab(_eng.CurrentWeek()); };
                    modeBar.Children.Add(clsBtn);
                    labsHost.Children.Add(modeBar);
                }

                if (_labsPlaygroundMode)
                    labsHost.Children.Add(LabPlaygroundUI.BuildPlayground(_eng, Dispatcher,
                        delegate { RenderActiveTab(_eng.CurrentWeek()); },
                        _labMaximized,
                        delegate { _labMaximized = !_labMaximized; RenderActiveTab(_eng.CurrentWeek()); },
                        delegate(string rel) { OpenDocInApp(rel); }));
                else
                    labsHost.Children.Add(WebTabsUI.BuildPhase1Labs(_eng, _labsFilter, _labsCompletedOnly,
                        delegate(string f) { _labsFilter = f; RenderActiveTab(_eng.CurrentWeek()); },
                        delegate(bool only) { _labsCompletedOnly = only; RenderActiveTab(_eng.CurrentWeek()); }));
                _content.Content = labsHost;
            }
            else _content.Content = BuildNotesAndGit();
        }

        private UIElement BuildTodayWork(WeekDef wk)
        {
            DailyLog log = _eng.EnsureTodayLog();
            int td, tt;
            _eng.GetTodayCounts(out td, out tt);
            int streak = _eng.DailyStreak();
            bool inSlot;
            string slotTxt = TrackerEngine.StudySlotStatus(out inSlot);
            bool isWeekend = (DateTime.Today.DayOfWeek == DayOfWeek.Saturday || DateTime.Today.DayOfWeek == DayOfWeek.Sunday);
            int dayHrs = isWeekend ? 5 : 2;
            double pct = tt > 0 ? (td * 100.0 / tt) : 0;

            StackPanel sp = new StackPanel();

            // Top Slim Hero Strip
            Border hero = new Border();
            hero.Background = Theme.BrushHex("#0E1A30");
            hero.BorderBrush = Theme.BlueBorder;
            hero.BorderThickness = new Thickness(1);
            hero.CornerRadius = new CornerRadius(14);
            hero.Padding = new Thickness(18, 14, 18, 13);
            hero.Margin = new Thickness(0, 0, 0, 12);

            StackPanel hs = new StackPanel();
            Grid hTop = new Grid();
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hl = new StackPanel();
            hl.Children.Add(new TextBlock { Text = DateTime.Today.ToString("dddd, MMM dd, yyyy").ToUpperInvariant() + "  ·  " + wk.Id + " (" + wk.Phase + ")  ·  TARGET " + dayHrs + "H", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = inSlot ? Theme.Green : Theme.Sky });
            hl.Children.Add(new TextBlock { Text = wk.Title, FontSize = 18, FontWeight = FontWeights.ExtraBold, Foreground = Theme.Text, Margin = new Thickness(0, 3, 0, 2) });
            hl.Children.Add(new TextBlock { Text = "Exit Gate: " + wk.Gate, FontSize = 11.5, Foreground = Theme.Muted });
            hTop.Children.Add(hl);

            StackPanel rightHero = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button startBlockBtn = Theme.ActionButton("▶ Start Study Block", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 8, 11.5);
            startBlockBtn.Margin = new Thickness(0, 0, 10, 0);
            startBlockBtn.ToolTip = "1-click routine: starts Focus Timer, refreshes Git, and opens your #1 zero-skip video, due Q&A, or lab!";
            startBlockBtn.Click += delegate
            {
                if (!_host.TimerRunning) _host.ToggleTimer();
                _eng.RefreshGitOnlyAsync();
                VideoItem nextV = _eng.NextUnwatchedVideoToday();
                if (nextV != null)
                {
                    TrackerEngine.OpenUrl(nextV.Url);
                }
                else if (_eng.DueQaCount(true) > 0)
                {
                    _qaDueOnly = true;
                    SwitchToTab("qa");
                    return;
                }
                else
                {
                    DayExtras exNow = _eng.GetDayExtras(wk, _viewDayIdx);
                    if (exNow != null && !string.IsNullOrEmpty(exNow.LabUrl))
                        HandleNavTarget(exNow.LabUrl);
                }
                UpdateTopBar();
                RefreshTimerOnly();
            };
            rightHero.Children.Add(startBlockBtn);

            Border streakBadge = new Border { Background = Theme.GreenBg, BorderBrush = Theme.GreenBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(16, 8, 16, 8), VerticalAlignment = VerticalAlignment.Center };
            StackPanel sbPanel = new StackPanel();
            sbPanel.Children.Add(new TextBlock { Text = td + " / " + tt + " DONE", FontSize = 14.5, FontWeight = FontWeights.ExtraBold, Foreground = Theme.GreenText, HorizontalAlignment = HorizontalAlignment.Center });
            sbPanel.Children.Add(new TextBlock { Text = "Streak: " + streak + " day" + (streak == 1 ? "" : "s"), FontSize = 10.5, Foreground = Theme.BlueText, HorizontalAlignment = HorizontalAlignment.Center });
            streakBadge.Child = sbPanel;
            rightHero.Children.Add(streakBadge);
            Grid.SetColumn(rightHero, 1);
            hTop.Children.Add(rightHero);
            hs.Children.Add(hTop);

            Border pb = Theme.ProgressBar(pct, Theme.AccentGradient(), 7);
            pb.Margin = new Thickness(0, 11, 0, 10);
            hs.Children.Add(pb);

            WrapPanel blocks = new WrapPanel();
            if (isWeekend)
            {
                blocks.Children.Add(TimeBlockPill("08:00–10:00 AM", "Morning Build / Recap (2h)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText));
                blocks.Children.Add(TimeBlockPill("08:00–10:30 PM", DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? "Weak-Spot + 22 Q&A (2.5h)" : "Build Sprint & Push (2.5h)", Theme.Card, Theme.Indigo, Theme.Text));
                blocks.Children.Add(TimeBlockPill("10:30–11:00 PM", DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? "Scorecard & Next Week (0.5h)" : "Cloud $0 Kill-Switch (0.5h)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText));
            }
            else
            {
                blocks.Children.Add(TimeBlockPill("08:00–09:00 AM", "YouTube Module (60m)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText));
                blocks.Children.Add(TimeBlockPill("09:00–09:45 AM", "Hands-On Lab (45m)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText));
                blocks.Children.Add(TimeBlockPill("09:45–10:00 AM", "D+1 Active Recall (15m)", Theme.WarnBg, Theme.Warn, Theme.Warn));
            }
            hs.Children.Add(blocks);
            hero.Child = hs;
            sp.Children.Add(hero);

            // 1-Click "Resume Where You Left Off" Session Memory Strip
            bool hasResumeLab = !string.IsNullOrEmpty(_eng.State.LastLabId);
            bool hasResumeDoc = !string.IsNullOrEmpty(_eng.State.LastDocRel);
            bool hasPins = (_eng.State.PinnedDocs != null && _eng.State.PinnedDocs.Count > 0);
            if (hasResumeLab || hasResumeDoc || hasPins)
            {
                Border resBar = new Border
                {
                    Background = Theme.PanelSoft,
                    BorderBrush = Theme.BorderStrong,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 7, 12, 7),
                    Margin = new Thickness(0, 0, 0, 12)
                };
                WrapPanel rw = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                rw.Children.Add(new TextBlock { Text = "▶ RESUME WHERE YOU LEFT OFF  ", FontSize = 9.8, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 2) });
                if (hasResumeLab)
                {
                    string lbl = LabPlaygroundUI.LookupLabLabel(_eng.RepoRoot, _eng.State.LastLabId);
                    string capLab = _eng.State.LastLabId;
                    Button rLabBtn = Theme.ActionButton("Lab: " + lbl + " →", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 9, 4, 10.5);
                    rLabBtn.Margin = new Thickness(0, 0, 6, 2);
                    rLabBtn.Click += delegate { LabPlaygroundUI.SelectChallenge(capLab); _labsPlaygroundMode = true; SwitchToTab("labs"); };
                    rw.Children.Add(rLabBtn);
                }
                if (hasResumeDoc)
                {
                    string capDoc = _eng.State.LastDocRel;
                    string dName = IOPath.GetFileName(capDoc);
                    Button rDocBtn = Theme.ActionButton("Note: " + dName + " →", Theme.Card, Theme.BorderStrong, Theme.GreenText, 9, 4, 10.5);
                    rDocBtn.Margin = new Thickness(0, 0, 6, 2);
                    rDocBtn.ToolTip = capDoc;
                    rDocBtn.Click += delegate { OpenDocInApp(capDoc); };
                    rw.Children.Add(rDocBtn);
                }
                if (hasPins)
                {
                    int maxPins = Math.Min(2, _eng.State.PinnedDocs.Count);
                    for (int pi = 0; pi < maxPins; pi++)
                    {
                        string capPin = _eng.State.PinnedDocs[pi];
                        Button pBtn = Theme.ActionButton("★ " + IOPath.GetFileName(capPin), Theme.WarnBg, Theme.Warn, Theme.Warn, 8, 4, 10.2);
                        pBtn.Margin = new Thickness(0, 0, 6, 2);
                        pBtn.ToolTip = "Pinned doc: " + capPin;
                        pBtn.Click += delegate { OpenDocInApp(capPin); };
                        rw.Children.Add(pBtn);
                    }
                }
                Button mockExamBtn = Theme.ActionButton("Timed Cert Mock ↗", Theme.BrushHex("#1A1838"), Theme.Indigo, Theme.Indigo, 9, 4, 10.5);
                mockExamBtn.Margin = new Thickness(0, 0, 0, 2);
                mockExamBtn.Click += delegate { ExamSimulator.Show(this, _eng, delegate { RefreshAll(); }); };
                rw.Children.Add(mockExamBtn);
                resBar.Child = rw;
                sp.Children.Add(resBar);
            }

            // Responsive 2-Column Workspace Grid
            Grid twoCol = new Grid();
            twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.48, GridUnitType.Star) });
            twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
            StackPanel leftCol = new StackPanel();
            StackPanel rightCol = new StackPanel();
            Grid.SetColumn(leftCol, 0);
            Grid.SetColumn(rightCol, 2);
            twoCol.Children.Add(leftCol);
            twoCol.Children.Add(rightCol);

            // Enterprise Crash-Safe Focus Timer Card (Right Column Top!)
            TextBlock tReadRef;
            UIElement timerCard = StudyAnalyticsUI.BuildFocusTimerCard(
                _eng, _host,
                delegate { RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); },
                delegate { _activeTab = "analytics"; RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); },
                out tReadRef);
            _timerReadout = tReadRef;
            rightCol.Children.Add(timerCard);

            // Day-Wise Videos & Direct Watch Queue Card
            int todayIdx = TrackerEngine.TodayDayIndex(wk);
            if (_viewDayIdx < 0 || _viewDayIdx > 6) _viewDayIdx = todayIdx;
            DateTime viewDate = DateTime.Parse(wk.StartIso).AddDays(_viewDayIdx);
            string dayFocus;
            List<VideoItem> dayVids = _eng.GetVideosForDay(wk, _viewDayIdx, out dayFocus);
            List<VideoItem> carriedVids = _eng.GetCarryOverVideos(wk, _viewDayIdx);
            int totalWithCarry = dayVids.Count + carriedVids.Count;
            int vDone = 0;
            for (int i = 0; i < dayVids.Count; i++) if (_eng.IsVideoWatched(dayVids[i])) vDone++;

            // Zero-skip carry-over banner for yesterday's unfinished pillars (when viewing Today)
            if (_viewDayIdx == todayIdx)
            {
                string yLbl;
                List<string> yOpen = _eng.GetYesterdayOpenPillars(out yLbl);
                if (yOpen.Count > 0)
                {
                    Border yBan = new Border { Background = Theme.BrushArgb(255, 45, 34, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(13, 8, 13, 8), Margin = new Thickness(0, 0, 0, 10) };
                    yBan.Child = new TextBlock
                    {
                        Text = "↩ CARRIED FROM " + yLbl.ToUpperInvariant() + " (NO SKIP):  " + string.Join("  ·  ", yOpen.ToArray()) + " — finish these before marking today 100%!",
                        FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Warn, TextWrapping = TextWrapping.Wrap
                    };
                    sp.Children.Add(yBan);
                }
            }
            sp.Children.Add(twoCol);

            Border vidBox = new Border { Background = Theme.Panel, BorderBrush = carriedVids.Count > 0 ? Theme.Warn : Theme.BlueBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel vs = new StackPanel();

            Grid vHead = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            vHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            vHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel vhl = new StackPanel();
            string carrySuffix = carriedVids.Count > 0 ? ("  ·  +" + carriedVids.Count + " CARRIED") : "";
            vhl.Children.Add(new TextBlock { Text = "DAY-WISE YOUTUBE VIDEOS  ·  " + viewDate.ToString("ddd MMM dd").ToUpperInvariant() + (_viewDayIdx == todayIdx ? " (TODAY)" : "") + "  ·  " + vDone + " / " + totalWithCarry + " WATCHED" + carrySuffix, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = carriedVids.Count > 0 ? Theme.Warn : Theme.Sky });
            vhl.Children.Add(new TextBlock { Text = dayFocus, FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
            vHead.Children.Add(vhl);

            StackPanel dNav = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button prevD = Theme.ActionButton("← Prev", Theme.Card, Theme.Border, Theme.Text, 8, 4, 11);
            prevD.Margin = new Thickness(0, 0, 4, 0);
            prevD.IsEnabled = (_viewDayIdx > 0);
            prevD.Click += delegate { _viewDayIdx--; RenderActiveTab(_eng.CurrentWeek()); };
            Button todD = Theme.ActionButton("Today", _viewDayIdx == todayIdx ? Theme.BlueBg : Theme.Card, _viewDayIdx == todayIdx ? Theme.BlueBorder : Theme.Border, _viewDayIdx == todayIdx ? Theme.BlueText : Theme.Text, 8, 4, 11);
            todD.Margin = new Thickness(0, 0, 4, 0);
            todD.Click += delegate { _viewDayIdx = todayIdx; RenderActiveTab(_eng.CurrentWeek()); };
            Button nextD = Theme.ActionButton("Next →", Theme.Card, Theme.Border, Theme.Text, 8, 4, 11);
            nextD.IsEnabled = (_viewDayIdx < 6);
            nextD.Click += delegate { _viewDayIdx++; RenderActiveTab(_eng.CurrentWeek()); };
            dNav.Children.Add(prevD);
            dNav.Children.Add(todD);
            dNav.Children.Add(nextD);
            Grid.SetColumn(dNav, 1);
            vHead.Children.Add(dNav);
            vs.Children.Add(vHead);

            // Quick direct links for this week's field manuals, trackers & labs
            WrapPanel resRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 10) };
            for (int i = 0; i < _eng.Repo.Notes.Count; i++)
            {
                NoteEntry ne = _eng.Repo.Notes[i];
                if (ne.Week != wk.Id) continue;
                bool isDeepNote = (!ne.IsUrl && ne.Target.EndsWith("-notes.md", StringComparison.OrdinalIgnoreCase));
                bool isLabUrl = (ne.IsUrl && ne.Target.StartsWith("labs-phase1", StringComparison.OrdinalIgnoreCase));
                string btnLabel;
                if (isDeepNote)
                {
                    string shortName = ne.Title.Replace(" Field Manual (10/10 Gates)", "").Replace(" (10/10 Gates · 4 Diagrams)", "").Replace(" (11/11 Done · 4 Diagrams)", "");
                    if (shortName.Length > 26) shortName = shortName.Substring(0, 25) + "…";
                    btnLabel = "📘 " + shortName;
                }
                else if (isLabUrl)
                {
                    btnLabel = "🛠 Local Labs ($0)";
                }
                else
                {
                    string tShort = ne.Title.Replace(" — Videos, 22 Q&As & Notes Checklist", " Tracker").Replace(" Mastery Tracker", " Tracker").Replace(" (Videos + 22 Q&As + Labs)", "");
                    if (tShort.Length > 28) tShort = tShort.Substring(0, 27) + "…";
                    btnLabel = (ne.Type.StartsWith("✅") ? "✅ " : "☐ ") + tShort;
                }
                Button rb = Theme.ActionButton(btnLabel,
                    isDeepNote ? Theme.BlueBg : (isLabUrl ? Theme.GreenBg : Theme.Card),
                    isDeepNote ? Theme.BlueBorder : (isLabUrl ? Theme.GreenBorder : Theme.Border),
                    isDeepNote ? Theme.BlueText : (isLabUrl ? Theme.GreenText : Theme.Text), 9, 4, 10.5);
                rb.Margin = new Thickness(0, 0, 6, 4);
                rb.ToolTip = ne.Title + (ne.IsUrl ? "" : ("\nOpens in Docs Reader: " + ne.Target));
                NoteEntry capNe = ne;
                bool capLab = isLabUrl;
                rb.Click += delegate
                {
                    if (capLab) SwitchToTab("labs");
                    else if (capNe.IsUrl) TrackerEngine.OpenUrl(Catalog.WebBase + capNe.Target);
                    else OpenDocInApp(capNe.Target);
                };
                resRow.Children.Add(rb);
            }
            Button wkWebBtn = Theme.ActionButton("Full " + wk.Id + " Page ↗", Theme.Card, Theme.Border, Theme.Muted, 9, 4, 10.5);
            wkWebBtn.Margin = new Thickness(0, 0, 6, 4);
            wkWebBtn.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?week=" + wk.Id); };
            resRow.Children.Add(wkWebBtn);
            vs.Children.Add(resRow);

            if (carriedVids.Count > 0)
            {
                vs.Children.Add(new TextBlock { Text = "CARRIED FORWARD FROM EARLIER DAYS (" + carriedVids.Count + " — ZERO SKIP, WATCH FIRST!)", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn, Margin = new Thickness(0, 2, 0, 6) });
                for (int i = 0; i < carriedVids.Count; i++)
                {
                    VideoItem v = carriedVids[i];
                    Border vr = new Border { Background = Theme.BrushArgb(255, 42, 32, 14), BorderBrush = Theme.Warn, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 10, 8), Margin = new Thickness(0, 0, 0, 6) };
                    Grid vg = new Grid();
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    CheckBox vcb = new CheckBox { IsChecked = false, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                    VideoItem capV = v;
                    vcb.Click += delegate
                    {
                        bool target = (vcb.IsChecked == true);
                        if (!Theme.ConfirmToggle(capV.Title, target)) { vcb.IsChecked = !target; return; }
                        _eng.ToggleVideo(capV);
                    };
                    vg.Children.Add(vcb);

                    StackPanel vl = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
                    vl.Children.Add(new TextBlock { Text = "CARRIED  ·  " + v.Topic.ToUpperInvariant() + "  ·  " + v.Label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Warn });
                    vl.Children.Add(new TextBlock { Text = v.Title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap });
                    vl.MouseLeftButtonUp += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(vl, 1);
                    vg.Children.Add(vl);

                    StackPanel vActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
                    string noteRelC;
                    if (_eng.Repo.NotePathByTopic.TryGetValue(v.Topic, out noteRelC))
                    {
                        string capNoteC = noteRelC;
                        Button nBtn = Theme.ActionButton("Notes", Theme.Card, Theme.BorderStrong, Theme.BlueText, 9, 5, 10.5);
                        nBtn.Margin = new Thickness(0, 0, 5, 0);
                        nBtn.ToolTip = "Open " + v.Topic + " field manual in app (" + noteRelC + ")";
                        nBtn.Click += delegate { OpenDocInApp(capNoteC); };
                        vActions.Children.Add(nBtn);
                    }
                    Button wBtn = Theme.ActionButton("Catch Up ↗", Theme.Card, Theme.Warn, Theme.Warn, 11, 5, 11);
                    wBtn.Click += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    vActions.Children.Add(wBtn);
                    Grid.SetColumn(vActions, 2);
                    vg.Children.Add(vActions);

                    vr.Child = vg;
                    vs.Children.Add(vr);
                }
                if (dayVids.Count > 0)
                    vs.Children.Add(new TextBlock { Text = "TODAY'S SCHEDULED QUEUE", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 6, 0, 5) });
            }

            if (dayVids.Count == 0 && carriedVids.Count == 0)
            {
                vs.Children.Add(new TextBlock { Text = "No videos scheduled for this day — focus on labs, mocks & review!", FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 2) });
            }
            else
            {
                for (int i = 0; i < dayVids.Count; i++)
                {
                    VideoItem v = dayVids[i];
                    bool watched = _eng.IsVideoWatched(v);
                    Border vr = new Border { Background = watched ? Theme.GreenBg : Theme.PanelSoft, BorderBrush = watched ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 8, 10, 8), Margin = new Thickness(0, 0, 0, 6) };
                    Grid vg = new Grid();
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    vg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    CheckBox vcb = new CheckBox { IsChecked = watched, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                    VideoItem capV = v;
                    vcb.Click += delegate
                    {
                        bool target = (vcb.IsChecked == true);
                        if (!Theme.ConfirmToggle(capV.Title, target)) { vcb.IsChecked = !target; return; }
                        _eng.ToggleVideo(capV);
                    };
                    vg.Children.Add(vcb);

                    StackPanel vl = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
                    vl.Children.Add(new TextBlock { Text = v.Topic.ToUpperInvariant() + "  ·  " + v.Label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = watched ? Theme.GreenText : Theme.Muted });
                    vl.Children.Add(new TextBlock { Text = v.Title, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = watched ? Theme.GreenText : Theme.BlueText, TextWrapping = TextWrapping.Wrap });
                    vl.MouseLeftButtonUp += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    Grid.SetColumn(vl, 1);
                    vg.Children.Add(vl);

                    StackPanel vActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
                    string noteRel;
                    if (_eng.Repo.NotePathByTopic.TryGetValue(v.Topic, out noteRel))
                    {
                        string capNote = noteRel;
                        Button nBtn = Theme.ActionButton("Notes", Theme.Card, Theme.BorderStrong, Theme.BlueText, 9, 5, 10.5);
                        nBtn.Margin = new Thickness(0, 0, 5, 0);
                        nBtn.ToolTip = "Open " + v.Topic + " field manual in app (" + noteRel + ")";
                        nBtn.Click += delegate { OpenDocInApp(capNote); };
                        vActions.Children.Add(nBtn);
                    }
                    Button wBtn = Theme.ActionButton(watched ? "Rewatch ↗" : "Watch ↗",
                        watched ? Theme.GreenBg : Theme.BlueBg,
                        watched ? Theme.GreenBorder : Theme.BlueBorder,
                        watched ? Theme.GreenText : Theme.BlueText, 11, 5, 11);
                    wBtn.Click += delegate { TrackerEngine.OpenUrl(capV.Url); };
                    vActions.Children.Add(wBtn);
                    Grid.SetColumn(vActions, 2);
                    vg.Children.Add(vActions);

                    vr.Child = vg;
                    vs.Children.Add(vr);
                }
            }
            vidBox.Child = vs;
            leftCol.Children.Add(vidBox);

            // Day-Wise Pillars stacked cleanly in Right Column
            DailyLog viewLog = _eng.EnsureLogForDate(viewDate);
            DayExtras ex = _eng.GetDayExtras(wk, _viewDayIdx);
            int engStreak = _eng.EnglishStreak();

            string todaySbLabel;
            string todaySbId = SuggestSandboxForWeek(wk, _viewDayIdx, out todaySbLabel);
            Border labCard = BuildPillarCard(
                "HANDS-ON LAB  ·  " + ex.LabSlot, ex.LabTitle, ex.LabTask, viewLog.LabDone, Theme.Sky,
                delegate(bool v) { viewLog.LabDone = v; _eng.SaveState(); },
                ex.LabUrl.StartsWith("app:lab:") ? "Open Playground →" : (ex.LabUrl.StartsWith("app:") ? "Open Lab" : "Open Lab ↗"), ex.LabUrl,
                "Sandbox: " + todaySbLabel + " ↗", "app:sandbox:" + todaySbId);
            labCard.Margin = new Thickness(0, 0, 0, 10);
            rightCol.Children.Add(labCard);

            Border revCard = BuildPillarCard(
                "REVISION  ·  " + ex.RevSlot, ex.RevTitle, ex.RevTask, viewLog.RevDone, Theme.Indigo,
                delegate(bool v) { viewLog.RevDone = v; _eng.SaveState(); },
                "Q&A Bank", ex.RevQuizUrl, "Recap Plan", ex.RevUrl);
            revCard.Margin = new Thickness(0, 0, 0, 10);
            rightCol.Children.Add(revCard);

            Border engCard = BuildPillarCard(
                "ENGLISH & SPEAKING  ·  STREAK: " + engStreak + "D", "15m Duolingo + 5m Explain Aloud", ex.EngPrompt, viewLog.EnglishDone, Theme.Warn,
                delegate(bool v) { viewLog.EnglishDone = v; _eng.SaveState(); },
                "Duolingo ↗", "https://www.duolingo.com/", "Interview Hooks", "doc:01-Roadmap/interview-memory-short-notes.md");
            // Embed 60-Second Spoken Interview Recorder & Playback inside the English card
            Grid engGrid = engCard.Child as Grid;
            if (engGrid != null)
            {
                engGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                UIElement voiceBar = VoiceRecorderUI.BuildCompactRecorder(_eng.BackupDir, Dispatcher);
                Grid.SetRow(voiceBar, 3);
                engGrid.Children.Add(voiceBar);
            }
            engCard.Margin = new Thickness(0, 0, 0, 12);
            rightCol.Children.Add(engCard);

            // Task Checklist Card
            Border listBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 12) };
            StackPanel ls = new StackPanel();
            ls.Children.Add(new TextBlock { Text = "TODAY'S ACTION CHECKLIST (ZERO-SKIP · UNFINISHED TASKS CARRY FORWARD)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 10) });

            for (int i = 0; i < log.Tasks.Count; i++)
            {
                DailyTask t = log.Tasks[i];
                Border row = new Border { Background = t.Done ? Theme.GreenBg : Theme.PanelSoft, BorderBrush = t.Done ? Theme.GreenBorder : Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 9, 10, 9), Margin = new Thickness(0, 0, 0, 7) };
                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                CheckBox cb = new CheckBox { IsChecked = t.Done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 11, 0), Cursor = Cursors.Hand };
                DailyTask cap = t;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Text, target)) { cb.IsChecked = !target; return; }
                    cap.Done = target;
                    _eng.SaveState();
                };
                rg.Children.Add(cb);

                StackPanel tl = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                if (!string.IsNullOrEmpty(t.Slot))
                {
                    tl.Children.Add(new TextBlock { Text = t.Slot, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = t.Done ? Theme.GreenText : Theme.Sky });
                }
                tl.Children.Add(new TextBlock { Text = t.Text, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = t.Done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap, TextDecorations = t.Done ? TextDecorations.Strikethrough : null });
                Grid.SetColumn(tl, 1);
                rg.Children.Add(tl);

                Button del = Theme.ActionButton("✕", Theme.BrushArgb(70, 30, 41, 59), Theme.Border, Theme.Muted, 7, 3, 10.5);
                del.VerticalAlignment = VerticalAlignment.Center;
                del.Click += delegate
                {
                    if (!Theme.ConfirmDelete(cap.Text)) return;
                    log.Tasks.Remove(cap);
                    _eng.SaveState();
                };
                Grid.SetColumn(del, 2);
                rg.Children.Add(del);

                row.Child = rg;
                ls.Children.Add(row);
            }

            // Add custom task row
            Grid addRow = new Grid { Margin = new Thickness(0, 6, 0, 0) };
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBox slotIn = new TextBox { Text = "Extra", Background = Theme.PanelSoft, Foreground = Theme.Sky, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(8, 6, 8, 6), FontSize = 12, Margin = new Thickness(0, 0, 6, 0), CaretBrush = Theme.Sky };
            TextBox taskIn = new TextBox { Background = Theme.PanelSoft, Foreground = Theme.Text, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), Padding = new Thickness(10, 6, 10, 6), FontSize = 12.5, Margin = new Thickness(0, 0, 7, 0), CaretBrush = Theme.Sky };
            Grid.SetColumn(taskIn, 1);
            Button addBtn = Theme.ActionButton("+ Add Task", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 12, 6, 12);
            addBtn.Click += delegate
            {
                string txt = taskIn.Text.Trim();
                if (string.IsNullOrEmpty(txt)) return;
                log.Tasks.Add(new DailyTask { Id = Guid.NewGuid().ToString("N").Substring(0, 6), Slot = slotIn.Text.Trim(), Text = txt, Done = false });
                _eng.SaveState();
            };
            taskIn.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) addBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            };
            Grid.SetColumn(addBtn, 2);
            addRow.Children.Add(slotIn);
            addRow.Children.Add(taskIn);
            addRow.Children.Add(addBtn);
            ls.Children.Add(addRow);
            listBox.Child = ls;
            leftCol.Children.Add(listBox);

            // Today's 3-Question Snap Check (fills left column cleanly right below Action Checklist!)
            List<QaItem> snapQs = _eng.GetTodaySnapQuestions(wk, _viewDayIdx, 3);
            if (snapQs.Count > 0)
            {
                Border qBox = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0, 0, 0, 12), Theme.Indigo);
                StackPanel qs = new StackPanel();
                Grid qh = new Grid { Margin = new Thickness(0, 0, 0, 8) };
                qh.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                qh.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                qh.Children.Add(new TextBlock { Text = "DAILY 3-QUESTION SNAP CHECK  ·  " + string.Join(", ", _eng.GetUnlockedQaTopics().ToArray()).ToUpperInvariant(), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
                Button allQaBtn = Theme.ActionButton("Full " + _eng.TotalQaCount() + " Q&A Bank →", Theme.Card, Theme.Border, Theme.Sky, 10, 4, 10.5);
                allQaBtn.Click += delegate { SwitchToTab("qa"); };
                Grid.SetColumn(allQaBtn, 1);
                qh.Children.Add(allQaBtn);
                qs.Children.Add(qh);

                for (int i = 0; i < snapQs.Count; i++)
                {
                    qs.Children.Add(BuildQaCard(snapQs[i], false));
                }
                qBox.Child = qs;
                leftCol.Children.Add(qBox);
            }

            // Daily 60-Second Log Note (Right Column bottom!)
            Border noteBox = Theme.SectionCard(new Thickness(15, 13, 15, 13), new Thickness(0, 0, 0, 12), Theme.Border);
            StackPanel ns = new StackPanel();
            ns.Children.Add(new TextBlock { Text = "60-SECOND DAILY WIN LOG  ·  " + TrackerEngine.TodayKey(), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 7) });
            TextBox noteIn = new TextBox { Text = log.Note, AcceptsReturn = true, Height = 68, TextWrapping = TextWrapping.Wrap, VerticalContentAlignment = VerticalAlignment.Top, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(10, 8, 10, 8), FontSize = 12 };
            ns.Children.Add(noteIn);
            StackPanel nBar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            TextBlock savedLbl = new TextBlock { FontSize = 11, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
            Button saveNoteBtn = Theme.ActionButton("Save Log", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 12, 5, 11);
            saveNoteBtn.Click += delegate
            {
                log.Note = noteIn.Text.Trim();
                _eng.SaveState();
                savedLbl.Text = "Saved!";
            };
            nBar.Children.Add(saveNoteBtn);
            nBar.Children.Add(savedLbl);
            Button openLab = Theme.ActionButton("Phase 1 Labs", Theme.Card, Theme.Border, Theme.Sky, 11, 5, 11);
            openLab.Margin = new Thickness(8, 0, 0, 0);
            openLab.Click += delegate { HandleNavTarget("app:labs"); };
            nBar.Children.Add(openLab);
            ns.Children.Add(nBar);
            noteBox.Child = ns;
            rightCol.Children.Add(noteBox);

            return sp;
        }

        private Border BuildPillarCard(string eyebrow, string title, string desc, bool done, MediaBrush accent, Action<bool> onToggle, string btn1Txt, string btn1Url, string btn2Txt, string btn2Url)
        {
            Border b = new Border
            {
                Background = done ? Theme.GreenBg : Theme.Panel,
                BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12)
            };
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0), Cursor = Cursors.Hand };
            cb.Click += delegate
            {
                bool target = (cb.IsChecked == true);
                if (!Theme.ConfirmToggle(title, target)) { cb.IsChecked = !target; return; }
                onToggle(target);
            };
            top.Children.Add(cb);
            TextBlock eb = new TextBlock { Text = eyebrow, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : accent, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
            Grid.SetColumn(eb, 1);
            top.Children.Add(eb);
            Grid.SetRow(top, 0);
            g.Children.Add(top);

            StackPanel mid = new StackPanel { Margin = new Thickness(0, 7, 0, 10) };
            TextBlock titleTb = new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : Theme.Text, TextWrapping = TextWrapping.Wrap };
            if (!string.IsNullOrEmpty(btn1Url) && btn1Url.StartsWith("app:lab:"))
            {
                titleTb.Cursor = Cursors.Hand;
                titleTb.ToolTip = "Click to open this lab directly in the W01 Live WSL2 Playground";
                titleTb.MouseLeftButtonUp += delegate { HandleNavTarget(btn1Url); };
            }
            mid.Children.Add(titleTb);
            TextBox descTb = LabPlaygroundUI.MakeSelectableText(desc, Theme.Muted, 11.5, "Segoe UI", false);
            descTb.Margin = new Thickness(0, 3, 0, 0);
            mid.Children.Add(descTb);
            Grid.SetRow(mid, 1);
            g.Children.Add(mid);

            WrapPanel btns = new WrapPanel();
            Button b1 = Theme.ActionButton(btn1Txt, done ? Theme.GreenBg : Theme.BlueBg, done ? Theme.GreenBorder : Theme.BlueBorder, done ? Theme.GreenText : Theme.BlueText, 9, 4, 10.5);
            b1.Margin = new Thickness(0, 0, 6, 4);
            b1.Click += delegate { HandleNavTarget(btn1Url); };
            btns.Children.Add(b1);
            if (!string.IsNullOrEmpty(btn2Txt) && !string.IsNullOrEmpty(btn2Url))
            {
                Button b2 = Theme.ActionButton(btn2Txt, Theme.Card, Theme.Border, Theme.Text, 9, 4, 10.5);
                b2.Margin = new Thickness(0, 0, 6, 4);
                b2.Click += delegate { HandleNavTarget(btn2Url); };
                btns.Children.Add(b2);
            }
            if (!string.IsNullOrEmpty(desc))
            {
                Button cpBtn = Theme.ActionButton("Copy", Theme.Card, Theme.Border, Theme.Muted, 9, 4, 10.5);
                cpBtn.Margin = new Thickness(0, 0, 0, 4);
                cpBtn.ToolTip = "Copy task/prompt to clipboard (or highlight & press Ctrl+C)";
                string capDesc = desc;
                cpBtn.Click += delegate
                {
                    try
                    {
                        Clipboard.SetText(capDesc);
                        cpBtn.Content = "Copied!";
                        DispatcherTimer resetT = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
                        resetT.Tick += delegate { resetT.Stop(); cpBtn.Content = "Copy"; };
                        resetT.Start();
                    }
                    catch { }
                };
                btns.Children.Add(cpBtn);
            }
            Grid.SetRow(btns, 2);
            g.Children.Add(btns);

            b.Child = g;
            return b;
        }

        private Border TimeBlockPill(string time, string desc, MediaBrush bg, MediaBrush bd, MediaBrush fg)
        {
            Border b = new Border { Background = bg, BorderBrush = bd, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 0, 7, 5) };
            StackPanel p = new StackPanel();
            p.Children.Add(new TextBlock { Text = time, FontSize = 10, FontWeight = FontWeights.ExtraBold, Foreground = fg });
            p.Children.Add(new TextBlock { Text = desc, FontSize = 10.5, Foreground = Theme.Text });
            b.Child = p;
            return b;
        }

        private Border MakeKpiCard(string label, string val, string note, MediaBrush color, double pct, int col, int lastCol)
        {
            Border c = Theme.SectionCard(new Thickness(14, 12, 14, 12), new Thickness(col == 0 ? 0 : 5, 0, col == lastCol ? 0 : 5, 0), Theme.Border);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Subtle });
            sp.Children.Add(new TextBlock { Text = val, FontSize = 23, FontWeight = FontWeights.ExtraBold, Foreground = color, Margin = new Thickness(0, 3, 0, 3) });
            if (pct >= 0)
            {
                Border pb = Theme.ProgressBar(pct, color, 5);
                pb.Margin = new Thickness(0, 3, 0, 5);
                sp.Children.Add(pb);
            }
            sp.Children.Add(new TextBlock { Text = note, FontSize = 10.5, Foreground = Theme.Muted });
            c.Child = sp;
            Grid.SetColumn(c, col);
            return c;
        }

        private UIElement BuildOverview(WeekDef wk)
        {
            StackPanel sp = new StackPanel();

            // 5-KPI Metric Strip (cleanly scoped to Overview so other tabs stay spacious!)
            Grid kpi = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            for (int i = 0; i < 5; i++) kpi.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            int ds = _eng.DoneSkills(); int ip = _eng.InProgressSkills();
            int dw = _eng.DoneWeeks(); int dp = _eng.DoneProjects();
            int azD = TrackerEngine.DaysUntil("2027-02-21");
            int ckaD = TrackerEngine.DaysUntil("2027-04-11");
            kpi.Children.Add(MakeKpiCard("35 CORE SKILLS", ds + " / 35", ip > 0 ? (ip + " in progress (blue)") : "Click Skills to track", Theme.Green, ds * 100.0 / 35.0, 0, 4));
            kpi.Children.Add(MakeKpiCard("48 WEEKS (960H)", dw + " / 48", "Active: " + wk.Id + " · " + wk.Phase, Theme.Sky, dw * 100.0 / 48.0, 1, 4));
            kpi.Children.Add(MakeKpiCard("18 PROJECTS", dp + " / 18", "8 AWS · 8 AZ · CAP · OCP", Theme.Indigo, dp * 100.0 / 18.0, 2, 4));
            kpi.Children.Add(MakeKpiCard("AZ-104 EXAM", azD > 0 ? azD + "d" : "Due!", "Target: Sun Feb 21, 2027", Theme.Sky, -1, 3, 4));
            kpi.Children.Add(MakeKpiCard("CKA EXAM", ckaD > 0 ? ckaD + "d" : "Due!", "Target: Sun Apr 11, 2027", Theme.Green, -1, 4, 4));
            sp.Children.Add(kpi);

            // Live Cert Exam Domain Readiness Matrix (AZ-104 · CKA · SAA-C03)
            sp.Children.Add(CertReadinessUI.BuildMatrixSection(
                _eng,
                delegate(string labId)
                {
                    LabPlaygroundUI.SelectChallenge(labId);
                    _labsPlaygroundMode = true;
                    SwitchToTab("labs");
                },
                delegate { ExamSimulator.Show(this, _eng, delegate { RefreshAll(); }); }
            ));

            // Active Week hero card
            Border aw = new Border();
            aw.Background = Theme.BrushHex("#0E1A30");
            aw.BorderBrush = Theme.BlueBorder;
            aw.BorderThickness = new Thickness(1);
            aw.CornerRadius = new CornerRadius(14);
            aw.Padding = new Thickness(18, 15, 18, 15);
            aw.Margin = new Thickness(0, 0, 0, 12);

            StackPanel aws = new StackPanel();
            aws.Children.Add(new TextBlock { Text = "ACTIVE WEEK · " + wk.Id + " (" + wk.Phase + ")   ·   " + wk.Dates, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Green });
            aws.Children.Add(new TextBlock { Text = wk.Title, FontSize = 18, FontWeight = FontWeights.Bold, Foreground = Theme.Text, Margin = new Thickness(0, 4, 0, 2) });
            aws.Children.Add(new TextBlock { Text = "Exit Gate: " + wk.Gate + "   ·   Slots: Mon–Fri 08–10 AM · Sat–Sun 08–10 AM & 08–11 PM", FontSize = 12, Foreground = Theme.Muted });

            WrapPanel wkSkills = new WrapPanel { Margin = new Thickness(0, 11, 0, 12) };
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                if (!sk.WeekIds.Contains(wk.Id)) continue;
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                Button chip = Theme.ActionButton(
                    sk.Name + (!string.IsNullOrEmpty(lbl) ? " (" + lbl + ")" : ""),
                    st == "done" ? Theme.GreenBg : (st == "in-progress" ? Theme.BlueBg : Theme.Card),
                    st == "done" ? Theme.GreenBorder : (st == "in-progress" ? Theme.BlueBorder : Theme.Border),
                    st == "done" ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text),
                    12, 6, 12);
                chip.Margin = new Thickness(0, 0, 8, 6);
                SkillDef cap = sk;
                chip.Click += delegate
                {
                    string curLbl;
                    bool markDone = (_eng.GetSkillState(cap, out curLbl) != "done");
                    if (!Theme.ConfirmToggle(cap.Name, markDone)) return;
                    _eng.ToggleSkill(cap);
                };
                wkSkills.Children.Add(chip);
            }
            aws.Children.Add(wkSkills);

            WrapPanel quick = new WrapPanel();
            AddQuickBtn(quick, "Open " + wk.Id + " Web ↗", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, Catalog.WebBase + "detail.html?week=" + wk.Id);
            AddQuickBtn(quick, "Phase 1 Local Labs ($0)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, "app:labs");
            AddQuickBtn(quick, "Install & Fixes ↗", Theme.Card, Theme.Danger, Theme.Danger, Catalog.WebBase + "troubleshooting-guide.html");
            AddQuickBtn(quick, "Hours & Dates Audit", Theme.Card, Theme.Warn, Theme.Warn, "app:audit");
            AddQuickBtn(quick, "Spaced Recap Plan", Theme.Card, Theme.Indigo, Theme.Indigo, "app:recap");
            AddQuickBtn(quick, "Video Audit (127)", Theme.Card, Theme.Border, Theme.Text, "doc:01-Roadmap/video-duration-audit.md");
            Button openDir = Theme.ActionButton("Open Repo Folder", Theme.Card, Theme.Border, Theme.Text, 11, 6, 11.5);
            openDir.Click += delegate { TrackerEngine.OpenUrl(_eng.RepoRoot); };
            quick.Children.Add(openDir);
            aws.Children.Add(quick);
            aw.Child = aws;
            sp.Children.Add(aw);

            // Certs + Syllabus tracker row
            Grid mid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
            mid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border certBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 6, 0) };
            StackPanel cs = new StackPanel();
            cs.Children.Add(new TextBlock { Text = "CERTIFICATION TARGETS", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 10) });
            UniformGrid cg = new UniformGrid { Columns = 2 };
            cg.Children.Add(CertCard("Microsoft AZ-104", "Sun Feb 21, 2027 (W08)", TrackerEngine.DaysUntil("2027-02-21") + " days", Theme.Sky));
            cg.Children.Add(CertCard("CKA (Kubernetes)", "Sun Apr 11, 2027 (W15)", TrackerEngine.DaysUntil("2027-04-11") + " days", Theme.Green));
            cg.Children.Add(CertCard("AWS SAA-C03 (Opt)", "Sun May 23, 2027 (W21)", TrackerEngine.DaysUntil("2027-05-23") + " days", Theme.Warn));
            cg.Children.Add(CertCard("OpenShift EX280 (Opt)", "Sun Dec 26, 2027+ (W48)", TrackerEngine.DaysUntil("2027-12-26") + " days", Theme.Danger));
            cs.Children.Add(cg);
            certBox.Child = cs;
            Grid.SetColumn(certBox, 0);
            mid.Children.Add(certBox);

            Border sylBox = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(6, 0, 0, 0) };
            StackPanel ss = new StackPanel();
            ss.Children.Add(new TextBlock { Text = "LIVE REPO PROGRESS", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(0, 0, 0, 8) });
            double sPct = _eng.Repo.SyllabusTotal > 0 ? (_eng.Repo.SyllabusDone * 100.0 / _eng.Repo.SyllabusTotal) : 0;
            ss.Children.Add(new TextBlock { Text = "Syllabus Checkboxes: " + _eng.Repo.SyllabusDone + " / " + _eng.Repo.SyllabusTotal, FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Theme.Text });
            Border spb = Theme.ProgressBar(sPct, Theme.Green, 8);
            spb.Margin = new Thickness(0, 6, 0, 10);
            ss.Children.Add(spb);
            ss.Children.Add(new TextBlock { Text = "Logged Notes & Trackers: " + _eng.Repo.Notes.Count, FontSize = 12.5, Foreground = Theme.BlueText });
            ss.Children.Add(new TextBlock { Text = "Git: " + _eng.Repo.GitSummary, FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(0, 4, 0, 10) });
            Button openSyl = Theme.ActionButton("Read syllabus-tracker.md", Theme.Card, Theme.Border, Theme.Sky, 11, 6, 11.5);
            openSyl.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            openSyl.Click += delegate { OpenDocInApp("01-Roadmap/syllabus-tracker.md"); };
            ss.Children.Add(openSyl);
            sylBox.Child = ss;
            Grid.SetColumn(sylBox, 1);
            mid.Children.Add(sylBox);
            sp.Children.Add(mid);

            return sp;
        }

        private string SuggestSandboxForWeek(WeekDef wk, int dayIdx, out string label)
        {
            string id = (wk != null && !string.IsNullOrEmpty(wk.Id)) ? wk.Id.ToUpperInvariant() : "W01";
            int wn = 1;
            if (id.StartsWith("W")) int.TryParse(id.Substring(1), out wn);
            if (wn == 1)
            {
                if (dayIdx <= 1) { label = "HW Lab"; return "hardware"; }
                label = "NET 3-Node"; return "networking";
            }
            if (wn == 2) { label = "Ubuntu Linux"; return "linux"; }
            if (wn == 3) { label = "Git / Bash"; return "git"; }
            if (wn >= 4 && wn <= 6) { label = "Azure Azurite"; return "azure"; }
            if (wn >= 7 && wn <= 9) { label = "Docker Engine"; return "docker"; }
            if (wn >= 10 && wn <= 15) { label = "K8s k3d"; return "kubernetes"; }
            if (wn >= 16 && wn <= 19) { label = "AWS LocalStack"; return "aws"; }
            if (wn == 20) { label = "Postgres DB"; return "db-ops"; }
            if (wn >= 21 && wn <= 22) { label = "Nginx Proxy"; return "nginx"; }
            if (wn >= 23 && wn <= 24) { label = "Maven / CI"; return "maven"; }
            if (wn >= 25 && wn <= 26) { label = "Terraform 1.9"; return "terraform"; }
            if (wn >= 27 && wn <= 28) { label = "Combo CI/CD"; return "combo-cicd"; }
            if (wn >= 29 && wn <= 30) { label = "Ansible Pair"; return "ansible"; }
            if (wn >= 31 && wn <= 32) { label = "Vault Secrets"; return "vault"; }
            if (wn == 33) { label = "Combo GitOps"; return "combo-gitops"; }
            if (wn >= 34 && wn <= 35) { label = "Python SRE"; return "python"; }
            if (wn >= 36 && wn <= 38) { label = "Obs Stack"; return "combo-obs"; }
            if (wn >= 39 && wn <= 40) { label = "ChromaDB RAG"; return "rag"; }
            label = "OpenShift 4"; return "openshift";
        }

        private void HandleNavTarget(string target)
        {
            if (string.IsNullOrEmpty(target)) return;
            if (target.StartsWith("app:sandbox:"))
            {
                string sbId = target.Substring(12);
                SandboxLabUI.FocusSandbox(sbId);
                _activeTab = "sandbox";
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (target.StartsWith("app:lab:"))
            {
                string labId = target.Substring(8);
                LabPlaygroundUI.SelectChallenge(labId);
                _labsPlaygroundMode = true;
                _activeTab = "labs";
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                if (_bodyScroll != null) _bodyScroll.ScrollToTop();
                return;
            }
            if (target.StartsWith("app:day:"))
            {
                int dayNum;
                if (int.TryParse(target.Substring(8), out dayNum) && dayNum >= 0 && dayNum <= 6)
                    _viewDayIdx = dayNum;
                _activeTab = "today";
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                if (_bodyScroll != null) _bodyScroll.ScrollToTop();
                return;
            }
            if (target.StartsWith("app:qa:"))
            {
                _qaTopic = target.Substring(7);
                _qaOrder = null;
                _activeTab = "qa";
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (target.StartsWith("app:"))
            {
                _activeTab = target.Substring(4);
                RenderTabs();
                RenderActiveTab(_eng.CurrentWeek());
                return;
            }
            if (target.StartsWith("doc:"))
            {
                OpenDocInApp(target.Substring(4));
                return;
            }
            TrackerEngine.OpenUrl(target);
        }

        private void AddQuickBtn(WrapPanel host, string text, MediaBrush bg, MediaBrush bd, MediaBrush fg, string url)
        {
            Button b = Theme.ActionButton(text, bg, bd, fg, 11, 6, 11.5);
            b.Margin = new Thickness(0, 0, 7, 6);
            b.Click += delegate { HandleNavTarget(url); };
            host.Children.Add(b);
        }

        private Border CertCard(string name, string dateTxt, string daysTxt, MediaBrush accent)
        {
            Border b = new Border { Background = Theme.PanelSoft, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(11, 9, 11, 9), Margin = new Thickness(0, 0, 7, 7) };
            StackPanel s = new StackPanel();
            s.Children.Add(new TextBlock { Text = name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text });
            s.Children.Add(new TextBlock { Text = daysTxt, FontSize = 17, FontWeight = FontWeights.ExtraBold, Foreground = accent, Margin = new Thickness(0, 2, 0, 1) });
            s.Children.Add(new TextBlock { Text = dateTxt, FontSize = 10.5, Foreground = Theme.Muted });
            b.Child = s;
            return b;
        }

        private void PopulateSkillsGrid()
        {
            if (_skillGridHost == null) return;
            _skillGridHost.Children.Clear();
            string q = (_skillQuery ?? "").Trim().ToLowerInvariant();
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                SkillDef sk = Catalog.Skills[i];
                string lbl;
                string st = _eng.GetSkillState(sk, out lbl);
                if (_skillFilter != "all" && st != _skillFilter) continue;
                if (!string.IsNullOrEmpty(q))
                {
                    string hay = (sk.Name + " " + sk.Category + " " + sk.WeeksText + " " + sk.Slug).ToLowerInvariant();
                    if (!hay.Contains(q)) continue;
                }

                Border card = new Border();
                card.Width = 252;
                card.Margin = new Thickness(0, 0, 9, 9);
                card.CornerRadius = new CornerRadius(10);
                card.BorderThickness = new Thickness(1);
                card.Cursor = Cursors.Hand;
                MediaBrush accent = st == "done" ? Theme.Green : (st == "in-progress" ? Theme.Sky : Theme.BorderStrong);
                if (st == "done") { card.Background = Theme.GreenBg; card.BorderBrush = Theme.GreenBorder; }
                else if (st == "in-progress") { card.Background = Theme.BlueBg; card.BorderBrush = Theme.BlueBorder; }
                else { card.Background = Theme.Panel; card.BorderBrush = Theme.Border; }

                Grid cg = new Grid();
                cg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
                cg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                cg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                Border stripe = new Border { Background = accent, CornerRadius = new CornerRadius(3, 0, 0, 3) };
                cg.Children.Add(stripe);

                StackPanel left = new StackPanel { Margin = new Thickness(11, 10, 8, 10) };
                string pill = !string.IsNullOrEmpty(lbl) ? "  ·  " + lbl : "";
                left.Children.Add(new TextBlock { Text = sk.Name + pill, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = (st == "done") ? Theme.GreenText : (st == "in-progress" ? Theme.BlueText : Theme.Text), TextWrapping = TextWrapping.Wrap });
                left.Children.Add(new TextBlock { Text = sk.Category + " · " + sk.WeeksText, FontSize = 10.5, Foreground = Theme.Muted, Margin = new Thickness(0, 3, 0, 0) });
                Grid.SetColumn(left, 1);
                cg.Children.Add(left);

                StackPanel skBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
                string skNoteRel;
                if (_eng.Repo.NotePathByTopic.TryGetValue(sk.Slug, out skNoteRel))
                {
                    string capSkNote = skNoteRel;
                    Button nBtn = Theme.ActionButton("📘", Theme.PanelSoft, Theme.Border, Theme.BlueText, 6, 3, 10.5);
                    nBtn.Margin = new Thickness(0, 0, 4, 0);
                    nBtn.ToolTip = "Read " + sk.Name + " field manual in app";
                    nBtn.Click += delegate(object s, RoutedEventArgs e)
                    {
                        e.Handled = true;
                        OpenDocInApp(capSkNote);
                    };
                    skBtns.Children.Add(nBtn);
                }
                Button webBtn = Theme.ActionButton("↗", Theme.PanelSoft, Theme.Border, Theme.Sky, 7, 3, 10.5);
                webBtn.ToolTip = "Open web page for " + sk.Name;
                SkillDef cap = sk;
                webBtn.Click += delegate(object s, RoutedEventArgs e)
                {
                    e.Handled = true;
                    TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?topic=" + cap.Slug);
                };
                skBtns.Children.Add(webBtn);
                Grid.SetColumn(skBtns, 2);
                cg.Children.Add(skBtns);

                card.Child = cg;
                card.MouseLeftButtonUp += delegate
                {
                    string curLbl;
                    bool markDone = (_eng.GetSkillState(cap, out curLbl) != "done");
                    if (!Theme.ConfirmToggle(cap.Name, markDone)) return;
                    _eng.ToggleSkill(cap);
                };
                _skillGridHost.Children.Add(card);
            }
        }

        private UIElement BuildSkills()
        {
            StackPanel sp = new StackPanel();
            int cDone = 0, cIp = 0, cPend = 0;
            for (int i = 0; i < Catalog.Skills.Count; i++)
            {
                string l; string st = _eng.GetSkillState(Catalog.Skills[i], out l);
                if (st == "done") cDone++; else if (st == "in-progress") cIp++; else cPend++;
            }

            Border bar = Theme.SectionCard(new Thickness(12, 10, 12, 10), new Thickness(0, 0, 0, 12), Theme.Border);
            WrapPanel filt = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            string[][] opts = new string[][] {
                new string[] { "all", "All (" + Catalog.Skills.Count + ")" },
                new string[] { "done", "Done (" + cDone + ")" },
                new string[] { "in-progress", "In Progress (" + cIp + ")" },
                new string[] { "pending", "Pending (" + cPend + ")" }
            };
            for (int i = 0; i < opts.Length; i++)
            {
                string fv = opts[i][0];
                bool act = (_skillFilter == fv);
                Button fb = Theme.ActionButton(opts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 11, 5, 11.5);
                fb.Margin = new Thickness(0, 0, 6, 0);
                fb.Click += delegate { _skillFilter = fv; RenderActiveTab(_eng.CurrentWeek()); };
                filt.Children.Add(fb);
            }
            TextBox skSearch = new TextBox { Text = _skillQuery, Width = 200, Padding = new Thickness(9, 5, 9, 5), FontSize = 11.5, Margin = new Thickness(6, 0, 8, 0), ToolTip = "Filter skills by name or category" };
            skSearch.TextChanged += delegate { _skillQuery = skSearch.Text; PopulateSkillsGrid(); };
            filt.Children.Add(skSearch);
            filt.Children.Add(new TextBlock { Text = "Click any card to toggle Done", FontSize = 11, Foreground = Theme.Subtle, VerticalAlignment = VerticalAlignment.Center });
            bar.Child = filt;
            sp.Children.Add(bar);

            _skillGridHost = new WrapPanel();
            PopulateSkillsGrid();
            sp.Children.Add(_skillGridHost);
            return sp;
        }

        private void PopulateWeeksList()
        {
            if (_weekListHost == null) return;
            _weekListHost.Children.Clear();
            string q = (_weekQuery ?? "").Trim().ToLowerInvariant();
            string curId = _eng.CurrentWeek().Id;
            for (int i = 0; i < Catalog.Weeks.Count; i++)
            {
                WeekDef wk = Catalog.Weeks[i];
                if (_weekPhaseFilter == "current" && wk.Id != curId) continue;
                if (_weekPhaseFilter == "p1-4" && !Regex.IsMatch(wk.Phase, @"^P[1-4]$")) continue;
                if (_weekPhaseFilter == "p5-8" && !Regex.IsMatch(wk.Phase, @"^P[5-8]$")) continue;
                if (_weekPhaseFilter == "p9-12" && !Regex.IsMatch(wk.Phase, @"^P(9|1[0-2])$")) continue;

                string hay = (wk.Id + " " + wk.Phase + " " + wk.Title + " " + wk.Gate + " " + wk.Dates).ToLowerInvariant();
                if (!string.IsNullOrEmpty(q) && !hay.Contains(q)) continue;
                bool done = false;
                _eng.State.Weeks.TryGetValue(wk.Id, out done);
                bool isCur = (wk.Id == curId);

                Border row = new Border
                {
                    Background = done ? Theme.GreenBg : (isCur ? Theme.BlueBg : Theme.Panel),
                    BorderBrush = done ? Theme.GreenBorder : (isCur ? Theme.BlueBorder : Theme.Border),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 9, 12, 9),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                CheckBox cb = new CheckBox { IsChecked = done, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0), Cursor = Cursors.Hand };
                WeekDef cap = wk;
                cb.Click += delegate
                {
                    bool target = (cb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Id + " · " + cap.Title, target)) { cb.IsChecked = !target; return; }
                    _eng.State.Weeks[cap.Id] = target;
                    _eng.SaveState();
                };
                rg.Children.Add(cb);

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                string curTag = isCur ? "  ·  ACTIVE" : "";
                info.Children.Add(new TextBlock { Text = wk.Id + " (" + wk.Phase + ")" + curTag + "  ·  " + wk.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = done ? Theme.GreenText : (isCur ? Theme.BlueText : Theme.Text) });
                info.Children.Add(new TextBlock { Text = wk.Dates + "   ·   Gate: " + wk.Gate, FontSize = 11, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 0) });
                Grid.SetColumn(info, 1);
                rg.Children.Add(info);

                Button ob = Theme.ActionButton("Open " + wk.Id + " ↗", Theme.Card, Theme.Border, Theme.Sky, 10, 5, 11);
                ob.VerticalAlignment = VerticalAlignment.Center;
                ob.Click += delegate { TrackerEngine.OpenUrl(Catalog.WebBase + "detail.html?week=" + cap.Id); };
                Grid.SetColumn(ob, 2);
                rg.Children.Add(ob);

                row.Child = rg;
                _weekListHost.Children.Add(row);
            }
            if (_weekListHost.Children.Count == 0)
            {
                _weekListHost.Children.Add(new TextBlock { Text = "No weeks match your filter.", FontSize = 12, Foreground = Theme.Muted, Margin = new Thickness(4, 12, 0, 0) });
            }
        }

        private UIElement BuildWeeks()
        {
            StackPanel sp = new StackPanel();
            Border bar = Theme.SectionCard(new Thickness(12, 10, 12, 10), new Thickness(0, 0, 0, 12), Theme.Border);
            WrapPanel srow = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };

            string[][] pOpts = new string[][] {
                new string[] { "all", "All 48" },
                new string[] { "current", "Current" },
                new string[] { "p1-4", "P1–P4" },
                new string[] { "p5-8", "P5–P8" },
                new string[] { "p9-12", "P9–P12" }
            };
            for (int i = 0; i < pOpts.Length; i++)
            {
                string pv = pOpts[i][0];
                bool act = (_weekPhaseFilter == pv);
                Button pb = Theme.ActionButton(pOpts[i][1], act ? Theme.BlueBg : Theme.Card, act ? Theme.BlueBorder : Theme.Border, act ? Theme.BlueText : Theme.Muted, 10, 5, 11);
                pb.Margin = new Thickness(0, 0, 5, 0);
                pb.Click += delegate { _weekPhaseFilter = pv; RenderActiveTab(_eng.CurrentWeek()); };
                srow.Children.Add(pb);
            }

            TextBlock lbl = new TextBlock { Text = "   Search:  ", FontSize = 11.5, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center };
            srow.Children.Add(lbl);
            TextBox search = new TextBox { Text = _weekQuery, Width = 260, Padding = new Thickness(10, 5, 10, 5), FontSize = 12, ToolTip = "Search W01, Azure, CKA, OpenShift... (never loses focus!)" };
            search.TextChanged += delegate { _weekQuery = search.Text; PopulateWeeksList(); };
            srow.Children.Add(search);
            bar.Child = srow;
            sp.Children.Add(bar);

            _weekListHost = new StackPanel();
            PopulateWeeksList();
            sp.Children.Add(_weekListHost);
            return sp;
        }

        private UIElement BuildProjects()
        {
            string[][] milestones = new string[][] {
                new string[] { "arch", "Arch" },
                new string[] { "iac", "IaC/YAML" },
                new string[] { "cicd", "CI/CD" },
                new string[] { "obs", "Obs" },
                new string[] { "readme", "README" },
                new string[] { "demo", "Demo" }
            };
            if (_eng.State.ProjectSteps == null) _eng.State.ProjectSteps = new Dictionary<string, bool>();
            if (_eng.State.ProjectUrls == null) _eng.State.ProjectUrls = new Dictionary<string, string>();

            WrapPanel grid = new WrapPanel();
            for (int i = 0; i < Catalog.Projects.Count; i++)
            {
                ProjectDef pr = Catalog.Projects[i];
                ProjectDef cap = pr;
                bool done = false;
                _eng.State.Projects.TryGetValue(pr.Id, out done);

                int mDone = 0;
                for (int mi = 0; mi < milestones.Length; mi++)
                {
                    bool mv;
                    if (_eng.State.ProjectSteps.TryGetValue(pr.Id + ":" + milestones[mi][0], out mv) && mv) mDone++;
                }

                Border card = new Border
                {
                    Width = 370,
                    Margin = new Thickness(0, 0, 10, 10),
                    Background = done ? Theme.GreenBg : Theme.Panel,
                    BorderBrush = done ? Theme.GreenBorder : Theme.Border,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(11),
                    Padding = new Thickness(13, 11, 13, 11)
                };

                StackPanel info = new StackPanel();
                Grid hdr = new Grid();
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                TextBlock ey = new TextBlock { Text = (done ? "✓ " : "○ ") + pr.Id + " · " + pr.Group + " (" + pr.Week + ")", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = done ? Theme.GreenText : Theme.Sky, VerticalAlignment = VerticalAlignment.Center };
                hdr.Children.Add(ey);

                CheckBox pDoneCb = new CheckBox { Content = done ? " Shipped" : " Mark Done", IsChecked = done, Foreground = done ? Theme.GreenText : Theme.Muted, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Center };
                pDoneCb.Click += delegate
                {
                    bool target = (pDoneCb.IsChecked == true);
                    if (!Theme.ConfirmToggle(cap.Id + " · " + cap.Title, target)) { pDoneCb.IsChecked = !target; return; }
                    _eng.State.Projects[cap.Id] = target;
                    _eng.SaveState();
                };
                Grid.SetColumn(pDoneCb, 1); hdr.Children.Add(pDoneCb);
                info.Children.Add(hdr);

                info.Children.Add(new TextBlock { Text = pr.Title, FontSize = 12.8, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, Margin = new Thickness(0, 3, 0, 6), TextWrapping = TextWrapping.Wrap });

                // 6-Step Portfolio Milestone Pills + Progress Bar
                Border pb = Theme.ProgressBar(mDone * 100.0 / milestones.Length, mDone == milestones.Length ? Theme.Green : Theme.Sky, 4);
                pb.Margin = new Thickness(0, 0, 0, 6);
                info.Children.Add(pb);

                WrapPanel mRow = new WrapPanel { Margin = new Thickness(0, 0, 0, 7) };
                for (int mi = 0; mi < milestones.Length; mi++)
                {
                    string mk = pr.Id + ":" + milestones[mi][0];
                    string ml = milestones[mi][1];
                    bool mOn = false;
                    _eng.State.ProjectSteps.TryGetValue(mk, out mOn);
                    Button mb = Theme.ActionButton((mOn ? "✓ " : "") + ml, mOn ? Theme.GreenBg : Theme.Card, mOn ? Theme.GreenBorder : Theme.Border, mOn ? Theme.GreenText : Theme.Muted, 6, 2, 9.5);
                    mb.Margin = new Thickness(0, 0, 4, 3);
                    mb.ToolTip = "Toggle portfolio milestone: " + ml;
                    mb.Click += delegate
                    {
                        bool curM = false;
                        _eng.State.ProjectSteps.TryGetValue(mk, out curM);
                        _eng.State.ProjectSteps[mk] = !curM;
                        _eng.SaveState();
                    };
                    mRow.Children.Add(mb);
                }
                info.Children.Add(mRow);

                // GitHub / Live Demo Proof URL Row + Local Portfolio Fallback
                string savedUrl = "";
                _eng.State.ProjectUrls.TryGetValue(pr.Id, out savedUrl);
                string relFolder = (pr.Folder ?? "").Trim('/');
                string localFolder = string.IsNullOrEmpty(relFolder) ? "" : System.IO.Path.Combine(_eng.RepoRoot, relFolder.Replace('/', System.IO.Path.DirectorySeparatorChar));
                string localReadme = string.IsNullOrEmpty(localFolder) ? "" : System.IO.Path.Combine(localFolder, "README.md");
                bool hasLocalReadme = !string.IsNullOrEmpty(localReadme) && File.Exists(localReadme);
                bool hasLocalFolder = !string.IsNullOrEmpty(localFolder) && Directory.Exists(localFolder);
                string capLocalFolder = localFolder;

                Grid urlRow = new Grid();
                urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                if (hasLocalFolder)
                {
                    urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                }

                TextBox urlTb = new TextBox
                {
                    Text = savedUrl ?? "",
                    Height = 24,
                    FontSize = 10.2,
                    Padding = new Thickness(6, 2, 6, 2),
                    Background = Theme.BrushHex("#060A13"),
                    Foreground = Theme.Sky,
                    BorderBrush = Theme.Border,
                    BorderThickness = new Thickness(1),
                    ToolTip = hasLocalReadme
                        ? "Optional custom demo/repo URL (leave blank to open " + relFolder + "/README.md in-app)"
                        : "Optional custom demo/repo URL (leave blank to open Portfolio Hub; scaffold via: make -C 07-Projects-Portfolio scaffold ID=" + pr.Id + ")"
                };
                Action saveUrl = delegate
                {
                    string u = (urlTb.Text ?? "").Trim();
                    string prev = "";
                    _eng.State.ProjectUrls.TryGetValue(cap.Id, out prev);
                    if (u != (prev ?? ""))
                    {
                        _eng.State.ProjectUrls[cap.Id] = u;
                        _eng.SaveStateQuiet();
                    }
                };
                urlTb.LostFocus += delegate { saveUrl(); };
                urlTb.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) saveUrl(); };
                urlRow.Children.Add(urlTb);

                Button openUrlBtn = Theme.ActionButton(
                    "Open ↗",
                    hasLocalReadme ? Theme.GreenBg : Theme.Card,
                    hasLocalReadme ? Theme.GreenBorder : Theme.BorderStrong,
                    hasLocalReadme ? Theme.GreenText : Theme.BlueText,
                    7, 2, 9.8);
                openUrlBtn.Margin = new Thickness(5, 0, 0, 0);
                openUrlBtn.ToolTip = hasLocalReadme
                    ? "Open custom URL if set, otherwise open " + relFolder + "/README.md in-app (right-click for Explorer)"
                    : "Planned — opens 07-Projects-Portfolio/README.md in-app (scaffold via: make -C 07-Projects-Portfolio scaffold ID=" + pr.Id + ")";
                openUrlBtn.Click += delegate
                {
                    saveUrl();
                    string u = (urlTb.Text ?? "").Trim();
                    if (!string.IsNullOrEmpty(u))
                    {
                        TrackerEngine.OpenUrl(u);
                        return;
                    }
                    string rFolder = (cap.Folder ?? "").Trim('/');
                    string lReadme = string.IsNullOrEmpty(rFolder) ? "" : System.IO.Path.Combine(_eng.RepoRoot, rFolder.Replace('/', System.IO.Path.DirectorySeparatorChar), "README.md");
                    if (!string.IsNullOrEmpty(lReadme) && File.Exists(lReadme))
                        OpenDocInApp(rFolder + "/README.md");
                    else
                        OpenDocInApp("07-Projects-Portfolio/README.md");
                };
                if (hasLocalFolder)
                {
                    openUrlBtn.MouseRightButtonUp += delegate
                    {
                        if (Directory.Exists(capLocalFolder)) TrackerEngine.OpenUrl(capLocalFolder);
                    };
                }
                Grid.SetColumn(openUrlBtn, 1); urlRow.Children.Add(openUrlBtn);

                if (hasLocalFolder)
                {
                    Button dirBtn = Theme.ActionButton("Dir", Theme.Card, Theme.Border, Theme.Muted, 6, 2, 9.5);
                    dirBtn.Margin = new Thickness(4, 0, 0, 0);
                    dirBtn.ToolTip = "Open local folder in File Explorer: " + relFolder;
                    dirBtn.Click += delegate
                    {
                        if (Directory.Exists(capLocalFolder)) TrackerEngine.OpenUrl(capLocalFolder);
                    };
                    Grid.SetColumn(dirBtn, 2); urlRow.Children.Add(dirBtn);

                    string capRelFolder = relFolder;
                    Button valBtn = Theme.ActionButton("Validate", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 6, 2, 9.5);
                    valBtn.Margin = new Thickness(4, 0, 0, 0);
                    valBtn.ToolTip = "Run $0 CI gate in WSL2 (terraform fmt/validate/mock tests + trivy + gitleaks + yamllint) & stream results in Sandbox Console";
                    valBtn.Click += delegate
                    {
                        _activeTab = "sandbox";
                        SandboxLabUI.RunPortfolioValidation(cap.Id, capRelFolder, _eng.RepoRoot, Dispatcher, delegate { RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); });
                        RenderTabs();
                        RenderActiveTab(_eng.CurrentWeek());
                    };
                    Grid.SetColumn(valBtn, 3); urlRow.Children.Add(valBtn);
                }

                info.Children.Add(urlRow);

                card.Child = info;
                grid.Children.Add(card);
            }
            return grid;
        }

        private Border BuildQaCard(QaItem q, bool startOpen)
        {
            bool mastered = _eng.IsQaMastered(q);
            Border card = new Border
            {
                Background = mastered ? Theme.GreenBg : Theme.PanelSoft,
                BorderBrush = mastered ? Theme.GreenBorder : Theme.Border,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 0, 0, 7)
            };
            StackPanel cs = new StackPanel();
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            CheckBox cb = new CheckBox { IsChecked = mastered, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 2, 10, 0), Cursor = Cursors.Hand, ToolTip = "Mark Mastered" };
            QaItem capQ = q;
            cb.Click += delegate
            {
                bool target = (cb.IsChecked == true);
                if (!Theme.ConfirmToggle(capQ.Topic.ToUpperInvariant() + " Q#" + (capQ.Index + 1) + ": " + capQ.Question, target)) { cb.IsChecked = !target; return; }
                _eng.ToggleQa(capQ);
            };
            top.Children.Add(cb);

            QaReviewMeta rev = _eng.GetQaReview(q);
            bool isDue = _eng.IsQaDue(q);
            string smBadge = "";
            MediaBrush eyebrowFg = mastered ? Theme.GreenText : Theme.Muted;
            if (isDue)
            {
                smBadge = "  ·  DUE / WEAK" + (rev != null && rev.MissCount > 0 ? (" (" + rev.MissCount + "x miss)") : "");
                eyebrowFg = Theme.Warn;
            }
            else if (rev != null && !string.IsNullOrEmpty(rev.NextDue))
            {
                smBadge = "  ·  " + (rev.Rating ?? "good").ToUpperInvariant() + " (NEXT " + rev.NextDue + ")";
                eyebrowFg = rev.Rating == "easy" ? Theme.Sky : Theme.GreenText;
            }
            else if (mastered)
            {
                smBadge = "  ·  MASTERED";
            }

            StackPanel ql = new StackPanel();
            ql.Children.Add(new TextBlock { Text = q.Topic.ToUpperInvariant() + "  ·  Q#" + (q.Index + 1) + smBadge, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = eyebrowFg });
            TextBox qTxt = LabPlaygroundUI.MakeSelectableText(q.Question, mastered ? Theme.GreenText : Theme.Text, 12.5, "Segoe UI", true);
            qTxt.Margin = new Thickness(0, 1, 0, 0);
            ql.Children.Add(qTxt);
            Grid.SetColumn(ql, 1);
            top.Children.Add(ql);

            Border ansBox = new Border
            {
                Visibility = startOpen ? Visibility.Visible : Visibility.Collapsed,
                Background = Theme.BrushArgb(90, 52, 211, 153),
                BorderBrush = Theme.Green,
                BorderThickness = new Thickness(3, 0, 0, 0),
                CornerRadius = new CornerRadius(0, 6, 6, 0),
                Padding = new Thickness(10, 7, 10, 7),
                Margin = new Thickness(26, 7, 0, 2)
            };
            StackPanel ansSp = new StackPanel();
            ansSp.Children.Add(LabPlaygroundUI.MakeSelectableText(q.Answer, Theme.Text, 12, "Segoe UI", false));

            WrapPanel rateRow = new WrapPanel { Margin = new Thickness(0, 8, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            rateRow.Children.Add(new TextBlock { Text = "SPACED RECALL: ", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) });

            Button bAgain = Theme.ActionButton("Again (D+1)", Theme.Card, Theme.Danger, Theme.Danger, 8, 3, 10);
            bAgain.Margin = new Thickness(0, 0, 5, 0);
            bAgain.ToolTip = "Missed it — schedule for tomorrow & prioritize in Daily Snap Check";
            bAgain.Click += delegate { _eng.RateQa(capQ, "again"); };
            rateRow.Children.Add(bAgain);

            Button bGood = Theme.ActionButton("Good (D+3/7)", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 8, 3, 10);
            bGood.Margin = new Thickness(0, 0, 5, 0);
            bGood.ToolTip = "Solid recall — schedules D+3 -> D+7 -> D+14 & marks Mastered";
            bGood.Click += delegate { _eng.RateQa(capQ, "good"); };
            rateRow.Children.Add(bGood);

            Button bEasy = Theme.ActionButton("Easy (D+14/30)", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 8, 3, 10);
            bEasy.ToolTip = "Instant mastery — schedules D+14 -> D+30 & marks Mastered";
            bEasy.Click += delegate { _eng.RateQa(capQ, "easy"); };
            rateRow.Children.Add(bEasy);

            ansSp.Children.Add(rateRow);
            ansBox.Child = ansSp;

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(8, 0, 0, 0) };
            Button aiBtn = Theme.ActionButton("AI Prompt", Theme.Card, Theme.Indigo, Theme.Indigo, 8, 4, 10.2);
            aiBtn.Margin = new Thickness(0, 0, 5, 0);
            aiBtn.ToolTip = "Copy a ready-made Senior 5-YOE SRE prompt for Gemini/ChatGPT/Google";
            aiBtn.Click += delegate
            {
                try
                {
                    string prompt = "Explain this like a 5-YOE Senior DevOps/SRE with: (1) plain-English definition, (2) real-world analogy, (3) exact commands/flags/numbers, (4) 1 real production incident & fix, and (5) AWS/Azure/K8s trade-offs: " + (capQ.Question ?? "");
                    Clipboard.SetText(prompt);
                    aiBtn.Content = "Copied!";
                    DispatcherTimer resetT = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
                    resetT.Tick += delegate { resetT.Stop(); aiBtn.Content = "AI Prompt"; };
                    resetT.Start();
                }
                catch { }
            };
            btnRow.Children.Add(aiBtn);

            Button cpBtn = Theme.ActionButton("Copy", Theme.Card, Theme.Border, Theme.Muted, 9, 4, 10.5);
            cpBtn.Margin = new Thickness(0, 0, 5, 0);
            cpBtn.ToolTip = "Copy question to clipboard (paste into Gemini or Google)";
            cpBtn.Click += delegate
            {
                try
                {
                    Clipboard.SetText(capQ.Question ?? "");
                    cpBtn.Content = "Copied!";
                    DispatcherTimer resetT = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
                    resetT.Tick += delegate { resetT.Stop(); cpBtn.Content = "Copy"; };
                    resetT.Start();
                }
                catch { }
            };
            btnRow.Children.Add(cpBtn);

            Button revBtn = Theme.ActionButton(startOpen ? "Hide" : "Answer", Theme.Card, Theme.Border, Theme.Sky, 9, 4, 10.5);
            revBtn.Click += delegate
            {
                bool open = (ansBox.Visibility == Visibility.Visible);
                ansBox.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
                revBtn.Content = open ? "Answer" : "Hide";
            };
            btnRow.Children.Add(revBtn);
            Grid.SetColumn(btnRow, 2);
            top.Children.Add(btnRow);

            cs.Children.Add(top);
            cs.Children.Add(ansBox);
            card.Child = cs;
            return card;
        }

        private void PopulateQaList()
        {
            if (_qaListHost == null) return;
            _qaListHost.Children.Clear();
            string q = (_qaQuery ?? "").Trim().ToLowerInvariant();
            List<QaItem> items = _qaOrder != null ? _qaOrder : GetFilteredQaPool();
            if (!string.IsNullOrEmpty(q))
            {
                items = items.Where(it =>
                    it.Question.ToLowerInvariant().Contains(q) ||
                    it.Answer.ToLowerInvariant().Contains(q) ||
                    it.Topic.ToLowerInvariant().Contains(q)
                ).ToList();
            }
            int showCap = Math.Min(items.Count, 80);
            if (_qaCountTxt != null)
            {
                _qaCountTxt.Text = (_qaCompletedOnly && items.Count == 0)
                    ? "No questions unlocked yet — complete videos or mark a topic Done in 35 Skills to unlock its Q&As!"
                    : ("Showing " + showCap + " of " + items.Count + " questions" + (_qaCompletedOnly ? " (unlocked from your completed/started topics)" : "") + (items.Count > 80 ? " — pick a topic or search to narrow down" : ""));
            }
            for (int i = 0; i < showCap; i++)
            {
                _qaListHost.Children.Add(BuildQaCard(items[i], _qaExpandAll));
            }
        }

        private UIElement BuildQaBank()
        {
            StackPanel sp = new StackPanel();
            Border bar = Theme.SectionCard(new Thickness(14, 11, 14, 11), new Thickness(0, 0, 0, 12), Theme.Border);
            WrapPanel wp = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };

            List<string> unlockedTopics = _eng.GetUnlockedQaTopics();
            CheckBox onlyDoneCb = new CheckBox { Content = "Completed / Started only (" + unlockedTopics.Count + "/35)", IsChecked = _qaCompletedOnly, Foreground = Theme.GreenText, FontSize = 11.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 4), Cursor = Cursors.Hand };
            onlyDoneCb.Click += delegate
            {
                _qaCompletedOnly = (onlyDoneCb.IsChecked == true);
                _qaTopic = "all";
                _qaOrder = null;
                RenderActiveTab(_eng.CurrentWeek());
            };
            wp.Children.Add(onlyDoneCb);

            int dueCnt = _eng.DueQaCount(_qaCompletedOnly);
            CheckBox dueCb = new CheckBox { Content = "Due / Weak only (" + dueCnt + ")", IsChecked = _qaDueOnly, Foreground = dueCnt > 0 ? Theme.Warn : Theme.Muted, FontSize = 11.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 4), Cursor = Cursors.Hand };
            dueCb.Click += delegate
            {
                _qaDueOnly = (dueCb.IsChecked == true);
                _qaOrder = null;
                PopulateQaList();
            };
            wp.Children.Add(dueCb);

            Button examBtn = Theme.ActionButton("Start Timed Exam", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 10, 4, 11);
            examBtn.Margin = new Thickness(0, 0, 10, 4);
            examBtn.ToolTip = "Launch Timed Cert / Interview Exam Simulator (10/20/30 Qs, 70% pass bar, auto-SM-2 miss flagging)";
            examBtn.Click += delegate { ExamSimulator.Show(this, _eng, delegate { RefreshAll(); }); };
            wp.Children.Add(examBtn);

            ComboBox topicBox = new ComboBox { Width = 165, Margin = new Thickness(0, 0, 8, 4), FontSize = 12 };
            topicBox.Items.Add("all");
            IEnumerable<string> topicKeys = _qaCompletedOnly ? unlockedTopics.OrderBy(k => k) : _eng.Repo.QaByTopic.Keys.OrderBy(k => k);
            foreach (string key in topicKeys) topicBox.Items.Add(key);
            if (!topicBox.Items.Contains(_qaTopic)) _qaTopic = "all";
            topicBox.SelectedItem = _qaTopic;
            topicBox.SelectionChanged += delegate
            {
                if (topicBox.SelectedItem != null)
                {
                    _qaTopic = topicBox.SelectedItem.ToString();
                    _qaOrder = null;
                    PopulateQaList();
                }
            };
            wp.Children.Add(topicBox);

            TextBox srch = new TextBox { Text = _qaQuery, Width = 240, Padding = new Thickness(9, 5, 9, 5), FontSize = 12, Margin = new Thickness(0, 0, 8, 4), ToolTip = "Search questions & answers (never loses focus!)" };
            srch.TextChanged += delegate { _qaQuery = srch.Text; PopulateQaList(); };
            wp.Children.Add(srch);

            Button expBtn = Theme.ActionButton(_qaExpandAll ? "Hide Answers" : "Reveal All", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 10, 5, 11);
            expBtn.Margin = new Thickness(0, 0, 6, 4);
            expBtn.Click += delegate { _qaExpandAll = !_qaExpandAll; RenderActiveTab(_eng.CurrentWeek()); };
            wp.Children.Add(expBtn);

            Button shufBtn = Theme.ActionButton("Shuffle", Theme.Card, Theme.Border, Theme.Warn, 10, 5, 11);
            shufBtn.Margin = new Thickness(0, 0, 10, 4);
            shufBtn.Click += delegate
            {
                List<QaItem> pool = GetFilteredQaPool();
                Random rng = new Random();
                for (int i = pool.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    QaItem tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
                }
                _qaOrder = pool;
                PopulateQaList();
            };
            wp.Children.Add(shufBtn);

            wp.Children.Add(new TextBlock { Text = "Mastered: " + _eng.MasteredQaCount() + " / " + _eng.TotalQaCount(), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Theme.GreenText, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 0, 4) });
            bar.Child = wp;
            sp.Children.Add(bar);

            _qaCountTxt = new TextBlock { FontSize = 11.5, Foreground = Theme.Muted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 0, 0, 8) };
            sp.Children.Add(_qaCountTxt);
            _qaListHost = new StackPanel();
            PopulateQaList();
            sp.Children.Add(_qaListHost);
            return sp;
        }

        private List<QaItem> GetFilteredQaPool()
        {
            List<QaItem> pool = new List<QaItem>();
            List<string> unlocked = _eng.GetUnlockedQaTopics();
            if (_qaTopic == "all")
            {
                if (_qaCompletedOnly)
                {
                    for (int i = 0; i < unlocked.Count; i++)
                    {
                        if (_eng.Repo.QaByTopic.ContainsKey(unlocked[i]))
                            pool.AddRange(_eng.Repo.QaByTopic[unlocked[i]]);
                    }
                }
                else
                {
                    foreach (KeyValuePair<string, List<QaItem>> kv in _eng.Repo.QaByTopic) pool.AddRange(kv.Value);
                }
            }
            else if (_eng.Repo.QaByTopic.ContainsKey(_qaTopic))
            {
                if (!_qaCompletedOnly || unlocked.Contains(_qaTopic))
                    pool.AddRange(_eng.Repo.QaByTopic[_qaTopic]);
            }
            if (_qaDueOnly)
            {
                pool = pool.Where(q => _eng.IsQaDue(q)).ToList();
            }
            return pool;
        }

        private UIElement BuildNotesAndGit()
        {
            StackPanel sp = new StackPanel();

            // 2-Column Control Deck: Git Sync | Preferences & Backups
            Grid deck = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            deck.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });
            deck.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            deck.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border gc = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0), Theme.BorderStrong);
            StackPanel gs = new StackPanel();
            gs.Children.Add(new TextBlock { Text = "GIT SYNC & TRACKER AUTOMATION", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Sky, Margin = new Thickness(0, 0, 0, 6) });
            gs.Children.Add(new TextBlock { Text = "Latest: " + _eng.Repo.LastCommit, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap });
            gs.Children.Add(new TextBlock { Text = "Working Tree: " + _eng.Repo.GitSummary, FontSize = 11.5, Foreground = Theme.Muted, Margin = new Thickness(0, 2, 0, 12) });

            TextBlock syncOut = new TextBlock { FontSize = 11.5, Foreground = Theme.GreenText, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            WrapPanel bar = new WrapPanel();
            Button syncBtn = Theme.ActionButton("Commit & Push to GitHub", Theme.GreenBg, Theme.GreenBorder, Theme.GreenText, 13, 7, 11.5);
            syncBtn.Margin = new Thickness(0, 0, 8, 6);
            syncBtn.Click += delegate
            {
                syncBtn.IsEnabled = false;
                syncOut.Text = "Syncing with GitHub…";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    string res = _eng.SyncStudyNotesToGit();
                    Dispatcher.Invoke(new Action(delegate
                    {
                        syncOut.Text = res;
                        syncBtn.IsEnabled = true;
                    }));
                });
            };
            bar.Children.Add(syncBtn);

            Button syncMdBtn = Theme.ActionButton("Sync Trackers Now", Theme.BlueBg, Theme.BlueBorder, Theme.BlueText, 12, 7, 11.5);
            syncMdBtn.Margin = new Thickness(0, 0, 8, 6);
            syncMdBtn.ToolTip = "Update Markdown video tables (Pending → Done) & data/week-notes.js from progress.json without pushing";
            syncMdBtn.Click += delegate
            {
                string msg = _eng.SyncMarkdownTrackersFromProgress();
                _eng.RefreshRepo(true);
                syncOut.Text = msg;
            };
            bar.Children.Add(syncMdBtn);

            Button repoBtn = Theme.ActionButton("Open Folder", Theme.Card, Theme.Border, Theme.Text, 11, 7, 11.5);
            repoBtn.Margin = new Thickness(0, 0, 0, 6);
            repoBtn.Click += delegate { TrackerEngine.OpenUrl(_eng.RepoRoot); };
            bar.Children.Add(repoBtn);
            gs.Children.Add(bar);
            gs.Children.Add(syncOut);
            gc.Child = gs;
            Grid.SetColumn(gc, 0);
            deck.Children.Add(gc);

            Border pc = Theme.SectionCard(new Thickness(16, 14, 16, 14), new Thickness(0), Theme.Border);
            StackPanel ps = new StackPanel();
            ps.Children.Add(new TextBlock { Text = "PREFERENCES & LOCAL BACKUPS", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Indigo, Margin = new Thickness(0, 0, 0, 8) });

            CheckBox autoCb = new CheckBox { Content = "Auto-start Widget on Windows boot", IsChecked = TrackerEngine.IsAutoStartEnabled(), Foreground = Theme.Text, FontSize = 12, Margin = new Thickness(0, 0, 0, 8), Cursor = Cursors.Hand };
            autoCb.Click += delegate
            {
                try { TrackerEngine.SetAutoStart(autoCb.IsChecked == true); syncOut.Text = (autoCb.IsChecked == true) ? "Startup shortcut enabled!" : "Startup shortcut removed."; }
                catch (Exception ex) { syncOut.Text = "Startup shortcut error: " + ex.Message; }
            };
            ps.Children.Add(autoCb);

            CheckBox remCb = new CheckBox { Content = "Study-slot tray reminders (08:00 / 09:00 / 09:45)", IsChecked = _eng.State.SlotReminders, Foreground = Theme.Text, FontSize = 12, Margin = new Thickness(0, 0, 0, 8), Cursor = Cursors.Hand };
            remCb.Click += delegate { _eng.State.SlotReminders = (remCb.IsChecked == true); _eng.SaveState(); syncOut.Text = "Reminders " + (_eng.State.SlotReminders ? "enabled." : "muted."); };
            ps.Children.Add(remCb);

            CheckBox drCb = new CheckBox { Content = "Auto-backup progress to GitHub every 30m & on exit (DR)", IsChecked = _eng.State.AutoGitBackup, Foreground = Theme.GreenText, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4), Cursor = Cursors.Hand };
            drCb.ToolTip = "Safely commits & pushes only progress.json, week-notes.js, live-stats.js & study notes (never secrets!)";
            drCb.Click += delegate { _eng.State.AutoGitBackup = (drCb.IsChecked == true); _eng.SaveState(); syncOut.Text = "GitHub DR Auto-Backup " + (_eng.State.AutoGitBackup ? "enabled (every 30m + on exit)." : "paused."); };
            ps.Children.Add(drCb);

            string drInfo = "Last Cloud DR Backup: " + (string.IsNullOrEmpty(_eng.State.LastGitBackupIso) ? "Not yet pushed this session" : _eng.State.LastGitBackupIso)
                + (string.IsNullOrEmpty(_eng.LastGitBackupStatus) ? "" : ("  ·  " + _eng.LastGitBackupStatus));
            ps.Children.Add(new TextBlock { Text = drInfo, FontSize = 10.5, Foreground = Theme.Muted, Margin = new Thickness(22, 0, 0, 10), TextWrapping = TextWrapping.Wrap });

            WrapPanel bakRow = new WrapPanel();
            Button bakBtn = Theme.ActionButton("Open Backups (" + _eng.BackupCount() + ")", Theme.Card, Theme.BorderStrong, Theme.Sky, 11, 6, 11.2);
            bakBtn.Margin = new Thickness(0, 0, 6, 6);
            bakBtn.Click += delegate
            {
                try
                {
                    if (!Directory.Exists(_eng.BackupDir)) Directory.CreateDirectory(_eng.BackupDir);
                    TrackerEngine.OpenUrl(_eng.BackupDir);
                }
                catch { }
            };
            bakRow.Children.Add(bakBtn);

            Button logBtn = Theme.ActionButton("Open Crash Logs (" + ResourceGuard.LogFileCount() + ")", Theme.Card, Theme.Border, Theme.Muted, 11, 6, 11.2);
            logBtn.Margin = new Thickness(0, 0, 0, 6);
            logBtn.ToolTip = "14-day rolling unhandled exception & crash logs (gitignored)";
            logBtn.Click += delegate
            {
                try
                {
                    if (!string.IsNullOrEmpty(ResourceGuard.LogDir))
                    {
                        if (!Directory.Exists(ResourceGuard.LogDir)) Directory.CreateDirectory(ResourceGuard.LogDir);
                        TrackerEngine.OpenUrl(ResourceGuard.LogDir);
                    }
                }
                catch { }
            };
            bakRow.Children.Add(logBtn);
            ps.Children.Add(bakRow);

            List<string> snaps = _eng.ListBackupsNewestFirst();
            if (snaps.Count > 0)
            {
                WrapPanel restRow = new WrapPanel { Margin = new Thickness(0, 2, 0, 0) };
                ComboBox snapBox = new ComboBox { Width = 215, Height = 29, FontSize = 11, Margin = new Thickness(0, 0, 6, 0) };
                for (int si = 0; si < snaps.Count; si++) snapBox.Items.Add(snaps[si]);
                snapBox.SelectedIndex = 0;
                restRow.Children.Add(snapBox);
                Button restBtn = Theme.ActionButton("Restore Snapshot", Theme.Card, Theme.Warn, Theme.Warn, 10, 5, 10.8);
                restBtn.Click += delegate
                {
                    string pick = snapBox.SelectedItem as string;
                    if (string.IsNullOrEmpty(pick)) return;
                    if (!Theme.ConfirmToggle("Restore progress.json from '" + pick + "' (current state auto-saved first)", true)) return;
                    syncOut.Text = _eng.RestoreBackup(pick);
                    RefreshAll();
                };
                restRow.Children.Add(restBtn);
                ps.Children.Add(restRow);
            }
            pc.Child = ps;
            Grid.SetColumn(pc, 2);
            deck.Children.Add(pc);

            sp.Children.Add(deck);

            // 1-Click 6-Point Environment & Sync Doctor (WSL2, Docker, .wslconfig, Disk, Git, Backups)
            sp.Children.Add(SystemDoctorUI.BuildDoctorCard(_eng, Dispatcher, delegate { RenderActiveTab(_eng.CurrentWeek()); }));

            // Runtime Resource & Health Guard Card (live CPU, RAM, Handles, Hung & Timeout telemetry)
            HealthSnapshot hs = ResourceGuard.Sample();
            Border healthCard = Theme.SectionCard(new Thickness(16, 12, 16, 12), new Thickness(0, 0, 0, 14), hs.PtyCircuitOpen ? Theme.Danger : Theme.GreenBorder);
            StackPanel hsp = new StackPanel();
            Grid hTop = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hTop.Children.Add(new TextBlock { Text = "RESOURCE & HEALTH GUARD  ·  WINDOWS PROCESS BENCHMARK", FontSize = 10, FontWeight = FontWeights.Bold, Foreground = hs.PtyCircuitOpen ? Theme.Danger : Theme.Green, VerticalAlignment = VerticalAlignment.Center });
            WrapPanel hBtns = new WrapPanel();
            TextBlock healthTxt = new TextBlock { Text = ResourceGuard.FormatShortLine(hs) + "\nGit avg: " + hs.GitAvgMs + " ms (" + hs.GitTotal + " calls, " + hs.GitTimeouts + " timeouts)  ·  WSL2 avg: " + hs.WslAvgMs + " ms (" + hs.WslTotal + " jobs, " + hs.WslTimeouts + " timeouts)  ·  Responding: " + (hs.Responding ? "YES" : "HUNG"), FontSize = 11.2, Foreground = Theme.Text, TextWrapping = TextWrapping.Wrap, FontFamily = new MediaFontFamily("Consolas"), Margin = new Thickness(0, 2, 0, 0) };
            Button trimBtn = Theme.ActionButton("Trim Idle RAM", Theme.Card, Theme.BorderStrong, Theme.Sky, 9, 4, 10.5);
            trimBtn.Margin = new Thickness(0, 0, 6, 0);
            trimBtn.Click += delegate
            {
                double freed = ResourceGuard.TrimIdleMemory();
                HealthSnapshot ns = ResourceGuard.Sample();
                healthTxt.Text = ResourceGuard.FormatShortLine(ns) + "  ·  Freed " + freed.ToString("0.0") + " MB\nGit avg: " + ns.GitAvgMs + " ms (" + ns.GitTotal + " calls, " + ns.GitTimeouts + " timeouts)  ·  WSL2 avg: " + ns.WslAvgMs + " ms (" + ns.WslTotal + " jobs, " + ns.WslTimeouts + " timeouts)  ·  Responding: " + (ns.Responding ? "YES" : "HUNG");
            };
            hBtns.Children.Add(trimBtn);
            Button refHealthBtn = Theme.ActionButton("Refresh", Theme.Card, Theme.Border, Theme.Muted, 9, 4, 10.5);
            refHealthBtn.Click += delegate
            {
                HealthSnapshot ns = ResourceGuard.Sample();
                healthTxt.Text = ResourceGuard.FormatShortLine(ns) + "\nGit avg: " + ns.GitAvgMs + " ms (" + ns.GitTotal + " calls, " + ns.GitTimeouts + " timeouts)  ·  WSL2 avg: " + ns.WslAvgMs + " ms (" + ns.WslTotal + " jobs, " + ns.WslTimeouts + " timeouts)  ·  Responding: " + (ns.Responding ? "YES" : "HUNG");
            };
            hBtns.Children.Add(refHealthBtn);
            Grid.SetColumn(hBtns, 1);
            hTop.Children.Add(hBtns);
            hsp.Children.Add(hTop);
            hsp.Children.Add(healthTxt);
            healthCard.Child = hsp;
            sp.Children.Add(healthCard);

            // Logged Notes List
            sp.Children.Add(new TextBlock { Text = "LOGGED NOTES & LAB LINKS (FROM data/week-notes.js)", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Theme.Muted, Margin = new Thickness(2, 0, 0, 8) });
            for (int i = 0; i < _eng.Repo.Notes.Count; i++)
            {
                NoteEntry ne = _eng.Repo.Notes[i];
                Border nb = new Border { Background = Theme.Panel, BorderBrush = Theme.Border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 10, 14, 10), Margin = new Thickness(0, 0, 0, 7) };
                Grid ng = new Grid();
                ng.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                ng.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                StackPanel nl = new StackPanel();
                nl.Children.Add(new TextBlock { Text = ne.Week + "  ·  " + ne.Type, FontSize = 10.5, Foreground = Theme.Sky, FontWeight = FontWeights.Bold });
                nl.Children.Add(new TextBlock { Text = ne.Title, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Theme.Text, Margin = new Thickness(0, 2, 0, 0) });
                ng.Children.Add(nl);
                Button op = Theme.ActionButton(ne.IsUrl ? "Open" : "Read In App", Theme.Card, Theme.Border, Theme.Sky, 10, 5, 11);
                NoteEntry cap = ne;
                op.Click += delegate
                {
                    if (cap.IsUrl)
                    {
                        if (cap.Target.StartsWith("labs-phase1")) { _activeTab = "labs"; RenderTabs(); RenderActiveTab(_eng.CurrentWeek()); }
                        else TrackerEngine.OpenUrl(Catalog.WebBase + cap.Target);
                    }
                    else OpenDocInApp(cap.Target);
                };
                Grid.SetColumn(op, 1);
                ng.Children.Add(op);
                nb.Child = ng;
                sp.Children.Add(nb);
            }
            return sp;
        }
    }

    public class AppHost : Application
    {
        public bool IsExiting { get; private set; }
        public bool TimerRunning { get; private set; }
        public string TimerLabel { get; private set; }
        private int _timerSeconds = 60 * 60;
        private int _timerPresetMins = 60;
        private int _ticksSinceSave = 0;
        private string _lastNotifiedSlot = "";
        public string TimerText
        {
            get
            {
                int m = _timerSeconds / 60;
                int s = _timerSeconds % 60;
                return m.ToString("00") + ":" + s.ToString("00");
            }
        }
        private TrackerEngine _eng;
        private WidgetWindow _widget;
        private DashboardWindow _dash;
        private WinForms.NotifyIcon _tray;
        private FileSystemWatcher _watcher;
        private DispatcherTimer _clock;
        private DispatcherTimer _focusTick;
        private readonly bool _startWidgetOnly;

        public AppHost(bool startWidgetOnly)
        {
            _startWidgetOnly = startWidgetOnly;
            TimerLabel = "Video Block";
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }

        private void PersistTimerSnapshot(bool isRunning)
        {
            if (_eng == null || _eng.State == null) return;
            StudyAnalyticsEngine.EnsureStateLists(_eng.State);
            FocusTimerState ft = _eng.State.ActiveTimer;
            ft.Label = TimerLabel;
            ft.PresetMins = _timerPresetMins;
            ft.RemainingSec = _timerSeconds;
            ft.WasRunning = isRunning;
            ft.LastSavedUtcIso = DateTime.UtcNow.ToString("o");
            _eng.SaveStateQuiet();
            _ticksSinceSave = 0;
        }

        private void RestoreTimerFromDisk()
        {
            if (_eng == null || _eng.State == null) return;
            StudyAnalyticsEngine.EnsureStateLists(_eng.State);
            FocusTimerState ft = _eng.State.ActiveTimer;
            if (ft.PresetMins < 1) ft.PresetMins = 45;
            if (ft.RemainingSec < 0 || ft.RemainingSec > 180 * 60) ft.RemainingSec = ft.PresetMins * 60;
            if (string.IsNullOrEmpty(ft.Category)) ft.Category = "Lab";
            if (string.IsNullOrEmpty(ft.Label)) ft.Label = StudyAnalyticsEngine.FindPreset(ft.Category).Label;
            if (string.IsNullOrEmpty(ft.Topic)) ft.Topic = "networking";
            _timerPresetMins = ft.PresetMins;
            _timerSeconds = ft.RemainingSec > 0 ? ft.RemainingSec : ft.PresetMins * 60;
            TimerLabel = ft.Label;
            TimerRunning = false;
            if (ft.WasRunning && ft.RemainingSec > 0 && ft.RemainingSec < ft.PresetMins * 60)
            {
                string stamp = "";
                DateTime parsed;
                if (DateTime.TryParse(ft.LastSavedUtcIso, out parsed)) stamp = " from " + parsed.ToLocalTime().ToString("HH:mm");
                ft.RecoveredNotice = "Restored paused session" + stamp + " (" + TimerText + " left · " + ft.Category + " · " + ft.Topic + "). Click Resume!";
                ft.WasRunning = false;
                _eng.SaveStateQuiet();
            }
        }

        public void SetTimer(int mins, string label)
        {
            string cat = label.IndexOf("Lab", StringComparison.OrdinalIgnoreCase) >= 0 ? "Lab"
                : label.IndexOf("Recall", StringComparison.OrdinalIgnoreCase) >= 0 ? "Recall"
                : label.IndexOf("English", StringComparison.OrdinalIgnoreCase) >= 0 ? "English"
                : label.IndexOf("Mock", StringComparison.OrdinalIgnoreCase) >= 0 ? "Mock"
                : "Video";
            SetTimerCategory(cat, mins, label, (_eng != null && _eng.State.ActiveTimer != null) ? _eng.State.ActiveTimer.Topic : "networking");
        }

        public void SetTimerCategory(string category, int mins, string label, string topic)
        {
            IsBreakMode = false;
            TimerRunning = false;
            if (_focusTick != null) _focusTick.Stop();
            _timerPresetMins = mins;
            _timerSeconds = mins * 60;
            TimerLabel = label;
            if (_eng != null && _eng.State != null)
            {
                StudyAnalyticsEngine.EnsureStateLists(_eng.State);
                FocusTimerState ft = _eng.State.ActiveTimer;
                ft.Category = category;
                ft.Topic = string.IsNullOrEmpty(topic) ? ft.Topic : topic;
                ft.Label = label;
                ft.PresetMins = mins;
                ft.RemainingSec = _timerSeconds;
                ft.ActiveSessionId = "";
                ft.RecoveredNotice = "";
                PersistTimerSnapshot(false);
            }
            if (_widget != null) _widget.Render();
        }

        public void SetTimerTopic(string topic)
        {
            if (_eng == null || _eng.State == null) return;
            StudyAnalyticsEngine.EnsureStateLists(_eng.State);
            _eng.State.ActiveTimer.Topic = topic;
            _eng.State.ActiveTimer.ActiveSessionId = "";
            PersistTimerSnapshot(TimerRunning);
        }

        public void ExtendTimer(int extraMins)
        {
            _timerSeconds += extraMins * 60;
            _timerPresetMins += extraMins;
            PersistTimerSnapshot(TimerRunning);
            if (_widget != null) _widget.UpdateTimerText();
        }

        public void FinishCurrentBlock()
        {
            TimerRunning = false;
            if (_focusTick != null) _focusTick.Stop();
            if (_eng != null && _eng.State != null)
            {
                StudyAnalyticsEngine.EnsureStateLists(_eng.State);
                _eng.State.ActiveTimer.ActiveSessionId = "";
                _eng.State.ActiveTimer.RecoveredNotice = "";
            }
            _timerSeconds = _timerPresetMins * 60;
            PersistTimerSnapshot(false);
            if (_widget != null) _widget.Render();
        }

        public bool IsBreakMode { get; private set; }

        public void StartBreak(int mins)
        {
            if (mins < 1) mins = 5;
            IsBreakMode = true;
            _timerPresetMins = mins;
            _timerSeconds = mins * 60;
            TimerLabel = mins + "m Break";
            TimerRunning = true;
            if (_focusTick != null) _focusTick.Start();
            if (_widget != null) _widget.Render();
            if (_dash != null && _dash.IsVisible) { _dash.UpdateTopBar(); _dash.RefreshTimerOnly(); }
        }

        public void ToggleTimer()
        {
            if (IsBreakMode && !TimerRunning) IsBreakMode = false;
            if (_timerSeconds <= 0) _timerSeconds = _timerPresetMins * 60;
            TimerRunning = !TimerRunning;
            if (!IsBreakMode && _eng != null && _eng.State != null)
            {
                StudyAnalyticsEngine.EnsureStateLists(_eng.State);
                _eng.State.ActiveTimer.RecoveredNotice = "";
                if (TimerRunning) StudyAnalyticsEngine.EnsureActiveSession(_eng, _eng.State.ActiveTimer);
            }
            if (_focusTick != null) { if (TimerRunning) _focusTick.Start(); else _focusTick.Stop(); }
            if (!IsBreakMode) PersistTimerSnapshot(TimerRunning);
            if (_widget != null) _widget.Render();
        }

        public void ResetTimer()
        {
            IsBreakMode = false;
            TimerRunning = false;
            if (_focusTick != null) _focusTick.Stop();
            _timerSeconds = _timerPresetMins * 60;
            if (_eng != null && _eng.State != null)
            {
                StudyAnalyticsEngine.EnsureStateLists(_eng.State);
                _eng.State.ActiveTimer.ActiveSessionId = "";
                _eng.State.ActiveTimer.RecoveredNotice = "";
            }
            PersistTimerSnapshot(false);
            if (_widget != null) _widget.Render();
        }

        public void ApplyWidgetScale()
        {
            if (_widget != null) _widget.ApplyScale();
        }

        public void NotifyBalloon(string title, string text)
        {
            try
            {
                if (_tray != null) _tray.ShowBalloonTip(5000, title, text, WinForms.ToolTipIcon.Info);
            }
            catch { }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Theme.InstallGlobalStyles(this);
            _eng = new TrackerEngine();
            VendorLoader.Install(_eng.RepoRoot);
            ResourceGuard.InstallCrashLogger(this, IOPath.Combine(_eng.RepoRoot, "desktop-app"));
            RestoreTimerFromDisk();
            _widget = new WidgetWindow(_eng, this);
            _dash = new DashboardWindow(_eng, this);

            _eng.Changed += delegate
            {
                Dispatcher.Invoke(new Action(delegate
                {
                    if (_widget != null) _widget.Render();
                    if (_dash != null && _dash.IsVisible) _dash.RefreshAll();
                }));
            };

            BuildTray();
            StartWatcher();

            _focusTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _focusTick.Tick += delegate
            {
                if (!TimerRunning) return;
                _timerSeconds--;
                if (IsBreakMode)
                {
                    if (_timerSeconds <= 0)
                    {
                        _timerSeconds = 0;
                        TimerRunning = false;
                        IsBreakMode = false;
                        _focusTick.Stop();
                        try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
                        NotifyBalloon("Break Complete!", "Recharge done — ready for your next Focus Block!");
                        if (_dash != null && _dash.IsVisible) _dash.RefreshAll();
                    }
                    if (_widget != null && _widget.IsVisible) _widget.UpdateTimerText();
                    if (_dash != null && _dash.IsVisible) _dash.RefreshTimerOnly();
                    return;
                }

                StudySession sess = StudyAnalyticsEngine.EnsureActiveSession(_eng, _eng.State.ActiveTimer);
                sess.Seconds += 1;
                sess.EndedUtcIso = DateTime.UtcNow.ToString("o");
                _ticksSinceSave++;

                if (_timerSeconds <= 0)
                {
                    _timerSeconds = 0;
                    TimerRunning = false;
                    _focusTick.Stop();
                    _eng.State.ActiveTimer.ActiveSessionId = "";
                    PersistTimerSnapshot(false);
                    try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
                    NotifyBalloon("DevOps 2027 Timer Done!", TimerLabel + " complete & logged! Click '5m Break' to recharge.");
                    if (_dash != null && _dash.IsVisible) _dash.RefreshAll();
                }
                else if (_ticksSinceSave >= 5)
                {
                    PersistTimerSnapshot(true);
                }
                if (_widget != null && _widget.IsVisible) _widget.UpdateTimerText();
                if (_dash != null && _dash.IsVisible) _dash.RefreshTimerOnly();
            };

            int clockTicks = 0;
            _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            _clock.Tick += delegate
            {
                clockTicks++;
                CheckSlotReminders();
                // Throttle background git polling to every 120s (75% fewer git.exe spawns!)
                if (clockTicks % 4 == 0) _eng.RefreshGitOnlyAsync();
                // Disaster Recovery: auto-backup progress & trackers to GitHub every 30 min when dirty!
                if (clockTicks % 60 == 0 && _eng.State.AutoGitBackup && _eng.Repo.ProgressDirtyCount > 0)
                    _eng.RunAutoGitBackupAsync();
                if (_widget != null && _widget.IsVisible) _widget.Render();
                if (_dash != null && _dash.IsVisible) _dash.RefreshClockOnly();
            };
            _clock.Start();

            ShowWidget();
            if (!_startWidgetOnly) ShowDashboard();
        }

        private Icon BuildTrayIcon()
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.Transparent);
                using (System.Drawing.Drawing2D.LinearGradientBrush bg = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new System.Drawing.Rectangle(0, 0, 32, 32),
                    System.Drawing.Color.FromArgb(15, 23, 42),
                    System.Drawing.Color.FromArgb(30, 41, 59), 45f))
                {
                    g.FillEllipse(bg, 1, 1, 30, 30);
                }
                using (System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(56, 189, 248), 2.2f))
                {
                    g.DrawEllipse(pen, 2, 2, 28, 28);
                }
                using (System.Drawing.Font f = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold))
                using (System.Drawing.SolidBrush tb = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(52, 211, 153)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("27", f, tb, new RectangleF(0, 1, 32, 31), sf);
                }
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        private void BuildTray()
        {
            _tray = new WinForms.NotifyIcon();
            _tray.Icon = BuildTrayIcon();
            _tray.Text = "DevOps 2027 Tracker & Widget";
            _tray.Visible = true;
            _tray.DoubleClick += delegate { ShowDashboard(); };

            WinForms.ContextMenuStrip menu = new WinForms.ContextMenuStrip();
            menu.Items.Add("Open Full Dashboard", null, delegate { ShowDashboard(); });
            menu.Items.Add("Show / Hide Desktop Widget", null, delegate
            {
                if (_widget.IsVisible) _widget.Hide();
                else ShowWidget();
            });
            menu.Items.Add("Refresh Repo Data", null, delegate { _eng.RefreshRepo(true); });
            menu.Items.Add("Open Live Web UI", null, delegate { TrackerEngine.OpenUrl(Catalog.WebBase); });
            menu.Items.Add(new WinForms.ToolStripSeparator());
            menu.Items.Add("Exit Tracker", null, delegate { ExitApp(); });
            _tray.ContextMenuStrip = menu;
        }

        private void StartWatcher()
        {
            try
            {
                _watcher = new FileSystemWatcher(_eng.RepoRoot);
                _watcher.IncludeSubdirectories = true;
                _watcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName;
                _watcher.Filter = "*.md";
                FileSystemEventHandler handler = delegate(object s, FileSystemEventArgs args)
                {
                    if (args.FullPath.IndexOf(".git", StringComparison.OrdinalIgnoreCase) >= 0) return;
                    ThreadPool.QueueUserWorkItem(delegate
                    {
                        Thread.Sleep(500);
                        _eng.RefreshRepo(true);
                    });
                };
                _watcher.Changed += handler;
                _watcher.Created += handler;
                _watcher.EnableRaisingEvents = true;
            }
            catch { }
        }

        public void ShowDashboardTab(string tabId)
        {
            if (_dash == null) return;
            _dash.SwitchToTab(tabId);
            ShowDashboard();
        }

        public void ShowDashboard()
        {
            _dash.RefreshAll();
            if (!_dash.IsVisible) _dash.Show();
            if (_dash.WindowState == WindowState.Minimized) _dash.WindowState = WindowState.Normal;
            _dash.Activate();
        }

        public void ShowWidget()
        {
            _widget.Render();
            if (!_widget.IsVisible) _widget.Show();
            _widget.Activate();
        }

        private void CheckSlotReminders()
        {
            DateTime now = DateTime.Now;
            bool isWknd = (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday);
            string hm = now.ToString("HH:mm");
            string key = now.ToString("yyyy-MM-dd_") + hm;
            if (key == _lastNotifiedSlot) return;

            bool allowDelay = _eng.State.DelayReminders && !_eng.IsDelayReminderSnoozed();
            if (_eng.State.SlotReminders)
            {
                if (hm == "08:00")
                {
                    _lastNotifiedSlot = key;
                    PaceReport pr = allowDelay ? _eng.CurrentPace() : null;
                    string extra = (pr != null && pr.DelayedCount > 0) ? (" (" + pr.DelayedCount + " overdue area(s) — check Pace & Alerts!)") : " You're on track!";
                    NotifyBalloon("DevOps 2027 · 08:00 AM", "Morning study slot started!" + extra);
                }
                else if (!isWknd && hm == "09:00") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 09:00 AM", "Switch to Hands-On Lab (45m)!"); }
                else if (!isWknd && hm == "09:45") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 09:45 AM", "Switch to D+1 Active Recall (15m) & log today."); }
                else if (!isWknd && hm == "09:55")
                {
                    _lastNotifiedSlot = key;
                    PaceReport pr = allowDelay ? _eng.CurrentPace() : null;
                    string extra = (pr != null && pr.DelayedCount > 0) ? (" Also check Pace & Alerts (" + pr.DelayedCount + " item(s) need attention).") : "";
                    NotifyBalloon("DevOps 2027 · 09:55 AM", "Teardown check: verify $0 cloud resources & lab cleanup!" + extra);
                }
                else if (isWknd && hm == "20:00") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 08:00 PM", "Weekend evening build sprint started!"); }
                else if (isWknd && hm == "22:30") { _lastNotifiedSlot = key; NotifyBalloon("DevOps 2027 · 10:30 PM", "Cloud $0 Kill-Switch & Weekly Scorecard time!"); }
            }
            if (allowDelay && hm == "20:30")
            {
                PaceReport pr = _eng.CurrentPace();
                if (pr.DelayedCount > 0)
                {
                    _lastNotifiedSlot = key;
                    NotifyBalloon("DevOps 2027 · Delay Check", pr.Headline + " — open Pace & Alerts to catch up!");
                }
            }
        }

        public void BringDashboardToFront()
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (_dash == null) return;
                if (!_dash.IsVisible) _dash.Show();
                if (_dash.WindowState == WindowState.Minimized) _dash.WindowState = WindowState.Normal;
                _dash.Activate();
                _dash.Topmost = true;
                _dash.Topmost = false;
                _dash.Focus();
            }));
        }

        private void ExitApp()
        {
            IsExiting = true;
            try { VoiceRecorderUI.StopAny(); } catch { }
            try { PersistTimerSnapshot(TimerRunning); } catch { }
            if (_focusTick != null) _focusTick.Stop();
            if (_clock != null) _clock.Stop();
            if (_watcher != null) _watcher.Dispose();
            if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
            // Final DR safety push on clean exit (non-blocking max 10s so app never hangs!)
            try
            {
                if (_eng != null && _eng.State.AutoGitBackup && _eng.Repo.ProgressDirtyCount > 0)
                {
                    System.Threading.Tasks.Task t = System.Threading.Tasks.Task.Run(delegate { _eng.RunAutoGitBackupBlocking(); });
                    t.Wait(10000);
                }
            }
            catch { }
            Shutdown();
        }
    }

    public static class Program
    {
        private const string ActivateEventName = "DevOps2027Tracker_Activate";

        [STAThread]
        public static void Main(string[] args)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "DevOps2027Tracker_SingleInstance", out createdNew))
            {
                if (!createdNew)
                {
                    // Silently wake & bring the existing window straight to the front (zero popup!)
                    try
                    {
                        using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ActivateEventName))
                        {
                            ev.Set();
                        }
                    }
                    catch { }
                    return;
                }
                bool widgetOnly = false;
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--widget", StringComparison.OrdinalIgnoreCase)) widgetOnly = true;
                }
                AppHost app = new AppHost(widgetOnly);
                EventWaitHandle activateEv = new EventWaitHandle(false, EventResetMode.AutoReset, ActivateEventName);
                Thread waiter = new Thread(delegate()
                {
                    while (!app.IsExiting)
                    {
                        if (activateEv.WaitOne(500) && !app.IsExiting)
                            app.BringDashboardToFront();
                    }
                });
                waiter.IsBackground = true;
                waiter.Start();
                app.Run();
                try { activateEv.Dispose(); } catch { }
            }
        }
    }
}
