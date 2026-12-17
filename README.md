# CCD-FFB-Tuner

Adjusts the force feedback of **City Car Driving** (Steam), per car or for all cars.
It was made because the Logitech G29 hardly returns to center while driving.

*[Deutsche Beschreibung weiter unten](#deutsch)*

![Screenshot](docs/screenshot.png)

## Features

- 44 force feedback values per car: self-centering, steering resistance, crash, vibration
- Writes only the values you changed; everything else in the file stays byte for byte the same
- Automatic backups, undo and restore
- Presets, and a text generator for sharing your settings
- Shows the current car and force feedback strength of each player profile
- Can reset the free driving penalty points of a profile
- English and German

## Usage

1. Download the ZIP from the releases page, unpack it and start `CCD-FFB-Tuner.exe`.
   Windows 10/11, nothing to install. Windows may warn about an unknown publisher because the file is not signed.
2. Select a car, move the sliders and click **Apply**.
3. Restart the drive in the game. The values are only read when a drive is loaded.

Good starting point: load the included preset **Car01 G29**. It was tuned on a Logitech G29 at 100 % force feedback
strength in the game. Use the strength in the game to adjust everything to your taste.
More hints are in [README.txt](CcdFfbTuner/README.txt).

> **Caution:** The wheel can move suddenly and with force. Change values in small steps and start with a low
> force feedback strength in the game.

## Without the tool

All values are in `City Car Driving\data\gamedata\cars\<car>\CarProperty.ini`, in the `[Force Feedback.*]` sections.
Make a backup, then change for example:

```ini
ff_SideForce_AngleFactor = 0.15
ff_SideForce_SpeedFactor = 0.15
ff_SideForce_MaxSpeed = 20
ff_SideForce_SteeringFactorLimit = 0.04
```

A smaller `SteeringFactorLimit` makes the self-centering stronger. These values were tuned at 100 % strength in the game.

## Building

Open `CcdFfbTuner.slnx` in Visual Studio 2026 or run `dotnet build -c Release`.
VB.NET, WinForms, .NET Framework 4.8, no external packages.

The tests in `CcdFfbTuner.Tests` need your own copies of the game's car folders in `data-gamedata-cars`.
These files belong to the game and are not part of this repository. Some checks expect the author's set of cars.

## License and disclaimer

[MIT](LICENSE). Use at your own risk.

This is an unofficial tool. It is not affiliated with the developers of City Car Driving or with Logitech.
All names belong to their respective owners. No game files are included.

Large parts of the code were written with the help of AI (Claude).

---

## Deutsch

Stellt das Force Feedback von **City Car Driving** (Steam) ein, pro Auto oder für alle Autos.
Anlass war das Logitech G29, das während der Fahrt kaum zur Mitte zurückstellt.

1. ZIP-Datei von der Release-Seite laden, entpacken und `CCD-FFB-Tuner.exe` starten.
   Windows 10/11, keine Installation nötig. Windows warnt eventuell, weil die Datei nicht signiert ist.
2. Auto wählen, Regler bewegen und **Anwenden** klicken.
3. Im Spiel die Fahrt neu starten.

Guter Einstieg: das mitgelieferte Preset **Car01 G29** laden. Es ist mit einem Logitech G29 bei 100 %
Force-Feedback-Stärke im Spiel abgestimmt. Über die Stärke im Spiel lässt sich alles gemeinsam anpassen.
Vor jeder Änderung wird automatisch gesichert. Die ausführliche Anleitung steht in
[LIESMICH.txt](CcdFfbTuner/LIESMICH.txt).

> **Vorsicht:** Das Lenkrad kann sich plötzlich und kräftig bewegen. Werte in kleinen Schritten ändern und im Spiel
> mit niedriger Force-Feedback-Stärke anfangen.

Inoffizielles Werkzeug, Benutzung auf eigene Gefahr. Lizenz: [MIT](LICENSE).
