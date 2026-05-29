# ClipboardFusion Macro Help

## Table of Contents

* [BFS.Application](#bfsapplication): Contains functions to deal with Applications and Processes.
* [BFS.Audio](#bfsaudio): Contains functions to deal with Audio devices and volumes.
* [BFS.Clipboard](#bfsclipboard): Contains functions to deal with the Clipboard.
* [BFS.ClipboardFusion](#bfsclipboardfusion): Contains functions specific to ClipboardFusion.
* [BFS.Dialog](#bfsdialog): Contains functions to show message boxes and get user input.
* [BFS.General](#bfsgeneral): Contains general purpose functions that don't fit into any other groups.
* [BFS.Input](#bfsinput): Contains functions to simulate mouse or keyboard input.
* [BFS.Monitor](#bfsmonitor): Contains functions related to attached desktop monitors.
* [BFS.ScreenSaver](#bfsscreensaver): Contains functions to manage your Screen Savers.
* [BFS.ScriptSettings](#bfsscriptsettings): Contains functions that allow you to read and write setting values that are persisted between running functions and can be shared between functions.
* [BFS.Speech](#bfsspeech): Contains functions to deal with speech recognition and text-to-speech.
* [BFS.Taskbar](#bfstaskbar): Contains functions to deal with the Windows taskbar.
* [BFS.Text](#bfstext): Contains functions to manipulate text strings.
* [BFS.Web](#bfsweb): Contains functions related to web requests and the internet.
* [BFS.Window](#bfswindow): Contains functions to manipulate desktop windows.

---

## [BFS.Application](#bfsapplication)

---

### Description

Gets a list of filenames of all running processes that DisplayFusion has access to see.

### Function

```C#
string[] GetAllRunningApplicationFiles();
```

### Sample

```C#
string[] files = BFS.Application.GetAllRunningApplicationFiles();
```

---

### Description

Gets a list of all running appIDs (processIDs) that DisplayFusion has access to see.

### Function

```C#
uint[] GetAllRunningApplicationIDs();
```

### Sample

```C#
uint[] apps = BFS.Application.GetAllRunningApplicationIDs();
```

---

### Description

Gets the appID (processID) of the given file, if that file is running.

### Function

```C#
uint GetAppIDByFile(string file);
```

### Sample

```C#
uint appID = BFS.Application.GetAppIDByFile("*excel.exe");
```

---

### Description

Gets the appID (processID) of the given window.

### Function

```C#
uint GetAppIDByWindow(IntPtr windowHandle);
```

### Sample

```C#
uint appID = BFS.Application.GetAppIDByWindow(windowHandle);
```

---

### Description

Returns the description of the currently running script.

### Function

```C#
string BFS.General.GetCurrentScriptDescription();
```

### Sample

```C#
string description = BFS.General.GetCurrentScriptDescription();
```

---

### Description

Returns the name of the currently running script.

### Function

```C#
string BFS.General.GetCurrentScriptName();
```

### Sample

```C#
string name = BFS.General.GetCurrentScriptName();
```

---

### Description

This function returns the main filename from the given App ID.

### Function

```C#
string GetMainFileByAppID(uint appID);
```

### Sample

```C#
string file = BFS.Application.GetMainFileByAppID(appID);
```

---

### Description

Returns the full path for the given wildcard for a running process.

### Function

```C#
string GetMainFileByWildcard(string file);
```

### Sample

```C#
string mainfile = GetMainFileByWildcard("*\Outlook.exe");
```

---

### Description

This function returns the main filename from the given window handle.

### Function

```C#
string GetMainFileByWindow(IntPtr windowHandle);
```

### Sample

```C#
string file = BFS.Application.GetMainFileByWindow(windowHandle);
```

---

### Description

Returns the main window handle for the given appID (ProcessID).

### Function

```C#
IntPtr GetMainWindowByAppID(uint appID);
```

### Sample

```C#
IntPtr windowHandle = BFS.Application.GetMainWindowByAppID(appID);
```

---

### Description

Returns the main window handle for the given absolute filename or wildcard.

### Function

```C#
IntPtr GetMainWindowByFile(string file);
```

### Sample

```C#
IntPtr windowHandle = BFS.Application.GetMainWindowByFile("*excel.exe");
```

---

### Description

Checks if the given appID (ProcessID) is running.

### Function

```C#
bool IsAppRunningByAppID(uint appID);
```

### Sample

```C#
bool isRunning = BFS.Application.IsAppRunningByAppID(appID);
```

---

### Description

Checks if the given absolute filename or wildcard is running.

### Function

```C#
bool IsAppRunningByFile(string file);
```

### Sample

```C#
bool isRunning = BFS.Application.IsAppRunningByFile("*excel.exe");
```

---

### Description

Terminates the given appID (ProcessID).

### Function

```C#
bool Kill(uint appID);
```

### Sample

```C#
bool ok = BFS.Application.Kill(appID);
```

---

### Description

Use this function as a replacement for the System.Windows.Forms.Application.Run to support graceful stopping.

### Function

```C#
void Run()  --  Run(Form form)  --  Run(ApplicationContext context)
```

### Sample

```C#
BFS.Application.Run();  --  BFS.Application.Run(new FormMain());  --  BFS.Application.Run(new ApplicationContext());
```

---

### Description

Starts the given application using the command line parameters (optional).

### Function

```C#
uint Start(string filename, string arguments);
```

### Sample

```C#
uint appID = BFS.Application.Start("C:\\Games\\Main.exe", "-Mode=1");
```

---

### Description

Starts a Universal app using the app's ID.

### Function

```C#
uint BFS.Application.StartByAppID(string appID);
```

### Sample

```C#
uint processId = BFS.Application.StartByAppID("MyUwpAppId");
```

---

### Description

Starts the given application using the command line parameters (optional) with a hidden window.

### Function

```C#
uint StartHidden(string filename, string arguments);
```

### Sample

```C#
uint appID = BFS.Application.StartHidden("C:\\Games\\Main.exe", "-Mode=1");
```

---

### Description

Starts the given application using the command line parameters (optional) with a maximized window.

### Function

```C#
uint StartMaximized(string filename, string arguments);
```

### Sample

```C#
uint appID = BFS.Application.StartMaximized("C:\\Games\\Main.exe", "-Mode=1");
```

---

### Description

Starts the given application using the command line parameters (optional) with a minimized window.

### Function

```C#
uint StartMinimized(string filename, string arguments);
```

### Sample

```C#
uint appID = BFS.Application.StartMinimized("C:\\Games\\Main.exe", "-Mode=1");
```

---

### Description

Starts the given application using the command line parameters (optional) and doesn't wait to return the process ID.

### Function

```C#
void StartWithoutWait(string filename, string arguments);
```

### Sample

```C#
BFS.Application.StartWithoutWait("C:\\Games\\Main.exe", "-Mode=1");
```

---

### Description

Waits for the given appID (ProcessID) to exit, stops waiting after 5000ms (5 seconds). Pass 0 for waitMS to wait forever until it exits.

### Function

```C#
bool WaitForExitByAppID(uint appID, uint waitMS);
```

### Sample

```C#
bool exited = BFS.Application.WaitForExitByAppID(appID, 5000);
```

---

### Description

Waits for the given absolute filename or wildcard to exit, stops waiting after 5000ms (5 seconds). Pass 0 for waitMS to wait forever until it exits.

### Function

```C#
bool WaitForExitByFile(uint appID, uint waitMS);
```

### Sample

```C#
bool exited = BFS.Application.WaitForExitByFile("*excel.exe", 5000);
```

## [BFS.Audio](#bfsaudio)

---

### Description

Adjusts the master volume down one tick.

### Function

```C#
bool AdjustVolumeDown();
```

### Sample

```C#
bool ok = BFS.Audio.AdjustVolumeDown();
```

---

### Description

Adjusts the master volume up one tick.

### Function

```C#
bool AdjustVolumeUp();
```

### Sample

```C#
bool ok = BFS.Audio.AdjustVolumeUp();
```

---

### Description

Gets whether or not an application is muted from its process ID.

### Function

```C#
bool GetApplicationMute(uint appID);
```

### Sample

```C#
bool isMuted = BFS.Audio.GetApplicationMute(appID);
```

---

### Description

Gets the volume of an application by its process ID. The returned value will be between 0 and 1.

### Function

```C#
decimal GetApplicationVolume(uint appID);
```

### Sample

```C#
decimal volume = BFS.Audio.SetApplicationVolume(appID);
```

---

### Description

Gets the name of the default playback device for communications.

### Function

```C#
string GetDefaultPlaybackCommunications();
```

### Sample

```C#
string defaultName = BFS.Audio.GetDefaultPlaybackCommunications();
```

---

### Description

Gets the name of the default playback device for sounds.

### Function

```C#
string GetDefaultPlaybackSounds();
```

### Sample

```C#
string defaultName = BFS.Audio.GetDefaultPlaybackSounds();
```

---

### Description

Gets the name of the default recording device for communications.

### Function

```C#
string GetDefaultRecordingCommunications();
```

### Sample

```C#
string defaultName = BFS.Audio.GetDefaultRecordingCommunications();
```

---

### Description

Gets the name of the default recording device for sounds.

### Function

```C#
string GetDefaultRecordingSounds();
```

### Sample

```C#
string defaultName = BFS.Audio.GetDefaultRecordingSounds();
```

---

### Description

Returns the current muted status for the system volume.

### Function

```C#
bool GetMute();
```

### Sample

```C#
bool muted = BFS.Audio.GetMute();
```

---

### Description

Gets a list of all the enabled playback devices.

### Function

```C#
string[] GetPlaybackDevices();
```

### Sample

```C#
string[] devices = GetPlaybackDevices();
```

---

### Description

Gets a list of all the enabled recording devices.

### Function

```C#
string[] GetRecordingDevices();
```

### Sample

```C#
string[] devices = GetRecordingDevices();
```

---

### Description

Gets current the master volume level for the system.

### Function

```C#
decimal GetVolume();
```

### Sample

```C#
decimal volume = BFS.Audio.GetVolume();
```

---

### Description

This function allows you to play an audio file (wav, mp3... etc).

### Function

```C#
bool PlayFile(string filename);
```

### Sample

```C#
bool ok = BFS.Audio.PlayFile("C:\myfile.mp3");
```

---

### Description

This function allows you to play a .wav file.

### Function

```C#
bool PlayWAV(string filename);
```

### Sample

```C#
bool ok = BFS.Audio.PlayWAV("C:\myfile.wav");
```

---

### Description

Sets mute on an application by its process ID.

### Function

```C#
bool SetApplicationMute(uint appID, bool mute);
```

### Sample

```C#
bool ok = BFS.Audio.SetApplicationMute(appID, true);
```

---

### Description

Sets the volume of an application by its process ID. Accepts values between 0 and 1.

### Function

```C#
bool SetApplicationVolume(uint appID, decimal volume);
```

### Sample

```C#
bool ok = BFS.Audio.SetApplicationVolume(appID, 0.5m);
```

---

### Description

Raises the volume of an application to its maximum value by process ID.

### Function

```C#
bool SetApplicationVolumeMax(uint appID);
```

### Sample

```C#
bool ok = BFS.Audio.SetApplicationVolumeMax(appID);
```

---

### Description

Lowers the volume of an application to its minimum value by process ID.

### Function

```C#
bool SetApplicationVolumeMin(uint appID);
```

### Sample

```C#
bool ok = BFS.Audio.SetApplicationVolumeMin(appID);
```

---

### Description

Sets the default playback device for communications (like Skype).

### Function

```C#
bool SetDefaultPlaybackCommunications(string name);
```

### Sample

```C#
bool ok = BFS.Audio.SetDefaultPlaybackCommunications("Main Speakers");
```

---

### Description

Sets the default playback device for sounds, music and applications.

### Function

```C#
bool SetDefaultPlaybackSounds(string name);
```

### Sample

```C#
bool ok = BFS.Audio.SetDefaultPlaybackSounds("Main Speakers");
```

---

### Description

Sets the default recording device for communications (like Skype).

### Function

```C#
bool SetDefaultRecordingCommunications(string name);
```

### Sample

```C#
bool ok = BFS.Audio.SetDefaultRecordingCommunications("Main Microphone");
```

---

### Description

Sets the default recording device for sounds, music and applications.

### Function

```C#
bool SetDefaultRecordingSounds(string name);
```

### Sample

```C#
bool ok = BFS.Audio.SetDefaultRecordingSounds("Main Microphone");
```

---

### Description

Sets the master system volume to muted or unmuted.

### Function

```C#
bool SetMute(bool mute);
```

### Sample

```C#
bool ok = BFS.Audio.SetMute(true);
```

---

### Description

Sets the master system volume.

### Function

```C#
bool SetVolume(decimal volume);
```

### Sample

```C#
bool ok = BFS.Audio.SetVolume(0.5m);
```

---

### Description

Sets the master volume to maximum.

### Function

```C#
bool SetVolumeMax();
```

### Sample

```C#
bool ok = BFS.Audio.SetVolumeMax();
```

---

### Description

Sets the master volume to 0.

### Function

```C#
bool SetVolumeMin();
```

### Sample

```C#
bool ok = BFS.Audio.SetVolumeMin();
```

---

### Description

Toggles the master volume mute on/off.

### Function

```C#
bool ToggleMute();
```

### Sample

```C#
bool ok = BFS.Audio.ToggleMute();
```

## [BFS.Clipboard](#bfsclipboard)

---

### Description

Clears the clipboard.

### Function

```C#
bool Clear();
```

### Sample

```C#
bool ok = BFS.Clipboard.Clear();
```

---

### Description

Copies from the currently active window. (same as pressing Ctrl+C)

### Function

```C#
bool Copy();
```

### Sample

```C#
bool ok = BFS.Clipboard.Copy();
```

---

### Description

Copies from the currently active window and returns the text string that was copied.

### Function

```C#
string CopyText();
```

### Sample

```C#
string text = BFS.Clipboard.CopyText();
```

---

### Description

Returns the text value that is currently on the clipboard.

### Function

```C#
string GetText();
```

### Sample

```C#
string text = BFS.Clipboard.GetText();
```

---

### Description

Returns true if the clipboard currently contains an image.

### Function

```C#
bool HasImage();
```

### Sample

```C#
bool hasImage = BFS.Clipboard.HasImage();
```

---

### Description

Returns true if the clipboard currently contains text.

### Function

```C#
bool HasText();
```

### Sample

```C#
bool hasText = BFS.Clipboard.HasText();
```

---

### Description

Pastes to the currently active window. (same as pressing Ctrl+V)

### Function

```C#
bool Paste();
```

### Sample

```C#
bool ok = BFS.Clipboard.Paste();
```

---

### Description

Pastes the given text to the current active window.

### Function

```C#
bool PasteText(string text);
```

### Sample

```C#
bool ok = BFS.Clipboard.PasteText("My text.");
```

---

### Description

Sets the given html code to the clipboard.

### Function

```C#
bool SetHTML(string html);
```

### Sample

```C#
bool ok = BFS.Clipboard.SetHTML("<li>List Item</li>");
```

---

### Description

Sets the given text value to the clipboard.

### Function

```C#
bool SetText(string text);
```

### Sample

```C#
bool ok = BFS.Clipboard.SetText("My text.");
```

## [BFS.ClipboardFusion](#bfsclipboardfusion)

---

### Description

Adds a list of files to the Clipboard History.

### Function

```C#
void AddHistoryFileList(string[] paths)
```

### Sample

```C#
BFS.ClipboardFusion.AddHistoryFileList(new string[]{"C:\test.txt", "C:\image.jpg"});
```

---

### Description

Adds an image to the Clipboard History.

### Function

```C#
void AddHistoryImage(Bitmap image)
```

### Sample

```C#
BFS.ClipboardFusion.AddHistoryImage(myImage);
```

---

### Description

Adds text to the Clipboard History.

### Function

```C#
void AddHistoryText(string text)
```

### Sample

```C#
BFS.ClipboardFusion.AddHistoryText("text");
```

---

### Description

This function adds a new Local Pinned Item to the end of the list, with the file list provided.

### Function

```C#
void AddLocalPinnedFileList(string[] paths);
```

### Sample

```C#
BFS.ClipboardFusion.AddLocalPinnedFileList(files);
```

---

### Description

This function adds a new Local Pinned Item to the end of the list, with the image provided.

### Function

```C#
void AddLocalPinnedImage(Bitmap image);
```

### Sample

```C#
BFS.ClipboardFusion.AddLocalPinnedImage(image);
```

---

### Description

This function adds a new Local Pinned Item to the end of the list, with the text provided.

### Function

```C#
void AddLocalPinnedText(string text);
```

### Sample

```C#
BFS.ClipboardFusion.AddLocalPinnedText("text");
```

---

### Description

Adds a file list to the list that was selected when the Macro was run. Only works with History and Local Pinned Item lists.

### Function

```C#
AddSelectedListFileList(string[] paths);
```

### Sample

```C#
BFS.ClipboardFusion.AddSelectedListFileList(files);
```

---

### Description

Adds an image to the list that was selected when the Macro was run. Only works with History and Local Pinned Item lists.

### Function

```C#
AddSelectedListImage(Bitmap image);
```

### Sample

```C#
BFS.ClipboardFusion.AddSelectedListImage(image);
```

---

### Description

Adds text to the list that was selected when the Macro was run. Does not work with the Macros list.

### Function

```C#
AddSelectedListText(string text);
```

### Sample

```C#
BFS.ClipboardFusion.AddSelectedListText("text");
```

---

### Description

This function retrieves all of the text from your Online Pinned Items.

### Function

```C#
string[] CFOGetAllPinnedText();
```

### Sample

```C#
string[] allPinnedText = BFS.ClipboardFusion.CFOGetAllPinnedText();
```

---

### Description

This function retrieves all of the text from your Online Recent Items.

### Function

```C#
string[] CFOGetAllSavedText();
```

### Sample

```C#
string[] allSavedText = BFS.ClipboardFusion.CFOGetAllSavedText();
```

---

### Description

This function retrieves the last synced item.

### Function

```C#
string CFOGetLastSavedText();
```

### Sample

```C#
string text = BFS.ClipboardFusion.CFOGetLastSavedText();
```

---

### Description

This function get the text from your Online Pinned Item at the specified index.

### Function

```C#
string CFOGetPinnedText(int index);
```

### Sample

```C#
string pinnedText = BFS.ClipboardFusion.CFOGetPinnedText();
```

---

### Description

This function retrieves the synced item from the specified index.

### Function

```C#
string CFOGetSavedText(int index);
```

### Sample

```C#
string text = BFS.ClipboardFusion.CFOGetSavedText(0); //Gets the first item
```

---

### Description

Removes the Pinned Online Item at the specified index.

### Function

```C#
void CFORemovePinnedText(int index)
```

### Sample

```C#
BFS.ClipboardFusion.CFORemovePinnedText(0);
```

---

### Description

Removes the Recent Online Item at the specified index.

### Function

```C#
void CFORemoveSavedText(int index)
```

### Sample

```C#
BFS.ClipboardFusion.CFORemoveSavedText(0);
```

---

### Description

Saves a new Pinned Online Item to ClipboardFusion Online.

### Function

```C#
bool CFOSavePinnedText(string text)
```

### Sample

```C#
BFS.ClipboardFusion.CFOSavePinnedText("text");
```

---

### Description

This function syncs the given text to your Binary Fortress Account.

### Function

```C#
bool CFOSaveText(string text);
```

### Sample

```C#
bool ok = BFS.ClipboardFusion.CFOSaveText("My text.");
```

---

### Description

Sets the text of the Pinned Online Item at the specified index.

### Function

```C#
void CFOSetPinnedText(int index, string text)
```

### Sample

```C#
BFS.ClipboardFusion.CFOSetPinnedText(0, "text");
```

---

### Description

Sets the text of the Recent Online Item at the specified index.

### Function

```C#
void CFOSetSavedText(int index, string text)
```

### Sample

```C#
BFS.ClipboardFusion.CFOSetSavedText(0, "text");
```

---

### Description

This function clears the Clipboard History.

### Function

```C#
bool ClearHistory();
```

### Sample

```C#
bool ok = BFS.ClipboardFusion.ClearHistory();
```

---

### Description

Converts a device indpendant bitmap into a bitmap object.

### Function

```C#
Bitmap ConvertDibToBitmap(byte[] dib)
```

### Sample

```C#
Bitmap bitmap = ConvertDibToBitmap(data);
```

---

### Description

Converts a bitmap into a device indpendant bitmap.

### Function

```C#
byte[] ConvertToDib5(Bitmap bitmap)
```

### Sample

```C#
byte[] dib = ConvertToDib5(bitmap);
```

---

### Description

This function retrieves all of the text from the Clipboard History.

### Function

```C#
string[] GetAllHistoryText();
```

### Sample

```C#
string[] allText = BFS.ClipboardFusion.GetAllHistoryText();
```

---

### Description

This function returns the text of every Local Pinned Item.

### Function

```C#
string[] GetAllLocalPinnedText();
```

### Sample

```C#
string[] allText = BFS.ClipboardFusion.GetAllLocalPinnedText();
```

---

### Description

Gets all of the text from the list that was selected when the Macro was first run.

### Function

```C#
string[] GetAllSelectedListText();
```

### Sample

```C#
string[] allText = BFS.ClipboardFusion.GetAllSelectedListText();
```

---

### Description

Get the index that was selected when the Macro was first run.

### Function

```C#
int GetClipboardManagerSelectedIndex();
```

### Sample

```C#
int selectedIndex = BFS.ClipboardFusion.GetClipboardManagerSelectedIndex();
```

---

### Description

This function retrieves the list of files from the history item at the specified index.

### Function

```C#
string[] GetHistoryFileList(int index);
```

### Sample

```C#
string[] files = BFS.ClipboardFusion.GetHistoryFileList(0);
```

---

### Description

This function returns the image from a specific index in the Clipboard History.

### Function

```C#
Image GetHistoryImage(int index);
```

### Sample

```C#
Image picture = BFS.ClipboardFusion.GetHistoryImage(0); //Gets the first image
```

---

### Description

This function returns true if there is a file list at the specified index.

### Function

```C#
bool GetHistoryIndexContainsFileList(int index);
```

### Sample

```C#
bool hasFiles = BFS.ClipboardFusion.GetHistoryIndexContainsFileList(0);
```

---

### Description

This function returns true if there is an image at the specified index.

### Function

```C#
bool GetHistoryIndexContainsImage(int index);
```

### Sample

```C#
bool hasImage = BFS.ClipboardFusion.GetHistoryIndexContainsImage(0);
```

---

### Description

This function returns true if there is text at the specified index.

### Function

```C#
bool GetHistoryIndexContainsText(int index);
```

### Sample

```C#
bool hasText = BFS.ClipboardFusion.GetHistoryIndexContainsText(0);
```

---

### Description

This function returns the number of items that are currently in the Clipboard History.

### Function

```C#
int GetHistoryItemCount();
```

### Sample

```C#
int count = BFS.ClipboardFusion.GetHistoryItemCount();
```

---

### Description

This function retrieves an item from a specific index in the Clipboard History.

### Function

```C#
string GetHistoryText(int index);
```

### Sample

```C#
string text = BFS.ClipboardFusion.GetHistoryText(0); //Gets the first item
```

---

### Description

This function retrieves the last saved item in the Clipboard History.

### Function

```C#
string GetLastHistoryText();
```

### Sample

```C#
string text = BFS.ClipboardFusion.GetLastHistoryText();
```

---

### Description

This function returns the file list of the Local Pinned Item at the specified index.

### Function

```C#
string[] GetLocalPinnedFileList(int index);
```

### Sample

```C#
string[] files = BFS.ClipboardFusion.GetLocalPinnedFileList(0);
```

---

### Description

This function returns the image of the Local Pinned Item at the specified index.

### Function

```C#
Bitmap GetLocalPinnedImage(int index);
```

### Sample

```C#
Bitmap image = BFS.ClipboardFusion.GetLocalPinnedImage(0);
```

---

### Description

This function returns true if the Local Pinned Item at the index contains a file list.

### Function

```C#
bool GetLocalPinnedItemContainsFileList(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetLocalPinnedItemContainsFileList(0);
```

---

### Description

This function returns true if the Local Pinned Item at the index contains an image.

### Function

```C#
bool GetLocalPinnedItemContainsImage(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetLocalPinnedItemContainsImage(0);
```

---

### Description

This function returns true if the Local Pinned Item at the index contains text.

### Function

```C#
bool GetLocalPinnedItemContainsText(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetLocalPinnedItemContainsText(0);
```

---

### Description

This function returns the number of Local Pinned Items in the list.

### Function

```C#
GetLocalPinnedItemCount();
```

### Sample

```C#
int count = BFS.ClipboardFusion.GetLocalPinnedItemCount();
```

---

### Description

This function returns the text of the Local Pinned Item at the specified index.

### Function

```C#
string GetLocalPinnedText(int index);
```

### Sample

```C#
string text = BFS.ClipboardFusion.GetLocalPinnedText(0);
```

---

### Description

Gets an array of macro names.

### Function

```C#
string[] GetMacros();
```

### Sample

```C#
string[] macros = BFS.ClipboardFusion.GetMacros();
```

---

### Description

Gets the list that was selected when the Macro was run. The possible values are: History, LocalPinned, OnlineRecent, OnlinePinned, and Macros.

### Function

```C#
BFS.ClipboardFusion.ClipboardManagerListEnum GetSelectedClipboardManagerList();
```

### Sample

```C#
BFS.ClipboardFusion.ClipboardManagerListEnum selectedList = BFS.ClipboardFusion.GetSelectedClipboardManagerList();
```

---

### Description

Gets a list of files from the list that was selected when the Macro was first run at the specified index. Only works with History and Local Pinned Item lists.

### Function

```C#
string[] GetSelectedListFileList(int index);
```

### Sample

```C#
string files = BFS.ClipboardFusion.GetSelectedListFileList(0);
```

---

### Description

Gets the image from the specified index from the list that was selected when the Macro was first run. Only works with History and Local Pinned Item lists.

### Function

```C#
Bitmap GetSelectedListImage(int index);
```

### Sample

```C#
Bitmap image = BFS.ClipboardFusion.GetSelectedListImage(0);
```

---

### Description

This function return true if the specified index contains a file list from the list that was selected when the Macro first run. Only works with History and Local Pinned Item lists.

### Function

```C#
bool GetSelectedListItemContainsFileList(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetSelectedListItemContainsFileList(0);
```

---

### Description

This function return true if the specified index contains an image from the list that was selected when the Macro first run. Only works with History and Local Pinned Item lists.

### Function

```C#
bool GetSelectedListItemContainsImage(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetSelectedListItemContainsImage(0);
```

---

### Description

This function return true if the specified index contains text from the list that was selected when the Macro first run. Does not work with the Macros list.

### Function

```C#
bool GetSelectedListItemContainsText(int index);
```

### Sample

```C#
bool hasData = BFS.ClipboardFusion.GetSelectedListItemContainsText(0);
```

---

### Description

Gets the number of items in the list that was selected when the Macro was first run.

### Function

```C#
int GetSelectedListItemCount();
```

### Sample

```C#
int count = BFS.ClipboardFusion.GetSelectedListItemCount();
```

---

### Description

Gets the text at the specified index from the list that was selected when the Macro was first run.

### Function

```C#
string GetSelectedListText(int index);
```

### Sample

```C#
string text = BFS.ClipboardFusion.GetSelectedListText(0);
```

---

### Description

Returns whether or not Auto Syncing is enabled.

### Function

```C#
bool IsAutoSyncEnabled();
```

### Sample

```C#
bool enabled = BFS.ClipboardFusion.IsAutoSyncEnabled();
```

---

### Description

This function returns true if ClipboardFusoin is currently syncing with ClipboardFusion Online.

### Function

```C#
bool IsClipboardFusionSyncing()
```

### Sample

```C#
bool isSyncing = BFS.ClipboardFusion.IsClipboardFusionSyncing();
```

---

### Description

This function returns true if ClipboardFusoin is watching the Clipboard.

### Function

```C#
bool IsClipboardListenerRunning()
```

### Sample

```C#
bool isRunning = BFS.ClipboardFusion.IsClipboardListenerRunning();
```

---

### Description

Returns whether or not Online Syncing is enabled.

### Function

```C#
bool IsOnlineEnabled();
```

### Sample

```C#
bool enabled = BFS.ClipboardFusion.IsOnlineEnabled();
```

---

### Description

This function stops ClipboardFusion from watching the Clipboard.

### Function

```C#
void PauseClipboardListener()
```

### Sample

```C#
BFS.ClipboardFusion.PauseClipboardListener();
```

---

### Description

Removes the Clipboard History Item at the specified index.

### Function

```C#
void RemoveHistoryItem(int index)
```

### Sample

```C#
BFS.ClipboardFusion.RemoveHistoryItem(0);
```

---

### Description

This function removes the Local Pinned Item at the specified index.

### Function

```C#
void RemoveLocalPinnedItem(int index);
```

### Sample

```C#
BFS.ClipboardFusion.RemoveLocalPinnedItem(0);
```

---

### Description

Removes an item from the list that was selected when the Macro was first run.

### Function

```C#
RemoveSelectedListItem(int index);
```

### Sample

```C#
BFS.ClipboardFusion.RemoveSelectedListItem(0);
```

---

### Description

This function gets ClipboardFusion to continue watching the Clipboard.

### Function

```C#
void ResumeClipboardListener()
```

### Sample

```C#
BFS.ClipboardFusion.ResumeClipboardListener();
```

---

### Description

This function allows you to run other Macros you have created.

### Function

```C#
bool RunMacro(string macroName, string text, out string textOut);
bool BFS.ClipboardFusion.RunMacro(string macroName, string text, out string textOut, out string error);
```

### Sample

```C#
string text;
bool ok = BFS.ClipboardFusion.RunMacro("My Macro", "Testing Text.", out text);

string text;
string error;
bool ok = BFS.ClipboardFusion.RunMacro("My Macro", "Testing Text.", out text, out error);
```

---

### Description

Runs the Triggers in the Trigger Command section, and returns the result.

### Function

```C#
string RunTriggers(string text);
```

### Sample

```C#
string text = BFS.ClipboardFusion.RunTriggers("text");
```

---

### Description

Sets the Auto Syncing setting.

### Function

```C#
void SetAutoSyncEnabled(bool enabled);
```

### Sample

```C#
BFS.ClipboardFusion.SetAutoSyncEnabled(enabled);
```

---

### Description

Sets the Clipboard with a Clipboard History Item specified by the index.

### Function

```C#
void SetClipboardWithHistoryItem(int index)
```

### Sample

```C#
SetClipboardWithHistoryItem(0);
```

---

### Description

Sets the Clipboard with a Local Pinned Item specified by the index.

### Function

```C#
void SetClipboardWithLocalPinnedItem(int index)
```

### Sample

```C#
SetClipboardWithLocalPinnedItem(0);
```

---

### Description

Sets the Clipboard with an Online Pinned Item specified by the index.

### Function

```C#
void SetClipboardWithOnlinePinnedItem(int index)
```

### Sample

```C#
SetClipboardWithOnlinePinnedItem(0);
```

---

### Description

Sets the Clipboard with an Online Recent Item specified by the index.

### Function

```C#
void SetClipboardWithOnlineRecentItem(int index)
```

### Sample

```C#
SetClipboardWithOnlineRecentItem(0);
```

---

### Description

Sets the Clipboard with an item from the selected list, specified by the index.

### Function

```C#
void SetClipboardWithSelectedList(int index)
```

### Sample

```C#
SetClipboardWithSelectedList(0);
```

---

### Description

Sets the files of the Clipboard History Item at the specified index.

### Function

```C#
void SetHistoryFileList(int index, string[] paths)
```

### Sample

```C#
BFS.ClipboardFusion.SetHistoryFileList(0, new string[]{"C:\test.txt", "C:\image.jpg"});
```

---

### Description

Sets the image of the Clipboard History Item at the specified index.

### Function

```C#
void SetHistoryImage(int index, Bitmap image)
```

### Sample

```C#
BFS.ClipboardFusion.SetHistoryImage(0, myImage);
```

---

### Description

Sets the text of the Clipboard History Item at the specified index.

### Function

```C#
void SetHistoryText(int index, string text)
```

### Sample

```C#
BFS.ClipboardFusion.SetHistoryText(0, "text");
```

---

### Description

This function sets the file list of the Local Pinned Item at the specified index.

### Function

```C#
void SetLocalPinnedFileList(int index, string[] paths);
```

### Sample

```C#
BFS.ClipboardFusion.SetLocalPinnedFileList(0, paths);
```

---

### Description

This function sets the image of the Local Pinned Item at the specified index.

### Function

```C#
void SetLocalPinnedImage(int index, Bitmap image);
```

### Sample

```C#
BFS.ClipboardFusion.SetLocalPinnedImage(0, image);
```

---

### Description

This function sets the text of the Local Pinned Item at the specified index.

### Function

```C#
void SetLocalPinnedText(int index, string text);
```

### Sample

```C#
BFS.ClipboardFusion.SetLocalPinnedText(0, "text");
```

---

### Description

Sets the index of the list that was selected when the Macro was first run with the specified files. Only works with History and Local Pinned Item lists.

### Function

```C#
SetSelectedListFileList(int index, string[] paths);
```

### Sample

```C#
BFS.ClipboardFusion.SetSelectedListFileList(0, files);
```

---

### Description

Sets the index of the list that was selected when the Macro was first run with the specified image. Only works with History and Local Pinned Item lists.

### Function

```C#
SetSelectedListImage(int index, Bitmap image);
```

### Sample

```C#
BFS.ClipboardFusion.SetSelectedListImage(0, image);
```

---

### Description

Sets the index of the list that was selected when the Macro was first run with the specified text. Does not work with the Macros list.

### Function

```C#
SetSelectedListText(int index, string text);
```

### Sample

```C#
BFS.ClipboardFusion.SetSelectedListText(0, "text");
```

---

### Description

Shows the Clipboard Manager Pinned tab.

### Function

```C#
void ShowLocalPinnedItemMenu(isFocusingQuery = false);
```

### Sample

```C#
BFS.ClipboardFusion.ShowLocalPinnedItemMenu();
```

---

### Description

Shows the Clipboard Manager Macro tab.

### Function

```C#
void ShowMacroMenu(isFocusingQuery = false);
```

### Sample

```C#
BFS.ClipboardFusion.ShowMacroMenu();
```

---

### Description

Shows the Clipboard Manager Online Pinned tab.

### Function

```C#
void ShowOnlinePinnedItemMenu(isFocusingQuery = false);
```

### Sample

```C#
BFS.ClipboardFusion.ShowOnlinePinnedItemMenu();
```

---

### Description

Shows the Clipboard Manager Online Recent tab.

### Function

```C#
void ShowOnlineRecentItemMenu(isFocusingQuery = false);
```

### Sample

```C#
BFS.ClipboardFusion.ShowOnlineRecentItemMenu();
```

---

### Description

Shows the Preview Popup window.

### Function

```C#
void ShowPreviewPopup();
```

### Sample

```C#
BFS.ClipboardFusion.ShowPreviewPopup();
```

---

### Description

Shows the Clipboard Manager History tab.

### Function

```C#
void ShowQuickHistoryMenu(isFocusingQuery = false);
```

### Sample

```C#
BFS.ClipboardFusion.ShowQuickHistoryMenu();
```

---

### Description

Shows the Settings window.

### Function

```C#
void ShowSettingsWindow();
```

### Sample

```C#
BFS.ClipboardFusion.ShowSettingsWindow();
```

---

### Description

Toggles the Online Syncing setting on and off.

### Function

```C#
void ToggleOnlineEnabled();
```

### Sample

```C#
BFS.ClipboardFusion.ToggleOnlineEnabled();
```

---

### Description

Toggles the Trigger Command on and off.

### Function

```C#
void ToggleTriggerCommandOverride();
```

### Sample

```C#
BFS.ClipboardFusion.ToggleTriggerCommandOverride();
```

## [BFS.Dialog](#bfsdialog)

---

### Description

Shows a Yes/No prompt to the user, and returns True/False depending on what they select.

### Function

```C#
bool GetUserConfirm(string message);
```

### Sample

```C#
bool isHappy = BFS.Dialog.GetUserConfirm("Are you happy?");
```

---

### Description

Shows an input dialog to the user where they can type anything they want. You can provide a preset value.

### Function

```C#
string GetUserInput(string title, string value);
```

### Sample

```C#
string input = BFS.Dialog.GetUserInput("How old are you?", "preset value here");
```

---

### Description

Shows a list of given items in a dropdown list and returns the selected string. Returns an empty string if the user clicks "Cancel".

### Function

```C#
string GetUserInputList(string title, string[] values);
```

### Sample

```C#
string input = BFS.Dialog.GetUserInputList("Test", new string[] { "Item #1", "Item #2", "Item #3" });
```

---

### Description

Shows a list of given items in a listview with a filter box, and returns the selected string. Returns an empty string if the user clicks "Cancel".

### Function

```C#
string GetUserInputListViewWithFilter(string title, string[] values);
```

### Sample

```C#
string input = BFS.Dialog.GetUserInputListViewWithFilter("Test", new string[] { "Item #1", "Item #2", "Item #3" });
```

---

### Description

Shows a list of given items in a listview with a filter box, and returns the selected string. Returns an empty string if the user clicks "Cancel".

### Function

```C#
string GetUserInputList(string title, string[] values, int width, int height);
```

### Sample

```C#
string input = BFS.Dialog.GetUserInputListViewWithFilter("Test", new string[] {"Item #1", "Item #2", "Item #3" }, 350, 500);
```

---

### Description

Shows a list of given items in a dropdown list and returns the selected string. Returns an empty string if the user clicks "Cancel".

### Function

```C#
string GetUserInputList(string title, string[] values, int width, int height);
```

### Sample

```C#
string input = BFS.Dialog.GetUserInputList("Test", new string[] { "Item #1", "Item #2", "Item #3" }, 350, 500);
```

---

### Description

Shows an error messagebox to the user with an OK button.

### Function

```C#
void ShowMessageError(string message);
```

### Sample

```C#
BFS.Dialog.ShowMessageInfo("An error has occurred!");
```

---

### Description

Shows an error messagebox to the user with an OK button in a Monospaced font.

### Function

```C#
void ShowMessageErrorMonospaced(string message);
```

### Sample

```C#
BFS.Dialog.ShowMessageErrorMonospaced("An error has occurred in monoospaced!");
```

---

### Description

Shows a messagebox to the user with an OK button.

### Function

```C#
void ShowMessageInfo(string message);
```

### Sample

```C#
BFS.Dialog.ShowMessageInfo("This is a message!");
```

---

### Description

Shows a messagebox to the user with an OK button using a Monospaced font.

### Function

```C#
void ShowMessageInfoMonospaced(string message);
```

### Sample

```C#
BFS.Dialog.ShowMessageInfoMonospaced("This is a monospaced message!");
```

---

### Description

Shows a tray balloon or toast message.

### Function

```C#
void ShowTrayMessage(string message);
```

### Sample

```C#
BFS.Dialog.ShowTrayMessage("My tray message!");
```

## [BFS.General](#bfsgeneral)

---

### Description

This returns a count of the number of functions running with the given name. If you use the current function's name the count will be at least 1, the current function is also included in the count.

### Function

```C#
int CountRunningFunctions(string name)
```

### Sample

```C#
int count = BFS.General.CountRunningFunctions("My Function");
```

---

### Description

Gets the current application's executable.

### Function

```C#
string GetAppExecutable();
```

### Sample

```C#
string exe = BFS.General.GetAppExecutable();
```

---

### Description

Gets the current application's installation folder.

### Function

```C#
string GetAppInstallPath();
```

### Sample

```C#
string path = BFS.General.GetAppInstallPath();
```

---

### Description

Returns true if the application is currently the Pro Licenses version.

### Function

```C#
bool GetAppIsProVersion();
```

### Sample

```C#
bool isPro = BFS.General.GetAppIsProVersion();
```

---

### Description

Gets the current application's version.

### Function

```C#
string GetAppVersion();
```

### Sample

```C#
string version = BFS.General.GetAppVersion();
```

---

### Description

Returns true if the desktop is currently locked.

### Function

```C#
bool IsDesktopLocked();
```

### Sample

```C#
bool isLocked = BFS.General.IsDesktopLocked();
```

---

### Description

Use this to check if a function is running already with the given name.

### Function

```C#
bool IsFunctionRunning(string name);
```

### Sample

```C#
bool isRunning = BFS.General.IsFunctionRunning("My Custom Function");
```

---

### Description

Locks the desktop and forces the user to login again.

### Function

```C#
bool LockDesktop();
```

### Sample

```C#
bool ok = BFS.General.LockDesktop();
```

---

### Description

Logs a text string in your Debug log (if enabled) for troubleshooting.

### Function

```C#
void LogText(string text);
```

### Sample

```C#
BFS.General.LogText("This will appear in your application log!");
```

---

### Description

Waits for the given amount of time (in ms) before running the next lines of code. This is the same as BFS.General.ThreadWait.

### Function

```C#
bool Sleep(uint waitMS);
```

### Sample

```C#
bool ok = BFS.General.Sleep(500);
```

---

### Description

Puts all of the monitors to sleep (power-saving mode).

### Function

```C#
bool SleepMonitors();
```

### Sample

```C#
bool ok = BFS.General.SleepMonitors();
```

---

### Description

Waits for the given amount of time (in ms) before running the next lines of code. This is the same as BFS.General.Sleep.

### Function

```C#
bool ThreadWait(uint waitMS);
```

### Sample

```C#
bool ok = BFS.General.ThreadWait(500);
```

---

### Description

Wakes up any sleeping (power-saving) monitors.

### Function

```C#
bool WakeMonitors();
```

### Sample

```C#
bool ok = BFS.General.WakeMonitors();
```

## [BFS.Input](#bfsinput)

---

### Description

Gets the mouse X position on the screen.

### Function

```C#
int GetMousePositionX();
```

### Sample

```C#
int mouseX = BFS.Input.GetMousePositionX();
```

---

### Description

Gets the mouse Y position on the screen.

### Function

```C#
int GetMousePositionY();
```

### Sample

```C#
int mouseY = BFS.Input.GetMousePositionY();
```

---

### Description

Returns true if the Virtual Key Codes (VK) are down. Separate multiple codes with ; and the function will only return true if all the keys are pressed at once.

### Function

```C#
bool IsKeyDown(string keys);
```

### Sample

```C#
bool isKeyDown = BFS.Input.IsKeyDown("54;65");
```

---

### Description

Returns true if the Virtual Key Codes (VK) are down. Separate multiple codes with ; and the function will only return true if all the keys and mouse buttons are pressed at once.

### Function

```C#
bool IsMouseDown(string buttons);
```

### Sample

```C#
bool isMouseDown = BFS.Input.IsMouseDown("1;");
```

---

### Description

Simulates a mouse left-click at the current mouse position.

### Function

```C#
bool LeftClickMouse();
```

### Sample

```C#
bool ok = BFS.Input.LeftClickMouse();
```

---

### Description

Simulates a mouse middle-click at the current mouse position.

### Function

```C#
bool MiddleClickMouse();
```

### Sample

```C#
bool ok = BFS.Input.MiddleClickMouse()
```

---

### Description

Simulates a mouse right-click at the current mouse position.

### Function

```C#
bool RightClickMouse();
```

### Sample

```C#
bool ok = BFS.Input.RightClickMouse()
```

---

### Description

Presses a key down without releasing it. This is the same as pressing and holding a key.

### Function

```C#
bool SendKeyDown(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeyDown("X"); //Press X
```

---

### Description

Presses a key down without releasing it. This is the same as pressing and holding a key. This doesn't wait for keys to be released before virtually pressing this key.

### Function

```C#
bool SendKeyDownWithoutWait(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeyDownWithoutWait("X"); //Press X
```

---

### Description

Simulates key presses, with or without modifiers (Alt, Ctrl, Shift, Win).

### Function

```C#
bool SendKeys(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeys("%{X}"); //Sends Alt+X
```

---

### Description

The same as SendKeys but uses a lower delay for the keypress duration. This may cause compatibility issues with some applications.

### Function

```C#
bool SendKeysFast(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeysFast("%{X}"); //Sends Alt+X
```

---

### Description

The same as SendKeys but uses a lower delay for the keypress duration. This may cause compatibility issues with some applications. This doesn't wait for keys to be released before virtually pressing these keys.

### Function

```C#
bool SendKeysFastWithoutWait(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeysFastWithoutWait("%{X}"); //Sends Alt+X
```

---

### Description

Simulates key presses, with or without modifiers (Alt, Ctrl, Shift, Win). This doesn't wait for keys to be released before virtually pressing these keys.

### Function

```C#
bool SendKeysWithoutWait(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeysWithoutWait("%{X}"); //Sends Alt+X
```

---

### Description

Releases a key that was previously pressed.

### Function

```C#
bool SendKeyUp(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeyUp("X"); //Release X
```

---

### Description

Releases a key that was previously pressed. This doesn't wait for keys to be released before virtually unpressing this key.

### Function

```C#
bool SendKeyUpWithoutWait(string keys);
```

### Sample

```C#
bool ok = BFS.Input.SendKeyUpWithoutWait("X"); //Release X
```

---

### Description

This function types the given text string, as if it was being typed by a user.

### Function

```C#
bool SendText(string text);
```

### Sample

```C#
bool ok = BFS.Input.SendText("hello world"); //Types out 'hello world'
```

---

### Description

Moves the mouse cursor to a specific location on the screen.

### Function

```C#
bool SetMousePosition(int x, int y);
```

### Sample

```C#
bool ok = BFS.Input.SetMousePosition(100, 200); //Moves the mouse cursor to 100, 200
```

---

### Description

Moves the mouse cursor relatively from the current position on the screen and generates WM\_MouseMove messages.

### Function

```C#
bool SetMousePositionRelative(int x, int y);
```

### Sample

```C#
bool ok = BFS.Input.SetMousePositionRelative(10, 20); //Moves the mouse cursor right 10, down 20
```

---

### Description

Moves the mouse cursor relatively from the current position on the screen without any DPI acceleration, and doesn't generate WM\_MouseMove messages.

### Function

```C#
bool SetMousePositionRelativeNoAcceleration(int x, int y);
```

### Sample

```C#
bool ok = BFS.Input.SetMousePositionRelativeNoAcceleration(10, 20); //Moves the mouse cursor right 10, down 20
```

## [BFS.Monitor](#bfsmonitor)

---

### Description

Allows the user to select a monitor from a dialog and returns the monitorID or returns 0 if they cancel.

### Function

```C#
uint ShowMonitorSelector();
```

### Sample

```C#
uint monitorID = BFS.Monitor.ShowMonitorSelector();
```

## [BFS.ScreenSaver](#bfsscreensaver)

---

### Description

This function returns true if the screen saver requires a password.

### Function

```C#
bool GetPasswordLocked();
```

### Sample

```C#
bool isPasswordLocked = BFS.ScreenSaver.GetPasswordLocked();
```

---

### Description

This function gets the number of minutes before a screen saver will start (the screen saver timeout).

### Function

```C#
int GetTimeoutMinutes();
```

### Sample

```C#
int timeoutMinutes = BFS.ScreenSaver.GetTimeoutMinutes();
```

---

### Description

This function sets whether you need to enter a screen saver after it runs.

### Function

```C#
bool SetPasswordLocked(bool isPasswordLocked);
```

### Sample

```C#
bool ok = BFS.ScreenSaver.SetPasswordLocked(true); //sets to need a password
```

---

### Description

This function sets the screen saver timeout in minutes.

### Function

```C#
bool SetTimeoutMinutes(int timeoutMinutes);
```

### Sample

```C#
bool ok = BFS.ScreenSaver.SetTimeoutMinutes(60); //60 minutes
```

## [BFS.ScriptSettings](#bfsscriptsettings)

---

### Description

Deletes all saved values.

### Function

```C#
bool DeleteAllValues();
```

### Sample

```C#
bool ok = BFS.ScriptSettings.DeleteAllValues();
```

---

### Description

Deletes the value with the given name.

### Function

```C#
bool DeleteValue(string name);
```

### Sample

```C#
bool ok = BFS.ScriptSettings.DeleteValue("My Encrypted Setting");
```

---

### Description

Gets all the value names for all ScriptSetting values.

### Function

```C#
string[] GetValueNames();
```

### Sample

```C#
string[] names = GetValueNames();
```

---

### Description

Reads a setting value as a string from the given name.

### Function

```C#
string ReadValue(string name);
```

### Sample

```C#
string value = BFS.ScriptSettings.ReadValue("My Setting");
```

---

### Description

Reads a setting value as a bool from the given name.

### Function

```C#
bool ReadValueBool(string name);
```

### Sample

```C#
bool value = BFS.ScriptSettings.ReadValueBool("My Setting");
```

---

### Description

Reads a setting value from the given name and decrypts it.

### Function

```C#
string ReadValueEncrypted(string name);
```

### Sample

```C#
string value = BFS.ScriptSettings.ReadValueEncrypted("My Encrypted Setting");
```

---

### Description

Reads a setting value as an int from the given name.

### Function

```C#
int ReadValueInt(string name);
```

### Sample

```C#
int value = BFS.ScriptSettings.ReadValueInt("My Setting");
```

---

### Description

Writes a setting value as a string to the given name.

### Function

```C#
bool WriteValue(string name, string value);
```

### Sample

```C#
bool ok = BFS.ScriptSettings.WriteValue("My Setting", "value goes here...");
```

---

### Description

Writes a setting value as a bool to the given name.

### Function

```C#
bool WriteValueBool(string name, bool value);
```

### Sample

```C#
bool ok = BFS.ScriptSettings.WriteValue("My Setting", true);
```

---

### Description

Encrypts and writes a setting a value to the given name.

### Function

```C#
bool WriteValueEncrypted(string name, string value);
```

### Sample

```C#
bool ok = BFS.ScriptSettings.WriteValueEncrypted("My Encrypted Setting", "value goes here...");
```

---

### Description

Writes a setting value as ant int to the given name.

### Function

```C#
bool WriteValueInt(string name, int value);
```

### Sample

```C#
bool ok = BFS.ScriptSettings.WriteValue("My Setting", 75);
```

## [BFS.Speech](#bfsspeech)

---

### Description

This function allows you to convert the given text to speech that is spoken by your computer.

### Function

```C#
bool TextToSpeech(string text);
```

### Sample

```C#
bool ok = BFS.Speech.TextToSpeech("Hello, this is my voice!");
```

---

### Description

This function allows you to convert the given text to speech that is spoken by your computer in the given voice.

### Function

```C#
bool TextToSpeechWithVoice(string text, string voice);
```

### Sample

```C#
bool ok = BFS.Speech.TextToSpeechWithVoice("Hello, this is my voice!", "Microsoft David Desktop - English (United States)");
```

## [BFS.Taskbar](#bfstaskbar)

---

### Description

This function returns true if the Windows taskbar is currently set to auto-hide.

### Function

```C#
bool IsWindowsTaskbarAutoHideEnabled();
```

### Sample

```C#
bool isAutoHidden = BFS.Taskbar.IsWindowsTaskbarAutoHideEnabled();
```

---

### Description

This function allows you to enable or disable the Windows taskbar auto-hide.

### Function

```C#
bool SetWindowsTaskbarAutoHide(bool isAutoHidden);
```

### Sample

```C#
bool ok = BFS.Taskbar.SetWindowsTaskbarAutoHide(true); //Sets the Windows taskbar to auto-hide
```

## [BFS.Text](#bfstext)

---

### Description

Allows you to use the powerful TextQuery engine to match the given text to the given query.

### Function

```C#
bool QueryIsMatch(string query, string text);
```

### Sample

```C#
bool isMatch = BFS.Text.QueryIsMatch("test", "This is my test"); //this will return true because it matches TEST
```

---

### Description

This function removes all html tags from a string, with an option to remove empty tags as well.

### Function

```C#
string ScrubHtml(string text, bool isIgnorningEmptyTags);
```

### Sample

```C#
string text = BFS.Text.ScrubHtml("HTML text", true);
```

---

### Description

This function removes all line breaks from a string.

### Function

```C#
string ScrubLineBreaks(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubLineBreaks("My text");
```

---

### Description

This function removes all line breaks from the end of a string.

### Function

```C#
string ScrubLineBreaksAfter(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubLineBreaksAfter("My text");
```

---

### Description

This function removes all line breaks at the beginning of a string.

### Function

```C#
string ScrubLineBreaksBefore(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubLineBreaksBefore("My text");
```

---

### Description

This function removes all tabs from a string.

### Function

```C#
string ScrubTabs(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubTabs("My text");
```

---

### Description

This function removes all tabs from the end of a string.

### Function

```C#
string ScrubTabsAfter(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubTabsAfter("My text");
```

---

### Description

This function removes all tabs at the beginning of a string.

### Function

```C#
string ScrubTabsBefore(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubTabsBefore("My text");
```

---

### Description

This function removes all whitespace from a string.

### Function

```C#
string ScrubWhitespace(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubWhitespace("My text");
```

---

### Description

This function removes all whitespace from the end of a string.

### Function

```C#
string ScrubWhitespaceAfter(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubWhitespaceAfter("My text");
```

---

### Description

This function removes all whitespace at the beginning of a string.

### Function

```C#
string ScrubWhitespaceBefore(string text);
```

### Sample

```C#
string text = BFS.Text.ScrubWhitespaceBefore("My text");
```

## [BFS.Web](#bfsweb)

---

### Description

This allows you to download a string or a web page's HTML source.

### Function

```C#
string DownloadString(string url);
```

### Sample

```C#
string json = BFS.Web.DownloadString("https://www.server.com/file.json");
```

---

### Description

Returns the complete path and filename of the default web browser.

### Function

```C#
string GetDefaultBrowserExe();
```

### Sample

```C#
string file = BFS.Web.GetDefaultBrowserExe();
```

---

### Description

Opens the given Url in the default web browser.

### Function

```C#
bool OpenUrl(string url);
```

### Sample

```C#
bool ok = BFS.Web.OpenUrl("http://www.binaryfortress.com");
```

---

### Description

Opens the given Url in a new default web browser window and returns the new window handle.

### Function

```C#
IntPtr OpenUrlNewWindow(string url);
```

### Sample

```C#
IntPtr windowHandle = BFS.Web.OpenUrlNewWindow("http://www.binaryfortress.com");
```

## [BFS.Window](#bfswindow)

---

### Description

This function adds the given window handle to the Windows taskbar as a taskbar item.

### Function

```C#
bool AddToWindowsTaskbar(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.AddToWindowsTaskbar(windowHandle);
```

---

### Description

Builds a helpful string of debug information aboout the given window handle.

### Function

```C#
string BuildWindowDebug(IntPtr windowHandle);
```

### Sample

```C#
string debug = BFS.Window.BuildWindowDebug(windowHandle);
```

---

### Description

Close the given window handle (kills the window).

### Function

```C#
bool Close(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.Close(windowHandle);
```

---

### Description

Disables the given window, this prevents the window from receiving input. Same as the WS\_DISABLED style.

### Function

```C#
bool DisableWindow(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.DisableWindow(windowHandle);
```

---

### Description

Enables the given window handle.

### Function

```C#
bool EnableWindow(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.EnableWindow(windowHandle);
```

---

### Description

Focus the given window handle (make it the top window).

### Function

```C#
bool Focus(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.Focus(windowHandle);
```

---

### Description

Gets an array of all the window handles for all applications.

### Function

```C#
IntPtr[] GetAllWindowHandles();
```

### Sample

```C#
IntPtr[] handles = BFS.Window.GetAllWindowHandles();
```

---

### Description

Returns true if the given window is always on top.

### Function

```C#
bool GetAlwaysOnTop(IntPtr windowHandle);
```

### Sample

```C#
bool alwaysOnTop = BFS.Window.GetAlwaysOnTop(windowHandle);
```

---

### Description

Returns the window's bounds for the given window handle.

### Function

```C#
Rectangle GetBounds(IntPtr windowHandle);
```

### Sample

```C#
Rectangle bounds = BFS.Window.GetBounds(windowHandle);
```

---

### Description

Gets the direct child window handle for a given parent window, by searching for the given class name.

### Function

```C#
IntPtr GetChildWindowByClass(IntPtr windowHandleParent, string windowClass);
```

### Sample

```C#
IntPtr windowHandle = GetChildWindowByClass(windowHandleParent, "myclass");
```

---

### Description

Gets the given window handle's window class name.

### Function

```C#
string GetClass(IntPtr windowHandle);
```

### Sample

```C#
string windowClass = BFS.Window.GetClass(windowHandle);
```

---

### Description

Returns the client area size (the area inside the window border) for the given window handle.

### Function

```C#
Rectangle GetClientRect(IntPtr windowHandle);
```

### Sample

```C#
Rectangle client = BFS.Window.GetClientRect(windowHandle);
```

---

### Description

Gets the currently focused window (the foreground window).

### Function

```C#
IntPtr GetFocusedWindow();
```

### Sample

```C#
IntPtr windowHandle = BFS.Window.GetFocusedWindow();
```

---

### Description

Returns the owner window's handle for the given window handle, if the given window handle has an owner.

### Function

```C#
IntPtr GetOwner(IntPtr windowHandle);
```

### Sample

```C#
IntPtr handleOwner = BFS.Window.GetOwner(windowHandle);
```

---

### Description

Returns the parent window's handle for the given window handle.

### Function

```C#
IntPtr GetParent(IntPtr windowHandle);
```

### Sample

```C#
IntPtr handleParent = BFS.Window.GetParent(windowHandle);
```

---

### Description

Returns the root parent window's handle for the given window handle.

### Function

```C#
IntPtr GetParentRoot(IntPtr windowHandle);
```

### Sample

```C#
IntPtr handleParentRoot = BFS.Window.GetParentRoot(windowHandle);
```

---

### Description

Gets the given window handle's title text.

### Function

```C#
string GetText(IntPtr windowHandle);
```

### Sample

```C#
string text = BFS.Window.GetText(windowHandle);
```

---

### Description

Gets the given windows transparency percent, between 0% and 100%.

### Function

```C#
decimal GetTransparency(IntPtr windowHandle);
```

### Sample

```C#
decimal percent = BFS.Window.GetTransparency(windowHandle);
```

---

### Description

Gets an array of all the visible window handles for all applications including windows that are minimized.

### Function

```C#
IntPtr[] GetVisibleAndMinimizedWindowHandles();
```

### Sample

```C#
IntPtr[] handles = BFS.Window.GetVisibleAndMinimizedWindowHandles();
```

---

### Description

Gets an array of all the visible window handles for all applications excluding windows that are minimized.

### Function

```C#
IntPtr[] GetVisibleWindowHandles();
```

### Sample

```C#
IntPtr[] handles = BFS.Window.GetVisibleWindowHandles();
```

---

### Description

Searches through all desktop windows and returns the first one it finds with the given window class.

### Function

```C#
IntPtr GetWindowByClass(string windowClass);
```

### Sample

```C#
IntPtr windowHandle = BFS.Window.GetWindowByClass("mywindowclass");
```

---

### Description

Searches through all desktop windows and returns the first one it finds with the given window text. This method supports wildcards, like "\*ends" or "\*title\*".

### Function

```C#
IntPtr GetWindowByText(string windowText);
```

### Sample

```C#
IntPtr windowHandle = BFS.Window.GetWindowByText("starts with*");
```

---

### Description

Searches through all desktop windows and returns the first one it finds with the given window text. This method does not support wildcards.

### Function

```C#
IntPtr GetWindowByTextExact(string windowText);
```

### Sample

```C#
IntPtr windowHandle = BFS.Window.GetWindowByTextExact("my title text exactly");
```

---

### Description

Gets the IntPtr value associated with the given window handle and window property name.

### Function

```C#
IntPtr GetWindowProperty(IntPtr windowHandle, string propertyName);
```

### Sample

```C#
IntPtr propertyValue = BFS.Window.GetWindowProperty(windowHandle, "MyProperty");
```

---

### Description

Searches through all desktop windows and returns a list of windows that match the given window text. This method supports wildcards, like "\*ends" or "\*title\*".

### Function

```C#
IntPtr[] GetWindowsByText(string windowText);
```

### Sample

```C#
IntPtr[] windowHandles = BFS.Window.GetWindowsByText("starts with*");
```

---

### Description

Searches through all desktop windows and returns a list of windows that match the given window text. This method does not support wildcards.

### Function

```C#
IntPtr[] GetWindowsByTextExact(string windowText);
```

### Sample

```C#
IntPtr[] windowHandles = BFS.Window.GetWindowsByTextExact("my window title");
```

---

### Description

Gets the window style for a given window.

### Function

```C#
BFS.WindowEnum.WindowStyle GetWindowStyle(IntPtr windowHandle);
```

### Sample

```C#
BFS.WindowEnum.WindowStyle windowStyle = BFS.Window.GetWindowStyle(windowHandle);
```

---

### Description

Gets the extended window style for a given window.

### Function

```C#
BFS.WindowEnum.WindowStyleEx GetWindowStyleEx(IntPtr windowHandle);
```

### Sample

```C#
BFS.WindowEnum.WindowStyleEx windowStyle = BFS.Window.GetWindowStyleEx(windowHandle);
```

---

### Description

Gets the window handle for the window under the mouse cursor, or the desktop window handle if the cursor is over the desktop.

### Function

```C#
IntPtr GetWindowUnderMouse();
```

### Sample

```C#
IntPtr windowHandle = BFS.Window.GetWindowUnderMouse();
```

---

### Description

Checks if the given window has a certain style set.

### Function

```C#
bool HasWindowStyle(BFS.WindowEnum.WindowStyle windowStyle, IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.HasWindowStyle(windowStyle, windowHandle);
```

---

### Description

Checks if the given window has a certain extended style set.

### Function

```C#
bool HasWindowStyleEx(BFS.WindowEnum.WindowStyleEx windowStyleEx, IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.HasWindowStyleEx(windowStyle, windowHandle);
```

---

### Description

Returns true if the given window handle is hung (not responding).

### Function

```C#
bool IsHung(IntPtr windowHandle);
```

### Sample

```C#
bool isHung = BFS.Window.IsHung(windowHandle);
```

---

### Description

Returns true if the given window handle is maximized.

### Function

```C#
bool IsMaximized(IntPtr windowHandle);
```

### Sample

```C#
bool isMaximized = BFS.Window.IsMaximized(windowHandle);
```

---

### Description

Returns true if the given window handle is minimized.

### Function

```C#
bool IsMinimized(IntPtr windowHandle);
```

### Sample

```C#
bool isMinimized = BFS.Window.IsMinimized(windowHandle);
```

---

### Description

Gets whether or not the window handle provided is on the current Virtual Desktop.

### Function

```C#
bool IsOnCurrentVirtualDesktop(IntPtr windowHandle)
```

### Sample

```C#
bool isWindowOnCurrentVirtualDesktop = BFS.Window.IsOnCurrentVirtualDesktop(windowHandle);
```

---

### Description

Returns true if the given window handle is restored (not minimized or maximized).

### Function

```C#
bool IsRestored(IntPtr windowHandle);
```

### Sample

```C#
bool isRestored = BFS.Window.IsRestored(windowHandle);
```

---

### Description

Returns true if the given window handle is visible.

### Function

```C#
bool IsVisible(IntPtr windowHandle);
```

### Sample

```C#
bool isVisible = BFS.Window.IsVisible(windowHandle);
```

---

### Description

Maximizes the given window handle.

### Function

```C#
bool Maximize(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.Maximize(windowHandle);
```

---

### Description

Minimizes the given window handle.

### Function

```C#
bool Minimize(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.Minimize(windowHandle);
```

---

### Description

This function removes the given window handle from the Windows taskbar.

### Function

```C#
bool RemoveFromWindowsTaskbar(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.RemoveFromWindowsTaskbar(windowHandle);
```

---

### Description

Removes the given window property name from the given window handle.

### Function

```C#
bool RemoveWindowProperty(IntPtr windowHandle, string propertyName);
```

### Sample

```C#
bool ok = BFS.Window.RemoveWindowProperty(windowHandle, "MyProperty");
```

---

### Description

Restores the given window handle.

### Function

```C#
bool Restore(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.Restore(windowHandle);
```

---

### Description

Sets the given window to always on top or not on top.

### Function

```C#
bool SetAlwaysOnTop(IntPtr windowHandle, bool alwaysOnTop);
```

### Sample

```C#
bool ok = BFS.Window.SetAlwaysOnTop(windowHandle, true);
```

---

### Description

Moves the given window to 200x300.

### Function

```C#
bool SetLocation(IntPtr windowHandle, int x, int y);
```

### Sample

```C#
bool ok = BFS.Window.SetLocation(windowHandle, 200, 300);
```

---

### Description

Sets the given window handle's owner to WindowHandleOwner.

### Function

```C#
bool SetOwner(IntPtr windowHandle, IntPtr windowHandleOwner);
```

### Sample

```C#
bool ok = BFS.Window.SetOwner(windowHandle, windowHandleOwner);
```

---

### Description

Resizes the given window to 800x600.

### Function

```C#
bool SetSize(IntPtr windowHandle, int width, int height);
```

### Sample

```C#
bool ok = BFS.Window.SetSize(windowHandle, 800, 600);
```

---

### Description

Resizes the given window to 800x600 and moves it to 200x300.

### Function

```C#
bool SetSizeAndLocation(IntPtr windowHandle, int x, int y, int width, int height);
```

### Sample

```C#
bool ok = BFS.Window.SetSizeAndLocation(windowHandle, 200, 300, 800, 600);
```

---

### Description

Sets the given window handle's title text.

### Function

```C#
bool SetText(IntPtr windowHandle, string text);
```

### Sample

```C#
bool ok = BFS.Window.SetText(windowHandle, text);
```

---

### Description

Sets the given windows transparency to 50%. Use values between 0 and 100 for the percent.

### Function

```C#
bool SetTransparency(IntPtr windowHandle, decimal transparencyPercent);
```

### Sample

```C#
bool ok = BFS.Window.SetTransparency(windowHandle, 50);
```

---

### Description

Sets the given window property value.

### Function

```C#
bool SetWindowProperty(IntPtr windowHandle, string propertyName, IntPtr propertyValue);
```

### Sample

```C#
bool ok = BFS.Window.SetWindowProperty(windowHandle, "MyProperty", new IntPtr(67, "7.0.0+")
```

---

### Description

Sets the given window to the given style.

### Function

```C#
bool SetWindowStyle(BFS.WindowEnum.WindowStyle windowStyle, IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.SetWindowStyle(windowStyle, windowHandle);
```

---

### Description

Sets the given window to the given extended style.

### Function

```C#
bool SetWindowStyleEx(BFS.WindowEnum.WindowStyleEx windowStyleEx, IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.SetWindowStyleEx(windowStyle, windowHandle);
```

---

### Description

Hides all windows and shows the desktop. (same as pressing Win+D)

### Function

```C#
bool ShowDesktop(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.ShowDesktop();
```

---

### Description

Toggles the given window between always on top and not on top.

### Function

```C#
bool ToggleAlwaysOnTop(IntPtr windowHandle);
```

### Sample

```C#
bool ok = BFS.Window.ToggleAlwaysOnTop(windowHandle);
```
