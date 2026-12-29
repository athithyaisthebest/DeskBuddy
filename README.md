# Desk Buddy

A little Pillaiyar who sits in the corner of your Windows desktop. He stays quiet until you want to play.

**[Download the installer](https://github.com/athithyaisthebest/DeskBuddy/raw/main/DeskBuddies-Setup.exe)**

Double-click it and he moves in. He starts with Windows and updates himself. The app isn't signed, so Windows may show "Windows protected your PC": click **More info**, then **Run anyway**.

## What he does

- **Click** him for a few words that fit the time of day.
- **Double-click** him to play: feed him, play catch, rock paper scissors, break a coconut, or catch Mooshika the mouse.
- **Right-click** him for focus timers, countdowns to your events, size and settings.

Your countdowns, scores and settings stay on your computer. The only thing he goes online for is checking this page for a new version.

## Removing him

Windows Settings → Apps → Desk Buddies → Uninstall.

## The code

It's a C# WinForms app in [`src`](src). `src/build.sh` builds the installer and `version.txt`, which holds the newest version number and the installer's SHA-256. The app reads that file to know when to update.
