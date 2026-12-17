CCD-FFB-Tuner
=============

Adjusts the force feedback of City Car Driving (Steam), per car or for all cars.
It was made because the Logitech G29 hardly returns to center while driving.

The tool edits the [Force Feedback.*] values in the game's CarProperty.ini files.
It does not modify any program files and does not run inside the game.


REQUIREMENTS
- Windows 10 or 11 (nothing to install)
- City Car Driving, tested with files from version 1.5.12


FIRST STEPS
1. Unpack the ZIP file into any folder and start CCD-FFB-Tuner.exe.
   Windows may warn about an unknown publisher because the file is not signed.
2. The game folder is found through Steam. Otherwise use "Folder...".
3. Select a car and move a slider. Changed values turn blue.
4. Click "Apply" and restart the drive in the game.
   The game only reads the values when a drive is loaded.


RECOMMENDED START FOR STRONGER SELF-CENTERING
There are two presets for Car01, made on a Logitech G29. They belong to a certain force
feedback strength in the game, because that setting scales all effects:

  Car01 G29 - game strength 25     slider in the game at the far left (the author's favorite)
  Car01 G29 - game strength 100    slider in the game at the far right

Do not use the first one at 100 %: the wheel then shakes violently.

                                     original      25     100
  Full force from angle              0.1           0.01   0.04   smaller = stronger
  Full force from speed              30 or 60      3      6
  Angle factor / speed factor        0.5 / 0.5     0.5    0.1    probably the overall force
  Steering resistance                0.2 or 0.3    0.03   0.03   at standstill only on/off

- Force feedback must be enabled in the game.
- G HUB: turn the centering spring off.
- Steam: disable Steam Input for the game.

CAUTION: The wheel can move suddenly and with force. Change values in small steps
and keep your hands on the wheel, but not between the spokes. If it starts to
oscillate, increase "Full force from angle" or the steering resistance.

The wheel may swing slightly past the center if you let go of it completely.


HELP FIND BETTER SETTINGS
The values in the game are not documented, and these presets are only a starting point.
If you find better ones, please share them: "Text for posting..." creates a ready-made
text with all changes. Please add your wheel. Change only one value per test drive.
Open questions:
- Values for other wheels and other cars
- How to make steering lighter at standstill without turning the resistance off
- After a crash the wheel sometimes keeps turning slowly to the opposite stop
- Useful frequencies for the ground and low speed effects


BACKUPS
Before writing, the tool saves two copies next to each CarProperty.ini:
  CarProperty.ini.ffb-original   state before the very first change
  CarProperty.ini.ffb-vorher     state before the last change
"Restore original" and "Undo last change" bring them back.


PROFILES AND FREE DRIVING
The list at the top left shows the current car and force feedback strength of each
player profile. Double-click selects the car.
"Reset free driving" (Advanced tab) deletes the free drives and penalty points of one
profile from profiles.db3. Close the game first. A backup named
profiles.db3.sicherung-<date> is created next to the database.


UNINSTALL
Restore the originals if you like, then delete the folder. Settings are stored in
%AppData%\CCD-FFB-Tuner.

License: MIT, see LICENSE.txt. Use at your own risk. This is an unofficial tool and is not affiliated with the
developers of City Car Driving or with Logitech.
