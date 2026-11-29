# Signature Capture for Topaz LCD pads

> **Superseded reference copy. Do not modify or build for production.** This repository preserves version 1.0.0 of the Windows Forms application as a rollback baseline. The maintained WinUI 3 rewrite is version 2.0.0. Its README lives in the maintainer's Windows workspace at `C:\workspace\CSharp\topaz`.

Signature Capture gives a signer a place to write on a Topaz pad and lets a clerk watch the same strokes on a Windows PC. The small C# application has one job in a larger ID workflow. It captures the ink, writes a PNG to a predictable location and exits so the calling application can pick up the image.

![Topaz signature pad displaying a signing line with Clear and Done controls on the right](docs/images/lcd-signing-pad.jpg)

*The 240 × 64 LCD has a signing area and two stylus controls. Clear starts over and Done finishes the capture.*

## Two views of a single signature

[Form1.cs](Form1.cs) uses Topaz's `SigPlusNET.dll` to draw the [bitmap prompts](imgs/) on the LCD, reserve a rectangle for ink and map stylus taps to Clear and Done. The Windows Forms controls provide the same actions for the clerk. Pressing Done before anyone signs flashes a prompt on the tablet or opens a warning on the PC, depending on which device received the action.

![Windows Signature Capture form with an empty signing panel and Clear and Done buttons](docs/images/windows-form.png)

*The Windows form mirrors the signing area for the operator.*

## What happens between picking up the stylus and pressing Done

When the form opens, it turns the tablet on, paints the signing prompt and the Clear and Done buttons into the LCD's background buffer, and exposes a smaller rectangle for the actual pen strokes. The two buttons occupy separate touch regions. A signer can tap Clear with the stylus without drawing a line through the signature itself. Persistent ink mode keeps the strokes visible between pen lifts. The Windows window also shows the build version, which helps a clerk distinguish this archived capture utility from the later rewrite. [Form initialization](Form1.cs) · [Version display](VersionBadge.cs)

| Action | What the signer or clerk sees |
| --- | --- |
| Clear on the pad or PC | The program discards the strokes and restores the signing prompt so the person can try again. |
| Done on an empty tablet | The pad briefly flashes the signing prompt and returns to capture mode. |
| Done on an empty Windows form | The PC displays a warning and keeps the form open. |
| Done with pen points present | The program renders the captured strokes, saves the PNG and displays a completion message on the pad before closing. |

The test for completion is the presence of pen points. The utility records what was drawn. The calling clerk application is responsible for associating the image with a person's record and deciding whether it is usable.

## What the signer sees on the pad

The signing layout consists of four small bitmaps. The program writes `Sign.bmp` into the background display buffer, places Clear and Done graphics on the right and restricts signature collection to a 174 × 44 area beginning at (17, 17). The SDK treats the two button regions as separate hotspots. On pen-up, the form checks Clear first, then Done. That separation lets a signer lift the stylus between letters without accepting the form, and tap the buttons without adding their shapes to the exported ink.

![The four original Topaz bitmap resources showing the signing line, Clear button, Done button and Please sign prompt at twice their stored dimensions.](docs/images/lcd-prompts.png)

*The actual [bitmap resources](imgs/) used by this version. The full signing background is 240 × 64 pixels. The Clear and Done bitmaps are placed over that background, and the Please prompt appears briefly when Done is tapped without any pen points.*

For example, a signer can write half a name, decide to start again, tap Clear and sign a second time. Clearing discards the current points and restores the signing layout. Only accepting the second set of strokes writes the PNG. If the signer taps Done immediately after clearing, the tablet displays the prompt for about three quarters of a second and re-arms capture. The clerk can perform the same empty-signature check from the PC and gets a Windows message box. [Pen-up handler and form controls](Form1.cs)

## The image that goes back to the host

After Done, the form requests a 2000 × 700 image from the SDK and saves it as `signature.png` beside the executable. Every successful capture uses that same filename. Peddler ID and Veteran ID launch `topaz\Signature Capture.exe` by name, which explains the executable name in the [project file](Signature%20Capture.csproj). The form resets the pad when it closes.

![The word Sample handwritten in black on a white background](docs/images/sample-signature.png)

*A reduced preview of the sample PNG supplied with the project.*

## The file handoff

The export is rendered from the SDK's captured strokes with a centered layout, a 10-pixel margin and a heavier pen for legibility at the target size. This explains how a small physical LCD can produce a 2000 × 700 image without enlarging a screenshot of the pad. Look for the sample above when comparing the expected background and stroke appearance. [Export routine](Form1.cs)

There is one output slot per installation. A host that needs to retain a previous signature must read or copy it before the next successful capture replaces it. Closing the form clears the tablet's touch regions, restores the full LCD and signing windows, returns capture mode to its default and switches the device off. The next caller can then begin with a fresh pad. The sample and device photograph are repository artifacts. A physical tablet is needed to check the device interaction end to end.

### A second session and an older PNG

Suppose an ID application launches Signature Capture, retrieves a successful `signature.png` and later starts the utility for a different applicant. The archived helper clears the **tablet** on startup. Its startup and form-close paths do not delete the **file** left by the first session. If the operator closes the second window before pressing Done, the pad returns to idle and the first PNG can still be on disk. A caller that uses file existence as its only completion check could pick up the wrong signature. This follows from the WinForms lifecycle and export code in this version. [Application entry point](Program.cs) · [Initialization, export and shutdown](Form1.cs)

The bottom-right version badge reads the running assembly's version. The installer uses a published version file to identify updates. That distinction matters on a workstation where an older executable is still in use: the badge identifies the build that opened the capture window. [Version lookup](VersionInfo.cs) · [Badge display](VersionBadge.cs)

## Using an existing installation

An existing installation needs a compatible Topaz LCD pad, its [SigPlus driver](https://www.sigpluspro.com/sigplus.html), the SDK assembly and the bitmap folder. The source archive omits the executable. The vendor's [SigPlusNET documentation](https://www.topazsystems.com/sdks/sigplusnet.html) describes the device API.
