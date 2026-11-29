# Changelog

## 1.9.41
- **The pen no longer erases itself.** A freehand stroke is filled as a ribbon; with the even-odd fill rule the places where the stroke crossed itself turned into transparent holes. The ribbon is now filled with the non-zero rule, so the overlapping parts of one stroke stay solid.

## 1.9.40
- **The right language for recognition.** English text on a Russian Windows was sometimes “read” as Cyrillic, because the engine uses the language from the user profile. The picture is now recognised with both the profile language and English, and the result with more common words wins.
- **0 and O.** In number-like tokens the usual confusion is corrected: “1O:3O” becomes “10:30”, “2O24” becomes “2024”, while words such as “B2B” are left alone.

## 1.9.39
- **Markdown lists survive better.** A line indented relative to the body text becomes a list item even when the OCR dropped the bullet glyph itself, and the first letter of such items is capitalised — “copy and share” turns into “Copy and share”.

## 1.9.38
- **More accurate recognition.** Small fragments are scaled up more before OCR (3× below 900 px instead of 2×), words no longer get a stray space before commas and dots, table columns are aligned by the left edge of the cells — which stays stable when a cell holds several words — and Markdown heading levels are picked from the relative line height instead of fixed thresholds.

## 1.9.37
- **QR codes from a screenshot.** The recognition window gets a “QR code” button: a QR code in the picture is decoded and its contents copied to the clipboard.

## 1.9.36
- **Tables from a screenshot.** The text-recognition window gets a “Table” button: recognised words are grouped into rows and cells using their boxes, and the result is copied as TSV — ready to paste into Excel, Numbers or Google Sheets.
- **Copy as Markdown.** The “Markdown” button turns the recognised lines into Markdown: larger short lines become headings, bulleted lines become list items, everything else becomes paragraphs.

## 1.9.35
- **Apple artwork in the emoji category tabs.** When the Apple emoji set is selected, the tabs above the library use the same Apple images as the emoji themselves instead of the system font, and they switch back if the set changes while the library is open.

## 1.9.34
- **Missing translations.** Ten strings had no translations at all and fell back to Russian in every language: the recording panel (Pause, Resume recording, the drag hint, save and resume errors), “Emoji size”, “Corner radius” and the GIF label. They now have English, German, French, Italian and Spanish text; a check over the whole UI shows no string used by the program without a translation.

## 1.9.33
- **Emoji category tabs are centred.** The tabs in the emoji library now use the chip style, so the category icons sit in the middle of their cells and the selected category is highlighted instead of showing a focus ring.
- **Rounded corners for rectangles.** A selected rectangle gets a “Corner radius” stepper (0–64) in its style panel; 0 keeps the previous soft corners that scale with the line thickness.

## 1.9.32
- **The timer no longer rolls back a second after resuming.** Resuming started the stopwatch right away and then restarted it again when ffmpeg actually began writing, so the startup interval was counted and then dropped. The clock now starts only at the moment recording really resumes, so the timer stands still while the recorder spins up.

## 1.9.31
- **Fixed: the timer jumped when pausing.** Pause added the elapsed time to the total but left the stopwatch value in the sum, so the counter doubled and then dropped back on resume. The stopwatch is reset when pausing now.
- **The recording panel opens at the bottom centre of the screen** by default (a position you drag it to is still remembered for the next recording).

## 1.9.30
- **Fixed: a recording that used pause was not saved.** The first stretch was written under the final file name and then used as an input for joining, so ffmpeg could not produce a result. Each stretch now goes to its own file next to the final one; if joining ever fails, the parts stay next to the video instead of being deleted.
- **The pause button now matches the other icons.** It uses the same stroked icon set and colour as the rest of the recording bar instead of a filled white glyph.

## 1.9.29
- **Move the recording panel.** A small grip on the left of the recording bar lets you drag the panel anywhere on the screen, and the position is remembered for the next recording.
- **Pause while recording.** A pause button next to Stop freezes the timer and turns the dot grey; the paused stretch is cut out of the result, because each stretch is recorded separately and joined at the end. GIF recording has no pause yet.

## 1.9.28
- **Rotate cursor redesigned.** The circular arrow now sits on the tangent at the top of the circle and continues the arc, instead of hanging in the gap at an odd angle. Same size as before.

## 1.9.27
- **Emoji size in the object panel.** An Apple emoji sticker is now resized with the same numeric stepper as text instead of a drag handle, and the size is capped at 320 px so the picture stays sharp.
- **Smaller rotate cursor.** The arc with the arrow is now the size of a normal cursor instead of a huge badge.
- **The emoji library closes when you click anywhere outside it**, not only when you press its button again.

## 1.9.26
- **Rotate cursor.** The rotation cursor is drawn by SnapMark itself now: a crisp arc with an arrow, macOS style, instead of a pixelated bitmap with a dark square around it. It stays sharp at any display scale.
- **Emoji quality and size.** Apple emoji are taken at 160×160 instead of 64×64, so stickers no longer look blurry. An emoji sticker can also be resized: select it and drag the round handle in its corner.

## 1.9.25
- **Rotate without the handle.** The rotate knob under the selection frame is gone. Move the pointer just outside the object — the cursor turns into a circular arrow — and drag to rotate around the object's centre. It works at any angle, so the handle can no longer hide under the style panel. Hold Shift for 15° steps, double-click outside the object to reset the rotation.
- **Apple emoji.** Settings → Screenshots → “Emoji set”: “Apple — like iOS” draws the emoji library and stickers with Apple artwork instead of the system font. Pictures are downloaded once and cached, so emoji look the same on Windows, macOS and Linux; without a network the system font is used.

## 1.9.24
- **Rotate:** The rotation handle is now below the selected object, keeping it clear of the object's settings panel.
- **Emoji:** Add emojis to text or place them on the image as stickers using the emoji picker.
- 
## 1.9.23
- **Emoji:** An emoji library with categories, search, and recently used emojis. Insert an emoji into text you’re editing or add it to the image as a sticker.
- **Rotate:** Rotate annotations using the handle on the selection frame. Hold Shift to snap to 15° increments; double-click the handle to reset the rotation.

## 1.9.22
- Text recognition: a small selection (narrower than the button bar), especially near the right edge of the screen, no longer shifts the picture and shows a black area next to it. The picture stays exactly where the fragment was, and the button bar moves to fit on the screen.

## 1.9.21
- If the shot name is changed in the middle of a series, the shots already taken are renamed too, so a series never mixes Screenshot_1.png and Capture_2.png.
- README: mentions double-press PrtSc and the customizable shot name.

## 1.9.20
- **Your own word instead of “Screenshot”.** Settings → Series & export → “Shot name”: type e.g. “Capture” and comments become Capture_1_A, headings Capture_1:, and the series files Capture_1.png. The “Default” button brings back “Screenshot”. The marker line and heading templates are updated automatically; the rest of their text stays as you wrote it.

## 1.9.19
- **Double-press PrtSc — whole screen, no editor.** Press the region-screenshot key twice in a row and SnapMark takes the whole screen (the monitor under the cursor) at once. In Settings → Hotkeys → “Double press” choose what happens: copy and save (default), copy only, save only, or nothing. Shots go to the main screenshots folder or to a folder of your own.
- The marker panel no longer covers the marker's comment on the image, so you can see what you type; the text panel likewise keeps clear of a text you are typing as it grows.

## 1.9.18
- “Pin on top”: the thin outline around a pinned screenshot now has the same thickness all the way round — it no longer fades out at the rounded corners (the same fix as for the text-recognition frame in 1.9.5).

## 1.9.17
- The shape buttons for markers (in the style panel, the marker's own panel and in screen recording) now show the new shapes — the continuous-corner square and the rounded diamond.
- A rounded-square marker can be picked up by its corners too, not only near the centre.
- Small memory cleanup for marker shadows when many different marker sizes are used.

## 1.9.16
- **New marker design in the style of iOS 26.** Markers get a soft “Liquid Glass” look: a gentle top-to-bottom gradient, a glassy highlight on the upper half, a luminous white rim and a soft shadow in the marker's own colour. The shapes are redrawn too — a continuous-corner square like iOS icons, a diamond with rounded corners and a smoother pin — and letters and numbers use a rounded typeface, like the counters in iOS apps.
- **Glass on or off.** The new “Glass” switch next to the marker shapes turns the effect off for a flat look: the same shapes and typeface with a solid colour, a crisp white rim and a soft neutral shadow. It works for the selected marker, as the default for new markers (style panel), in screen recording and in the step-by-step guide, and is remembered.
- The letters in the “Marker comments” list use the same rounded typeface.

## 1.9.15
- The toolbars (the editor's bottom toolbar, the actions bar, recording and step-guide panels) keep the white glass highlight for the selected button — for example the line thickness — like the drawing tools. Blue stays for switched-on chips and buttons in the panels.

## 1.9.14
- **Selected buttons are blue.** Chips that are switched on (Auto, Plain/Border/Plate, Shadow, font weights, On image, A B C / 1 2 3…) and selected buttons (marker shape, line thickness, recording tools…) now use the accent blue with white text and icons, instead of a pale glass highlight that was hard to tell apart, especially in the light theme. The main toolbar keeps its glass lens.

## 1.9.13
- The “Marker comments” panel no longer covers the side actions bar. When the selection takes the whole screen (or reaches the screen edge) the actions bar sits inside it, and the comments panel used to be pushed to the right edge on top of it; now it goes next to the actions bar, and also stays clear of the toolbar and the style panel. Checked for full-screen, edge, wide, tall and small selections.

## 1.9.12
- **Recording starts even when an audio device can't be opened.** If “computer sound” or the microphone is on but there are no speakers/headphones, or the microphone is unplugged or busy, the video is recorded without that sound and a notification says why — instead of the whole recording failing to start.
- **Shadows of selected buttons and chips are round again.** The soft shadow under a selected chip (Auto, Plate, Shadow, On image…), shape button or settings section was cut off at the button's square edges; now it fades out smoothly around the rounded shape.
- Scrolling screenshot: if the window suddenly stops reacting to the wheel or jumps far ahead, SnapMark switches to manual mode (scroll yourself — a little back is fine, stitching continues) instead of ending the capture, and it no longer guesses the scroll distance right after such a pause.

## 1.9.11
- **Half the size on Windows.** Parts of the built-in .NET that SnapMark never uses are now left out of the Windows build: the installer is about 19 MB instead of 37 MB, the installed app takes about 62 MB instead of 119 MB, and the portable zip is smaller too. Startup stays as fast as in 1.9.9.
- Nothing else changes: before the release the trimmed and the normal builds were run through the same checks side by side — screenshots and the editor, markers and comments, blur, text recognition, step-by-step guide with the clipboard, scrolling screenshots in Chrome, Edge, Firefox, Notepad and Explorer, screen recording, trimming and GIF export, settings saving, all six languages, update check, PrtSc and the command line — with identical results, and the windows were compared pixel by pixel.
- The editor that opens right after SnapMark starts is given keyboard focus more reliably.

## 1.9.10
- PrtSc and Snipping Tool: SnapMark now recognises a conflict whichever of its shortcuts is set to plain PrtSc (region, full screen, video or step guide), and no longer touches the Windows setting when its shortcuts only use PrtSc with Ctrl, Shift or Alt — those don't open Snipping Tool.

## 1.9.9
- **Smaller installer, same fast start.** In 1.9.8 the installer grew to 49 MB: the precompiled (ReadyToRun) app was additionally compressed inside the exe, and an already compressed file can't be packed further by the installer. Now the installer carries the app uncompressed and packs it itself with LZMA2 — about 35 MB, smaller than before 1.9.8 — and the app no longer unpacks itself on every start.
- The portable zip is built as before 1.9.8 (about 39 MB).

## 1.9.8
- **PrtSc works right after SnapMark starts.** Notifying Windows about the Print Screen setting no longer holds up startup (it used to wait for every open window to answer, which on a busy desktop took several seconds).
- **Faster start on Windows.** The app is now published precompiled (ReadyToRun): it is ready about twice as fast — around 1.3 s instead of 2–2.5 s on the test machine. The download is ~10 MB larger.
- CI checks how soon PrtSc opens SnapMark after start, with the Windows Snipping Tool setting on, off and managed by SnapMark.

## 1.9.7
- **PrtSc works in Windows again when SnapMark is closed.** If you let SnapMark turn off “Use the Print screen key to open screen capture” (Settings → Hotkeys → Fix), it now only does so while it is running: on exit the Windows setting is turned back on, and on the next start SnapMark takes the key again. If you move SnapMark's capture to another shortcut, PrtSc goes back to Windows right away.

## 1.9.6
- Scrolling screenshot:
  - If the window was still loading when capture started (an Explorer folder, a slow page), capture restarts from what has loaded instead of stopping.
  - In manual mode, frames where nothing changed no longer count towards the frame limit, so capture doesn't end by itself while you read or scroll slowly.
  - Very wide areas (4K screens) are limited to a safe amount of memory.
  - Changing the screen resolution or scale during capture ends it with what was already captured, instead of an error.
  - The scroll step grows gradually, so one bad measurement can't make SnapMark jump past half a page; if scrolling never works and the picture changes by itself (a popup, an animation), it switches to manual mode instead of giving up.
- New text recognition screenshot in the README and on the site.

## 1.9.5
- Text recognition window: the blue frame has the same thickness all around — the picture no longer covers it at the rounded corners, and the picture sits exactly where the selected area was on screen.

## 1.9.4
- Scrolling screenshot: in long lists of very similar rows (file lists, tables) a rare wrong match could skip a few rows when the browser started scrolling late — such matches are now rejected and the step is retried.

## 1.9.3 — scrolling screenshots that don't give up
- **Animated pages.** Twinkling backgrounds, carousels with progress bars, videos and blinking cursors no longer stop the capture (it used to halt at such blocks — e.g. the starry “Members save 90%” banner on yellowimages.com). Frames are compared cell by cell with tolerance for what moves on its own; when a block has nothing to match at all, the measured scroll distance is used.
- **Floating elements appear once.** Chat buttons, “back to top”, cookie popups and Windows notifications that hover over the page are no longer repeated in every chunk of the picture.
- **Fixed side menus** (documentation sites, mail) and **lists with similar rows** (Explorer, mail, tables) are stitched correctly and no longer end early.
- **Firefox** is supported: its delayed smooth scrolling is waited for.
- If the wheel can't scroll anything under the selection (a map, a carousel, a program running as administrator), SnapMark tries other points and then switches to manual mode — scroll yourself, frames are captured automatically.
- The window under the selection is activated before scrolling, so it works even with “Scroll inactive windows” turned off.
- Tested in CI on Chrome, Edge and Firefox at 100/125/150 % (sticky header, animations, floating button, cookie bar, side menu — all 200 rows of the test page, in order, no gaps or duplicates), Notepad, Explorer and SnapMark's own lists.

## 1.9.2
- **Scrolling screenshots work on web pages at 125–150 % display scale.** Browsers scroll 100 px × the display scale per wheel notch (Edge — even more), so the fixed step jumped past the captured area: no overlap was found and the result was a plain screenshot, or capture stopped halfway. Now SnapMark measures how far one notch actually scrolls and picks the step from that; if it ever jumps too far, it scrolls back and continues with a smaller step.
- **Sticky headers that appear while scrolling** (GitHub and many other sites) no longer break stitching.
- Frames are taken once smooth scrolling has finished, so nothing is skipped or doubled.
- Tested in CI on real Chrome and Edge at 100 %, 125 % and 150 %: all 200 rows of the test page, in order, with no gaps or duplicates.

## 1.9.1
- Scrolling screenshot: moving the mouse pauses auto-scrolling, so the **Done** button is easy to reach (the cursor is no longer pulled back to the area); faster scrolling for tall areas.
- Trimming GIFs and videos with odd width or height no longer fails (H.264 needs even dimensions).
- Code clean-up from a review: a compiler warning in the webcam bubble, a guarded file picker in the trim window; CI actions updated to the Node 24 versions.

## 1.9.0 — scrolling screenshots, trimming, webcam
- **Scrolling screenshot** (<kbd>Ctrl</kbd>+<kbd>L</kbd> or the new button in the editor). Select the scrollable part of a page, document or list — SnapMark scrolls it with the mouse wheel, captures frames and stitches them by matching rows. Sticky headers and footers appear once, the scrollbar is ignored, and it stops by itself at the end of the page (or press **Done** / Esc). The result opens in a window with Copy, Save and Pin. Where automatic scrolling isn't available, scroll yourself — frames are captured automatically.
- **Trim a video and export a GIF.** After recording, the notification has **Trim** (also in the tray: “Trim video / to GIF…”). Drag the yellow handles on the filmstrip, click it to preview a frame, then **Save clip** (MP4, frame-accurate) or **Export GIF** (10/15/24 fps, original/960/720/480 width, per-frame palette for crisp text).
- **Webcam in the corner of the video.** Turn on “Camera” in the recording options (choose the device in Settings → Video): a round bubble with your webcam sits in the corner of the recorded area and is part of the video. Drag it, resize with the wheel, right-click for size and shape.
- Notifications can now have two buttons (e.g. Trim and Show).

## 1.8.2
- **Fixed: glass lost its transparency in 1.8.1** — the extra density meant for “Always light / dark” glass over a background of the opposite brightness kicked in too early (also in Auto) and made panels nearly opaque, so the Transparency and Frost sliders seemed to do nothing. Now it applies only to a manually chosen appearance, only over a clearly opposite background, and adds to the slider values instead of overriding them.

## 1.8.1
- **Select text on the image, like in a text editor.** “Recognize text” (<kbd>Ctrl</kbd>+<kbd>T</kbd>) now keeps the captured area in place and highlights the recognized words: drag to select, double-click for a word, triple-click for a line, Shift+click to extend, <kbd>Ctrl</kbd>+<kbd>C</kbd> copies the selection, <kbd>Ctrl</kbd>+<kbd>A</kbd> selects all; buttons “Copy selection” and “Copy all”.
- **Blur really hides text now.** It used to leave the original faintly visible (Skia made the blurred layer semi-transparent); now it's computed in separate passes and is fully opaque, much stronger by default, and grows with the area and the strength (1–10, remembered).
- **Readable notifications and panels with “Always light” / “Always dark” glass.** Over a background of the opposite brightness the glass becomes denser automatically, and secondary text on glass has more contrast.
- **Shortcut keys in videos are on by default** (Ctrl+Z, Enter… at the bottom of the video; regular typing is never shown).

## 1.8.0 — pro tools
- **Step-by-step guide in one hotkey** (<kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>PrtSc</kbd>, ⌘⇧8 on Mac, or the tray menu). Work as usual: every click becomes a screenshot with an A, B, C marker and an arrow pointing at what you clicked, captioned with the window name (“Click: Notepad”). On Windows the frame is taken at the moment of the click — before menus open. A small bar shows the step count, pause and **Done**: the whole guide — images and “Screenshot_1_A — Click: …” lines — goes to the clipboard and pastes with one Ctrl+V. Steps stay in the series, so you can caption or delete them.
- **Copy text from the screen (OCR)** — the new button in the editor (<kbd>Ctrl</kbd>+<kbd>T</kbd>) recognizes the text in the selected area and copies it. Offline: Windows OCR (languages from Windows), Vision on macOS, tesseract on Linux.
- **Redact: blur and pixelate** — new tool (<kbd>B</kbd>; click again to switch mode) for passwords, emails and faces. Strength 1–10 in the object panel; the saved image contains no original pixels under the area.
- **Click highlights and shortcut keys in videos** — circles at every click and a caption with pressed shortcuts (Ctrl+C, Enter, F5…) at the bottom of the video. Regular typing is never shown, so passwords don't get into recordings. Toggles in the recording options and Settings → Video.
- **Pin a screenshot on top of all windows** (<kbd>Ctrl</kbd>+<kbd>F</kbd> in the editor) — drag to move, wheel to zoom, Ctrl+wheel for opacity, double-click or Esc to unpin, right-click for copy/save.
- New command: `snapmark --steps`.
- macOS needs the *Input Monitoring* permission for step guides and key captions.

## 1.7.1
- Sharper icon in the Settings sidebar, the About page and notifications: they now use renders made for their exact size (with 2× detail for 150–200 % displays) and high-quality scaling, instead of a shrunken 256 px image.

## 1.7.0 — new icon
- **New app icon** in the iOS 26 / macOS 26 Liquid Glass style: a dark plum tile with a frosted glass frame, a glowing neon stroke drawn by a marker, a red recording dot and an A marker — capture, recording, drawing and markers in one picture.
- Every size is drawn from vector: a simplified version for 32 px and below (taskbar, tray), the Apple icon grid with margins for macOS, and a larger tile for Windows and Linux so it matches neighbouring icons.
- Icon sources (SVG) and the export script live in `packaging/icon/`.

## 1.6.0 — typography
- **Apple type scale.** All text now follows one scale based on Apple's macOS text styles (body 13 pt): Large Title 26, Title 1 22, Title 2 17, Title 3 15, Headline 13, Body 13, Callout 12, Footnote 12, Caption 11. Buttons, fields and lists use the same body size as labels (they used to be 14).
- **Optical sizes, like San Francisco.** On Windows SnapMark uses Segoe UI Variable with its three optical sizes: Display for titles from 20 pt, Text for regular text, Small for tiny labels. macOS uses San Francisco; Linux uses Inter, Ubuntu or Cantarell.
- **Tracking and leading.** Large text is set slightly tighter and small text slightly looser, as in SF; wrapped descriptions get even line spacing. Settings section titles are stronger, and the recording timer uses the system font.
- **System text size.** The Windows setting Accessibility → Text size now enlarges SnapMark's text too (up to 140 %), like Dynamic Type.

## 1.5.3
- **Glass appearance.** New option in Settings → General → Glass appearance: *Auto* (light glass over light content, dark over dark — as before), *Always light* or *Always dark*.
- **Fixed: bars overlapping on small selections.** For a small capture area the tool bar is wider than the selection and used to run under the action bar. The action bar now looks for a free spot next to the selection, and the tool bar moves aside (or below the action bar) when space is tight.

## 1.5.2
- **Fixed: no frost on Windows.** With hardware (GPU) rendering, the glass shader drew the background shifted or transparent, so panels showed sharp content behind a dark tint. The frosted background is now always drawn with a plain image brush, and the shader only adds lensing and highlights at the edges, computing its own coordinates.
- Glass is now also checked in CI in a real Windows window with GPU rendering (ANGLE).
- Setting the environment variable `SNAPMARK_GLASS_NOSHADER=1` turns off the edge shader if a graphics driver misbehaves.

## 1.5.1
- **Fixed: the glass was never frosted.** Since 1.3.0 the blurred background under the glass was silently not created (Avalonia can't resize the bitmap type SnapMark uses for screenshots), so panels were only tinted and the Frost and Transparency sliders seemed to do nothing. Backdrops are now built with Skia: frost, adaptive light/dark glass and the sliders work as intended.
- Glass panels also pick up a background that appears after they're shown, and glass errors are written to the log instead of being swallowed.
- Glass rendering is now checked in CI with a headless render of real SnapMark panels.

## 1.5.0 — real Liquid Glass optics
- **Frost from clear to fully frosted.** New slider in Settings → General → Glass frost: at 0 % the background under the glass stays sharp, at 100 % it's fully frosted with a subtle grain, like real frosted glass. (System "Reduce transparency" makes glass fully frosted, as in iOS.)
- **Lensing at the edges.** As Apple describes it, Liquid Glass bends light rather than just blurring it: near the edges of every panel and button bar the content behind is pulled in from beyond the border and curves around the glass, with a hint of dispersion right at the rim. Larger panels bend light more, small ones more gently.
- **Specular highlights** that follow the shape: the edges facing the light (top-left) glow, the opposite edge gets a faint reflection.
- **Adaptive shadow:** denser over text and busy content, lighter over plain bright backgrounds.
- Lensing needs GPU rendering (the default on Windows and macOS). With software rendering SnapMark keeps the frost and simply skips the bending, so it can never crash.

## 1.4.1
- **Morphing selection lens.** In the editor toolbar and on the recording bar the glass lens no longer just jumps: when you pick another tool it glides over to it with a light spring and stretches along the way like a drop of liquid glass, as in iOS / macOS 26. With "Reduce motion" (macOS) or Windows animations turned off it moves instantly.

## 1.4.0 — Liquid Glass, by Apple's rules
- **Adaptive glass (Regular):** each panel looks at what's under it — over a bright page it turns light with dark text, over a dark one it turns dark with light text, so everything stays readable over any screenshot.
- **Clear glass** — a second style for bright backgrounds and video: almost transparent, with a light dimming layer and always-light content. Settings → General → Glass style. One style for the whole app, as Apple recommends.
- **Apple's shape system:** toolbars, the recording and series bars are capsules; tool buttons, chips and buttons are capsules too; nested elements are concentric with their panel.
- **No decorated bars:** groups inside glass are separated by space instead of lines; the current color is marked with a neutral ring — color is reserved for primary actions (Start recording, Stop).
- **Press feedback:** tool buttons gently press in when clicked, like interactive glass.
- **System accessibility:** with "Transparency effects" off (Windows) or "Reduce transparency" (macOS) the glass becomes frosted without blur; with High contrast / Increase contrast panels become solid with a contrasting edge.

## 1.3.0 — Liquid Glass
- **New design in the style of iOS / macOS 26 Liquid Glass.** Toolbars, style panels, the recording bar, notifications and the series panel are now frosted glass: the screenshot (or, on Windows, whatever is behind a floating panel) shows through blurred, with a soft tint, a highlight at the top and a thin bright rim.
- The selected tool, switched-on chips and the current Settings section are a glass "lens" with a highlight instead of a solid blue fill. Buttons, fields, drop-down lists and tooltips are translucent with larger rounded corners.
- **Glass transparency** slider in Settings → General: from almost frosted to almost clear; changes instantly.
- The Settings window uses the system Mica / Acrylic glass on Windows 11/10 (and translucent cards).

## 1.2.5
- Hidden mouse cursor now stays hidden in the video after you pick any drawing tool. On Windows the layer with SnapMark's own cursor and the selection frame could stop being hidden from the recording once it was made click-through; it now passes clicks differently, and SnapMark checks that the layer is really excluded before drawing its cursor there.

## 1.2.4
- Mouse cursor off really means no cursor in the video: while drawing, the crosshair, text cursor and other drawing cursors no longer get into the recording either. You still see them — SnapMark draws its own cursor on a layer that's hidden from the recording (Windows 10 2004+, macOS).

## 1.2.3
- Mouse cursor in recordings: show or hide it — in the recording options (Mouse cursor) and in Settings → Video. Works on Windows, macOS (also hides click highlights) and Linux.
- Drawing on video: fixed a freeze that could happen the first time you started typing text. The drawing layer now takes the keyboard with a normal activation instead of attaching to another app's input thread.

## 1.2.2
- Drawing on video: the Style panel's buttons (colors, shadow, frame, font…) now always work. Before, while typing text the drawing layer could cover the panel, and clicks went through it and created new text instead.

## 1.2.1
- Drawing on video now has every editor tool: pencil (C), line (L) and double arrow (D) joined the pen, highlighter, arrow, shapes, markers, text and eraser.
- A B C / 1 2 3 switch for markers on video (in the Style panel) — relabels all markers at once and is remembered, just like in the editor.

## 1.2.0
- **Full editor styles while recording.** New Select tool (V): move objects, double-click a text or a marker to edit it, Delete to remove, Ctrl+J to duplicate. The Style button opens the same settings as in the screenshot editor — color, thickness, opacity, dashes, fill, font, weight, italic, size, frame and plate colors, shadows, marker shapes and comment-label style — for the selected object, the text you're typing, or new objects.
- **Only your drawings get into the video.** The recording bar, the style panel, tooltips, drop-down lists and the selection frame are excluded from the recording (Windows 10 2004+ and macOS; on Linux the system can't hide windows from a recording).
- **Video quality:** Low, Standard, High (crisp small text) or Maximum — in the recording options and in Settings → Video. Works for MP4, MKV, WebM and GIF.
- **Exact recording size:** type width × height or pick 1280×720, 1920×1080, 1080×1080 or 1080×1920 (vertical for Reels/Shorts/TikTok); the area keeps its center and stays on screen.
- The Mouse button (Esc) now has its own icon: clicks go through the drawings to your apps.

## 1.1.1
- Drawing on video: markers with and without an arrow are now separate tools, as in the screenshot editor. The plain marker (M) is placed exactly where you click and never gets an accidental arrow; the arrow marker (N) — press and drag to the target.

## 1.1.0
- **Draw on the video while recording.** Press the pen button on the recording bar: pen, highlighter, arrow, rectangle, ellipse, A-B-C markers (click, or drag to point at something, then type a comment), text and eraser, 7 colors, undo and "erase all". Everything appears in the video as you draw and type.
- The cursor button (or Esc) lets clicks go through the drawings to your apps, so you can keep working while the drawings stay on screen.
- Hotkeys while drawing: P pen, H highlighter, A arrow, R rectangle, O ellipse, M marker, N marker with arrow, T text, E eraser, Ctrl+Z / Ctrl+Y undo / redo; hold the pen still at the end of a stroke to turn it into a clean shape; Shift — straight lines and squares.

## 1.0.9
- Notifications (copied, saved, recording finished…) now appear in the bottom-right corner just above the taskbar / Dock, so they no longer cover window buttons like Minimize and Close.
- Notifications are more compact: smaller card, icon and text.

## 1.0.8
- Moving the series panel no longer writes settings to disk on every pixel — the position is saved once the panel stops.
- Linux: standard file permissions inside the AppImage and .deb (fixes 200+ packaging warnings); proper maintainer and homepage in the .deb.

## 1.0.7
- Pin marker: smoother, symmetric teardrop shape (classic map-pin look).

## 1.0.6
- Marker tool icons: letter A with rounded strokes, matching the Text tool icon.

## 1.0.5
- Marker tool icons: wider, iOS-style letter A.

## 1.0.4
- Redesigned icon set in an iOS-like style: thin even strokes, rounded corners and caps, consistent 20-pt grid — tools, shapes, actions, recording and settings.

## 1.0.3
- Multi-line marker comments: Shift+Enter starts a new line (Enter still finishes the comment). Line breaks are kept on the image and in the copied text.
- New marker tool icons: a solid badge with a cut-out letter, perfectly centered and crisp at any scale.

## 1.0.2
- Marker comments drawn on the image no longer cover the marker's arrow, other markers or other comments — the best free spot around the marker is chosen automatically.
- The style panel next to an object no longer covers the editor's side panels (actions, comments, tools).
- The series panel can be moved: drag it by the ⋮⋮ grip or any free spot; the position is remembered. Double-click the grip to put it back.

## 1.0.1
- In-app update check: SnapMark tells you when a new version is out (Settings → About, can be turned off).

## 1.0.0 — first public release
- Screenshots of a region or full screen, multi-monitor, custom hotkeys.
- Markers A-B-C / 1-2-3 with comments, copied as text and optionally drawn on the image.
- Pen, pencil, highlighter, eraser, shapes with hold-to-snap, text with frames and shadows, per-object style panels.
- Series mode and smart paste (images + text in one Ctrl+V).
- Screen recording to MP4 / MKV / WebM / GIF with microphone and computer audio.
- Windows, macOS (Apple Silicon & Intel), Linux.
- English, Russian, German, French, Italian, Spanish.
