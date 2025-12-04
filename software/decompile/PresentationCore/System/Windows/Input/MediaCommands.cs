using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004EA RID: 1258
	public static class MediaCommands
	{
		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x001363BA File Offset: 0x001349BA
		public static RoutedUICommand Play
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Play);
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x001363C2 File Offset: 0x001349C2
		public static RoutedUICommand Pause
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Pause);
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06003381 RID: 13185 RVA: 0x001363CA File Offset: 0x001349CA
		public static RoutedUICommand Stop
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Stop);
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06003382 RID: 13186 RVA: 0x001363D2 File Offset: 0x001349D2
		public static RoutedUICommand Record
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Record);
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06003383 RID: 13187 RVA: 0x001363DA File Offset: 0x001349DA
		public static RoutedUICommand NextTrack
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.NextTrack);
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06003384 RID: 13188 RVA: 0x001363E2 File Offset: 0x001349E2
		public static RoutedUICommand PreviousTrack
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.PreviousTrack);
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06003385 RID: 13189 RVA: 0x001363EA File Offset: 0x001349EA
		public static RoutedUICommand FastForward
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.FastForward);
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x001363F2 File Offset: 0x001349F2
		public static RoutedUICommand Rewind
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Rewind);
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06003387 RID: 13191 RVA: 0x001363FA File Offset: 0x001349FA
		public static RoutedUICommand ChannelUp
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.ChannelUp);
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x00136403 File Offset: 0x00134A03
		public static RoutedUICommand ChannelDown
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.ChannelDown);
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06003389 RID: 13193 RVA: 0x0013640C File Offset: 0x00134A0C
		public static RoutedUICommand TogglePlayPause
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.TogglePlayPause);
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x0600338A RID: 13194 RVA: 0x00136415 File Offset: 0x00134A15
		public static RoutedUICommand Select
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.Select);
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x0600338B RID: 13195 RVA: 0x0013641E File Offset: 0x00134A1E
		public static RoutedUICommand IncreaseVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.IncreaseVolume);
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x0600338C RID: 13196 RVA: 0x00136427 File Offset: 0x00134A27
		public static RoutedUICommand DecreaseVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.DecreaseVolume);
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x0600338D RID: 13197 RVA: 0x00136430 File Offset: 0x00134A30
		public static RoutedUICommand MuteVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.MuteVolume);
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600338E RID: 13198 RVA: 0x00136439 File Offset: 0x00134A39
		public static RoutedUICommand IncreaseTreble
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.IncreaseTreble);
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600338F RID: 13199 RVA: 0x00136442 File Offset: 0x00134A42
		public static RoutedUICommand DecreaseTreble
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.DecreaseTreble);
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06003390 RID: 13200 RVA: 0x0013644B File Offset: 0x00134A4B
		public static RoutedUICommand IncreaseBass
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.IncreaseBass);
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06003391 RID: 13201 RVA: 0x00136454 File Offset: 0x00134A54
		public static RoutedUICommand DecreaseBass
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.DecreaseBass);
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06003392 RID: 13202 RVA: 0x0013645D File Offset: 0x00134A5D
		public static RoutedUICommand BoostBass
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.BoostBass);
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06003393 RID: 13203 RVA: 0x00136466 File Offset: 0x00134A66
		public static RoutedUICommand IncreaseMicrophoneVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.IncreaseMicrophoneVolume);
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06003394 RID: 13204 RVA: 0x0013646F File Offset: 0x00134A6F
		public static RoutedUICommand DecreaseMicrophoneVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.DecreaseMicrophoneVolume);
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06003395 RID: 13205 RVA: 0x00136478 File Offset: 0x00134A78
		public static RoutedUICommand MuteMicrophoneVolume
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.MuteMicrophoneVolume);
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06003396 RID: 13206 RVA: 0x00136481 File Offset: 0x00134A81
		public static RoutedUICommand ToggleMicrophoneOnOff
		{
			get
			{
				return MediaCommands._EnsureCommand(MediaCommands.CommandId.ToggleMicrophoneOnOff);
			}
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0013648C File Offset: 0x00134A8C
		private static string GetPropertyName(MediaCommands.CommandId commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case MediaCommands.CommandId.Play:
				result = "Play";
				break;
			case MediaCommands.CommandId.Pause:
				result = "Pause";
				break;
			case MediaCommands.CommandId.Stop:
				result = "Stop";
				break;
			case MediaCommands.CommandId.Record:
				result = "Record";
				break;
			case MediaCommands.CommandId.NextTrack:
				result = "NextTrack";
				break;
			case MediaCommands.CommandId.PreviousTrack:
				result = "PreviousTrack";
				break;
			case MediaCommands.CommandId.FastForward:
				result = "FastForward";
				break;
			case MediaCommands.CommandId.Rewind:
				result = "Rewind";
				break;
			case MediaCommands.CommandId.ChannelUp:
				result = "ChannelUp";
				break;
			case MediaCommands.CommandId.ChannelDown:
				result = "ChannelDown";
				break;
			case MediaCommands.CommandId.TogglePlayPause:
				result = "TogglePlayPause";
				break;
			case MediaCommands.CommandId.IncreaseVolume:
				result = "IncreaseVolume";
				break;
			case MediaCommands.CommandId.DecreaseVolume:
				result = "DecreaseVolume";
				break;
			case MediaCommands.CommandId.MuteVolume:
				result = "MuteVolume";
				break;
			case MediaCommands.CommandId.IncreaseTreble:
				result = "IncreaseTreble";
				break;
			case MediaCommands.CommandId.DecreaseTreble:
				result = "DecreaseTreble";
				break;
			case MediaCommands.CommandId.IncreaseBass:
				result = "IncreaseBass";
				break;
			case MediaCommands.CommandId.DecreaseBass:
				result = "DecreaseBass";
				break;
			case MediaCommands.CommandId.BoostBass:
				result = "BoostBass";
				break;
			case MediaCommands.CommandId.IncreaseMicrophoneVolume:
				result = "IncreaseMicrophoneVolume";
				break;
			case MediaCommands.CommandId.DecreaseMicrophoneVolume:
				result = "DecreaseMicrophoneVolume";
				break;
			case MediaCommands.CommandId.MuteMicrophoneVolume:
				result = "MuteMicrophoneVolume";
				break;
			case MediaCommands.CommandId.ToggleMicrophoneOnOff:
				result = "ToggleMicrophoneOnOff";
				break;
			case MediaCommands.CommandId.Select:
				result = "Select";
				break;
			}
			return result;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x001365E0 File Offset: 0x00134BE0
		internal static string GetUIText(byte commandId)
		{
			string result = string.Empty;
			switch (commandId)
			{
			case 1:
				result = SR.Get("MediaPlayText");
				break;
			case 2:
				result = SR.Get("MediaPauseText");
				break;
			case 3:
				result = SR.Get("MediaStopText");
				break;
			case 4:
				result = SR.Get("MediaRecordText");
				break;
			case 5:
				result = SR.Get("MediaNextTrackText");
				break;
			case 6:
				result = SR.Get("MediaPreviousTrackText");
				break;
			case 7:
				result = SR.Get("MediaFastForwardText");
				break;
			case 8:
				result = SR.Get("MediaRewindText");
				break;
			case 9:
				result = SR.Get("MediaChannelUpText");
				break;
			case 10:
				result = SR.Get("MediaChannelDownText");
				break;
			case 11:
				result = SR.Get("MediaTogglePlayPauseText");
				break;
			case 12:
				result = SR.Get("MediaIncreaseVolumeText");
				break;
			case 13:
				result = SR.Get("MediaDecreaseVolumeText");
				break;
			case 14:
				result = SR.Get("MediaMuteVolumeText");
				break;
			case 15:
				result = SR.Get("MediaIncreaseTrebleText");
				break;
			case 16:
				result = SR.Get("MediaDecreaseTrebleText");
				break;
			case 17:
				result = SR.Get("MediaIncreaseBassText");
				break;
			case 18:
				result = SR.Get("MediaDecreaseBassText");
				break;
			case 19:
				result = SR.Get("MediaBoostBassText");
				break;
			case 20:
				result = SR.Get("MediaIncreaseMicrophoneVolumeText");
				break;
			case 21:
				result = SR.Get("MediaDecreaseMicrophoneVolumeText");
				break;
			case 22:
				result = SR.Get("MediaMuteMicrophoneVolumeText");
				break;
			case 23:
				result = SR.Get("MediaToggleMicrophoneOnOffText");
				break;
			case 24:
				result = SR.Get("MediaSelectText");
				break;
			}
			return result;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x001367C4 File Offset: 0x00134DC4
		internal static InputGestureCollection LoadDefaultGestureFromResource(byte commandId)
		{
			InputGestureCollection inputGestureCollection = new InputGestureCollection();
			switch (commandId)
			{
			case 1:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaPlayKey"), SR.Get("MediaPlayKeyDisplayString"), inputGestureCollection);
				break;
			case 2:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaPauseKey"), SR.Get("MediaPauseKeyDisplayString"), inputGestureCollection);
				break;
			case 3:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaStopKey"), SR.Get("MediaStopKeyDisplayString"), inputGestureCollection);
				break;
			case 4:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaRecordKey"), SR.Get("MediaRecordKeyDisplayString"), inputGestureCollection);
				break;
			case 5:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaNextTrackKey"), SR.Get("MediaNextTrackKeyDisplayString"), inputGestureCollection);
				break;
			case 6:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaPreviousTrackKey"), SR.Get("MediaPreviousTrackKeyDisplayString"), inputGestureCollection);
				break;
			case 7:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaFastForwardKey"), SR.Get("MediaFastForwardKeyDisplayString"), inputGestureCollection);
				break;
			case 8:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaRewindKey"), SR.Get("MediaRewindKeyDisplayString"), inputGestureCollection);
				break;
			case 9:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaChannelUpKey"), SR.Get("MediaChannelUpKeyDisplayString"), inputGestureCollection);
				break;
			case 10:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaChannelDownKey"), SR.Get("MediaChannelDownKeyDisplayString"), inputGestureCollection);
				break;
			case 11:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaTogglePlayPauseKey"), SR.Get("MediaTogglePlayPauseKeyDisplayString"), inputGestureCollection);
				break;
			case 12:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaIncreaseVolumeKey"), SR.Get("MediaIncreaseVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 13:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaDecreaseVolumeKey"), SR.Get("MediaDecreaseVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 14:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaMuteVolumeKey"), SR.Get("MediaMuteVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 15:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaIncreaseTrebleKey"), SR.Get("MediaIncreaseTrebleKeyDisplayString"), inputGestureCollection);
				break;
			case 16:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaDecreaseTrebleKey"), SR.Get("MediaDecreaseTrebleKeyDisplayString"), inputGestureCollection);
				break;
			case 17:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaIncreaseBassKey"), SR.Get("MediaIncreaseBassKeyDisplayString"), inputGestureCollection);
				break;
			case 18:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaDecreaseBassKey"), SR.Get("MediaDecreaseBassKeyDisplayString"), inputGestureCollection);
				break;
			case 19:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaBoostBassKey"), SR.Get("MediaBoostBassKeyDisplayString"), inputGestureCollection);
				break;
			case 20:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaIncreaseMicrophoneVolumeKey"), SR.Get("MediaIncreaseMicrophoneVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 21:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaDecreaseMicrophoneVolumeKey"), SR.Get("MediaDecreaseMicrophoneVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 22:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaMuteMicrophoneVolumeKey"), SR.Get("MediaMuteMicrophoneVolumeKeyDisplayString"), inputGestureCollection);
				break;
			case 23:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaToggleMicrophoneOnOffKey"), SR.Get("MediaToggleMicrophoneOnOffKeyDisplayString"), inputGestureCollection);
				break;
			case 24:
				KeyGesture.AddGesturesFromResourceStrings(SR.Get("MediaSelectKey"), SR.Get("MediaSelectKeyDisplayString"), inputGestureCollection);
				break;
			}
			return inputGestureCollection;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x00136B20 File Offset: 0x00135120
		private static RoutedUICommand _EnsureCommand(MediaCommands.CommandId idCommand)
		{
			if (idCommand >= (MediaCommands.CommandId)0 && idCommand < MediaCommands.CommandId.Last)
			{
				object syncRoot = MediaCommands._internalCommands.SyncRoot;
				lock (syncRoot)
				{
					if (MediaCommands._internalCommands[(int)idCommand] == null)
					{
						RoutedUICommand routedUICommand = new RoutedUICommand(MediaCommands.GetPropertyName(idCommand), typeof(MediaCommands), (byte)idCommand);
						routedUICommand.AreInputGesturesDelayLoaded = true;
						MediaCommands._internalCommands[(int)idCommand] = routedUICommand;
					}
				}
				return MediaCommands._internalCommands[(int)idCommand];
			}
			return null;
		}

		// Token: 0x04002170 RID: 8560
		private static RoutedUICommand[] _internalCommands = new RoutedUICommand[25];

		// Token: 0x020004F4 RID: 1268
		private enum CommandId : byte
		{
			// Token: 0x040021B6 RID: 8630
			Play = 1,
			// Token: 0x040021B7 RID: 8631
			Pause,
			// Token: 0x040021B8 RID: 8632
			Stop,
			// Token: 0x040021B9 RID: 8633
			Record,
			// Token: 0x040021BA RID: 8634
			NextTrack,
			// Token: 0x040021BB RID: 8635
			PreviousTrack,
			// Token: 0x040021BC RID: 8636
			FastForward,
			// Token: 0x040021BD RID: 8637
			Rewind,
			// Token: 0x040021BE RID: 8638
			ChannelUp,
			// Token: 0x040021BF RID: 8639
			ChannelDown,
			// Token: 0x040021C0 RID: 8640
			TogglePlayPause,
			// Token: 0x040021C1 RID: 8641
			IncreaseVolume,
			// Token: 0x040021C2 RID: 8642
			DecreaseVolume,
			// Token: 0x040021C3 RID: 8643
			MuteVolume,
			// Token: 0x040021C4 RID: 8644
			IncreaseTreble,
			// Token: 0x040021C5 RID: 8645
			DecreaseTreble,
			// Token: 0x040021C6 RID: 8646
			IncreaseBass,
			// Token: 0x040021C7 RID: 8647
			DecreaseBass,
			// Token: 0x040021C8 RID: 8648
			BoostBass,
			// Token: 0x040021C9 RID: 8649
			IncreaseMicrophoneVolume,
			// Token: 0x040021CA RID: 8650
			DecreaseMicrophoneVolume,
			// Token: 0x040021CB RID: 8651
			MuteMicrophoneVolume,
			// Token: 0x040021CC RID: 8652
			ToggleMicrophoneOnOff,
			// Token: 0x040021CD RID: 8653
			Select,
			// Token: 0x040021CE RID: 8654
			Last
		}
	}
}
