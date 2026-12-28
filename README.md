# Bag of Holding (ModernUO)

A small add-on for [ModernUO](https://github.com/modernuo/ModernUO) shards: a bag whose contents weigh
nothing to whoever carries it. How much lighter they are, and how much the bag holds, is up to you.

- Holds up to 400 stones and 125 items. The tooltip shows the full weight inside, the limit and the
  weight reduction.
- The contents still count towards the backpack's own item limit.
- The bag keeps its weight limit in a bank box and in a secure container, so it can't be overfilled
  there and carried off.
- A bag of holding can't go inside another one, not even hidden in a pouch.
- It is an ordinary bag otherwise: it can be dyed, traded and looted, and it is lost on death like
  anything else that isn't blessed or insured.

## How players get one

Tailors make it: double-click a sewing kit and open Miscellaneous. It needs Tailoring 100 or higher and
is guaranteed at 120.

| Material | Quantity |
|---|---|
| Cloth | 50 |
| Barbed leather | 20 |
| Diamond | 10 |
| Gate Travel scroll | 5 |

Staff can also add one with `[add BagOfHolding`.

## Install

The add-on changes none of ModernUO's own files. From your ModernUO folder:

1. Put this repository in `Projects/UOContent/Custom/BagOfHolding`, as a copy or as a submodule:
   ```sh
   git submodule add https://github.com/Kol-ri/modernuo-bag-of-holding Projects/UOContent/Custom/BagOfHolding
   ```
2. Copy the serialization file to where ModernUO keeps them:
   ```sh
   cp Projects/UOContent/Custom/BagOfHolding/Migrations/*.json Projects/UOContent/Migrations/
   ```
3. Rebuild and restart the server.

## Settings

All optional. Add them under `settings` in `Distribution/Configuration/modernuo.json`; they are read at
start-up and apply to every bag, including those already in the world.

| Setting | Default | What it does |
|---|---|---|
| `bagOfHolding.weightReduction` | `100` | How much lighter the contents are, in percent (0 to 100). |
| `bagOfHolding.maxWeight` | `400` | The most the contents may really weigh, in stones (at least 1). |
| `bagOfHolding.maxItems` | `125` | The most items it holds. |
| `bagOfHolding.craftable` | `true` | `false` removes the Tailoring recipe. Existing bags stay. |

## Remove

Delete the bags in the world (`[global delete where BagOfHolding`), which also deletes what is in them,
so have players empty theirs first. Then `[save`, stop the server, remove the folder and
`Projects/UOContent/Migrations/Server.Items.BagOfHolding.v0.json`, and rebuild.

## Licence

GPL v3, the same as ModernUO. See [LICENSE](LICENSE).
