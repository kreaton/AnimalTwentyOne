# Animal 21 (Dyre 21)

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/AnimalTwentyOne?style=flat&logo=github&color=yellow)](https://github.com/kreaton/AnimalTwentyOne/stargazers)

⭐ If Animal 21 earns a place on your machine, [star it on GitHub](https://github.com/kreaton/AnimalTwentyOne) — it's free, made by one developer, and stars are how other people find it.

![Dyre 21: animal cards on a green and blue table](images/banner.png)

**A blackjack (21) card game for children, with animal cards to add up and a hard mode for adults.**

▶️ **Play it:** <https://kreaton.github.io/KidsGames/animaltwentyone/>

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend, and can be installed to an iPad/phone home screen as a PWA. The game is in Danish (*Dyre 21*) and English. There is no betting and no money: a won round gives one point.

## Rules

| | Easy | Hard (adult) |
|---|---|---|
| Deck | 48 animal cards, 1-12 | 52 playing cards |
| Card value | The number on the card | Face cards 10, ace 1 or 11 |
| Your total | Always shown | Shown only when the round ends |
| First two cards | Never over 21 | 21 is blackjack and ends the round |

In both modes the computer takes cards until it has at least 17, a total of 21 stops automatically, and a tie gives nobody a point.

The score, language, mode and sound setting are kept in the browser (localStorage). The cards are drawn as SVG and the sounds are synthesized, so there are no card images or audio files.

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/AnimalTwentyOne
```

Then open <http://localhost:5095> (or <https://localhost:7095>). In Visual Studio, open `AnimalTwentyOne.slnx` and press F5.

The rules tests are a plain console app that needs no test framework:

```bash
dotnet run --project tests/AnimalTwentyOne.EngineTests
```

They check the decks, card values, opening hands, blackjack, the dealer, and how a round is won, lost or tied.

## Publishing

Pushing to `main` runs the tests, builds the app and puts it in the `animaltwentyone/` folder of the KidsGames GitHub Pages site (<https://kreaton.github.io/KidsGames/animaltwentyone/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). It needs the repository secret `PAGES_DEPLOY_KEY`: the private half of a deploy key with write access to `kreaton/KidsGames`.

The app is served from an `animaltwentyone` sub-path: `<base href>` in [`wwwroot/index.html`](src/AnimalTwentyOne/wwwroot/index.html) is `animaltwentyone`.

## Project layout

| Path | What it is |
| --- | --- |
| `src/AnimalTwentyOne/Game/Cards.cs` | Decks and card values |
| `src/AnimalTwentyOne/Game/Round.cs` | The rules and the dealer |
| `src/AnimalTwentyOne/GameApi.cs` | The methods the page calls from JavaScript |
| `src/AnimalTwentyOne/Components/BuildStamp.razor` | The version in the footer |
| `src/AnimalTwentyOne/wwwroot/index.html` | The page, icons and PWA meta tags |
| `src/AnimalTwentyOne/wwwroot/js/app.js` | The game on screen |
| `src/AnimalTwentyOne/wwwroot/js/texts.js` | All Danish and English text |
| `src/AnimalTwentyOne/wwwroot/js/cards.js` | Card drawings, including the animals |
| `src/AnimalTwentyOne/wwwroot/js/sounds.js` | Synthesized sounds |
| `src/AnimalTwentyOne/wwwroot/css/app.css` | All styling |
| `tests/AnimalTwentyOne.EngineTests` | Rules tests |
| `art/icon.svg` | The icon artwork |
| `tools/make-icons.ps1` | Renders the artwork to the icon sizes and copies the 512 px icon to the KidsGames front page (`KidsGames/billeder`) |

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/AnimalTwentyOne/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

AnimalTwentyOne is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft or any other rights holder (including Google). Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
