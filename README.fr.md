![Skyrim Placeholders](docs/images/banner.jpg)

# Skyrim Placeholders

[English](README.md) | **Français**

[![CI](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/ci.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/ci.yml)
[![CodeQL](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/codeql.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-placeholder/actions/workflows/codeql.yml)
[![Licence : GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

Un moulage en verre indique la place de chaque objet manquant dans la Citerne, au sanctuaire de Bromjunaar et
dans l’Underforge, sous la Forge céleste de Blancherive. Examinez l’emplacement pour obtenir un indice. Le verre
disparaît quand le véritable objet prend sa place.

- **15 trophées de la Guilde des voleurs.** Retrouvez les objets à remettre à Delvin et suivez vos petits contrats.
- **9 masques de prêtres-dragons.** Demandez au buste quel masque lui appartient et où chercher son propriétaire.
- **3 totems d’Hircine.** Les indices évoluent au fil des quêtes des Compagnons et des chasses avec Aela.

Un seul plugin léger, un seul menu SkyUI facultatif. Le mod fonctionne sans SKSE, ne modifie aucun record du jeu et
n’ajoute aucune quête au journal. Les textes en jeu sont en anglais.

[Télécharger le mod](https://github.com/LINDECKER-Charles/skyrim-placeholder/releases/latest) ·
[Installation](#installation) · [Réglages](#réglages)

*Les illustrations proviennent de rendus Blender. Les messages et le menu sont des maquettes.
[Crédits et méthode](docs/images/CREDITS.md).*

## Les 15 trophées

![Les étagères au départ, avec 15 moulages en verre](docs/images/shelves-missing.jpg)

| Examiner un moulage | Quelques contrats plus tard |
|---|---|
| ![Le message d'un moulage : quête et indice](docs/images/hint.jpg) | ![Une partie des trophées en place, les autres en verre](docs/images/shelves-progress.jpg) |

Tous les indices, étagère par étagère :

| Étagère de gauche | Étagère de droite | Buste et couronne |
|---|---|---|
| ![L'étagère de gauche et ses sept indices](docs/images/left-shelf.jpg) | ![L'étagère de droite et ses six indices](docs/images/right-shelf.jpg) | ![Le buste, la couronne et leurs indices](docs/images/bust-and-crown.jpg) |

Les noms sont ceux de la version anglaise du jeu.

| Trophées | Comment les obtenir | Ce que dit l'indice |
|---|---|---|
| Queen Bee Statue, Honningbrew Decanter, East Empire Shipping Map, Model Ship, Dwemer Puzzle Cube, Bust of the Gray Fox, Left Eye of the Falmer | Trouvés pendant les quêtes de la Guilde, puis remis à Delvin Mallory | La quête et le lieu. Une fois l'objet en poche, il vous envoie voir Delvin. |
| Jeweled Candlestick, Ornate Drinking Horn, Golden Ship Model, Golden Urn, Jeweled Goblet, Jeweled Pitcher, Jeweled Flagon | Cadeaux pour les petits contrats de Delvin et de Vex | Le nombre habituel de contrats, et combien vous en avez fait |
| Barenziah's Crown | *No Stone Unturned* | Combien de pierres vous avez trouvées, et à qui parler |

## Les neuf masques

![L'autel au départ, avec huit masques en verre](docs/images/altar-missing.jpg)

| Examiner un buste | Quelques prêtres plus tard |
|---|---|
| ![Le message d'un buste : nom, lieu et indice](docs/images/mask-hint.jpg) | ![Une partie des masques en place, les autres en verre](docs/images/altar-progress.jpg) |

| À qui est-il ? | Tous réunis |
|---|---|
| ![Chaque buste, son prêtre et son lieu](docs/images/whose.jpg) | ![L'autel ouvert, avec les neuf masques](docs/images/altar-full.jpg) |

Les noms sont ceux de la version anglaise du jeu.

| Buste | Ce que dit l'indice |
|---|---|
| Volsung, Vokun, Otar, Krosis | Le lieu, sa direction depuis une ville, et où repose le prêtre |
| Rahgot, Hevnoraak | La même chose, avec la quête du lieu |
| Morokei | *The Staff of Magnus*, la quête qui ouvre Labyrinthian |
| Nahkriin | *The World-Eater's Eyrie*. On n'y va qu'une fois : l'indice prévient de ne pas repartir sans le masque. |
| Konahrik | Il est dans la tête de l'autel, qui s'ouvre quand les huit autres sont en place ensemble |

Konahrik reste caché jusqu'à l'ouverture de l'autel, comme dans le jeu de base. Ensuite, son verre se montre quand vous
reprenez son masque. Un masque déjà apporté à l'autel n'a plus besoin d'indice : une fois l'autel ouvert, les bustes disent
seulement que leur place est gardée.

## Les trois totems d’Hircine

![Les trois socles, chacun avec son moulage en verre](docs/images/totems-missing.jpg)

| Examiner un socle | Le premier totem est revenu |
|---|---|
| ![Le message d'un socle : totem, quête, indice et progression](docs/images/totem-hint.jpg) | ![Un totem en place, les deux autres en verre](docs/images/totems-progress.jpg) |

| La salle | Quand un totem peut être posé |
|---|---|
| ![L'Underforge et ses trois socles](docs/images/underforge.jpg) | ![Le même socle deux fois : l'indice du mod, puis l'emplacement du jeu](docs/images/receptacle.jpg) |

Les totems viennent un par un, toujours dans le même ordre : Totem of the Hunt, Totem of Brotherhood, Totem of Fear. Les
noms sont ceux de la version anglaise du jeu.

| Quand | Ce que dit l'indice |
|---|---|
| L'histoire des Compagnons n'est pas finie | De la finir d'abord. Rien de plus, donc rien n'est dévoilé. |
| L'histoire est finie | À qui demander du travail, quel totem vient d'abord, combien sont revenus |
| Vous cherchez justement ce totem | Quoi faire une fois que vous l'avez |
| Vous n'avez pas le sang de la bête, ou plus | Qui prend part à la chasse d'habitude |
| Vous avez montré le totem à Aela | Rien : le socle est celui du jeu, et vous posez le totem |

## Installation

[Téléchargez l’archive](https://github.com/LINDECKER-Charles/skyrim-placeholder/releases/latest) et installez-la avec
votre gestionnaire de mods. Activez `SkyrimPlaceholders.esp` (marqué ESL). Skyrim Special Edition 1.5.97 ou ultérieur
suffit. [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604) ajoute le menu facultatif.

**Choisissez le pack ou les versions individuelles.** Le pack remplace
[les trophées](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder),
[les masques](https://github.com/LINDECKER-Charles/skyrim-labyrinthian-placeholder) et
[les totems](https://github.com/LINDECKER-Charles/skyrim-underforge-placeholder). Désactivez les mods individuels,
scripts compris. Utilisez une sauvegarde qui ne les a jamais chargés. Le pack ne migre pas leurs données.

## Réglages

SkyUI regroupe les quatre réglages sur une page, **Skyrim Placeholders**. Sans SkyUI, utilisez la console.

| Réglage | Par défaut | Console |
|---|---|---|
| Thieves Guild - Show hints | Oui | `set TGTP_ShowHints to 0` / `1` |
| Allow taking trophies back | Non | `set TGTP_LockTrophies to 1` / `0` |
| Dragon Priest Masks - Show hints | Oui | `set DPMP_ShowHints to 0` / `1` |
| Underforge - Show hints | Oui | `set UFTP_ShowHints to 0` / `1` |

Seuls les sept objets remis à Delvin peuvent être repris. Pour les masques, retirez-les comme d’habitude et le verre revient. Après avoir montré un totem à Aela, utilisez le socle du jeu.

![La page de réglages : indices activés, reprise des trophées désactivée](docs/images/menu.jpg)

Un trophée pris laisse son moulage en verre sur l'étagère. Activez ce verre avec l'objet dans votre sac pour l'y
remettre, même une fois le réglage désactivé. Les cadeaux des petits contrats et la couronne ne partent jamais, comme dans
le jeu de base.

Certains mods cherchent les objets du jeu de base eux-mêmes : le musée de
[Legacy of the Dragonborn](https://www.nexusmods.com/skyrimspecialedition/mods/11802), par exemple, les récupère sur ces
étagères. `set TGTP_LockTrophies to 2` ramène ces objets-là quelques secondes plus tard.

## Compatibilité

- **Sanctuaire de Bromjunaar.** Le verre suit les bustes du jeu. Les masques et les bustes ajoutés par d’autres mods restent inchangés.
- **Underforge.** Les moulages suivent les totems du jeu, même si un autre mod modifie les conditions de la chasse.
- **Refontes de la Citerne :** le plugin ne touche pas à la cellule, donc leur lumière, leur musique et leurs meubles
  restent. Si l'une d'elles déplace les trophées, les moulages suivent.
- **Remplacements de meshes et de textures :** un trophée remis à la Guilde utilise votre version. Le moulage en verre
  garde la forme du jeu de base.
- **Mods qui changent le nombre de contrats :** les moulages suivent la quête, quel que soit ce nombre. Seul le nombre
  « habituel » de l'indice est celui du jeu de base.
- **Unofficial Skyrim Special Edition Patch :** fonctionne avec ou sans. Sans lui, le Jeweled Pitcher n'arrive jamais sur
  son étagère dans le jeu de base ; ce mod l'y met.

## Désinstallation

Allez dans la Citerne, tapez `set TGTP_LockTrophies to 2`, attendez une dizaine de secondes que les objets du jeu
reviennent, sortez de la Citerne et sauvegardez. Retirez ensuite le mod. Un trophée que vous
portez reste dans votre sac.

## Compilation

[Compiler le pack et mettre à jour une dépendance](docs/build.md) · [Recréer les illustrations](tools/visuals/README.md) ·
[Préparer la vidéo](tools/video/README.md)

## Licence

[GPL-3.0-or-later](LICENSE) pour le plugin, les scripts et l'outil. Les moulages en verre de la release dérivent des
meshes de Skyrim, qui appartiennent à Bethesda Softworks.
