# Autosave

Saves your game by itself every few minutes while you fly in Kitten Space Agency.

- It saves every 5 minutes into `autosave-1`, `autosave-2` and `autosave-3`, which take turns: the oldest one is written over. You find them in the game's own load menu.
- The time only runs while you fly. It stops while the game is paused and while you are building.
- Click Mods > QoLity in the menu bar and choose Autosave, to turn it off, or to change how often it saves and how many saves it keeps.

Your own saves are never touched, unless you give one the name `autosave-` and a number.

## The QoLity menu

This is one of the seven QoLity mods (QoL is for quality of life). They share one menu, **Mods > QoLity**, with a page for each one you have. Every mod works on its own too: the menu then shows only that one.

## Install

1. You need the StarMap mod loader.
2. Put the `Autosave` folder in `Documents\My Games\Kitten Space Agency\mods`.
3. Start the game through StarMap. When it says it found a new mod called Autosave, click Enable.

Made for KSA 2026.12.16.6121 and StarMap 0.5.4.

## Building

Set `KSA_DIR` to your Kitten Space Agency folder (the one with KSA.dll), then in `Code`:

```
dotnet build -c Release
```
