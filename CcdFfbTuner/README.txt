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
- Full force from angle:  0.03 (original 0.1, smaller = stronger)
- Full force from speed:  about half of the original value
- Force feedback must be enabled in the game. Check its strength there, too.
- G HUB: turn the centering spring off.
- Steam: disable Steam Input for the game.

CAUTION: The wheel can move suddenly and with force. Change values in small steps
and keep your hands on the wheel, but not between the spokes. If it starts to
oscillate, increase "Full force from angle" or the steering resistance.

The preset "Car01 optimiert" was tuned on a Logitech G29. How strong it feels also
depends on the force feedback strength set in the game, so start low there.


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
