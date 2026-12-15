# FrameSet

Capture the same Unity scene at several resolutions with one keypress. FrameSet saves matching landscape, portrait and square files with a shared sequence number.

**Unity 6 · Editor only · PNG and JPG**

<picture>
  <source media="(prefers-reduced-motion: reduce)" srcset="Documentation~/outputs.png">
  <img src="Documentation~/preview.gif" alt="FrameSet captures the same cat scene in landscape, square and portrait formats with the C shortcut." width="960">
</picture>

[View the static preview](Documentation~/outputs.png)

## Install

Download the repository ZIP, extract it, then open Unity's Package Manager. Choose **Install package from disk** and select `package.json`. Keep the extracted folder in place.

In Package Manager, use **Install package from git URL** with `https://github.com/ozgurmu/frameset.git#v0.2.0`. Use only one installation per project. Remove an older Assets/FrameSet copy before switching to UPM. The package declares a dependency on Unity Input System.

## Capture a set

1. Open **Tools → FrameSet**. Assign a camera or leave the field empty to use the camera tagged MainCamera.
2. Pick a preset or enter pixel dimensions. Swap reverses the two axes. Uncheck a row to skip it. Duplicate sizes produce one file.
3. Choose the output folder, prefix and format. The default folder is Screenshots beside Assets. JPG quality ranges from 1 to 100.
4. Click **Capture All** in Edit or Play Mode. During Play Mode, keep FrameSet open, focus Game view and press **C**. Choose A–Z or F1–F12 to change the shortcut. The game also receives the key.
5. Click **Open Folder** to inspect the results.

## Example output

```text
Screenshots/
├── 1920x1080/Screenshot_1920x1080_001.png
├── 1080x1920/Screenshot_1080x1920_001.png
└── 1080x1080/Screenshot_1080x1080_001.png
```

Each batch uses the first sequence number available across all selected paths. Optional timestamps use local time. Disable **Organize by resolution** to save all files in one folder.

## How it works

FrameSet renders each size separately into a temporary RenderTexture and reads the pixels into an RGB texture. Changing the aspect ratio can change framing. The camera target and previous active texture are restored after capture. Settings are stored locally per project in EditorPrefs. The camera belongs to the scene.

## Limitations

- Screen Space – Overlay UI is excluded. Use Screen Space – Camera with the selected camera to include compatible UI.
- Custom projection matrices, camera stacks and render pipeline effects can change the output. Check the result in your project.
- Capture and encoding run synchronously. Large batches can pause the editor. The maximum is 8192 pixels per edge or the device limit, whichever is lower, and 33,554,432 pixels per image.
- A failed batch keeps files already written. Existing files are never overwritten.


## License

[MIT](LICENSE)
