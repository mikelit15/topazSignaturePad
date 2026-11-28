# Signature Capture for Topaz LCD pads

> **Superseded reference copy. Do not modify or build for production.** This repository preserves version 1.0.0 of the Windows Forms application as a rollback baseline. The maintained WinUI 3 rewrite is version 2.0.0. Its README lives in the maintainer's Windows workspace at `C:\workspace\CSharp\topaz`.

Signature Capture lets a signer write on a Topaz LCD pad while an operator watches the strokes on a Windows PC. Finishing a capture writes one file, `signature.png`, beside the executable and closes the application.

![Topaz signature pad displaying a signing line with Clear and Done controls on the right](docs/images/lcd-signing-pad.jpg)

*The signer can clear the pad or finish the capture with the stylus.*

## Capture a signature with an existing installation

Use an installed copy of `Signature Capture.exe` in a folder where the operator can write files. This source archive does not include the executable.

1. Connect a compatible Topaz LCD pad to a Windows PC with the matching SigPlus driver. The form uses a 240 × 64 LCD layout. Keep the supplied `SigPlusNET.dll` and `imgs` folder with the installed application.
2. Launch `Signature Capture.exe`. The pad shows “Sign Your Name” and the PC opens a window with a white signing area.
3. Write inside the box on the pad. To discard the strokes and try again, press **Clear** on either device.
4. Press **Done** on either device. With a signature present, the pad displays “Signature capture complete.” and the application exits. Find the 2000 × 700 PNG in the executable's folder. The application uses the same filename each time, so move or rename a capture you want to keep before the next one.

![Windows Signature Capture form with an empty signing panel and Clear and Done buttons](docs/images/windows-form.png)

*The operator has the same two controls on the PC. Choosing Done with an empty panel opens a warning. The equivalent action on the pad flashes a signing prompt.*

![The word Sample handwritten in black on a white background](docs/images/sample-signature.png)

*A reduced preview of the original project's sample export.*

## Maintenance notes

Peddler ID and Veteran ID launch `topaz\Signature Capture.exe` by name. The WinForms project gets that name from [Signature Capture.csproj](Signature%20Capture.csproj). It references the bundled SigPlus assembly directly. The project file omits a standalone target framework, and this archived copy sits outside the maintainer's `CSharp.sln` build.

[Form1.cs](Form1.cs) sets the LCD hotspots, checks for pen points, exports the PNG, and resets the tablet on close. The four [LCD bitmaps](imgs/) provide the pad prompts and buttons. Update checking belongs to the WinUI rewrite.

For device setup, use the vendor's [SigPlus driver](https://www.sigpluspro.com/sigplus.html) and [SigPlusNET SDK documentation](https://www.topazsystems.com/sdks/sigplusnet.html).
