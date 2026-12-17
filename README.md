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

### Presets

Two presets for Car01, made on a Logitech G29. Each belongs to a certain force feedback strength **in the game**,
because that setting scales all effects:

| Preset | Slider in the game |
|---|---|
| `Car01 G29 - game strength 25` | far left (the author's favorite) |
| `Car01 G29 - game strength 100` | far right |

Do not use the first one at 100 %: the wheel then shakes violently.
More hints are in [README.txt](CcdFfbTuner/README.txt).

> **Caution:** The wheel can move suddenly and with force. Change values in small steps and start with a low
> force feedback strength in the game.

## Without the tool

**[Description of all force feedback parameters](docs/force-feedback-parameters.md)**: what they do, original values and test results.

All values are in `City Car Driving\data\gamedata\cars\<car>\CarProperty.ini`, in the `[Force Feedback.*]` sections.
Make a backup, then change for example:

```ini
ff_SideForce_MaxSpeed = 3
ff_SideForce_SteeringFactorLimit = 0.01
```

A smaller `SteeringFactorLimit` makes the self-centering stronger. These two values are meant for the lowest force
feedback strength in the game (25 %). At 100 %, start with `MaxSpeed = 6`, `SteeringFactorLimit = 0.04`,
`AngleFactor = 0.1` and `SpeedFactor = 0.1`.

## Help find better settings

The values in the game are not documented, and the presets are only a starting point. If you find better ones, please
share them in an issue: **Text for posting...** creates a ready-made text with all changes. Please add your wheel.

Open questions:

- Values for other wheels and other cars
- How to make steering lighter at standstill without turning the resistance off
- After a crash the wheel sometimes keeps turning slowly to the opposite stop
- Useful frequencies for the ground and low speed effects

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

Es gibt zwei Presets für Car01, erstellt mit einem Logitech G29: eines für 25 % Force-Feedback-Stärke im Spiel
(Regler ganz links) und eines für 100 % (ganz rechts). Das erste nicht bei 100 % benutzen, sonst wackelt das
Lenkrad heftig. Wer bessere Einstellungen findet, teilt sie bitte, am einfachsten über **Text zum Posten...**.

Vor jeder Änderung wird automatisch gesichert. Die ausführliche Anleitung steht in
[LIESMICH.txt](CcdFfbTuner/LIESMICH.txt).

> **Vorsicht:** Das Lenkrad kann sich plötzlich und kräftig bewegen. Werte in kleinen Schritten ändern und im Spiel
> mit niedriger Force-Feedback-Stärke anfangen.

Was die einzelnen Werte bewirken, steht in der
[Beschreibung aller Parameter](docs/force-feedback-parameters.md) (Englisch).

Inoffizielles Werkzeug, Benutzung auf eigene Gefahr. Lizenz: [MIT](LICENSE).
