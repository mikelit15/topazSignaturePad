# Signature Capture for Topaz LCD pads

> **Superseded reference copy. Do not modify or build for production.** This repository preserves version 1.0.0 of the Windows Forms application as a rollback baseline. The maintained WinUI 3 rewrite is version 2.0.0. Its README lives in the maintainer's Windows workspace at `C:\workspace\CSharp\topaz`.

Signature Capture gives a signer a place to write on a Topaz pad and lets a clerk watch the same strokes on a Windows PC. The small C# application has one job in a larger ID workflow. It captures the ink, writes a PNG to a predictable location and exits so the calling application can pick up the image.

![Topaz signature pad displaying a signing line with Clear and Done controls on the right](docs/images/lcd-signing-pad.jpg)

*The 240 × 64 LCD has a signing area and two stylus controls. Clear starts over and Done finishes the capture.*

## Two views of a single signature

[Form1.cs](Form1.cs) uses Topaz's `SigPlusNET.dll` to draw the [bitmap prompts](imgs/) on the LCD, reserve a rectangle for ink and map stylus taps to Clear and Done. The Windows Forms controls provide the same actions for the clerk. Pressing Done before anyone signs flashes a prompt on the tablet or opens a warning on the PC, depending on which device received the action.

![Windows Signature Capture form with an empty signing panel and Clear and Done buttons](docs/images/windows-form.png)

*The Windows form mirrors the signing area for the operator.*

## The image that goes back to the host

After Done, the form requests a 2000 × 700 image from the SDK and saves it as `signature.png` beside the executable. Every successful capture uses that same filename. Peddler ID and Veteran ID launch `topaz\Signature Capture.exe` by name, which explains the executable name in the [project file](Signature%20Capture.csproj). The form resets the pad when it closes.

![The word Sample handwritten in black on a white background](docs/images/sample-signature.png)

*A reduced preview of the sample PNG supplied with the project.*

An existing installation needs a compatible Topaz LCD pad, its [SigPlus driver](https://www.sigpluspro.com/sigplus.html), the SDK assembly and the bitmap folder. The source archive omits the executable. The vendor's [SigPlusNET documentation](https://www.topazsystems.com/sdks/sigplusnet.html) describes the device API.
